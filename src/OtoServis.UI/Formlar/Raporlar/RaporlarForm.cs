using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Services;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Raporlar;

/// <summary>
/// Raporlar: seçilen dönemde teslim edilen işlerin cirosu, en çok kullanılan parçalar
/// ve personel performansı ile primleri. Primler personelin kendi HesaplaPrim() metodundan gelir.
/// Ekran tamamen kodla kurulur.
/// </summary>
public class RaporlarForm : XtraForm, IYenilenebilir
{
    private readonly ComboBoxEdit _cmbDonem = new() { Width = 190 };
    private readonly OzetKarti _kartCiro = new("Toplam Ciro", Simgeler.Para);
    private readonly OzetKarti _kartIs = new("Teslim Edilen İş", Simgeler.IsEmri);
    private readonly OzetKarti _kartIscilik = new("İşçilik Geliri", Simgeler.Servis);
    private readonly OzetKarti _kartPrim = new("Toplam Prim", Simgeler.Personel);

    private readonly GridControl _gridPersonel = new() { Dock = DockStyle.Fill };
    private readonly GridView _viewPersonel;
    private readonly ChartControl _parcaGrafigi = new() { Dock = DockStyle.Fill };

    private static readonly string[] Donemler = ["Bu Ay", "Geçen Ay", "Son 3 Ay", "Bu Yıl", "Tüm Zamanlar"];

    public RaporlarForm()
    {
        Text = "Raporlar";
        Padding = new Padding(24, 0, 24, 20);
        Appearance.BackColor = KartRenkleri.Sayfa;
        Appearance.Options.UseBackColor = true;

        _viewPersonel = new GridView(_gridPersonel);
        _gridPersonel.MainView = _viewPersonel;

        // ---- Gövde: özet kartları + personel tablosu + parça grafiği ----
        var kok = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = KartRenkleri.Sayfa };
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var kartlar = Pano.Satir(4, 25, 25, 25, 25);
        kartlar.Controls.Add(_kartCiro.Kart, 0, 0);
        kartlar.Controls.Add(_kartIs.Kart, 1, 0);
        kartlar.Controls.Add(_kartIscilik.Kart, 2, 0);
        kartlar.Controls.Add(_kartPrim.Kart, 3, 0);

        PersonelGridiniHazirla();
        ParcaGrafiginiHazirla();

        var btnExcel = new SimpleButton { Text = "Excel'e Aktar", Size = new Size(140, 32) };
        SayfaStili.Buton(btnExcel, Simgeler.Rapor);
        btnExcel.Height = 32;
        btnExcel.Click += (_, _) => ExceleAktar();

        var alt = Pano.Satir(2, 62, 38);
        alt.Controls.Add(Pano.IcerikKarti("Personel Performansı ve Prim",
            "Prim = personelin katıldığı işlerin cirosu × unvanına özel oran (HesaplaPrim)", _gridPersonel, btnExcel), 0, 0);
        alt.Controls.Add(Pano.IcerikKarti("En Çok Kullanılan Parçalar", "Teslim edilen işlerde kullanılan adet", _parcaGrafigi), 1, 0);

        kok.Controls.Add(kartlar, 0, 0);
        kok.Controls.Add(alt, 0, 1);

