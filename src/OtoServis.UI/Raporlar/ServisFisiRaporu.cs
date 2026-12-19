using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Raporlar;

/// <summary>
/// İş emrinin müşteriye verilen A4 servis fişi (DevExpress XtraReports).
/// Rapor tasarımcı yerine kodla kurulur: her bölüm ayrı bir metotta, alt alta yerleştirilir.
/// Ölçüler kodda 0,1 mm cinsinden yazılır (A4 genişliği 2100) ve M() ile raporun birimine
/// (inçin yüzde biri) çevrilir. Yazdırma önizlemesinden PDF olarak da kaydedilebilir.
/// </summary>
public class ServisFisiRaporu : XtraReport
{
    // Kullanılabilir sayfa genişliği: 2100 - 2 × 120 kenar boşluğu
    private const float Genislik = 1860f;
    private const float SatirYuksekligi = 62f;

    private static readonly Color Kirmizi = Marka.Kirmizi;
    private static readonly Color KoyuGri = Color.FromArgb(31, 41, 55);
    private static readonly Color Gri = Color.FromArgb(107, 114, 128);
    private static readonly Color AcikGri = Color.FromArgb(243, 244, 246);
    private static readonly Color CizgiGri = Color.FromArgb(209, 213, 219);

    private static DXFont Yazi(float boyut, bool kalin = false) =>
        new("Segoe UI", boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular);

    /// <summary>0,1 mm → inçin yüzde biri (1/100 inç = 0,254 mm).</summary>
    private static float M(float onDaMm) => onDaMm / 2.54f;

    private static RectangleF R(float x, float y, float g, float y2) => new(M(x), M(y), M(g), M(y2));

    private static PaddingInfo P(float sol, float sag, float ust, float alt) =>
        new((int)M(sol), (int)M(sag), (int)M(ust), (int)M(alt));

    private readonly DetailBand _govde = new() { HeightF = 0 };
    private float _y;   // bir sonraki bölümün başlayacağı dikey konum

    public ServisFisiRaporu(ServisKaydi k)
    {
        ReportUnit = ReportUnit.HundredthsOfAnInch;   // kodla eklenen kontrollerin varsayılan birimi
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(M(120), M(120), M(230), M(110));   // üstte deneme sürümü uyarısına yer kalsın
        Font = Yazi(9);
        DisplayName = $"Servis Fişi {k.Arac.Plaka} #{k.Id}";   // PDF kaydederken önerilen dosya adı

        Bands.Add(new TopMarginBand { HeightF = M(230) });
        Bands.Add(_govde);
        Bands.Add(AltBilgiBandi());

        BaslikBolumu(k);
        BilgiBolumu(k);
        SikayetBolumu(k);
        IscilikBolumu(k);
        ParcaBolumu(k);
        ToplamBolumu(k);
        ImzaBolumu();

        _govde.HeightF = M(_y);
    }

    // ------------------------------------------------------------------
    //  Bölümler
    // ------------------------------------------------------------------

    private void BaslikBolumu(ServisKaydi k)
    {
        Ekle(new XRPictureBox
        {
            ImageSource = new ImageSource(Marka.Logo),
            Sizing = ImageSizeMode.ZoomImage,
            BoundsF = R(0, 0, 150, 150)
        });
        Ekle(Etiket(Marka.Ad, 175, 8, 500, 90, Yazi(22, true), KoyuGri));
        Ekle(Etiket("OTO SERVİS SİSTEMİ", 178, 98, 500, 40, Yazi(8, true), Kirmizi));

        Ekle(Etiket("SERVİS FİŞİ", Genislik - 900, 0, 900, 80, Yazi(18, true), Kirmizi, TextAlignment.TopRight));
        Ekle(Etiket($"İş Emri No: #{k.Id}", Genislik - 900, 82, 900, 40, Yazi(9.5f, true), KoyuGri, TextAlignment.TopRight));
        Ekle(Etiket($"Düzenlenme: {DateTime.Now:dd.MM.yyyy HH:mm}", Genislik - 900, 120, 900, 38, Yazi(8.5f), Gri, TextAlignment.TopRight));

        Ekle(new XRLine { BoundsF = R(0, 172, Genislik, 14), ForeColor = Kirmizi, LineWidth = 4 });
        _y = 210;
    }

