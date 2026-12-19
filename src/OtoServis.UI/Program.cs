using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace OtoServis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Tüm DevExpress formlarına modern Windows 11 görünümü
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

        Application.Run(new AnaForm());
    }
}
