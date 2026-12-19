using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Musteriler;

/// <summary>
/// Hem yeni müşteri ekleme hem düzenleme için kullanılan pencere.
/// Kayıt başarılı olursa DialogResult.OK ile kapanır; hata varsa açık kalır.
/// </summary>
public partial class MusteriDuzenleForm : XtraForm
{
    private readonly Musteri? _mevcut;

    public MusteriDuzenleForm(Musteri? mevcut = null)
    {
        InitializeComponent();
        SayfaStili.DialogButonlari(btnKaydet, btnIptal);
        _mevcut = mevcut;

        if (_mevcut is null)
        {
            Text = "Yeni Müşteri";
        }
        else
        {
            Text = "Müşteri Düzenle";
            txtAd.Text = _mevcut.Ad;
            txtSoyad.Text = _mevcut.Soyad;
            txtTelefon.Text = _mevcut.Telefon;
            txtEposta.Text = _mevcut.Eposta;
            memoAdres.Text = _mevcut.Adres;
        }
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        // Listedeki nesneyi doğrudan değiştirmek yerine yeni bir nesne oluşturuyoruz:
        // kayıt başarısız olursa listedeki eski bilgiler bozulmaz.
        var musteri = new Musteri
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            Ad = txtAd.Text.Trim(),
            Soyad = txtSoyad.Text.Trim(),
            Telefon = txtTelefon.Text.Trim(),
            Eposta = BosIseNull(txtEposta.Text),
            Adres = BosIseNull(memoAdres.Text)
        };

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var servis = new MusteriService(db);
            if (musteri.Id == 0)
                servis.Ekle(musteri);
            else
                servis.Guncelle(musteri);
        }, this);

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private static string? BosIseNull(string? metin) =>
        string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
