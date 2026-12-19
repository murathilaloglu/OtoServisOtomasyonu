using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Gösterge paneli tarzı sayfaların (Ana Sayfa, Raporlar) ortak yerleşim parçaları.
/// </summary>
public static class Pano
{
    internal static readonly Font DegerYazisi = new("Segoe UI Semibold", 22f);
    internal static readonly Font BaslikYazisi = new("Segoe UI", 10f);
    internal static readonly Font AltYazi = new("Segoe UI", 8.75f);
    internal static readonly Font KartBaslikYazisi = new("Segoe UI Semibold", 11.5f);

    /// <summary>Verilen yüzdelerle bölünmüş, tek satırlık yerleşim tablosu.</summary>
    public static TableLayoutPanel Satir(int sutun, params float[] yuzdeler)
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
    public static KartPanel IcerikKarti(string baslik, string aciklama, Control icerik, Control? sagUst = null)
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

        // İsteğe bağlı: başlığın sağında bir buton (ör. Excel'e aktar)
        if (sagUst is not null)
        {
            sagUst.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ust.Controls.Add(sagUst);
            ust.Resize += (_, _) => sagUst.Left = ust.ClientSize.Width - sagUst.Width;
        }

        // Dock sırası: önce Fill, sonra Top eklenir ki başlık üstte yer alsın
        kart.Controls.Add(icerik);
        kart.Controls.Add(ust);
        return kart;
    }
}

/// <summary>Özet kartı: simge dairesi, büyük değer, başlık ve açıklama satırı.</summary>
public sealed class OzetKarti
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
        _deger.Appearance.Font = Pano.DegerYazisi;
        _deger.Appearance.ForeColor = KartRenkleri.Koyu;

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(92, 56) };
        lblBaslik.Appearance.Font = Pano.BaslikYazisi;
        lblBaslik.Appearance.ForeColor = KartRenkleri.Soluk;

        _alt = new LabelControl { Location = new Point(92, 80), AllowHtmlString = true };
        _alt.Appearance.Font = Pano.AltYazi;
        _alt.Appearance.ForeColor = KartRenkleri.Soluk;

        Kart.Controls.AddRange(new Control[] { daire, _deger, lblBaslik, _alt });
    }

    public void Goster(string deger, string aciklama)
    {
        _deger.Text = deger;
        _alt.Text = aciklama;
    }
}
