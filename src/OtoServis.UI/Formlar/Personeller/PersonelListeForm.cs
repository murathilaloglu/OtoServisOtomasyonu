using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using OtoServis.Business.Services;
using OtoServis.Entities.Personeller;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Personeller;

/// <summary>
/// Usta ve danışmanlar aynı listede görünür. "Unvan" kolonu çok biçimliliğin
/// ekrandaki karşılığıdır: her satır kendi sınıfındaki Unvan değerini gösterir.
/// </summary>
public partial class PersonelListeForm : XtraForm, IYenilenebilir
{
    public PersonelListeForm()
    {
        InitializeComponent();
        SayfaStili.ListeSayfasi(this, "Personel", "Ustalar ve servis danışmanları.",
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
            gridControl.DataSource = new PersonelService(db).GetirTumu();
        }, this);
    }

    private void KolonlariHazirla()
    {
        foreach (GridColumn kolon in gridView.Columns)
            kolon.Visible = false;

        var gorunenler = new Dictionary<string, string>
        {
            ["Ad"] = "Ad",
            ["Soyad"] = "Soyad",
            ["Unvan"] = "Unvan",
            ["Telefon"] = "Telefon",
            ["IseBaslamaTarihi"] = "İşe Başlama",
            ["AktifMi"] = "Aktif"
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

    private Personel? SeciliPersonel => gridView.GetFocusedRow() as Personel;

    private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeEkraniAc(null);
    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();
    private void gridView_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();
    private void btnYenile_Click(object sender, EventArgs e) => Yukle();

    private void SeciliyiDuzenle()
    {
        if (SeciliPersonel is null) { Ui.Bilgi("Lütfen listeden bir personel seçin.", this); return; }
        DuzenlemeEkraniAc(SeciliPersonel);
    }

    private void DuzenlemeEkraniAc(Personel? personel)
    {
        using var form = new PersonelDuzenleForm(personel);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        var personel = SeciliPersonel;
        if (personel is null) { Ui.Bilgi("Lütfen silinecek personeli seçin.", this); return; }
        if (!Ui.Onayla($"{personel.AdSoyad} ({personel.Unvan}) silinsin mi?", this)) return;

        if (Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                new PersonelService(db).Sil(personel.Id);
            }, this))
            Yukle();
    }

    /// <summary>Menüden tekrar açıldığında listeyi tazeler.</summary>
    public void Yenile() => Yukle();
}
