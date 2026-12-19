using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;

namespace OtoServis.UI.Altyapi;

/// <summary>Kart tasarımında kullanılan, seçili temaya uyumlu renkler.</summary>
public static class KartRenkleri
{
    /// <summary>Kartın zemini (temanın "pencere" rengi; açık temada beyaz).</summary>
    public static Color Zemin => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.Window);

    /// <summary>Kartların durduğu sayfa zemini (zeminden bir ton koyu).</summary>
    public static Color Sayfa => LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.Control);

    public static readonly Color Kenar = Color.FromArgb(229, 231, 235);
    public static readonly Color Golge = Color.FromArgb(14, 0, 0, 0);
    public static readonly Color Soluk = Color.FromArgb(107, 114, 128);
    public static readonly Color Koyu = Color.FromArgb(31, 41, 55);

    public static GraphicsPath YuvarlakDikdortgen(RectangleF r, float yaricap)
    {
        var d = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}

/// <summary>
/// Köşeleri yuvarlatılmış, hafif gölgeli kart. Modern gösterge panellerindeki
/// "kart" görünümünü WinForms'ta sağlamak için zemin kendimiz çiziliyor (OnPaintBackground).
/// İçine eklenen saydam etiketler kartın zeminini gösterir.
/// </summary>
public class KartPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Yaricap { get; set; } = 14;

    public KartPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Padding = new Padding(20, 16, 20, 18);
        Margin = new Padding(8);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? KartRenkleri.Sayfa);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var alan = new RectangleF(1, 1, Width - 3, Height - 5);

        // Yumuşak gölge: kartın birkaç piksel altına, düşük opaklıkta iki katman
        for (var i = 3; i >= 1; i--)
        {
            using var golgeYolu = KartRenkleri.YuvarlakDikdortgen(
                new RectangleF(alan.X, alan.Y + i, alan.Width, alan.Height), Yaricap);
            using var golge = new SolidBrush(KartRenkleri.Golge);
            g.FillPath(golge, golgeYolu);
        }

        using var yol = KartRenkleri.YuvarlakDikdortgen(alan, Yaricap);
        using var zemin = new SolidBrush(KartRenkleri.Zemin);
        using var kenar = new Pen(KartRenkleri.Kenar);
        g.FillPath(zemin, yol);
        g.DrawPath(kenar, yol);
    }
}

/// <summary>Simgenin arkasındaki açık kırmızı daire.</summary>
public class SimgeDairesi : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Renk { get; set; } = Marka.AcikKirmizi;

    public SimgeDairesi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);   // saydam: kartın zemini çizilir
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var firca = new SolidBrush(Renk);
        e.Graphics.FillEllipse(firca, 0, 0, Width - 1, Height - 1);
    }
}

/// <summary>Stok seviyesini gösteren ince, yuvarlak uçlu çubuk.</summary>
public class SeviyeCubugu : Control
{
    private float _oran;

    /// <summary>0 ile 1 arası doluluk oranı.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Oran
    {
        get => _oran;
        set { _oran = Math.Clamp(value, 0, 1); Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Renk { get; set; } = Marka.Kirmizi;

    public SeviyeCubugu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Height = 8;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = Height / 2f;
        using (var iz = KartRenkleri.YuvarlakDikdortgen(new RectangleF(0, 0, Width - 1, Height - 1), r))
        using (var gri = new SolidBrush(Color.FromArgb(243, 244, 246)))
            g.FillPath(gri, iz);

        var dolu = Math.Max(Height, (Width - 1) * _oran);
        using var yol = KartRenkleri.YuvarlakDikdortgen(new RectangleF(0, 0, dolu, Height - 1), r);
        using var firca = new SolidBrush(Renk);
        g.FillPath(firca, yol);
    }
}

/// <summary>
/// İş emrinin durum akışını adım adım gösterir: Beklemede → İşlemde → Tamamlandı → Teslim.
/// Geçilen adımlar kırmızı ve onay işaretli, mevcut adım vurgulu, sonraki adımlar gri çizilir.
/// </summary>
public class DurumAdimlari : Control
{
    private static readonly (OtoServis.Entities.Enums.ServisDurumu Durum, string Ad)[] Adimlar =
    [
        (OtoServis.Entities.Enums.ServisDurumu.Beklemede, "Beklemede"),
        (OtoServis.Entities.Enums.ServisDurumu.Islemde, "İşlemde"),
        (OtoServis.Entities.Enums.ServisDurumu.Tamamlandi, "Tamamlandı"),
        (OtoServis.Entities.Enums.ServisDurumu.TeslimEdildi, "Teslim Edildi")
    ];

