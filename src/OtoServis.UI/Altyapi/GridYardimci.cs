using DevExpress.Utils;
using DevExpress.XtraEditors;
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
}
