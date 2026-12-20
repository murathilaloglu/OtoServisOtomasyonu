using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Parcalar;

public partial class ParcaListeForm : XtraForm, IYenilenebilir
{
    private const int KritikStokEsigi = 5;

    public ParcaListeForm()
    {
        InitializeComponent();
        SayfaStili.ListeSayfasi(this, "Parçalar", "Yedek parça stoğu. Kırmızı satırlar kritik stok seviyesindedir.",
            panelUst, gridView, btnYeni, btnDuzenle, btnSil, btnYenile);
        gridView.RowStyle += gridView_RowStyle;

        // Usta stoğu görür ama parça ekleyemez, düzenleyemez, silemez
        if (Oturum.UstaMi)
        {
            btnYeni.Visible = btnDuzenle.Visible = btnSil.Visible = false;
            btnYenile.Left = btnYeni.Left;
        }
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
            gridControl.DataSource = new ParcaService(db).GetirTumu();
        }, this);
    }

    private void KolonlariHazirla()
    {
        foreach (GridColumn kolon in gridView.Columns)
            kolon.Visible = false;

        var gorunenler = new Dictionary<string, string>
        {
            ["ParcaKodu"] = "Parça Kodu",
            ["Ad"] = "Parça Adı",
            ["StokMiktari"] = "Stok",
            ["BirimFiyat"] = "Birim Fiyat"
        };

        var sira = 0;
        foreach (var (alan, baslik) in gorunenler)
        {
            var kolon = gridView.Columns.ColumnByFieldName(alan);
            if (kolon is null) continue;
            kolon.Caption = baslik;
            kolon.VisibleIndex = sira++;
        }

        var fiyat = gridView.Columns.ColumnByFieldName("BirimFiyat");
        if (fiyat is not null)
        {
            fiyat.DisplayFormat.FormatType = FormatType.Numeric;
            fiyat.DisplayFormat.FormatString = "c2";   // Türk lirası biçimi: ₺1.250,00
        }

        gridView.BestFitColumns();
    }

    /// <summary>Stoğu kritik seviyenin altındaki parçalar kırmızı renkte gösterilir.</summary>
    private void gridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is Parca parca && parca.StokMiktari <= KritikStokEsigi)
        {
            e.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            e.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
        }
    }

    private Parca? SeciliParca => gridView.GetFocusedRow() as Parca;

    private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeEkraniAc(null);
    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();
    private void gridView_DoubleClick(object sender, EventArgs e) { if (!Oturum.UstaMi) SeciliyiDuzenle(); }
    private void btnYenile_Click(object sender, EventArgs e) => Yukle();

    private void SeciliyiDuzenle()
    {
        if (SeciliParca is null) { Ui.Bilgi("Lütfen listeden bir parça seçin.", this); return; }
        DuzenlemeEkraniAc(SeciliParca);
    }

    private void DuzenlemeEkraniAc(Parca? parca)
    {
        using var form = new ParcaDuzenleForm(parca);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        var parca = SeciliParca;
        if (parca is null) { Ui.Bilgi("Lütfen silinecek parçayı seçin.", this); return; }
        if (!Ui.Onayla($"{parca.Ad} silinsin mi?", this)) return;

        if (Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                new ParcaService(db).Sil(parca.Id);
            }, this))
            Yukle();
    }

    /// <summary>Menüden tekrar açıldığında listeyi tazeler.</summary>
    public void Yenile() => Yukle();
}
