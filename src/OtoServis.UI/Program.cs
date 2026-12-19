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
        Application.Run(new AnaForm());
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
