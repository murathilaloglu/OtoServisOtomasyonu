using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Entities.Enums;

namespace OtoServis.UI.Altyapi;

/// <summary>Grid ve editörler için tekrar eden ayarları toplayan yardımcı metotlar.</summary>
public static class GridYardimci
{
    /// <summary>
    /// Grid'de yalnızca verilen kolonları, verilen sırada ve başlıklarla gösterir.
    /// "Arac.Plaka" gibi ilişkili alanlar da yazılabilir.
    /// </summary>
    public static void KolonlariAyarla(GridView view, params (string Alan, string Baslik)[] kolonlar)
    {
        foreach (GridColumn kolon in view.Columns)
            kolon.Visible = false;

        var sira = 0;
        foreach (var (alan, baslik) in kolonlar)
        {
            var kolon = view.Columns.ColumnByFieldName(alan) ?? view.Columns.AddVisible(alan);
            kolon.Caption = baslik;
            kolon.VisibleIndex = sira++;
        }
        view.BestFitColumns();

        // Kısa sütunlar (plaka, ad, tarih…) hiçbir zaman kesilmesin: içeriğe sığan genişlik en az genişlik olur.
        // Şikâyet gibi uzun metinli sütunlar ise kalan alanı paylaşır.
        foreach (GridColumn kolon in view.Columns)
        {
            if (!kolon.Visible) continue;
            kolon.MinWidth = kolon.Width <= 260 ? kolon.Width + 8 : 280;
        }

        // Tarih kolonları kesilmesin
        foreach (GridColumn kolon in view.Columns)
            if (kolon.Visible && (kolon.ColumnType == typeof(DateTime) || kolon.ColumnType == typeof(DateTime?)))
                kolon.Width = Math.Max(kolon.Width, 140);
    }

    public static void ParaBicimi(GridView view, params string[] alanlar)
    {
        foreach (var alan in alanlar)
        {
            var kolon = view.Columns.ColumnByFieldName(alan);
            if (kolon is null) continue;
            kolon.DisplayFormat.FormatType = FormatType.Numeric;
            kolon.DisplayFormat.FormatString = "c2";
        }
    }

    /// <summary>
    /// Kutuya tıklanınca içindeki değerin tamamı seçilir; yazılan değer eskinin yerine geçer
    /// ("0" varken "12" yazınca "120" olmaz).
    /// </summary>
    public static void OdaktaTumunuSec(params TextEdit[] kutular)
    {
        foreach (var kutu in kutular)
        {
            var fareIleGeldi = false;

            // Klavye (Tab) ile gelindiğinde
            kutu.Enter += (_, _) =>
            {
                fareIleGeldi = true;
                kutu.BeginInvoke(new Action(kutu.SelectAll));
            };

            // Fare ile tıklandığında: tıklama imleci yerleştirdikten SONRA tümünü seç
            kutu.MouseUp += (_, _) =>
            {
                if (!fareIleGeldi) return;
                fareIleGeldi = false;
                kutu.BeginInvoke(new Action(kutu.SelectAll));
            };
        }
    }

    /// <summary>Enum değerinin kullanıcıya gösterilecek Türkçe karşılığı.</summary>
    public static string Metin(this ServisDurumu durum) => durum switch
    {
        ServisDurumu.Beklemede => "Beklemede",
        ServisDurumu.Islemde => "İşlemde",
        ServisDurumu.Tamamlandi => "Tamamlandı",
        ServisDurumu.TeslimEdildi => "Teslim Edildi",
        ServisDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    /// <summary>
    /// Durum renkleri marka diliyle uyumlu: kırmızı (aktif iş), kehribar (bekleyen),
    /// koyu gri tonları (biten işler). Yeşil/mavi kullanılmaz.
    /// </summary>
    public static Color Renk(this ServisDurumu durum) => durum switch
    {
        ServisDurumu.Beklemede => Color.FromArgb(217, 119, 6),     // kehribar
        ServisDurumu.Islemde => Color.FromArgb(198, 40, 40),       // marka kırmızısı
        ServisDurumu.Tamamlandi => Color.FromArgb(127, 29, 29),    // bordo
        ServisDurumu.TeslimEdildi => Color.FromArgb(75, 85, 99),   // koyu gri
        ServisDurumu.IptalEdildi => Color.FromArgb(156, 163, 175), // açık gri
        _ => Color.Black
    };

    private static readonly Font RozetYazisi = new("Segoe UI Semibold", 8.75f);

    /// <summary>
    /// Verilen sütundaki ServisDurumu değerini renkli, yuvarlak bir rozet (pill) olarak çizer.
    /// Ana sayfa ve Servis Kayıtları aynı görünümü buradan alır.
    /// </summary>
    public static void DurumRozeti(GridView view, string alan = "Durum")
    {
        view.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != alan || e.CellValue is not ServisDurumu durum) return;

            e.DisplayText = "";   // varsayılan yazı çizilmesin, yalnızca rozet görünsün
            e.DefaultDraw();      // satır zemini, seçim ve vurgu renkleri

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
    }

    private const string KaldirAlani = "Kaldir";

    /// <summary>
    /// Grid'e satır sonunda çöp kutusu simgeli bir "kaldır" sütunu hazırlar.
    /// Simgeye tıklanınca o satırın verisiyle <paramref name="kaldir"/> çağrılır.
    /// Bir kez (form oluşurken) çağrılır; sütunu göstermek için KaldirSutunuGoster kullanılır.
    /// </summary>
    public static void KaldirSutunuHazirla(GridView view, Action<object> kaldir)
    {
        var buton = new RepositoryItemButtonEdit { TextEditStyle = TextEditStyles.HideTextEditor };
        buton.Buttons[0].Kind = ButtonPredefines.Glyph;
        buton.Buttons[0].ImageOptions.SvgImage = Simgeler.Sil;
        buton.Buttons[0].ImageOptions.SvgImageSize = new Size(16, 16);
        buton.Buttons[0].ToolTip = "Kaldır";
        buton.ButtonClick += (_, _) =>
        {
            var satir = view.GetFocusedRow();
            view.CloseEditor();
            if (satir is not null) kaldir(satir);
        };
        view.GridControl.RepositoryItems.Add(buton);
        view.Tag = buton;

        // Yalnızca kaldır sütunu düzenlenebilir; tek tıkla buton çalışsın
        view.OptionsBehavior.Editable = true;
        view.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;
        view.ShowingEditor += (_, e) => e.Cancel = view.FocusedColumn?.FieldName != KaldirAlani;
    }

    /// <summary>KolonlariAyarla'dan sonra çağrılır: kaldır sütununu en sağa ekler.</summary>
    public static void KaldirSutunuGoster(GridView view)
    {
        if (view.Tag is not RepositoryItemButtonEdit buton) return;

        // Dar tablolarda (detay ekranı) yatay kaydırma olmasın: sütunlar genişliğe sığdırılır
        view.OptionsView.ColumnAutoWidth = true;
        foreach (GridColumn k in view.Columns)
            k.MinWidth = 40;

        var kolon = view.Columns.ColumnByFieldName(KaldirAlani) ?? view.Columns.AddField(KaldirAlani);
        kolon.UnboundDataType = typeof(string);
        kolon.Caption = " ";
        kolon.ColumnEdit = buton;
        kolon.ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        kolon.OptionsColumn.AllowSort = DefaultBoolean.False;
        kolon.OptionsColumn.FixedWidth = true;
        kolon.Width = kolon.MinWidth = 40;
        kolon.Visible = true;
        kolon.VisibleIndex = view.VisibleColumns.Count;
    }
}
