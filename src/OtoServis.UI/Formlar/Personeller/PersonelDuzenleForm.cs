using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities.Personeller;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Personeller;

public partial class PersonelDuzenleForm : XtraForm
{
    private const int TurUsta = 0;
    private const int TurDanisman = 1;

    private readonly Personel? _mevcut;

    public PersonelDuzenleForm(Personel? mevcut = null)
    {
        InitializeComponent();
        SayfaStili.DialogButonlari(btnKaydet, btnIptal);
        _mevcut = mevcut;

        if (_mevcut is null)
        {
            Text = "Yeni Personel";
            rdgTur.EditValue = TurUsta;
            dtIseBaslama.DateTime = DateTime.Today;
            chkAktif.Checked = true;
        }
        else
        {
            Text = "Personel Düzenle";
            // Mevcut bir personelin türü değiştirilemez (usta danışmana dönüşmez)
            rdgTur.EditValue = _mevcut is Usta ? TurUsta : TurDanisman;
            rdgTur.Enabled = false;

            txtAd.Text = _mevcut.Ad;
            txtSoyad.Text = _mevcut.Soyad;
            txtTelefon.Text = _mevcut.Telefon;
            dtIseBaslama.DateTime = _mevcut.IseBaslamaTarihi;
            chkAktif.Checked = _mevcut.AktifMi;
            if (_mevcut is Usta usta)
                txtUzmanlik.Text = usta.UzmanlikAlani;
        }

        UzmanlikAlaniniGuncelle();
    }

    private bool UstaSecili => rdgTur.EditValue is int tur && tur == TurUsta;

    private void rdgTur_SelectedIndexChanged(object sender, EventArgs e) => UzmanlikAlaniniGuncelle();

    /// <summary>Uzmanlık alanı yalnızca ustalar için anlamlı.</summary>
    private void UzmanlikAlaniniGuncelle()
    {
        txtUzmanlik.Enabled = UstaSecili;
        lblUzmanlik.Enabled = UstaSecili;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        // Çok biçimlilik: değişkenin türü Personel, ama oluşan nesne Usta ya da ServisDanismani.
        Personel personel = UstaSecili
            ? new Usta { UzmanlikAlani = txtUzmanlik.Text.Trim() }
            : new ServisDanismani();

        personel.Id = _mevcut?.Id ?? 0;
        personel.OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now;
        personel.Ad = txtAd.Text.Trim();
        personel.Soyad = txtSoyad.Text.Trim();
        personel.Telefon = txtTelefon.Text.Trim();
        personel.IseBaslamaTarihi = dtIseBaslama.DateTime.Date;
        personel.AktifMi = chkAktif.Checked;

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var servis = new PersonelService(db);
            if (personel.Id == 0) servis.Ekle(personel);
            else servis.Guncelle(personel);
        }, this);

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
