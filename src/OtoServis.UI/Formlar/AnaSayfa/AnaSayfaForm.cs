using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.AnaSayfa;

/// <summary>
/// Gösterge paneli: özet kartlar, servis durum dağılımı grafiği ve son kayıtlar.
/// Kontroller kodla oluşturulur; veriler OzetService'ten gelir.
/// </summary>
public partial class AnaSayfaForm : XtraForm, IYenilenebilir
{
    private readonly LabelControl _lblAcikIs;
    private readonly LabelControl _lblKritikStok;
    private readonly LabelControl _lblCiro;
    private readonly LabelControl _lblMusteri;
    private readonly ChartControl _grafik;
    private readonly GridControl _gridSon;
    private readonly GridView _viewSon;

    public AnaSayfaForm()
    {
        InitializeComponent();

        // ---- Düzen: başlık / kartlar / alt bölüm ----
        var kok = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(18, 16, 18, 16) };
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        for (var i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kartlar.Controls.Add(KartOlustur("Açık İş Emri", Simgeler.IsEmri, Marka.Kirmizi, out _lblAcikIs), 0, 0);
        kartlar.Controls.Add(KartOlustur("Kritik Stok", Simgeler.Uyari, Marka.Kirmizi, out _lblKritikStok), 1, 0);
        kartlar.Controls.Add(KartOlustur("Bu Ay Ciro", Simgeler.Para, Marka.Kirmizi, out _lblCiro), 2, 0);
        kartlar.Controls.Add(KartOlustur("Müşteri", Simgeler.Musteri, Marka.Kirmizi, out _lblMusteri), 3, 0);

        var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        // ---- Grafik ----
        _grafik = new ChartControl { Dock = DockStyle.Fill, BorderOptions = { Visibility = DefaultBoolean.False } };
        _grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        _grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        _grafik.Legend.Direction = LegendDirection.LeftToRight;
        var grpGrafik = new GroupControl { Text = "Servis Durum Dağılımı", Dock = DockStyle.Fill, Margin = new Padding(6) };
        grpGrafik.Controls.Add(_grafik);

        // ---- Son kayıtlar ----
        _gridSon = new GridControl { Dock = DockStyle.Fill };
        _viewSon = new GridView(_gridSon);
        _gridSon.MainView = _viewSon;
        _viewSon.OptionsBehavior.Editable = false;
        _viewSon.OptionsView.ShowGroupPanel = false;
        _viewSon.OptionsDetail.EnableMasterViewMode = false;
        _viewSon.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Column.FieldName == "Durum" && e.Value is ServisDurumu d) e.DisplayText = d.Metin();
        };
        _viewSon.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == "Durum" && _viewSon.GetRow(e.RowHandle) is ServisKaydi k)
            {
                e.Appearance.ForeColor = k.Durum.Renk();
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        };
        SayfaStili.GridStili(_viewSon);
        var grpSon = new GroupControl { Text = "Son Servis Kayıtları", Dock = DockStyle.Fill, Margin = new Padding(6) };
        grpSon.Controls.Add(_gridSon);

        alt.Controls.Add(grpGrafik, 0, 0);
        alt.Controls.Add(grpSon, 1, 0);

        kok.Controls.Add(kartlar, 0, 0);
        kok.Controls.Add(alt, 0, 1);
        Controls.Add(kok);

        MarkaBasligiEkle();
    }

    private LabelControl _lblOzetCumle = null!;

    /// <summary>
    /// Sayfanın üstüne marka kırmızısında bir karşılama bandı ekler:
    /// logo, "OtoSis", günün selamı ve kısa bir özet cümlesi.
    /// </summary>
    private void MarkaBasligiEkle()
    {
        var bant = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 112,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        bant.Appearance.BackColor = Marka.Kirmizi;
        bant.Appearance.Options.UseBackColor = true;

        var logo = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(72, 72),
            Location = new Point(28, 20)
        };
        logo.ImageOptions.SvgImage = Marka.Logo;
        logo.ImageOptions.SvgImageSize = new Size(68, 68);

        var ad = new LabelControl { Text = Marka.Ad, Location = new Point(112, 16) };
        ad.Appearance.Font = new Font("Segoe UI Semibold", 26f);
        ad.Appearance.ForeColor = Color.White;

        var altBaslik = new LabelControl
        {
            Text = $"{Marka.AltBaslik.ToUpper(new System.Globalization.CultureInfo("tr-TR"))}",
            Location = new Point(116, 66)
        };
        altBaslik.Appearance.Font = new Font("Segoe UI Semibold", 9f);
        altBaslik.Appearance.ForeColor = Color.FromArgb(255, 205, 210);

        // Sağ taraf: günün selamı ve özet
        var selam = new LabelControl
        {
            Text = $"{GununSelami()}  •  {DateTime.Today:dd MMMM yyyy, dddd}",
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(520, 30),
            Location = new Point(bant.Width - 548, 26)
        };
        selam.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        selam.Appearance.ForeColor = Color.White;
        selam.Appearance.TextOptions.HAlignment = HorzAlignment.Far;

        _lblOzetCumle = new LabelControl
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(520, 24),
            Location = new Point(bant.Width - 548, 60)
        };
        _lblOzetCumle.Appearance.Font = new Font("Segoe UI", 10.5f);
        _lblOzetCumle.Appearance.ForeColor = Color.FromArgb(255, 220, 222);
        _lblOzetCumle.Appearance.TextOptions.HAlignment = HorzAlignment.Far;

        bant.Controls.AddRange(new Control[] { logo, ad, altBaslik, selam, _lblOzetCumle });
        Controls.Add(bant);
    }

    private static string GununSelami() => DateTime.Now.Hour switch
    {
        < 6 => "İyi geceler",
        < 12 => "Günaydın",
        < 18 => "İyi günler",
        _ => "İyi akşamlar"
    };

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    public void Yenile()
    {
        OzetBilgi? ozet = null;
        if (!Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                ozet = new OzetService(db).Getir();
            }, this) || ozet is null)
            return;

        _lblAcikIs.Text = ozet.AcikIsEmri.ToString();
        _lblKritikStok.Text = ozet.KritikStok.ToString();
        _lblCiro.Text = ozet.BuAyCiro.ToString("c0");
        _lblMusteri.Text = ozet.MusteriSayisi.ToString();

        _lblOzetCumle.Text = ozet.AcikIsEmri == 0
            ? "Şu an bekleyen iş emri yok."
            : $"Serviste {ozet.AcikIsEmri} aracın işi devam ediyor.";

        GrafigiDoldur(ozet.DurumDagilimi);

        _gridSon.DataSource = ozet.SonKayitlar;
        GridYardimci.KolonlariAyarla(_viewSon,
            ("Id", "No"), ("GirisTarihi", "Giriş"), ("Arac.Plaka", "Plaka"),
            ("Arac.Musteri.AdSoyad", "Müşteri"), ("Usta.AdSoyad", "Usta"), ("Durum", "Durum"));
        var giris = _viewSon.Columns.ColumnByFieldName("GirisTarihi");
        if (giris is not null)
        {
            giris.DisplayFormat.FormatType = FormatType.DateTime;
            giris.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }
    }

    private void GrafigiDoldur(Dictionary<ServisDurumu, int> dagilim)
    {
        _grafik.Series.Clear();
        var seri = new Series("Durum", ViewType.Doughnut);

        foreach (var (durum, adet) in dagilim.OrderBy(d => d.Key))
        {
            var nokta = new SeriesPoint(durum.Metin(), (double)adet) { Color = durum.Renk() };
            seri.Points.Add(nokta);
        }

        seri.Label.TextPattern = "{V}";
        seri.LegendTextPattern = "{A}: {V}";

        // Halkanın ortasında toplam kayıt sayısı
        if (seri.View is DoughnutSeriesView halka)
        {
            halka.HoleRadiusPercent = 62;
            halka.TotalLabel.Visible = true;
            halka.TotalLabel.TextPattern = "{TV}\nKayıt";
        }

        _grafik.Series.Add(seri);
    }

    /// <summary>Simgeli, renkli bir özet kartı oluşturur; değer etiketini dışarı verir.</summary>
    private static PanelControl KartOlustur(string baslik, SvgImage simge, Color vurgu, out LabelControl deger)
    {
        var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6, 6, 6, 10) };

        var serit = new PanelControl
        {
            Dock = DockStyle.Left, Width = 6,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        serit.Appearance.BackColor = vurgu;
        serit.Appearance.Options.UseBackColor = true;

        var lblSimge = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(48, 48),
            Location = new Point(22, 24)
        };
        lblSimge.ImageOptions.SvgImage = simge;
        lblSimge.ImageOptions.SvgImageSize = new Size(40, 40);
        lblSimge.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;

        deger = new LabelControl { Text = "-", Location = new Point(84, 14) };
        deger.Appearance.Font = new Font("Segoe UI Semibold", 26f);

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(88, 70) };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 10.5f);
        lblBaslik.Appearance.ForeColor = DXSkinColors.ForeColors.ControlText;

        kart.Controls.Add(deger);
        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(lblSimge);
        kart.Controls.Add(serit);
        return kart;
    }
}
