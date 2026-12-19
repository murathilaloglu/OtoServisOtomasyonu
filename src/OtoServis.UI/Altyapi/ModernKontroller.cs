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
