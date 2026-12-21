using System.IO;
using DevExpress.XtraEditors;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        HataKaydi.Baslat();

        // Windows 11 görünümlü WXI teması, OtoSis kırmızı-beyaz paletiyle
        TemaAyari.Uygula();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

        if (!VeritabaniniHazirla())
            return;

        // Giriş → ana pencere. "Çıkış Yap" seçilirse tekrar giriş ekranına dönülür.
        while (true)
        {
            using (var giris = new Formlar.Giris.GirisForm())
                if (giris.ShowDialog() != DialogResult.OK)
                    return;

            using var ana = new AnaForm();
            Application.Run(ana);
            if (!ana.CikisYapildi)
                return;

            Oturum.Kapat();
        }
    }

    /// <summary>
    /// Açılışta veritabanını hazırlar:
    /// 1) Veritabanı yoksa oluşturur, eksik migration'ları uygular (kurulumdan sonraki ilk açılış için).
    /// 2) Program klasöründe "ornek-veri.yukle" varsa ve veritabanı boşsa örnek verileri ekler.
    /// 3) Yönetici hesabını ve hesabı olmayan personelin hesaplarını oluşturur.
    /// </summary>
    private static bool VeritabaniniHazirla()
    {
        try
        {
            using (var db = Db.Olustur())
                Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.Migrate(db.Database);

            OrnekVeriYukleGerekirse();

            using (var db = Db.Olustur())
                new OtoServis.Business.Services.KullaniciService(db).HesaplariTamamla();
            return true;
        }
        catch (Exception ex)
        {
            HataKaydi.Yaz(ex, "Başlangıç");
            XtraMessageBox.Show(
                "Veritabanına bağlanılamadı.\n\n" +
                "OtoSis, SQL Server Express LocalDB ile çalışır. Bilgisayarınızda kurulu değilse " +
                "Microsoft'un sitesinden \"SQL Server Express LocalDB\" kurulumunu yapıp uygulamayı yeniden başlatın.\n\n" +
                ex.Message,
                "OtoSis", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    /// <summary>
    /// Program klasöründe "ornek-veri.yukle" dosyası varsa ve veritabanında henüz müşteri yoksa
    /// örnek veriler eklenir. Kurulum paketi bu dosyayı içerir; böylece ilk açılışta ekranlar boş kalmaz.
    /// </summary>
    private static void OrnekVeriYukleGerekirse()
    {
        var bayrak = Path.Combine(AppContext.BaseDirectory, "ornek-veri.yukle");
        if (!File.Exists(bayrak)) return;

        using (var db = Db.Olustur())
        {
            if (!db.Musteriler.Any())
            {
                var eklenen = OtoServis.DataAccess.OrnekVeri.OrnekVeriYukleyici.Yukle(db);
                HataKaydi.Bilgi($"Örnek veri yüklendi ({eklenen} kayıt).");
            }
        }

        try { File.Delete(bayrak); }
        catch (Exception) { /* Program Files gibi yazılamayan klasörlerde dosya kalır; veri zaten dolu olduğu için tekrar yüklenmez */ }
    }
}
