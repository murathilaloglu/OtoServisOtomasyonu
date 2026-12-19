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

        // WXI paletindeki mavi tonların yerine marka kırmızısı tonları
        var degisenRenkler = new Dictionary<string, Color>
        {
            ["Primary Background 100"] = Color.FromArgb(255, 205, 210),  // seçili satır / öğe zemini
            ["Primary Background 0"] = Marka.Kirmizi,                    // ana butonlar, seçili menü çizgisi
            ["Primary Background -100"] = Marka.KoyuKirmizi,             // üzerine gelince
            ["Primary Background -200"] = Color.FromArgb(142, 20, 20),   // basılıyken
            ["Primary Foreground 100"] = Color.White,
            ["Primary Foreground 25"] = Color.FromArgb(239, 154, 154),
            ["Secondary Background 0"] = Marka.Kirmizi,
            ["Secondary Background -100"] = Marka.KoyuKirmizi,
            ["Secondary Background -200"] = Color.FromArgb(142, 20, 20),
            ["Secondary Foreground 100"] = Color.White,
            ["Secondary Foreground 25"] = Color.FromArgb(239, 154, 154),
            ["Edit Background -100"] = Marka.AcikKirmizi,                // odaklanan kutu / vurgulu satır
            ["Edit Background -200"] = Color.FromArgb(255, 224, 228),
            ["Blue"] = Marka.Kirmizi
        };

        var temel = skin.SvgPalettes[Skin.DefaultSkinPaletteName];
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