        // ---- Dönem seçimi ----
        var arac = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = KartRenkleri.Sayfa };
        var lblDonem = new LabelControl { Text = "Dönem:", Location = new Point(8, 14) };
        lblDonem.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
        _cmbDonem.Location = new Point(64, 10);
        _cmbDonem.Properties.Items.AddRange(Donemler);
        _cmbDonem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbDonem.SelectedIndex = 0;
        _cmbDonem.SelectedIndexChanged += (_, _) => Yenile();
        arac.Controls.AddRange(new Control[] { lblDonem, _cmbDonem });

        // Yerleşim sırası: Fill önce, Top'lar sonra (en son eklenen en üstte)
        Controls.Add(kok);
        Controls.Add(arac);
        SayfaStili.BaslikEkle(this, "Raporlar", "Teslim edilen işlere göre ciro, parça kullanımı ve personel primleri.");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    /// <summary>Seçili döneme karşılık gelen [başlangıç, bitiş) tarih aralığı.</summary>
    private (DateTime Bas, DateTime Bit) DonemAraligi()
    {
        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        return _cmbDonem.SelectedIndex switch
        {
            1 => (ayBasi.AddMonths(-1), ayBasi),
            2 => (ayBasi.AddMonths(-2), ayBasi.AddMonths(1)),
            3 => (new DateTime(bugun.Year, 1, 1), new DateTime(bugun.Year + 1, 1, 1)),
            4 => (DateTime.MinValue, DateTime.MaxValue),
            _ => (ayBasi, ayBasi.AddMonths(1))
        };
    }

    public void Yenile()
    {
        var (bas, bit) = DonemAraligi();
        DonemOzeti? ozet = null;
        List<PersonelPerformansi> personel = [];
        List<ParcaKullanimi> parcalar = [];

        if (!Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                var servis = new RaporService(db);
                ozet = servis.Ozet(bas, bit);
                personel = servis.PersonelPerformanslari(bas, bit);
                parcalar = servis.EnCokKullanilanParcalar(bas, bit);
            }, this) || ozet is null)
            return;

        var donem = _cmbDonem.Text.ToLower(new System.Globalization.CultureInfo("tr-TR"));
        _kartCiro.Goster(ozet.Ciro.ToString("c0"), $"{donem} teslim edilen işlerden");
        _kartIs.Goster(ozet.IsSayisi.ToString(), $"İş başına ortalama <b>{ozet.OrtalamaIsTutari:c0}</b>");
        _kartIscilik.Goster(ozet.IscilikToplami.ToString("c0"), $"Parça satışı: <b>{ozet.ParcaToplami:c0}</b>");
        _kartPrim.Goster(ozet.ToplamPrim.ToString("c0"), "Usta %5  •  Danışman %2");

        _gridPersonel.DataSource = personel;
        GridYardimci.KolonlariAyarla(_viewPersonel,
            ("AdSoyad", "Personel"), ("Unvan", "Unvan"), ("IsSayisi", "İş Sayısı"),
            ("Ciro", "Katıldığı İşlerin Cirosu"), ("PrimOrani", "Prim Oranı"), ("Prim", "Prim"));
        GridYardimci.ParaBicimi(_viewPersonel, "Ciro", "Prim");

        ParcaGrafiginiDoldur(parcalar);
    }

    // ------------------------------------------------------------------

    private void PersonelGridiniHazirla()
    {
        SayfaStili.GridStili(_viewPersonel);
        _viewPersonel.OptionsBehavior.Editable = false;
        _viewPersonel.OptionsView.ShowGroupPanel = false;
        _viewPersonel.OptionsView.ShowFooter = true;
        _viewPersonel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        _viewPersonel.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Column.FieldName == "PrimOrani" && e.Value is decimal oran)
                e.DisplayText = $"%{oran:0.#}";
        };
        _viewPersonel.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != "Prim") return;
            e.Appearance.ForeColor = Marka.Kirmizi;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        };

        // Alt satırda yalnızca prim toplamı: ciro ve iş sayısı toplanmaz, çünkü bir işte
        // hem usta hem danışman bulunur ve aynı iş iki kez sayılmış olur.
        _gridPersonel.DataSourceChanged += (_, _) =>
        {
            var kolon = _viewPersonel.Columns.ColumnByFieldName("Prim");
            if (kolon is not null && kolon.Summary.Count == 0)
                kolon.Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Prim", "Toplam: {0:c2}");
        };
    }

    private void ParcaGrafiginiHazirla()
    {
        _parcaGrafigi.BackColor = KartRenkleri.Zemin;
        _parcaGrafigi.BorderOptions.Visibility = DefaultBoolean.False;
        _parcaGrafigi.Legend.Visibility = DefaultBoolean.False;
        _parcaGrafigi.EmptyChartText.Text = "Bu dönemde parça kullanılmamış.";
    }

    private void ParcaGrafiginiDoldur(List<ParcaKullanimi> parcalar)
    {
        _parcaGrafigi.Series.Clear();
        var seri = new Series("Parça", ViewType.Bar);

        // Yatay çubuklarda en çok kullanılan en üstte görünsün diye ters sırayla eklenir
        foreach (var p in Enumerable.Reverse(parcalar))
            seri.Points.Add(new SeriesPoint(p.Ad, p.Adet));

        var gorunum = (BarSeriesView)seri.View;
        gorunum.Color = Marka.Kirmizi;
        gorunum.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
        gorunum.BarWidth = 0.55;
        gorunum.Border.Visibility = DefaultBoolean.False;

        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V} adet";
        seri.Label.Border.Visibility = DefaultBoolean.False;
        seri.Label.BackColor = Color.Transparent;
        seri.Label.TextColor = KartRenkleri.Koyu;
        if (seri.Label is BarSeriesLabel etiket)
            etiket.Position = BarSeriesLabelPosition.Top;

        _parcaGrafigi.Series.Add(seri);

        if (_parcaGrafigi.Diagram is XYDiagram diyagram)
        {
            diyagram.Rotated = true;   // yatay çubuk grafik
            diyagram.DefaultPane.BackColor = KartRenkleri.Zemin;
            diyagram.DefaultPane.BorderVisible = false;
            // Adetler çubukların üstünde yazdığı için değer ekseni gizlenir
            diyagram.AxisY.Visibility = DefaultBoolean.False;
            diyagram.AxisY.GridLines.Visible = false;
            diyagram.AxisX.Color = KartRenkleri.Kenar;
            diyagram.AxisX.Label.TextColor = KartRenkleri.Koyu;
            diyagram.AxisX.Tickmarks.Visible = false;
            diyagram.AxisX.Tickmarks.MinorVisible = false;
        }
    }

    private void ExceleAktar()
    {
        using var kaydet = new SaveFileDialog
        {
            Filter = "Excel Çalışma Kitabı (*.xlsx)|*.xlsx",
            FileName = $"OtoSis Personel Primleri {_cmbDonem.Text} {DateTime.Today:yyyy-MM-dd}.xlsx"
        };
        if (kaydet.ShowDialog(this) != DialogResult.OK) return;

        if (Ui.Calistir(() => _gridPersonel.ExportToXlsx(kaydet.FileName), this))
            Ui.Bilgi($"Rapor kaydedildi:\n{kaydet.FileName}", this);
    }
}
