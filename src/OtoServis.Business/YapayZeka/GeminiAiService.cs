using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OtoServis.Business.YapayZeka;

/// <summary>
/// Google Gemini API (generateContent uç noktası) ile ön teşhis üreten servis.
/// Resmi SDK yerine doğrudan HttpClient + JSON kullanılır; böylece isteğin ve yanıtın
/// yapısı kodda açıkça görülür.
/// </summary>
public class GeminiAiService : IAiService
{
    // Model adı belirtilmezse Google'ın güncel Flash-Lite modelini gösteren takma adı kullanılır.
    // Testlerde Flash-Lite yaklaşık 3-4 sn, Flash yaklaşık 40 sn'de yanıt verdi; ön teşhis için Lite yeterli.
    public const string VarsayilanModel = "gemini-flash-lite-latest";

    private const string UcNokta = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

    // HttpClient her istekte yeniden oluşturulmaz; uygulama boyunca tek örnek kullanılır.
    private static readonly HttpClient Http = new(new SocketsHttpHandler
    {
        ConnectTimeout = TimeSpan.FromSeconds(10),
        ConnectCallback = Ipv4OncelikliBaglan
    })
    { Timeout = TimeSpan.FromSeconds(90) };

    /// <summary>
    /// Bazı ev/okul ağlarında IPv6 görünür ama çalışmaz; .NET önce IPv6'yı deneyip uzun süre bekler.
    /// Tarayıcılar bunu otomatik atlar. Burada önce IPv4 adresleri denenir, olmazsa IPv6'ya geçilir.
    /// </summary>
    private static async ValueTask<Stream> Ipv4OncelikliBaglan(SocketsHttpConnectionContext baglam, CancellationToken iptal)
    {
        var adresler = await Dns.GetHostAddressesAsync(baglam.DnsEndPoint.Host, iptal);
        Exception? sonHata = null;

        foreach (var adres in adresler.OrderBy(a => a.AddressFamily == AddressFamily.InterNetwork ? 0 : 1))
        {
            var soket = new Socket(adres.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                using var adresSuresi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
                adresSuresi.CancelAfter(TimeSpan.FromSeconds(5));
                await soket.ConnectAsync(adres, baglam.DnsEndPoint.Port, adresSuresi.Token);
                return new NetworkStream(soket, ownsSocket: true);
            }
            catch (Exception ex) when (!iptal.IsCancellationRequested)
            {
                soket.Dispose();
                sonHata = ex;
            }
        }

        throw new HttpRequestException("Gemini sunucusuna bağlanılamadı.", sonHata);
    }

    private const string SistemTalimati =
        """
        Sen deneyimli bir oto servis ustası ve arıza teşhis uzmanısın.
        Servis danışmanının girdiği araç bilgisi ve müşteri şikâyetine göre bir ÖN TEŞHİS hazırla
        ve şikâyeti gidermek için gereken işçilik ile parçaları öner.
        Kurallar:
        - Tüm metinleri Türkçe, kısa ve sade yaz.
        - olasiNedenler ve onerilenKontroller: 2-4 kısa madde.
        - aciliyet: Düşük, Orta veya Yüksek. aciliyetGerekcesi: tek cümle.
        - islemler: yapılacak işçilik kalemleri. iscilikSaati, işin standart süresidir (örnek: balata değişimi 1, yağ değişimi 0.5).
        - parcalar: önce verilen servis kataloğundan uygun parçayı seç ve parcaKodu alanına katalogdaki kodu aynen yaz.
          Katalogda uygun parça yoksa parcaKodu alanını boş bırak ve ad alanına genel parça adını yaz.
        - oncelik: yalnızca şikâyeti gidermek için şart olan kalemler "Gerekli".
          Kilometre ve yaşa göre mantıklı olan ama şikâyetle doğrudan ilgili olmayan bakım/önleyici kalemleri
          "Önerilen" olarak ekle (en fazla 2-3 kalem); müşteri bunları isteyip istememeye kendisi karar verecek.
        - ASLA fiyat veya tutar yazma; fiyatları servis kendi hesaplar.
        - Şikâyet araçla ilgili değilse veya anlaşılmıyorsa listeleri boş bırak ve bunu olasiNedenler'de belirt.
        """;