    private void BilgiBolumu(ServisKaydi k)
    {
        var a = k.Arac;
        var satirlar = new (string, string, string, string)[]
        {
            ("Müşteri", a.Musteri.AdSoyad, "Plaka", a.Plaka),
            ("Telefon", a.Musteri.Telefon, "Araç", $"{a.Marka} {a.Model} ({a.Yil})"),
            ("Danışman", k.Danisman.AdSoyad, "Kilometre", $"{k.Kilometre:N0} km"),
            ("Usta", k.Usta?.AdSoyad ?? "-", "Giriş Tarihi", $"{k.GirisTarihi:dd.MM.yyyy HH:mm}"),
            ("Durum", k.Durum.Metin(), "Teslim Tarihi", k.TeslimTarihi?.ToString("dd.MM.yyyy HH:mm") ?? "-")
        };

        var tablo = YeniTablo(_y);
        foreach (var (e1, d1, e2, d2) in satirlar)
        {
            var satir = new XRTableRow { HeightF = M(SatirYuksekligi) };
            satir.Cells.Add(Hucre(e1, 280, Yazi(8.5f, true), Gri, AcikGri));
            satir.Cells.Add(Hucre(d1, 650, Yazi(9.5f), KoyuGri));
            satir.Cells.Add(Hucre(e2, 280, Yazi(8.5f, true), Gri, AcikGri));
            satir.Cells.Add(Hucre(d2, 650, Yazi(9.5f, true), KoyuGri));
            tablo.Rows.Add(satir);
        }
        TabloyuBitir(tablo, satirlar.Length);
    }

    private void SikayetBolumu(ServisKaydi k)
    {
        BolumBasligi("MÜŞTERİ ŞİKÂYETİ");
        var metin = Etiket(k.SikayetMetni, 0, _y, Genislik, 70, Yazi(9.5f), KoyuGri);
        metin.Multiline = true;
        metin.CanGrow = true;
        metin.WordWrap = true;
        metin.Padding = P(20, 20, 12, 12);
        metin.BackColor = AcikGri;
        Ekle(metin);
        _y += 70 + 40;
    }

    private void IscilikBolumu(ServisKaydi k)
    {
        BolumBasligi("İŞÇİLİK");
        var sutunlar = new (string, float, TextAlignment)[]
        {
            ("Yapılan İşlem", 1460, TextAlignment.MiddleLeft),
            ("Tutar", 400, TextAlignment.MiddleRight)
        };
        var satirlar = k.Islemler
            .Select(i => new[] { i.Aciklama, i.Ucret.ToString("c2") })
            .ToList();
        KalemTablosu(sutunlar, satirlar, "Bu iş emrine işçilik eklenmemiş.");
    }

    private void ParcaBolumu(ServisKaydi k)
    {
        BolumBasligi("KULLANILAN PARÇALAR");
        var sutunlar = new (string, float, TextAlignment)[]
        {
            ("Kod", 300, TextAlignment.MiddleLeft),
            ("Parça", 760, TextAlignment.MiddleLeft),
            ("Adet", 200, TextAlignment.MiddleCenter),
            ("Birim Fiyat", 300, TextAlignment.MiddleRight),
            ("Tutar", 300, TextAlignment.MiddleRight)
        };
        var satirlar = k.KullanilanParcalar
            .Select(p => new[] { p.Parca.ParcaKodu, p.Parca.Ad, p.Adet.ToString(), p.BirimFiyat.ToString("c2"), p.ToplamTutar.ToString("c2") })
            .ToList();
        KalemTablosu(sutunlar, satirlar, "Bu iş emrinde parça kullanılmamış.");
    }

    private void ToplamBolumu(ServisKaydi k)
    {
        const float sol = Genislik - 760;
        var tablo = YeniTablo(_y, sol, 760);

        void Satir(string etiket, string deger, bool vurgulu)
        {
            var satir = new XRTableRow { HeightF = M(vurgulu ? 86 : SatirYuksekligi) };
            var renk = vurgulu ? Color.White : KoyuGri;
            var zemin = vurgulu ? Kirmizi : Color.Transparent;
            satir.Cells.Add(Hucre(etiket, 400, Yazi(vurgulu ? 11 : 9.5f, vurgulu), renk, zemin));
            satir.Cells.Add(Hucre(deger, 360, Yazi(vurgulu ? 13 : 9.5f, true), renk, zemin, TextAlignment.MiddleRight));
            tablo.Rows.Add(satir);
        }

        Satir("İşçilik Toplamı", k.IscilikToplami.ToString("c2"), false);
        Satir("Parça Toplamı", k.ParcaToplami.ToString("c2"), false);
        Satir("GENEL TOPLAM", k.GenelToplam.ToString("c2"), true);

        tablo.Borders = BorderSide.None;
        tablo.HeightF = M(SatirYuksekligi * 2 + 86);
        tablo.EndInit();
        Ekle(tablo);
        _y += SatirYuksekligi * 2 + 86 + 60;
    }

