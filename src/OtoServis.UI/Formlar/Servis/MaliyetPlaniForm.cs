using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Maliyet;
using OtoServis.Business.Services;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Servis;

/// <summary>
/// Yapay zekânın önerdiği işlem ve parçaların tahmini maliyetini gösterir.
/// Müşteri istediği kalemleri işaretler; toplam anında güncellenir ve
/// onaylanan kalemler tek tıkla iş emrine eklenir.
/// Ekran tamamen kodla oluşturulur (tasarımcı dosyası yok).
/// </summary>
public class MaliyetPlaniForm : XtraForm
{
    private static readonly Font KalinFont = new("Segoe UI Semibold", 9.75f);

    private readonly int _kayitId;
    private readonly MaliyetPlani _plan;

    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly LabelControl _lblToplamlar = new();
    private readonly LabelControl _lblOnaylanan = new();
    private readonly SimpleButton _btnUygula = new() { Text = "Onaylananları İş Emrine Ekle" };
    private readonly SimpleButton _btnKapat = new() { Text = "Kapat" };

    public MaliyetPlaniForm(int kayitId, string baslik, MaliyetPlani plan, bool kayitKapali)
    {
        _kayitId = kayitId;
        _plan = plan;
        _view = new GridView(_grid);
        _grid.MainView = _view;

        Text = "Tahmini Maliyet Planı";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(1040, 520);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        GridOlustur();
        AltPanelOlustur(kayitKapali);
        SayfaStili.KirmiziBantEkle(this, "Tahmini Maliyet Planı", baslik);
        ToplamlariGuncelle();
    }

    private void GridOlustur()
    {
        var govde = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(16, 12, 16, 0) };
        govde.Controls.Add(_grid);
        Controls.Add(govde);

        _grid.DataSource = new BindingList<MaliyetKalemi>(_plan.Kalemler);
        SayfaStili.GridStili(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsCustomization.AllowSort = false;
        _view.OptionsCustomization.AllowFilter = false;

        GridYardimci.KolonlariAyarla(_view,
            ("Onaylandi", "Onay"), ("OncelikMetni", "Öncelik"), ("TurMetni", "Tür"),
            ("Aciklama", "Kalem"), ("MiktarMetni", "Miktar"),
            ("BirimFiyat", "Birim Fiyat"), ("Tutar", "Tutar"), ("Not", "Not"));
        GridYardimci.ParaBicimi(_view, "BirimFiyat", "Tutar");

        // Yalnızca onay kutusu düzenlenebilir
        foreach (DevExpress.XtraGrid.Columns.GridColumn k in _view.Columns)
            k.OptionsColumn.AllowEdit = k.FieldName == "Onaylandi";

        var onay = new RepositoryItemCheckEdit();
        // Kutu işaretlenir işaretlenmez değer nesneye yazılsın, toplam hemen güncellensin
        onay.EditValueChanged += (_, _) => _view.PostEditor();
        _grid.RepositoryItems.Add(onay);
        var kolonOnay = _view.Columns.ColumnByFieldName("Onaylandi");
        kolonOnay.ColumnEdit = onay;
        kolonOnay.Width = 52;
        kolonOnay.OptionsColumn.FixedWidth = true;

        // Sütunlar pencereye yayılır; para ve kısa sütunlar asla kesilmesin diye en az genişlik verilir
        _view.OptionsView.ColumnAutoWidth = true;
        foreach (var (alan, genislik) in new[] {
                     ("OncelikMetni", 80), ("TurMetni", 70), ("Aciklama", 300), ("MiktarMetni", 80),
                     ("BirimFiyat", 105), ("Tutar", 105), ("Not", 200) })
        {
            var k = _view.Columns.ColumnByFieldName(alan);
            k.Width = genislik;
            k.MinWidth = alan == "Aciklama" ? 200 : genislik;
        }

        // Fiyatı bilinmeyen (katalog dışı) kalem işaretlenemez
        _view.ShowingEditor += (_, e) =>
        {
            if (_view.GetFocusedRow() is MaliyetKalemi k && !k.Uygulanabilir)
                e.Cancel = true;
        };
        _view.CellValueChanged += (_, _) => ToplamlariGuncelle();

        // Öncelik ve not renkleri: gerekli kırmızı, önerilen gri; uyarı notları kehribar
        _view.RowCellStyle += (_, e) =>
        {
            if (_view.GetRow(e.RowHandle) is not MaliyetKalemi k) return;
            if (e.Column.FieldName == "OncelikMetni")
            {
                e.Appearance.ForeColor = k.Gerekli ? Marka.Kirmizi : Color.FromArgb(107, 114, 128);
                e.Appearance.Font = KalinFont;
            }
            else if (e.Column.FieldName == "Not")
            {
                e.Appearance.ForeColor = Color.FromArgb(217, 119, 6);
            }
            if (!k.Onaylandi && e.Column.FieldName is "Aciklama" or "Tutar")
                e.Appearance.ForeColor = Color.FromArgb(156, 163, 175);
        };
    }

