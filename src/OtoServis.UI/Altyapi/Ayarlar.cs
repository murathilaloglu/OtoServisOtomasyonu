using Microsoft.Extensions.Configuration;
using OtoServis.Business.YapayZeka;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// appsettings.Local.json dosyasındaki ayarları okur.
/// Bu dosya .gitignore'da olduğu için API anahtarı GitHub'a hiçbir zaman gönderilmez.
/// </summary>
public static class Ayarlar
{
    private static readonly Lazy<IConfiguration> Yapilandirma = new(() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.Local.json", optional: true)
            // Kurulumla gelen sürümde ayarlar (ör. Gemini anahtarı) kullanıcı klasöründe tutulur:
            // %AppData%\OtoServisOtomasyonu\appsettings.Local.json
            .AddJsonFile(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                         "OtoServisOtomasyonu", "appsettings.Local.json"), optional: true)
            .Build());

    /// <summary>Maliyet planında kullanılan saatlik işçilik ücreti (varsayılan 1.000 ₺).</summary>
    public static decimal SaatlikIscilikUcreti =>
        decimal.TryParse(Yapilandirma.Value["Servis:SaatlikIscilikUcreti"],
                         System.Globalization.NumberStyles.Number,
                         System.Globalization.CultureInfo.InvariantCulture, out var ucret) && ucret > 0
            ? ucret
            : 1000m;

    /// <summary>Ayarlardaki anahtar ve modelle yapay zekâ servisini oluşturur.</summary>
    public static IAiService AiServisiOlustur() =>
        new GeminiAiService(Yapilandirma.Value["Gemini:ApiKey"] ?? "", Yapilandirma.Value["Gemini:Model"]);
}
