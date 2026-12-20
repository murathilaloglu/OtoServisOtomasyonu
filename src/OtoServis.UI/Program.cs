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

        // Windows 11 görünümlü WXI teması; kullanıcının son seçtiği renk paleti geri yüklenir
        TemaAyari.Uygula();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

        OrnekVeriYukleGerekirse();
        if (!VarsayilanKullanicilariHazirla())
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
    /// Kullanıcı tablosu boşsa varsayılan kullanıcıları oluşturur.
    /// Tablo yoksa (veritabanı güncellenmemişse) anlaşılır bir mesaj gösterir.
    /// </summary>
    private static bool VarsayilanKullanicilariHazirla()
    {
        try
        {
            using var db = Db.Olustur();
            new OtoServis.Business.Services.KullaniciService(db).VarsayilanlariOlustur();
            return true;
        }
        catch (Exception ex)
        {
            HataKaydi.Yaz(ex, "Başlangıç");
            XtraMessageBox.Show(
                "Veritabanına bağlanılamadı ya da veritabanı güncel değil.\n\n" +
                "Visual Studio'da Package Manager Console'dan şu komutu çalıştırın:\n" +
                "Update-Database -Project OtoServis.DataAccess\n\n" + ex.Message,
                "OtoSis", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    /// <summary>
    /// Geliştirme kolaylığı: program klasöründe "ornek-veri.yukle" dosyası varsa
    /// örnek veriler bir kez eklenir ve dosya silinir. Normal kullanımda hiçbir şey yapmaz.
    /// </summary>
    private static void OrnekVeriYukleGerekirse()
    {
        var bayrak = Path.Combine(AppContext.BaseDirectory, "ornek-veri.yukle");
        if (!File.Exists(bayrak)) return;

        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var eklenen = OtoServis.DataAccess.OrnekVeri.OrnekVeriYukleyici.Yukle(db);
            HataKaydi.Bilgi($"Örnek veri yüklendi ({eklenen} kayıt).");
        });
        File.Delete(bayrak);
    }
}
