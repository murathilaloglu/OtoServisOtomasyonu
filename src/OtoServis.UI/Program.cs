using DevExpress.XtraEditors;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Windows 11 görünümlü WXI teması; kullanıcının son seçtiği renk paleti geri yüklenir
        TemaAyari.Uygula();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

        Application.Run(new AnaForm());
    }
}
