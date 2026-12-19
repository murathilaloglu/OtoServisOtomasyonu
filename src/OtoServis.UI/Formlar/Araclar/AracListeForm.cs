using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Araclar;

public partial class AracListeForm : XtraForm, IYenilenebilir
{
    public AracListeForm()
    {
        InitializeComponent();
        SayfaStili.ListeSayfasi(this, "Araçlar", "Servise gelen araçlar ve sahipleri.",
            panelUst, gridView, btnYeni, btnDuzenle, btnSil, btnYenile);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yukle();
        KolonlariHazirla();
    }

    private void Yukle()
    {
        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            // AracRepository.GetirTumu() araç sahibini (Musteri) de yükler
            gridControl.DataSource = new AracService(db).GetirTumu();
        }, this);
    }

    private void KolonlariHazirla()
    {
        foreach (GridColumn kolon in gridView.Columns)
            kolon.Visible = false;

        var gorunenler = new Dictionary<string, string>
        {
            ["Plaka"] = "Plaka",
            ["Marka"] = "Marka",
            ["Model"] = "Model",
            ["Yil"] = "Model Yılı",
            ["Musteri.AdSoyad"] = "Araç Sahibi",   // İlişkili tablodan gelen alan
            ["SasiNo"] = "Şasi No"
        };

        var sira = 0;
        foreach (var (alan, baslik) in gorunenler)
        {
            var kolon = gridView.Columns.ColumnByFieldName(alan) ?? gridView.Columns.AddVisible(alan);
            kolon.Caption = baslik;
            kolon.VisibleIndex = sira++;
        }

        gridView.BestFitColumns();
    }

    private Arac? SeciliArac => gridView.GetFocusedRow() as Arac;

    private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeEkraniAc(null);
    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();
    private void gridView_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();
    private void btnYenile_Click(object sender, EventArgs e) => Yukle();

    private void SeciliyiDuzenle()
    {
        if (SeciliArac is null) { Ui.Bilgi("Lütfen listeden bir araç seçin.", this); return; }
        DuzenlemeEkraniAc(SeciliArac);
    }

    private void DuzenlemeEkraniAc(Arac? arac)
    {
        using var form = new AracDuzenleForm(arac);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        var arac = SeciliArac;
        if (arac is null) { Ui.Bilgi("Lütfen silinecek aracı seçin.", this); return; }
        if (!Ui.Onayla($"{arac.Plaka} plakalı araç silinsin mi?", this)) return;

        if (Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                new AracService(db).Sil(arac.Id);
            }, this))
            Yukle();
    }

    /// <summary>Menüden tekrar açıldığında listeyi tazeler.</summary>
    public void Yenile() => Yukle();
}
