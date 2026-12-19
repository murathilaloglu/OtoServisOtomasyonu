using System.Drawing.Drawing2D;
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
using OtoServis.UI.Formlar.Araclar;
using OtoServis.UI.Formlar.Musteriler;
using OtoServis.UI.Formlar.Servis;

namespace OtoServis.UI.Formlar.AnaSayfa;

/// <summary>
/// Gösterge paneli. Üstte karşılama bandı ve hızlı işlemler; altında dört özet kartı,
/// son 7 günün cirosu, servis durum dağılımı, son kayıtlar ve kritik stoklar.
/// Tüm kontroller kodla kurulur; rakamlar OzetService'ten (Business katmanı) gelir.
/// </summary>
public partial class AnaSayfaForm : XtraForm, IYenilenebilir
{
    private static readonly Font DegerYazisi = new("Segoe UI Semibold", 22f);
    private static readonly Font BaslikYazisi = new("Segoe UI", 10f);
    private static readonly Font AltYazi = new("Segoe UI", 8.75f);
    private static readonly Font KartBaslikYazisi = new("Segoe UI Semibold", 11.5f);
    private static readonly Font RozetYazisi = new("Segoe UI Semibold", 8.75f);

    // Özet kartları
    private readonly OzetKarti _kartAcikIs, _kartKritik, _kartCiro, _kartMusteri;

    // Bant
    private LabelControl _lblSelam = null!;
    private LabelControl _lblOzetCumle = null!;