    /// <summary>
    /// Yanıtın JSON şeması. Gemini bu şemaya uyan JSON döndürür (structured output);
    /// böylece metin ayrıştırmaya gerek kalmaz ve sonuç doğrudan nesnelere dönüştürülür.
    /// </summary>
    private static JsonObject YanitSemasi()
    {
        static JsonObject Metin() => new() { ["type"] = "STRING" };
        static JsonObject Oncelik() => new() { ["type"] = "STRING", ["enum"] = new JsonArray("Gerekli", "Önerilen") };
        static JsonObject MetinListesi() => new() { ["type"] = "ARRAY", ["items"] = Metin() };
        static JsonObject Nesne(JsonObject alanlar, params string[] zorunlu) => new()
        {
            ["type"] = "OBJECT",
            ["properties"] = alanlar,
            ["required"] = new JsonArray(zorunlu.Select(z => (JsonNode)z).ToArray())
        };

        return Nesne(new JsonObject
        {
            ["olasiNedenler"] = MetinListesi(),
            ["onerilenKontroller"] = MetinListesi(),
            ["aciliyet"] = new JsonObject { ["type"] = "STRING", ["enum"] = new JsonArray("Düşük", "Orta", "Yüksek") },
            ["aciliyetGerekcesi"] = Metin(),
            ["islemler"] = new JsonObject
            {
                ["type"] = "ARRAY",
                ["items"] = Nesne(new JsonObject
                {
                    ["aciklama"] = Metin(),
                    ["iscilikSaati"] = new JsonObject { ["type"] = "NUMBER" },
                    ["oncelik"] = Oncelik()
                }, "aciklama", "iscilikSaati", "oncelik")
            },
            ["parcalar"] = new JsonObject
            {
                ["type"] = "ARRAY",
                ["items"] = Nesne(new JsonObject
                {
                    ["parcaKodu"] = Metin(),
                    ["ad"] = Metin(),
                    ["adet"] = new JsonObject { ["type"] = "INTEGER" },
                    ["oncelik"] = Oncelik()
                }, "parcaKodu", "ad", "adet", "oncelik")
            }
        }, "olasiNedenler", "onerilenKontroller", "aciliyet", "aciliyetGerekcesi", "islemler", "parcalar");
    }

    private readonly string _apiAnahtari;
    private readonly string _model;

    public GeminiAiService(string apiAnahtari, string? model = null)
    {
        if (!AnahtarGecerliMi(apiAnahtari))
            throw new AiServisException(
                "Gemini API anahtarı ayarlanmamış.\n" +
                "appsettings.Local.json dosyasındaki \"Gemini:ApiKey\" alanına Google AI Studio'dan aldığınız anahtarı yazın.");

        _apiAnahtari = apiAnahtari.Trim();
        _model = string.IsNullOrWhiteSpace(model) || model.StartsWith("BURAYA", StringComparison.OrdinalIgnoreCase)
            ? VarsayilanModel
            : model.Trim();
    }

    /// <summary>Anahtar boş veya örnek dosyadaki yer tutucu ise kullanılamaz.</summary>
    public static bool AnahtarGecerliMi(string? anahtar) =>
        !string.IsNullOrWhiteSpace(anahtar) && !anahtar.StartsWith("BURAYA", StringComparison.OrdinalIgnoreCase);

    public async Task<TeshisSonucu> OnTeshisUretAsync(TeshisIstegi istek, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(istek.Sikayet))
            throw new AiServisException("Ön teşhis için önce şikâyet metni girilmelidir.");

        var govde = IstekGovdesiOlustur(istek);

