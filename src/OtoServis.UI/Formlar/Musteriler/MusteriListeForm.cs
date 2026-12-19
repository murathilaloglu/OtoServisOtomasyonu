using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Musteriler;

/// <summary>Müşteri listesi: arama, ekleme, düzenleme, silme.</summary>
public partial class MusteriListeForm : XtraForm, IYenilenebilir
{
    public MusteriListeForm()
    {
        InitializeComponent();
        SayfaStili.ListeSayfasi(this, "Müşteriler", "Müşteri kayıtlarını görüntüleyin, arayın ve düzenleyin.",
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
            gridControl.DataSource = new MusteriService(db).GetirTumu();
        }, this);
    }

    /// <summary>Grid'de yalnızca kullanıcıya anlamlı kolonları, Türkçe başlıklarla gösterir.</summary>
    private void KolonlariHazirla()
    {
        var gorunenler = new Dictionary<string, string>
        {
            ["Ad"] = "Ad",
            ["Soyad"] = "Soyad",
            ["Telefon"] = "Telefon",
            ["Eposta"] = "E-posta",
            ["Adres"] = "Adres",
            ["OlusturmaTarihi"] = "Kayıt Tarihi"
        };

        foreach (GridColumn kolon in gridView.Columns)
            kolon.Visible = false;

        var sira = 0;
        foreach (var (alan, baslik) in gorunenler)
        {
            var kolon = gridView.Columns.ColumnByFieldName(alan);
            if (kolon is null) continue;
            kolon.Caption = baslik;
            kolon.VisibleIndex = sira++;
        }

        gridView.BestFitColumns();
    }

    private Musteri? SeciliMusteri => gridView.GetFocusedRow() as Musteri;

    private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeEkraniAc(null);

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void gridView_DoubleClick(object sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        if (SeciliMusteri is null)
        {
            Ui.Bilgi("Lütfen listeden bir müşteri seçin.", this);
            return;
        }
        DuzenlemeEkraniAc(SeciliMusteri);
    }

    private void DuzenlemeEkraniAc(Musteri? musteri)
    {
        using var form = new MusteriDuzenleForm(musteri);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        var musteri = SeciliMusteri;
        if (musteri is null)
        {
            Ui.Bilgi("Lütfen silinecek müşteriyi seçin.", this);
            return;
        }

        if (!Ui.Onayla($"{musteri.AdSoyad} silinsin mi?", this))
            return;

        var silindi = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            new MusteriService(db).Sil(musteri.Id);
        }, this);

        if (silindi) Yukle();
    }

    private void btnYenile_Click(object sender, EventArgs e) => Yukle();

    /// <summary>Menüden tekrar açıldığında listeyi tazeler.</summary>
    public void Yenile() => Yukle();
}
