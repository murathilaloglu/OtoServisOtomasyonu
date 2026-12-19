using DevExpress.XtraEditors;
using OtoServis.Business.Exceptions;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Arayüzdeki ortak hata yönetimi ve mesaj kutuları.
/// Her formda try/catch tekrar yazılmasın diye tek yerde toplanmıştır.
/// </summary>
public static class Ui
{
    /// <summary>
    /// Verilen işi çalıştırır. İş kuralı hatasında uyarı, beklenmeyen hatada hata mesajı gösterir.
    /// İş başarıyla biterse true döner.
    /// </summary>
    public static bool Calistir(Action islem, IWin32Window? sahip = null)
    {
        try
        {
            islem();
            return true;
        }
        catch (IsKuraliException ex)
        {
            // Bizim kurallarımızdan gelen, kullanıcının düzeltebileceği durum
            XtraMessageBox.Show(sahip, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            // Beklenmeyen durum (veritabanı kapalı vb.): kayda geçir, kullanıcıya göster
            HataKaydi.Yaz(ex, "İşlem");
            XtraMessageBox.Show(sahip, "Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    public static bool Onayla(string mesaj, IWin32Window? sahip = null) =>
        XtraMessageBox.Show(sahip, mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Bilgi(string mesaj, IWin32Window? sahip = null) =>
        XtraMessageBox.Show(sahip, mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