    private void ImzaBolumu()
    {
        const float kutu = 820;
        foreach (var (baslik, x) in new[] { ("Teslim Eden (Servis)", 0f), ("Teslim Alan (Müşteri)", Genislik - kutu) })
        {
            Ekle(Etiket(baslik, x, _y, kutu, 44, Yazi(9, true), KoyuGri, TextAlignment.TopCenter));
            Ekle(new XRLine { BoundsF = R(x + 60, _y + 190, kutu - 120, 10), ForeColor = CizgiGri, LineWidth = 2 });
            Ekle(Etiket("Ad Soyad / İmza", x, _y + 205, kutu, 36, Yazi(7.5f), Gri, TextAlignment.TopCenter));
        }
        _y += 260;
    }

    private static BottomMarginBand AltBilgiBandi()
    {
        var bant = new BottomMarginBand { HeightF = M(110) };
        bant.Controls.Add(new XRLine { BoundsF = R(0, 10, Genislik, 8), ForeColor = CizgiGri });
        bant.Controls.Add(Etiket($"{Marka.Ad} • {Marka.AltBaslik} ile oluşturulmuştur. Fiyatlar düzenlenme tarihindeki servis fiyatlarıdır.",
            0, 26, 1400, 40, Yazi(7.5f), Gri));
        bant.Controls.Add(new XRPageInfo
        {
            BoundsF = R(Genislik - 400, 26, 400, 40),
            TextFormatString = "Sayfa {0} / {1}",
            Font = Yazi(7.5f),
            ForeColor = Gri,
            TextAlignment = TextAlignment.TopRight
        });
        return bant;
    }

    // ------------------------------------------------------------------
    //  Yardımcılar
    // ------------------------------------------------------------------

    private void Ekle(XRControl kontrol) => _govde.Controls.Add(kontrol);

    private void BolumBasligi(string metin)
    {
        Ekle(new XRPanel { BoundsF = R(0, _y + 6, 8, 36), BackColor = Kirmizi, Borders = BorderSide.None });
        Ekle(Etiket(metin, 22, _y, 1200, 48, Yazi(10, true), KoyuGri));
        _y += 58;
    }

    /// <summary>Kırmızı başlık satırı + kalem satırları; kalem yoksa tek satırlık bilgi notu.</summary>
    private void KalemTablosu((string Baslik, float Genislik, TextAlignment Hiza)[] sutunlar, List<string[]> satirlar, string bosMetin)
    {
        if (satirlar.Count == 0)
        {
            Ekle(Etiket(bosMetin, 20, _y, Genislik, 50, Yazi(9), Gri));
            _y += 50 + 40;
            return;
        }

        var tablo = YeniTablo(_y);
        var baslik = new XRTableRow { HeightF = M(SatirYuksekligi) };
        foreach (var s in sutunlar)
            baslik.Cells.Add(Hucre(s.Baslik, s.Genislik, Yazi(8.5f, true), Color.White, Kirmizi, s.Hiza));
        tablo.Rows.Add(baslik);

        for (var i = 0; i < satirlar.Count; i++)
        {
            var satir = new XRTableRow { HeightF = M(SatirYuksekligi) };
            var zemin = i % 2 == 1 ? AcikGri : Color.White;   // okunurluk için zebra satırlar
            for (var j = 0; j < sutunlar.Length; j++)
                satir.Cells.Add(Hucre(satirlar[i][j], sutunlar[j].Genislik, Yazi(9), KoyuGri, zemin, sutunlar[j].Hiza));
            tablo.Rows.Add(satir);
        }
        TabloyuBitir(tablo, satirlar.Count + 1);
    }

    private static XRTable YeniTablo(float y, float x = 0, float genislik = Genislik)
    {
        var tablo = new XRTable
        {
            BoundsF = R(x, y, genislik, 0),
            Borders = BorderSide.Bottom,
            BorderColor = CizgiGri,
            BorderWidth = 1
        };
        tablo.BeginInit();
        return tablo;
    }

    private void TabloyuBitir(XRTable tablo, int satirSayisi)
    {
        tablo.HeightF = M(satirSayisi * SatirYuksekligi);
        tablo.EndInit();
        Ekle(tablo);
        _y += satirSayisi * SatirYuksekligi + 40;
    }

    private static XRTableCell Hucre(string metin, float genislik, DXFont yazi, Color renk,
                                     Color? zemin = null, TextAlignment hiza = TextAlignment.MiddleLeft) => new()
    {
        Text = metin,
        WidthF = M(genislik),
        Font = yazi,
        ForeColor = renk,
        BackColor = zemin ?? Color.Transparent,
        TextAlignment = hiza,
        Padding = P(16, 16, 0, 0),
        Borders = BorderSide.Bottom,
        BorderColor = CizgiGri
    };

    private static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, DXFont yazi, Color renk,
                                  TextAlignment hiza = TextAlignment.TopLeft) => new()
    {
        Text = metin,
        BoundsF = R(x, y, genislik, yukseklik),
        Font = yazi,
        ForeColor = renk,
        TextAlignment = hiza,
        Padding = P(0, 0, 0, 0)
    };
}
