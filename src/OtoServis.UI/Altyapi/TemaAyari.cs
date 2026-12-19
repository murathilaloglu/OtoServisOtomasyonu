using System.IO;
using System.Text.Json;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Tema yönetimi: OtoSis'e özel kırmızı-beyaz paleti tanımlar ve
/// kullanıcının son seçtiği paleti hatırlar.
/// </summary>
public static class TemaAyari
{
    private const string Tema = "WXI";
    public const string KirmiziBeyazPalet = "OtoSis Kırmızı-Beyaz";

    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "OtoServisOtomasyonu", "tema.json");

    public static void Uygula()
    {
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        KirmiziBeyazPaletiTanimla();

        string? kayitliPalet = null;
        try
        {
            if (File.Exists(Dosya))
                kayitliPalet = JsonSerializer.Deserialize<string>(File.ReadAllText(Dosya));
        }
        catch (Exception)
        {
            // Ayar dosyası bozuksa marka paletiyle devam edilir
        }

        // İlk açılışta (kayıt yoksa) marka paleti kullanılır
        UserLookAndFeel.Default.SetSkinStyle(Tema,
            string.IsNullOrWhiteSpace(kayitliPalet) ? KirmiziBeyazPalet : kayitliPalet);
    }

    /// <summary>
    /// WXI temasının varsayılan paletini kopyalar, vurgu renklerini marka kırmızısıyla değiştirir
    /// ve yeni paleti temaya ekler. Palet, başlık çubuğundaki palet seçicide de görünür.
    /// </summary>
    private static void KirmiziBeyazPaletiTanimla()
    {
        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
        if (skin.CustomSvgPalettes.Any(p => p.Key.Name == KirmiziBeyazPalet))
            return;

        var degisenRenkler = new Dictionary<string, Color>
        {
            ["Accent Paint"] = Marka.Kirmizi,           // seçili menü, ana butonlar, odak
            ["Accent Paint Light"] = Marka.AcikKirmizi, // vurgunun açık tonu (seçili satır vb.)
            ["Accent Brush"] = Color.White,             // kırmızı zemin üstündeki yazı
            ["Accent Brush Light"] = Color.White,
            ["Key Paint"] = Marka.KoyuKirmizi,          // başlık bölgeleri
            ["Key Brush"] = Color.White
        };

        var temel = skin.SvgPalettes[Skin.DefaultSkinPaletteName];
        // GEÇİCİ TEŞHİS: palet renk adlarını dosyaya yaz
        try
        {
            File.WriteAllLines(Path.Combine(AppContext.BaseDirectory, "palet-renkleri.txt"),
                temel.Colors.Select(c => $"{c.Name}\t#{c.Value.R:X2}{c.Value.G:X2}{c.Value.B:X2}"));
        }
        catch (Exception) { }
        var palet = new SvgPalette();
        foreach (var renk in temel.Colors)
        {
            var yeniRenk = degisenRenkler.TryGetValue(renk.Name, out var r) ? r : renk.Value;
            palet.Colors.Add(new SvgColor(renk.Name, yeniRenk));
        }

        skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, KirmiziBeyazPalet), palet);
    }

    public static void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
            File.WriteAllText(Dosya, JsonSerializer.Serialize(UserLookAndFeel.Default.ActiveSvgPaletteName));
        }
        catch (Exception)
        {
            // Tema kaydedilemezse uygulama çalışmaya devam eder
        }
    }
}
