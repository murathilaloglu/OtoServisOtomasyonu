using DevExpress.XtraEditors;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// İş emrine eklenmiş bir işçilik ya da parça kalemini düzeltmek için küçük pencere.
/// Kodla kurulur; OtoSis'in kırmızı bandını ve buton düzenini kullanır.
/// </summary>
public static class KalemDuzenleDialog
{
    /// <summary>İşçilik kaleminin açıklamasını ve ücretini düzenletir. Onaylanırsa true döner.</summary>
    public static bool Islem(IWin32Window sahip, ref string aciklama, ref decimal ucret)
    {
        using var form = Olustur("İşçiliği Düzenle", "Açıklamayı ve ücreti güncelleyin.");

        var txt = new TextEdit { Text = aciklama, Location = new Point(20, 46), Width = 380 };
        var spn = new SpinEdit { Location = new Point(20, 106), Width = 160 };
        spn.Properties.MinValue = 0;
        spn.Properties.MaxValue = 1_000_000;
        spn.Properties.DisplayFormat.FormatString = "c2";
        spn.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spn.Value = ucret;
        GridYardimci.OdaktaTumunuSec(spn);

        form.Controls.AddRange(new Control[] { Etiket("İşlem *", 24), txt, Etiket("Ücret (₺)", 84), spn });
        if (form.ShowDialog(sahip) != DialogResult.OK) return false;

        aciklama = txt.Text;
        ucret = spn.Value;
        return true;
    }

    /// <summary>Kullanılan parçanın adedini düzenletir. Onaylanırsa true döner.</summary>
    public static bool Adet(IWin32Window sahip, string parcaAdi, int stok, ref int adet)
    {
        using var form = Olustur("Parça Adedini Düzenle", parcaAdi);

        var spn = new SpinEdit { Location = new Point(20, 46), Width = 160 };
        spn.Properties.IsFloatValue = false;
        spn.Properties.MinValue = 1;
        spn.Properties.MaxValue = adet + stok;   // mevcut adet + stokta kalan kadar artırılabilir
        spn.Value = adet;
        GridYardimci.OdaktaTumunuSec(spn);

        var bilgi = Etiket($"Stokta {stok} adet daha var. En fazla {adet + stok} adet olabilir.", 80);
        bilgi.Appearance.ForeColor = KartRenkleri.Soluk;

        form.Controls.AddRange(new Control[] { Etiket("Adet", 24), spn, bilgi });
        if (form.ShowDialog(sahip) != DialogResult.OK) return false;

        adet = (int)spn.Value;
        return true;
    }

    private static XtraForm Olustur(string baslik, string altBaslik)
    {
        var form = new XtraForm
        {
            Text = baslik,
            ClientSize = new Size(420, 196),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };

        var kaydet = new SimpleButton { Text = "Kaydet", DialogResult = DialogResult.OK };
        var iptal = new SimpleButton { Text = "İptal", DialogResult = DialogResult.Cancel };
        form.Controls.AddRange(new Control[] { kaydet, iptal });
        form.AcceptButton = kaydet;
        form.CancelButton = iptal;

        SayfaStili.AnaButon(kaydet, Simgeler.BeyazKaydet);
        SayfaStili.Buton(iptal, Simgeler.Iptal);
        kaydet.Width = iptal.Width = 112;
        iptal.Location = new Point(form.ClientSize.Width - 112 - 16, form.ClientSize.Height - 36 - 14);
        kaydet.Location = new Point(iptal.Left - 112 - 8, iptal.Top);

        form.Load += (_, _) => SayfaStili.KirmiziBantEkle(form, baslik, altBaslik);
        return form;
    }

    private static LabelControl Etiket(string metin, int y) => new() { Text = metin, Location = new Point(20, y) };
}
