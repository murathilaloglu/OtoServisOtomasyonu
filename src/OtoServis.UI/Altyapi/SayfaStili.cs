using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Tüm sayfalara aynı görünümü veren yardımcı. Her form kendi görünümünü tek tek
/// ayarlamak yerine buradaki metotları çağırır; tasarım değişirse tek yerden değişir.
/// </summary>
public static class SayfaStili
{
    private static readonly Font BaslikFont = new("Segoe UI Semibold", 18f);
    private static readonly Font AltBaslikFont = new("Segoe UI", 10f);

    /// <summary>Liste sayfası: başlık şeridi, simgeli butonlar ve ferah bir grid.</summary>
    public static void ListeSayfasi(Form form, string baslik, string aciklama, PanelControl butonPaneli,
        GridView view, SimpleButton yeni, SimpleButton duzenle, SimpleButton sil, SimpleButton yenile)
    {
        BaslikEkle(form, baslik, aciklama);

        butonPaneli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        butonPaneli.Padding = new Padding(16, 0, 16, 0);

        AnaButon(yeni, Simgeler.Ekle);
        Buton(duzenle, Simgeler.Duzenle);
        Buton(sil, Simgeler.Sil);
        Buton(yenile, Simgeler.Yenile);

        // Butonlar başlıkla aynı hizadan başlasın
        var x = 16;
        foreach (var b in new[] { yeni, duzenle, sil, yenile })
        {
            b.Location = new Point(x, 10);
            x += b.Width + 8;
        }

        GridStili(view);
    }

    /// <summary>Sayfanın en üstüne büyük başlık ve kısa açıklama ekler.</summary>
    public static void BaslikEkle(Control sayfa, string baslik, string aciklama)
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 72,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(16, 10) };
        lblBaslik.Appearance.Font = BaslikFont;

        var lblAciklama = new LabelControl { Text = aciklama, Location = new Point(18, 46) };
        lblAciklama.Appearance.Font = AltBaslikFont;
        lblAciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        panel.Controls.Add(lblBaslik);
        panel.Controls.Add(lblAciklama);

        // Sonradan eklenen Top kontrolü en üste yerleşir
        sayfa.Controls.Add(panel);
    }

    public static void GridStili(GridView view)
    {
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        view.RowHeight = 34;
        view.ColumnPanelRowHeight = 38;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.75f);
        view.Appearance.HeaderPanel.Options.UseFont = true;
    }

    /// <summary>Sayfanın asıl eylemi: temanın vurgu rengiyle dolu buton.</summary>
    public static void AnaButon(SimpleButton buton, SvgImage simge)
    {
        Buton(buton, simge);
        buton.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
    }

    public static void Buton(SimpleButton buton, SvgImage simge)
    {
        buton.ImageOptions.SvgImage = simge;
        buton.ImageOptions.SvgImageSize = new Size(18, 18);
        buton.Height = 34;
        buton.Width = Math.Max(buton.Width, 118);
    }

    /// <summary>Düzenleme pencerelerinin Kaydet / İptal butonları.</summary>
    public static void DialogButonlari(SimpleButton kaydet, SimpleButton iptal)
    {
        AnaButon(kaydet, Simgeler.Kaydet);
        Buton(iptal, Simgeler.Iptal);
        kaydet.Width = iptal.Width = 110;
        // İki butonu formun sağ alt köşesine hizala
        var form = kaydet.FindForm();
        if (form is null) return;
        var y = form.ClientSize.Height - 34 - 14;
        iptal.Location = new Point(form.ClientSize.Width - 110 - 16, y);
        kaydet.Location = new Point(iptal.Left - 110 - 8, y);
    }
}
