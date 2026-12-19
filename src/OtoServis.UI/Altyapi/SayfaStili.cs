using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// OtoSis görsel dili: tüm sayfalar aynı başlık, buton, grid ve pencere düzenini
/// buradan alır. Tasarım değişirse tek yerden değişir.
/// </summary>
public static class SayfaStili
{
    private static readonly Font BaslikFont = new("Segoe UI Semibold", 20f);
    private static readonly Font KucukFont = new("Segoe UI", 9.75f);
    private static readonly Font BantBaslikFont = new("Segoe UI Semibold", 15f);

    // ------------------------------------------------------------------
    //  Liste sayfaları
    // ------------------------------------------------------------------

    /// <summary>
    /// Liste sayfası düzeni:
    ///   OtoSis › Müşteriler          (iz)
    ///   ▌Müşteriler                  (kırmızı çizgili büyük başlık)
    ///   açıklama
    ///   [+ Yeni] [Düzenle] [Sil] [Yenile]
    ///   ┌ grid (beyaz kart) ┐
    /// </summary>
    public static void ListeSayfasi(Form form, string baslik, string aciklama, PanelControl butonPaneli,
        GridView view, SimpleButton yeni, SimpleButton duzenle, SimpleButton sil, SimpleButton yenile)
    {
        form.Padding = new Padding(24, 0, 24, 20);

        butonPaneli.BorderStyle = BorderStyles.NoBorder;
        butonPaneli.Height = 56;
        Saydam(butonPaneli);

        AnaButon(yeni, Simgeler.BeyazEkle);
        Buton(duzenle, Simgeler.Duzenle);
        Buton(sil, Simgeler.Sil);
        Buton(yenile, Simgeler.Yenile);

        var x = 0;
        foreach (var b in new[] { yeni, duzenle, sil, yenile })
        {
            b.Location = new Point(x, 8);
            x += b.Width + 8;
        }

        BaslikEkle(form, baslik, aciklama);
        GridStili(view);
        view.BorderStyle = BorderStyles.NoBorder;

        if (form is XtraForm xf)
        {
            xf.Appearance.BackColor = KartRenkleri.Sayfa;
            xf.Appearance.Options.UseBackColor = true;
        }

        if (view.GridControl is GridControl grid)
        {
            grid.LookAndFeel.UseDefaultLookAndFeel = true;
            KartIcineAl(grid);
        }

        KayitSayaciEkle(butonPaneli, view);
    }

    /// <summary>
    /// Grid'i yerinden alıp yuvarlak köşeli bir kartın (KartPanel) içine koyar;
    /// kart, grid'in eski yerini ve yerleşim sırasını devralır.
    /// </summary>
    private static void KartIcineAl(Control icerik)
    {
        var ebeveyn = icerik.Parent;
        if (ebeveyn is null) return;

        var sira = ebeveyn.Controls.GetChildIndex(icerik);
        var kart = new KartPanel { Dock = icerik.Dock, Padding = new Padding(14, 12, 14, 16), Margin = Padding.Empty };

        ebeveyn.SuspendLayout();
        ebeveyn.Controls.Remove(icerik);
        kart.Controls.Add(icerik);
        ebeveyn.Controls.Add(kart);
        ebeveyn.Controls.SetChildIndex(kart, sira);
        ebeveyn.ResumeLayout(true);
    }

    /// <summary>Buton satırının sağında "13 kayıt" / arama yapılınca "3 / 13 kayıt" gösterir.</summary>
    private static void KayitSayaciEkle(PanelControl butonPaneli, GridView view)
    {
        var sayac = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(220, 24),
            Location = new Point(butonPaneli.Width - 224, 16),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        sayac.Appearance.Font = KucukFont;
        sayac.Appearance.ForeColor = KartRenkleri.Soluk;
        sayac.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        butonPaneli.Controls.Add(sayac);

        void Guncelle()
        {
            var gorunen = view.RowCount;
            var toplam = view.DataRowCount;
            var tum = view.GridControl?.DataSource is System.Collections.ICollection c ? c.Count : toplam;
            sayac.Text = gorunen == tum
                ? $"<b>{tum}</b> kayıt"
                : $"<b>{gorunen}</b> / {tum} kayıt gösteriliyor";
        }

        view.RowCountChanged += (_, _) => Guncelle();
        view.DataSourceChanged += (_, _) => Guncelle();
    }

    /// <summary>Sayfanın en üstüne iz (breadcrumb), kırmızı çizgili başlık ve açıklama ekler.</summary>
    public static void BaslikEkle(Control sayfa, string baslik, string aciklama)
    {
        var panel = new PanelControl { Dock = DockStyle.Top, Height = 104, BorderStyle = BorderStyles.NoBorder };
        Saydam(panel);

        var iz = new LabelControl
        {
            AllowHtmlString = true,
            Text = $"{Marka.Ad}  ›  <b>{baslik}</b>",
            Location = new Point(0, 14)
        };
        iz.Appearance.Font = KucukFont;
        iz.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        // Başlığın solundaki kırmızı çizgi: marka vurgusu
        var cizgi = new PanelControl
        {
            BorderStyle = BorderStyles.NoBorder,
            Location = new Point(0, 40),
            Size = new Size(5, 34)
        };
        cizgi.Appearance.BackColor = Marka.Kirmizi;
        cizgi.Appearance.Options.UseBackColor = true;

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(16, 36) };
        lblBaslik.Appearance.Font = BaslikFont;