    private void AltPanelOlustur(bool kayitKapali)
    {
        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 112, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        Controls.Add(alt);

        _lblToplamlar.AllowHtmlString = true;
        _lblToplamlar.Location = new Point(18, 12);
        _lblToplamlar.Appearance.Font = new Font("Segoe UI", 9.75f);

        _lblOnaylanan.AllowHtmlString = true;
        _lblOnaylanan.Location = new Point(18, 38);
        _lblOnaylanan.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        _lblOnaylanan.Appearance.ForeColor = Marka.Kirmizi;

        var lblNot = new LabelControl
        {
            Text = $"Fiyatlar servis parça kataloğundan ve saatlik işçilik ücretinden ({_plan.SaatlikIscilikUcreti:c0}) hesaplanmıştır. " +
                   "Kalemler yapay zekâ önerisidir; kesin fiyat muayeneden sonra belirlenir.",
            Location = new Point(18, 80)
        };
        lblNot.Appearance.ForeColor = Color.FromArgb(107, 114, 128);
        lblNot.Appearance.Font = new Font("Segoe UI", 8.25f);

        SayfaStili.AnaButon(_btnUygula, Simgeler.BeyazEkle);
        SayfaStili.Buton(_btnKapat, Simgeler.Iptal);
        _btnUygula.Width = 250;
        _btnKapat.Width = 112;
        _btnKapat.Location = new Point(ClientSize.Width - 112 - 16, 30);
        _btnUygula.Location = new Point(_btnKapat.Left - 250 - 8, 30);
        _btnUygula.Anchor = _btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        if (kayitKapali)
        {
            _btnUygula.Enabled = false;
            _btnUygula.ToolTip = "Teslim edilmiş veya iptal edilmiş iş emrine kalem eklenemez.";
        }

        _btnUygula.Click += (_, _) => Uygula();
        _btnKapat.Click += (_, _) => Close();

        alt.Controls.AddRange(new Control[] { _lblToplamlar, _lblOnaylanan, lblNot, _btnUygula, _btnKapat });
    }

    private void ToplamlariGuncelle()
    {
        _lblToplamlar.Text =
            $"Yalnızca gerekli işler: <b>{_plan.GerekliToplam:c2}</b>     Tüm öneriler: <b>{_plan.TumToplam:c2}</b>" +
            (_plan.FiyatsizKalemVar ? "     <color=217,119,6>(katalog dışı parçalar hariç)</color>" : "");
        _lblOnaylanan.Text = $"Müşterinin onayladığı: {_plan.OnaylananToplam:c2}";
        _view.RefreshData();   // gri/normal yazı renkleri onaya göre yenilensin
    }

    private void Uygula()
    {
        var adet = _plan.Kalemler.Count(k => k.Onaylandi && k.Uygulanabilir);
        if (!Ui.Onayla($"Onaylanan {adet} kalem ({_plan.OnaylananToplam:c2}) iş emrine eklensin mi?\nParçalar stoktan düşülecek.", this))
            return;

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            new ServisKaydiService(db).PlaniUygula(_kayitId, _plan.Kalemler);
        }, this);

        if (basarili)
        {
            Ui.Bilgi($"{adet} kalem iş emrine eklendi.", this);
            DialogResult = DialogResult.OK;
        }
    }
}
