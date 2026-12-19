using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Servis;

/// <summary>Araç servise geldiğinde danışmanın açtığı ilk kayıt (iş emri).</summary>
public partial class ServisKaydiYeniForm : XtraForm
{
    public int OlusanKayitId { get; private set; }

    public ServisKaydiYeniForm()
    {
        InitializeComponent();
        SayfaStili.DialogButonlari(btnKaydet, btnIptal);
        btnKaydet.ImageOptions.SvgImage = Simgeler.BeyazIleri;
        GridYardimci.OdaktaTumunuSec(spnKilometre);
        ListeleriYukle();
    }

    private void ListeleriYukle()
    {
        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();

            // Lookup'ta görünecek alanları sade bir listeye çeviriyoruz (projeksiyon)
            lkpArac.Properties.DataSource = new AracService(db).GetirTumu()
                .Select(a => new { a.Id, a.Plaka, Arac = $"{a.Marka} {a.Model}", Sahibi = a.Musteri.AdSoyad })
                .ToList();

            lkpDanisman.Properties.DataSource = new PersonelService(db).GetirAktifDanismanlar()
                .Select(d => new { d.Id, d.AdSoyad })
                .ToList();
        }, this);
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var kayit = new ServisKaydi
        {
            AracId = lkpArac.EditValue is int aracId ? aracId : 0,
            DanismanId = lkpDanisman.EditValue is int danismanId ? danismanId : 0,
            Kilometre = (int)spnKilometre.Value,
            SikayetMetni = memoSikayet.Text.Trim(),
            GirisTarihi = DateTime.Now
        };

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            new ServisKaydiService(db).Ekle(kayit);
        }, this);

        if (basarili)
        {
            OlusanKayitId = kayit.Id;   // EF Core kaydettikten sonra Id'yi nesneye yazar
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