        var lblAciklama = new LabelControl { Text = aciklama, Location = new Point(17, 78) };
        lblAciklama.Appearance.Font = KucukFont;
        lblAciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        panel.Controls.AddRange(new Control[] { iz, cizgi, lblBaslik, lblAciklama });

        // Sonradan eklenen Top kontrolü en üste yerleşir
        sayfa.Controls.Add(panel);
    }

    public static void GridStili(GridView view)
    {
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = false;   // zebra yerine ince yatay çizgiler: daha sade
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;

        // Fare üzerinde gezinirken satır hafif kırmızıyla vurgulanır
        view.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
        view.Appearance.HotTrackedRow.BackColor = Color.FromArgb(254, 242, 242);
        view.Appearance.HotTrackedRow.Options.UseBackColor = true;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        view.RowHeight = 36;
        view.ColumnPanelRowHeight = 40;
        // Başlıklar: küçük, kalın ve gri — veriler öne çıksın
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9f);
        view.Appearance.HeaderPanel.ForeColor = KartRenkleri.Soluk;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.75f);
        view.Appearance.Row.Options.UseFont = true;
    }

    // ------------------------------------------------------------------
    //  Butonlar
    // ------------------------------------------------------------------

    /// <summary>Sayfanın asıl eylemi: marka kırmızısıyla dolu buton.</summary>
    public static void AnaButon(SimpleButton buton, SvgImage beyazSimge)
    {
        Buton(buton, beyazSimge);
        buton.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        buton.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseFont = true;
    }

    public static void Buton(SimpleButton buton, SvgImage simge)
    {
        buton.ImageOptions.SvgImage = simge;
        buton.ImageOptions.SvgImageSize = new Size(18, 18);
        buton.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        buton.Height = 36;
        buton.Width = Math.Max(buton.Width, 120);
    }

    // ------------------------------------------------------------------
    //  Düzenleme pencereleri
    // ------------------------------------------------------------------

    /// <summary>
    /// Düzenleme penceresine kırmızı başlık bandı ekler, Kaydet / İptal butonlarını
    /// stillendirip sağ alta hizalar. Başlık metni pencere açılırken (Load) okunur.
    /// </summary>
    public static void DialogButonlari(SimpleButton kaydet, SimpleButton iptal)
    {
        AnaButon(kaydet, Simgeler.BeyazKaydet);
        Buton(iptal, Simgeler.Iptal);
        kaydet.Width = iptal.Width = 112;

        var form = kaydet.FindForm();
        if (form is null) return;

        var y = form.ClientSize.Height - 36 - 14;
        iptal.Location = new Point(form.ClientSize.Width - 112 - 16, y);
        kaydet.Location = new Point(iptal.Left - 112 - 8, y);

        form.Load += (_, _) => KirmiziBantEkle(form, form.Text, "Yıldızlı (*) alanların doldurulması zorunludur.");
    }

    /// <summary>
    /// Pencerenin üstüne kırmızı bir bant ekler; mevcut kontrolleri bant kadar aşağı kaydırır.
    /// </summary>
    public static PanelControl KirmiziBantEkle(Form form, string baslik, string altBaslik, int yukseklik = 64)
    {
        form.SuspendLayout();
        foreach (Control c in form.Controls)
            if (c.Dock == DockStyle.None) c.Top += yukseklik;
        form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + yukseklik);

        var bant = new PanelControl { Dock = DockStyle.Top, Height = yukseklik, BorderStyle = BorderStyles.NoBorder };
        bant.Appearance.BackColor = Marka.Kirmizi;
        bant.Appearance.Options.UseBackColor = true;

        var lblBaslik = new LabelControl { Text = baslik, Location = new Point(20, 9) };
        lblBaslik.Appearance.Font = BantBaslikFont;
        lblBaslik.Appearance.ForeColor = Color.White;

        var lblAlt = new LabelControl { Text = altBaslik, Location = new Point(21, 38) };
        lblAlt.Appearance.Font = KucukFont;
        lblAlt.Appearance.ForeColor = Color.FromArgb(255, 220, 222);

        bant.Controls.Add(lblBaslik);
        bant.Controls.Add(lblAlt);
        form.Controls.Add(bant);
        form.ResumeLayout(true);
        return bant;
    }

    private static void Saydam(PanelControl panel)
    {
        panel.Appearance.BackColor = Color.Transparent;
        panel.Appearance.Options.UseBackColor = true;
    }
}