    // İçerik kartları
    private readonly ChartControl _ciroGrafigi = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _durumGrafigi = new() { Dock = DockStyle.Fill };
    private readonly GridControl _gridSon = new() { Dock = DockStyle.Fill };
    private readonly GridView _viewSon;
    private readonly Panel _stokListesi = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };

    public AnaSayfaForm()
    {
        InitializeComponent();
        Appearance.BackColor = KartRenkleri.Sayfa;
        Appearance.Options.UseBackColor = true;

        _viewSon = new GridView(_gridSon);
        _gridSon.MainView = _viewSon;

        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Padding = new Padding(16, 12, 16, 12), BackColor = KartRenkleri.Sayfa
        };
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        // ---- 1. satır: özet kartları ----
        var kartlar = Satir(4, 25, 25, 25, 25);
        _kartAcikIs = new OzetKarti("Açık İş Emri", Simgeler.IsEmri);
        _kartKritik = new OzetKarti("Kritik Stok", Simgeler.Uyari);
        _kartCiro = new OzetKarti("Bu Ay Ciro", Simgeler.Para);
        _kartMusteri = new OzetKarti("Müşteri", Simgeler.Musteri);
        kartlar.Controls.Add(_kartAcikIs.Kart, 0, 0);
        kartlar.Controls.Add(_kartKritik.Kart, 1, 0);
        kartlar.Controls.Add(_kartCiro.Kart, 2, 0);
        kartlar.Controls.Add(_kartMusteri.Kart, 3, 0);

        // ---- 2. satır: ciro grafiği + durum dağılımı ----
        var grafikler = Satir(2, 60, 40);
        CiroGrafiginiHazirla();
        DurumGrafiginiHazirla();
        grafikler.Controls.Add(IcerikKarti("Son 7 Gün Ciro", "Teslim edilen işlerin günlük toplamı", _ciroGrafigi), 0, 0);
        grafikler.Controls.Add(IcerikKarti("Servis Durumu", "Tüm iş emirlerinin dağılımı", _durumGrafigi), 1, 0);

        // ---- 3. satır: son kayıtlar + kritik stok ----
        var listeler = Satir(2, 65, 35);
        SonKayitlarGridiniHazirla();
        listeler.Controls.Add(IcerikKarti("Son Servis Kayıtları", "Detayını açmak için satıra çift tıklayın", _gridSon), 0, 0);
        listeler.Controls.Add(IcerikKarti("Kritik Stok", $"Stoğu {OzetService.KritikStokEsigi} adet ve altına düşen parçalar", _stokListesi), 1, 0);

        kok.Controls.Add(kartlar, 0, 0);
        kok.Controls.Add(grafikler, 0, 1);
        kok.Controls.Add(listeler, 0, 2);
        Controls.Add(kok);

        KarsilamaBandiEkle();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    // ==================================================================
    //  Veriyi ekrana basma
    // ==================================================================

    public void Yenile()
    {
        OzetBilgi? ozet = null;
        if (!Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                ozet = new OzetService(db).Getir();
            }, this) || ozet is null)
            return;

        _lblSelam.Text = $"{GununSelami()}, hoş geldiniz";
        _lblOzetCumle.Text = $"{DateTime.Today:dd MMMM yyyy, dddd}   •   " + (ozet.AcikIsEmri == 0
            ? "Şu an bekleyen iş emri yok."
            : $"Serviste {ozet.AcikIsEmri} aracın işi devam ediyor.");

        _kartAcikIs.Goster(ozet.AcikIsEmri.ToString(),
            $"Beklemede {ozet.DurumdakiSayi(ServisDurumu.Beklemede)}  •  " +
            $"İşlemde {ozet.DurumdakiSayi(ServisDurumu.Islemde)}  •  " +
            $"Hazır {ozet.DurumdakiSayi(ServisDurumu.Tamamlandi)}");

        _kartKritik.Goster(ozet.KritikStok.ToString(), ozet.KritikStok == 0
            ? "Tüm stoklar yeterli seviyede"
            : $"<color=198,40,40><b>{ozet.KritikStok} parça</b></color> sipariş bekliyor");

        _kartCiro.Goster(ozet.BuAyCiro.ToString("c0"), CiroAltYazisi(ozet));

        _kartMusteri.Goster(ozet.MusteriSayisi.ToString(), ozet.BuAyYeniMusteri == 0
            ? "Bu ay yeni müşteri yok"
            : $"Bu ay <b>+{ozet.BuAyYeniMusteri}</b> yeni müşteri");

        CiroGrafiginiDoldur(ozet.Son7GunCiro);
        DurumGrafiginiDoldur(ozet.DurumDagilimi);
        SonKayitlariDoldur(ozet.SonKayitlar);
        KritikStokListesiniDoldur(ozet.KritikParcalar);
    }

    private static string CiroAltYazisi(OzetBilgi ozet)
    {
        if (ozet.CiroDegisimYuzdesi is not decimal yuzde)
            return $"Geçen ay: {ozet.GecenAyCiro:c0}";

        var ok = yuzde >= 0 ? "▲" : "▼";
        return $"<b>{ok} %{Math.Abs(yuzde):0}</b>  geçen aya göre ({ozet.GecenAyCiro:c0})";
    }

    private static string GununSelami() => DateTime.Now.Hour switch
    {
        < 6 => "İyi geceler",
        < 12 => "Günaydın",
        < 18 => "İyi günler",
        _ => "İyi akşamlar"
    };

    // ==================================================================
    //  Karşılama bandı ve hızlı işlemler
    // ==================================================================

    private void KarsilamaBandiEkle()
    {
        var bant = new PanelControl
        {
            Dock = DockStyle.Top, Height = 100,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        bant.Appearance.BackColor = Marka.Kirmizi;
        bant.Appearance.Options.UseBackColor = true;

        var logo = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(64, 64), Location = new Point(28, 18) };
        logo.ImageOptions.SvgImage = Marka.Logo;
        logo.ImageOptions.SvgImageSize = new Size(60, 60);

        _lblSelam = new LabelControl { Location = new Point(106, 18) };
        _lblSelam.Appearance.Font = new Font("Segoe UI Semibold", 20f);
        _lblSelam.Appearance.ForeColor = Color.White;

        _lblOzetCumle = new LabelControl { Location = new Point(108, 60) };
        _lblOzetCumle.Appearance.Font = new Font("Segoe UI", 10.5f);
        _lblOzetCumle.Appearance.ForeColor = Color.FromArgb(255, 220, 222);

        bant.Controls.AddRange(new Control[] { logo, _lblSelam, _lblOzetCumle });

        // Sağda hızlı işlem butonları (sağdan sola dizilir)
        var x = -24;
        foreach (var (metin, simge, islem) in new (string, SvgImage, Action)[]
                 {
                     ("Yeni Araç", Simgeler.Arac, YeniArac),
                     ("Yeni Müşteri", Simgeler.Musteri, YeniMusteri),
                     ("Yeni İş Emri", Simgeler.Ekle, YeniIsEmri)
                 })
        {
            var genislik = metin == "Yeni İş Emri" ? 160 : 140;
            x -= genislik;
            var buton = new SimpleButton
            {
                Text = metin,
                Size = new Size(genislik, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            buton.Location = new Point(bant.Width + x, 30);
            buton.ImageOptions.SvgImage = simge;
            buton.ImageOptions.SvgImageSize = new Size(18, 18);
            buton.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
            buton.Appearance.BackColor = Color.White;
            buton.Appearance.ForeColor = Marka.Kirmizi;
            buton.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
            buton.Appearance.Options.UseBackColor = true;
            buton.Appearance.Options.UseForeColor = true;
            buton.Appearance.Options.UseFont = true;
            buton.Click += (_, _) => islem();
            bant.Controls.Add(buton);
            x -= 10;
        }

        Controls.Add(bant);
    }

    private void YeniIsEmri()
    {
        using var form = new ServisKaydiYeniForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        using (var detay = new ServisKaydiDetayForm(form.OlusanKayitId))
            detay.ShowDialog(this);
        Yenile();
    }

    private void YeniMusteri()
    {
        using var form = new MusteriDuzenleForm();
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void YeniArac()
    {
        using var form = new AracDuzenleForm();
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    // ==================================================================
    //  Grafikler
    // ==================================================================

    private void CiroGrafiginiHazirla()
    {
        GrafikZemini(_ciroGrafigi);
        _ciroGrafigi.Legend.Visibility = DefaultBoolean.False;

        // Tutarı 0 olan günlerde çubuk etiketi gösterilmez
        _ciroGrafigi.CustomDrawSeriesPoint += (_, e) =>
        {
            if (e.SeriesPoint.Values[0] == 0) e.LabelText = "";
        };
    }

    private void CiroGrafiginiDoldur(List<GunlukCiro> gunler)
    {
        _ciroGrafigi.Series.Clear();
        var tr = new System.Globalization.CultureInfo("tr-TR");
        var seri = new Series("Ciro", ViewType.Bar);
        foreach (var g in gunler)
        {
            var etiket = g.Gun == DateTime.Today ? "Bugün" : g.Gun.ToString("ddd dd", tr);
            seri.Points.Add(new SeriesPoint(etiket, (double)g.Tutar));
        }

        var gorunum = (BarSeriesView)seri.View;
        gorunum.Color = Marka.Kirmizi;
        gorunum.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
        gorunum.BarWidth = 0.5;
        gorunum.Border.Visibility = DefaultBoolean.False;

        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:c0}";
        seri.Label.Border.Visibility = DefaultBoolean.False;
        seri.Label.BackColor = Color.Transparent;
        seri.Label.TextColor = KartRenkleri.Koyu;
        if (seri.Label is BarSeriesLabel cubukEtiketi)
            cubukEtiketi.Position = BarSeriesLabelPosition.Top;   // tutar çubuğun üstünde yazsın

        _ciroGrafigi.Series.Add(seri);

        if (_ciroGrafigi.Diagram is XYDiagram diyagram)
        {
            diyagram.DefaultPane.BackColor = KartRenkleri.Zemin;
            diyagram.DefaultPane.BorderVisible = false;
            diyagram.AxisY.GridLines.Color = KartRenkleri.Kenar;
            diyagram.AxisY.Label.TextPattern = "{V:c0}";
            diyagram.AxisY.Label.TextColor = KartRenkleri.Soluk;
            diyagram.AxisY.Visibility = DefaultBoolean.True;
            diyagram.AxisY.Color = Color.Transparent;
            diyagram.AxisX.Color = KartRenkleri.Kenar;
            diyagram.AxisX.Label.TextColor = KartRenkleri.Soluk;
            diyagram.AxisX.Tickmarks.Visible = false;
            diyagram.AxisX.Tickmarks.MinorVisible = false;
        }
    }

    private void DurumGrafiginiHazirla()
    {
        GrafikZemini(_durumGrafigi);
        _durumGrafigi.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        _durumGrafigi.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
        _durumGrafigi.Legend.Direction = LegendDirection.TopToBottom;
        _durumGrafigi.Legend.Border.Visibility = DefaultBoolean.False;
        _durumGrafigi.Legend.BackColor = Color.Transparent;
        _durumGrafigi.Legend.TextColor = KartRenkleri.Koyu;
        _durumGrafigi.Legend.Font = new Font("Segoe UI", 9.5f);
    }

    private void DurumGrafiginiDoldur(Dictionary<ServisDurumu, int> dagilim)
    {
        _durumGrafigi.Series.Clear();
        var seri = new Series("Durum", ViewType.Doughnut);
        foreach (var (durum, adet) in dagilim.OrderBy(d => d.Key))
            seri.Points.Add(new SeriesPoint(durum.Metin(), (double)adet) { Color = durum.Renk() });

        seri.LabelsVisibility = DefaultBoolean.False;
        seri.LegendTextPattern = "{A}   {V}";

        if (seri.View is DoughnutSeriesView halka)
        {
            halka.HoleRadiusPercent = 70;
            halka.TotalLabel.Visible = true;
            halka.TotalLabel.TextPattern = "{TV}\nİş Emri";
            halka.TotalLabel.TextColor = KartRenkleri.Koyu;
            halka.TotalLabel.Font = new Font("Segoe UI Semibold", 14f);
        }
        _durumGrafigi.Series.Add(seri);
    }

    private static void GrafikZemini(ChartControl grafik)
    {
        grafik.BackColor = KartRenkleri.Zemin;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
    }

    // ==================================================================
    //  Son kayıtlar
    // ==================================================================

    private void SonKayitlarGridiniHazirla()
    {
        SayfaStili.GridStili(_viewSon);
        _viewSon.OptionsBehavior.Editable = false;
        _viewSon.OptionsView.ShowGroupPanel = false;
        _viewSon.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        _viewSon.OptionsView.EnableAppearanceEvenRow = false;
        _viewSon.OptionsDetail.EnableMasterViewMode = false;
        _viewSon.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _viewSon.RowHeight = 34;

        // Durum sütunu: renkli "hap" (pill) rozet olarak çizilir
        _viewSon.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != "Durum" || e.CellValue is not ServisDurumu durum) return;

            e.DisplayText = "";   // varsayılan yazı çizilmesin, yalnızca rozet görünsün
            e.DefaultDraw();      // satır zemini ve seçim rengi
            var metin = durum.Metin();
            var boyut = TextRenderer.MeasureText(metin, RozetYazisi);
            var rozet = new RectangleF(e.Bounds.X + 6, e.Bounds.Y + (e.Bounds.Height - 22) / 2f, boyut.Width + 20, 22);

            var g = e.Cache.Graphics;
            var eski = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = KartRenkleri.YuvarlakDikdortgen(rozet, 11))
            using (var zemin = new SolidBrush(Color.FromArgb(28, durum.Renk())))
                g.FillPath(zemin, yol);
            g.SmoothingMode = eski;

            using var yazi = new SolidBrush(durum.Renk());
            using var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(metin, RozetYazisi, yazi, rozet, ortala);
            e.Handled = true;
        };

        _viewSon.DoubleClick += (_, _) =>
        {
            if (_viewSon.GetFocusedRow() is not ServisKaydi k) return;
            using (var detay = new ServisKaydiDetayForm(k.Id))
                detay.ShowDialog(this);
            Yenile();
        };
    }

    private void SonKayitlariDoldur(List<ServisKaydi> kayitlar)
    {
        _gridSon.DataSource = kayitlar;
        GridYardimci.KolonlariAyarla(_viewSon,
            ("Id", "No"), ("GirisTarihi", "Giriş"), ("Arac.Plaka", "Plaka"),
            ("Arac.Musteri.AdSoyad", "Müşteri"), ("Usta.AdSoyad", "Usta"), ("Durum", "Durum"));

        var giris = _viewSon.Columns.ColumnByFieldName("GirisTarihi");
        giris.DisplayFormat.FormatType = FormatType.DateTime;
        giris.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _viewSon.Columns.ColumnByFieldName("Id").Width = 50;
        _viewSon.Columns.ColumnByFieldName("Durum").MinWidth = 120;
    }

    // ==================================================================
    //  Kritik stok listesi
    // ==================================================================

    private void KritikStokListesiniDoldur(List<Parca> parcalar)
    {
        _stokListesi.SuspendLayout();
        _stokListesi.Controls.Clear();

        if (parcalar.Count == 0)
        {
            var tamam = new LabelControl { Text = "✓  Tüm stoklar yeterli seviyede.", Location = new Point(0, 8) };
            tamam.Appearance.Font = BaslikYazisi;
            tamam.Appearance.ForeColor = KartRenkleri.Soluk;
            _stokListesi.Controls.Add(tamam);
        }

        var y = 4;
        var genislik = Math.Max(200, _stokListesi.ClientSize.Width - 4);
        foreach (var p in parcalar)
        {
            var ad = new LabelControl { Text = p.Ad, Location = new Point(0, y) };
            ad.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
            ad.Appearance.ForeColor = KartRenkleri.Koyu;

            var miktar = new LabelControl
            {
                Text = $"{p.StokMiktari} adet",
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(90, 20),
                Location = new Point(genislik - 90, y),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            miktar.Appearance.Font = AltYazi;
            miktar.Appearance.ForeColor = p.StokMiktari <= 2 ? Marka.Kirmizi : KartRenkleri.Soluk;
            miktar.Appearance.TextOptions.HAlignment = HorzAlignment.Far;

            var kod = new LabelControl { Text = p.ParcaKodu, Location = new Point(0, y + 20) };
            kod.Appearance.Font = AltYazi;
            kod.Appearance.ForeColor = KartRenkleri.Soluk;

            var cubuk = new SeviyeCubugu
            {
                Location = new Point(0, y + 42),
                Width = genislik,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Oran = p.StokMiktari / (float)(OzetService.KritikStokEsigi * 2),
                Renk = p.StokMiktari <= 2 ? Marka.Kirmizi : Color.FromArgb(217, 119, 6)
            };

            _stokListesi.Controls.AddRange(new Control[] { ad, miktar, kod, cubuk });
            y += 64;
        }
        _stokListesi.ResumeLayout();
    }

    // ==================================================================
    //  Yerleşim yardımcıları
    // ==================================================================

    private static TableLayoutPanel Satir(int sutun, params float[] yuzdeler)
    {
        var satir = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = sutun, RowCount = 1,
            Margin = Padding.Empty, BackColor = KartRenkleri.Sayfa
        };
        foreach (var y in yuzdeler)
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, y));
        return satir;
    }

    /// <summary>Başlıklı içerik kartı: üstte başlık ve açıklama, altında verilen kontrol.</summary>
    private static KartPanel IcerikKarti(string baslik, string aciklama, Control icerik)
    {
        var kart = new KartPanel { Dock = DockStyle.Fill };

        var ust = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(0, 0) };
        lblBaslik.Appearance.Font = KartBaslikYazisi;
        lblBaslik.Appearance.ForeColor = KartRenkleri.Koyu;
        var lblAciklama = new LabelControl { Text = aciklama, Location = new Point(1, 24) };
        lblAciklama.Appearance.Font = AltYazi;
        lblAciklama.Appearance.ForeColor = KartRenkleri.Soluk;
        ust.Controls.AddRange(new Control[] { lblBaslik, lblAciklama });

        // Dock sırası: önce Fill, sonra Top eklenir ki başlık üstte yer alsın
        kart.Controls.Add(icerik);
        kart.Controls.Add(ust);
        return kart;
    }

    /// <summary>Üst sıradaki özet kartı: simge dairesi, büyük değer, başlık ve açıklama satırı.</summary>
    private sealed class OzetKarti
    {
        public KartPanel Kart { get; } = new() { Dock = DockStyle.Fill };
        private readonly LabelControl _deger;
        private readonly LabelControl _alt;

        public OzetKarti(string baslik, SvgImage simge)
        {
            var daire = new SimgeDairesi { Size = new Size(54, 54), Location = new Point(20, 30) };
            var lblSimge = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(54, 54),
                Location = Point.Empty
            };
            lblSimge.ImageOptions.SvgImage = simge;
            lblSimge.ImageOptions.SvgImageSize = new Size(28, 28);
            lblSimge.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
            lblSimge.ImageOptions.Alignment = ContentAlignment.MiddleCenter;
            daire.Controls.Add(lblSimge);

            _deger = new LabelControl { Text = "-", Location = new Point(90, 14) };
            _deger.Appearance.Font = DegerYazisi;
            _deger.Appearance.ForeColor = KartRenkleri.Koyu;

            var lblBaslik = new LabelControl { Text = baslik, Location = new Point(92, 56) };
            lblBaslik.Appearance.Font = BaslikYazisi;
            lblBaslik.Appearance.ForeColor = KartRenkleri.Soluk;

            _alt = new LabelControl { Location = new Point(92, 80), AllowHtmlString = true };
            _alt.Appearance.Font = AltYazi;
            _alt.Appearance.ForeColor = KartRenkleri.Soluk;

            Kart.Controls.AddRange(new Control[] { daire, _deger, lblBaslik, _alt });
        }

        public void Goster(string deger, string aciklama)
        {
            _deger.Text = deger;
            _alt.Text = aciklama;
        }
    }
}
