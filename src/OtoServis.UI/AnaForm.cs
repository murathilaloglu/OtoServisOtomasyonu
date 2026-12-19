using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar.Musteriler;

namespace OtoServis.UI;

/// <summary>
/// Ana pencere: üstte Ribbon menü, ekranlar sekme (tab) olarak açılır.
/// </summary>
public partial class AnaForm : RibbonForm
{
    public AnaForm()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Generic metot: istenen form türü zaten açıksa öne getirir, değilse yeni sekmede açar.
    /// "where TForm : Form, new()" → TForm bir Form olmalı ve parametresiz oluşturulabilmeli.
    /// </summary>
    private void FormuAc<TForm>() where TForm : Form, new()
    {
        var acik = MdiChildren.OfType<TForm>().FirstOrDefault();
        if (acik is not null)
        {
            acik.Activate();
            return;
        }

        var form = new TForm { MdiParent = this };
        form.Show();
    }

    private void btnMusteriler_ItemClick(object sender, ItemClickEventArgs e) => FormuAc<MusteriListeForm>();

    // Aşağıdaki ekranlar sonraki adımlarda eklenecek
    private void btnAraclar_ItemClick(object sender, ItemClickEventArgs e) => Yakinda("Araçlar");
    private void btnServisKayitlari_ItemClick(object sender, ItemClickEventArgs e) => Yakinda("Servis Kayıtları");
    private void btnParcalar_ItemClick(object sender, ItemClickEventArgs e) => Yakinda("Parçalar");
    private void btnPersonel_ItemClick(object sender, ItemClickEventArgs e) => Yakinda("Personel");

    private void Yakinda(string ekran) => Ui.Bilgi($"{ekran} ekranı bir sonraki adımda eklenecek.", this);
}
