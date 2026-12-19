using System.IO;
using System.Text;
using DevExpress.XtraEditors;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Uygulama genelinde hata yönetimi:
/// - Yakalanmamış her hata log dosyasına yazılır (%AppData%\OtoServisOtomasyonu\Loglar).
/// - Kullanıcıya teknik ayrıntı yerine anlaşılır bir mesaj gösterilir; uygulama kapanmaz.
/// </summary>
public static class HataKaydi
{
    private static readonly object Kilit = new();

    public static string LogKlasoru { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OtoServisOtomasyonu", "Loglar");

    /// <summary>Program başında bir kez çağrılır; yakalanmamış hataları dinlemeye başlar.</summary>
    public static void Baslat()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        // Arayüz iş parçacığındaki hatalar: kaydedilir, kullanıcı bilgilendirilir, uygulama çalışmaya devam eder
        Application.ThreadException += (_, e) =>
        {
            Yaz(e.Exception, "Arayüz");
            XtraMessageBox.Show(
                "Beklenmeyen bir hata oluştu, ancak uygulama çalışmaya devam ediyor.\n\n" +
                e.Exception.Message + $"\n\nAyrıntılar kaydedildi:\n{LogKlasoru}",
                "OtoSis", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        // Arka plan iş parçacıklarındaki hatalar: en azından kayda geçsin
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex) Yaz(ex, "Arka plan");
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Yaz(e.Exception, "Görev");
            e.SetObserved();
        };

        Bilgi("Uygulama başlatıldı.");
    }

    public static void Bilgi(string mesaj) => Satir("BİLGİ", mesaj);

    /// <summary>Hatayı tarih, kaynak ve tüm iç hatalarıyla birlikte günlük log dosyasına ekler.</summary>
    public static void Yaz(Exception ex, string kaynak)
    {
        var sb = new StringBuilder().AppendLine($"[{kaynak}] {ex.GetType().Name}: {ex.Message}");
        for (var ic = ex.InnerException; ic is not null; ic = ic.InnerException)
            sb.AppendLine($"  ↳ {ic.GetType().Name}: {ic.Message}");
        sb.Append(ex.StackTrace);
        Satir("HATA", sb.ToString());
    }

    private static void Satir(string seviye, string metin)
    {
        try
        {
            lock (Kilit)
            {
                Directory.CreateDirectory(LogKlasoru);
                var dosya = Path.Combine(LogKlasoru, $"otosis-{DateTime.Today:yyyy-MM-dd}.log");
                File.AppendAllText(dosya, $"{DateTime.Now:HH:mm:ss} {seviye,-5} {metin}{Environment.NewLine}");
            }
        }
        catch
        {
            // Log yazılamazsa (disk dolu, yetki yok) uygulama bundan etkilenmemeli
        }
    }
}