    private static readonly Font NumaraYazisi = new("Segoe UI Semibold", 9f);
    private static readonly Font AdYazisi = new("Segoe UI", 8.5f);
    private static readonly Font AktifAdYazisi = new("Segoe UI Semibold", 8.5f);
    private static readonly Color Gri = Color.FromArgb(209, 213, 219);

    private OtoServis.Entities.Enums.ServisDurumu _durum;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public OtoServis.Entities.Enums.ServisDurumu Durum
    {
        get => _durum;
        set { _durum = value; Invalidate(); }
    }

    public DurumAdimlari()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var iptal = _durum == OtoServis.Entities.Enums.ServisDurumu.IptalEdildi;
        var mevcut = iptal ? -1 : Array.FindIndex(Adimlar, a => a.Durum == _durum);
        var teslim = _durum == OtoServis.Entities.Enums.ServisDurumu.TeslimEdildi;

        const int r = 13, cy = 18, kenar = 34;
        var aralik = (Width - 2f * kenar) / (Adimlar.Length - 1);
        float X(int i) => kenar + i * aralik;

        // Adımları birleştiren çizgiler
        for (var i = 0; i < Adimlar.Length - 1; i++)
        {
            using var kalem = new Pen(i < mevcut ? Marka.Kirmizi : Gri, 3);
            g.DrawLine(kalem, X(i) + r, cy, X(i + 1) - r, cy);
        }

        using var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        for (var i = 0; i < Adimlar.Length; i++)
        {
            var daire = new RectangleF(X(i) - r, cy - r, 2 * r, 2 * r);
            var gecildi = i < mevcut || (teslim && i == mevcut);
            var aktif = i == mevcut && !teslim;

            if (gecildi)
            {
                using var dolgu = new SolidBrush(Marka.Kirmizi);
                g.FillEllipse(dolgu, daire);
                using var tik = new Pen(Color.White, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(tik, [new PointF(X(i) - 5, cy), new PointF(X(i) - 1.5f, cy + 4), new PointF(X(i) + 5.5f, cy - 4)]);
            }
            else
            {
                using var zemin = new SolidBrush(aktif ? Marka.AcikKirmizi : Color.White);
                using var cerceve = new Pen(aktif ? Marka.Kirmizi : Gri, aktif ? 2.5f : 2f);
                g.FillEllipse(zemin, daire);
                g.DrawEllipse(cerceve, daire);
                using var numara = new SolidBrush(aktif ? Marka.Kirmizi : KartRenkleri.Soluk);
                g.DrawString((i + 1).ToString(), NumaraYazisi, numara, daire, ortala);
            }

            var etiket = new RectangleF(X(i) - aralik / 2, cy + r + 4, aralik, 18);
            using var yazi = new SolidBrush(aktif ? Marka.Kirmizi : gecildi ? KartRenkleri.Koyu : KartRenkleri.Soluk);
            g.DrawString(Adimlar[i].Ad, aktif ? AktifAdYazisi : AdYazisi, yazi, etiket, ortala);
        }

        if (iptal)
        {
            using var kirmizi = new SolidBrush(Marka.Kirmizi);
            g.DrawString("✕  Bu iş emri iptal edildi", AktifAdYazisi, kirmizi,
                new RectangleF(0, cy + r + 24, Width, 18), ortala);
        }
    }
}