        // Gemini yoğunken geçici hata (5xx / 429) dönebilir: kısa bekleyip en fazla 2 kez yeniden denenir.
        for (var deneme = 1; ; deneme++)
        {
            var (kod, icerik) = await GonderAsync(govde, iptal);

            if ((int)kod >= 200 && (int)kod < 300)
                return SonucuCikar(icerik);

            var geciciHata = kod == HttpStatusCode.TooManyRequests || (int)kod >= 500;
            if (!geciciHata || deneme == 3)
                throw new AiServisException(HataMesaji(kod, icerik));

            await Task.Delay(TimeSpan.FromSeconds(1.5 * deneme), iptal);
        }
    }

    /// <summary>İsteği bir kez gönderir; durum kodunu ve yanıt metnini döndürür.</summary>
    private async Task<(HttpStatusCode Kod, string Icerik)> GonderAsync(JsonObject govde, CancellationToken iptal)
    {
        using var mesaj = new HttpRequestMessage(HttpMethod.Post, string.Format(UcNokta, _model))
        {
            Content = JsonContent.Create(govde)
        };
        // Anahtar adrese (URL) değil başlığa yazılır; böylece log'larda görünmez.
        mesaj.Headers.Add("x-goog-api-key", _apiAnahtari);

        HttpResponseMessage yanit;
        try
        {
            yanit = await Http.SendAsync(mesaj, iptal);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new AiServisException("Gemini zamanında yanıt vermedi. Lütfen tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new AiServisException("Gemini'ye bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }

        using (yanit)
            return (yanit.StatusCode, await yanit.Content.ReadAsStringAsync(iptal));
    }

    /// <summary>generateContent isteğinin JSON gövdesi.</summary>
    private static JsonObject IstekGovdesiOlustur(TeshisIstegi istek)
    {
        var metin = new StringBuilder()
            .AppendLine($"Araç: {istek.Marka} {istek.Model} ({istek.ModelYili})")
            .AppendLine($"Kilometre: {istek.Kilometre:N0} km")
            .AppendLine($"Müşteri şikâyeti: {istek.Sikayet}")
            .AppendLine()
            .AppendLine("Servis parça kataloğu (kod | ad | stok):");

        foreach (var p in istek.ParcaKatalogu)
            metin.AppendLine($"{p.Kod} | {p.Ad} | {p.Stok}");

        return new JsonObject
        {
            ["systemInstruction"] = new JsonObject
            {
                ["parts"] = new JsonArray(new JsonObject { ["text"] = SistemTalimati })
            },
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = metin.ToString() })
            }),
            ["generationConfig"] = new JsonObject
            {
                ["temperature"] = 0.3,
                ["maxOutputTokens"] = 4096,
                ["responseMimeType"] = "application/json",
                ["responseSchema"] = YanitSemasi(),
                // Ön teşhis için uzun "düşünme" gerekmez; düşük seviye yanıtı belirgin şekilde hızlandırır.
                ["thinkingConfig"] = new JsonObject { ["thinkingLevel"] = "low" }
            }
        };
    }

    /// <summary>Yanıttaki JSON metnini alır ve TeshisSonucu nesnesine dönüştürür.</summary>
    private static TeshisSonucu SonucuCikar(string json)
    {
        try
        {
            var kok = JsonNode.Parse(json);
            var aday = kok?["candidates"]?[0];

            var parcalar = aday?["content"]?["parts"]?.AsArray();
            var metin = parcalar is null
                ? ""
                : string.Concat(parcalar
                    .Where(p => p?["thought"]?.GetValue<bool>() != true)   // modelin "düşünme" parçaları alınmaz
                    .Select(p => p?["text"]?.GetValue<string>() ?? ""));

            if (string.IsNullOrWhiteSpace(metin))
            {
                var neden = aday?["finishReason"]?.GetValue<string>()
                            ?? kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
                throw new AiServisException(neden == "SAFETY"
                    ? "Gemini bu şikâyet metni için yanıt üretmedi (güvenlik filtresi)."
                    : "Gemini boş yanıt döndürdü. Lütfen tekrar deneyin.");
            }

            var dto = JsonSerializer.Deserialize<TeshisDto>(metin, JsonAyarlari)
                      ?? throw new AiServisException("Gemini'den gelen teşhis okunamadı.");
            return dto.Donustur();
        }
        catch (JsonException ex)
        {
            throw new AiServisException("Gemini'den gelen yanıt okunamadı.", ex);
        }
    }

    private static readonly JsonSerializerOptions JsonAyarlari = new() { PropertyNameCaseInsensitive = true };

    // ---- Gemini'nin JSON yanıtına birebir karşılık gelen veri aktarım sınıfları (DTO) ----

    private sealed class TeshisDto
    {
        public List<string> OlasiNedenler { get; set; } = [];
        public List<string> OnerilenKontroller { get; set; } = [];
        public string Aciliyet { get; set; } = "";
        public string AciliyetGerekcesi { get; set; } = "";
        public List<IslemDto> Islemler { get; set; } = [];
        public List<ParcaDto> Parcalar { get; set; } = [];

        public TeshisSonucu Donustur() => new(
            OlasiNedenler, OnerilenKontroller, Aciliyet, AciliyetGerekcesi,
            Islemler.Where(i => !string.IsNullOrWhiteSpace(i.Aciklama))
                    .Select(i => new OnerilenIslem(i.Aciklama.Trim(), Math.Max(0, i.IscilikSaati), i.Oncelik == "Gerekli"))
                    .ToList(),
            Parcalar.Where(p => !string.IsNullOrWhiteSpace(p.Ad) || !string.IsNullOrWhiteSpace(p.ParcaKodu))
                    .Select(p => new OnerilenParca(p.ParcaKodu?.Trim() ?? "", p.Ad.Trim(), Math.Max(1, p.Adet), p.Oncelik == "Gerekli"))
                    .ToList());
    }

    private sealed class IslemDto
    {
        public string Aciklama { get; set; } = "";
        public decimal IscilikSaati { get; set; }
        public string Oncelik { get; set; } = "";
    }

    private sealed class ParcaDto
    {
        public string? ParcaKodu { get; set; }
        public string Ad { get; set; } = "";
        public int Adet { get; set; }
        public string Oncelik { get; set; } = "";
    }

    /// <summary>HTTP hata kodlarını kullanıcının anlayacağı Türkçe mesajlara çevirir.</summary>
    private static string HataMesaji(HttpStatusCode kod, string icerik)
    {
        string? apiMesaji = null;
        try { apiMesaji = JsonNode.Parse(icerik)?["error"]?["message"]?.GetValue<string>(); }
        catch (JsonException) { /* gövde JSON değilse yok sayılır */ }

        return kod switch
        {
            HttpStatusCode.BadRequest when apiMesaji?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true
                => "Gemini API anahtarı geçersiz. appsettings.Local.json dosyasındaki anahtarı kontrol edin.",
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                => "Gemini API anahtarının bu işleme yetkisi yok. Anahtarı kontrol edin.",
            HttpStatusCode.NotFound
                => "Ayarlardaki Gemini model adı bulunamadı. \"Gemini:Model\" alanını boş bırakmayı deneyin.",
            HttpStatusCode.TooManyRequests
                => "Gemini kullanım kotası doldu. Biraz bekleyip tekrar deneyin.",
            >= HttpStatusCode.InternalServerError
                => "Gemini servisinde geçici bir sorun var. Biraz sonra tekrar deneyin.",
            _ => $"Gemini isteği başarısız oldu ({(int)kod}). {apiMesaji}"
        };
    }
}
