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
    private TextEdit txtKullaniciAdi = null!;
    private TextEdit txtSifre = null!;
    private bool _kullaniciAdiElleDegisti;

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
        HesapAlanlariniKur();
    }

    /// <summary>
    /// Her personelin kendi giriş hesabı olur. Form altına "Giriş Hesabı" bölümü eklenir;
    /// kullanıcı adı ad-soyaddan önerilir, şifre boş bırakılırsa değişmez (yeni hesapta geçici şifre verilir).
    /// </summary>
    private void HesapAlanlariniKur()
    {
        // Konumlar mevcut alanlardan hesaplanır (ekran ölçeklemesinde de hizalı kalsın)
        var satir = txtSoyad.Top - txtAd.Top;
        var solEtiket = lblAd.Left;
        var solKutu = txtAd.Left;
        var genislik = txtAd.Width;
        var ust = chkAktif.Bottom + satir / 2;

        var baslik = new LabelControl { Text = "Giriş Hesabı", Location = new Point(solEtiket, ust) };
        baslik.Appearance.Font = new Font(Font.FontFamily, 10f, FontStyle.Bold);
        baslik.Appearance.ForeColor = Marka.Kirmizi;
        var cizgi = new Panel
        {
            Location = new Point(solEtiket, ust + satir * 2 / 3),
            Size = new Size(solKutu + genislik - solEtiket, 1),
            BackColor = Color.FromArgb(225, 228, 232)
        };

        var y1 = ust + satir;
        var lblKullanici = new LabelControl { Text = "Kullanıcı Adı:", Location = new Point(solEtiket, y1 + 3) };
        txtKullaniciAdi = new TextEdit { Location = new Point(solKutu, y1), Size = new Size(genislik, txtAd.Height) };
        txtKullaniciAdi.Properties.MaxLength = 50;

        var y2 = y1 + satir;
        var lblSifre = new LabelControl { Text = "Yeni Şifre:", Location = new Point(solEtiket, y2 + 3) };
        txtSifre = new TextEdit { Location = new Point(solKutu, y2), Size = new Size(genislik, txtAd.Height) };
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.MaxLength = 64;

        var lblIpucu = new LabelControl
        {
            Location = new Point(solKutu, y2 + txtAd.Height + 4),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = genislik
        };
        lblIpucu.Appearance.ForeColor = Color.FromArgb(110, 117, 125);
        lblIpucu.Appearance.Font = new Font(Font.FontFamily, 8f);

        Controls.AddRange([baslik, cizgi, lblKullanici, txtKullaniciAdi, lblSifre, txtSifre, lblIpucu]);

        var butonUst = y2 + satir * 2;
        var fark = butonUst - btnKaydet.Top;
        btnKaydet.Top = btnIptal.Top = butonUst;
        ClientSize = new Size(ClientSize.Width, ClientSize.Height + fark);

        var hesap = _mevcut is null ? null : HesabiGetir(_mevcut.Id);
        if (hesap is null)
        {
            lblSifre.Text = "İlk Şifre *";
            lblIpucu.Text = "En az 6 karakter. Personel ilk girişte bu şifreyi kullanır.";
            KullaniciAdiniOner();
            txtAd.EditValueChanged += (_, _) => KullaniciAdiniOner();
            txtSoyad.EditValueChanged += (_, _) => KullaniciAdiniOner();
            txtKullaniciAdi.KeyPress += (_, _) => _kullaniciAdiElleDegisti = true;
        }
        else
        {
            txtKullaniciAdi.Text = hesap.KullaniciAdi;
            lblIpucu.Text = hesap.SonGirisTarihi is DateTime son
                ? $"Şifreyi değiştirmek için doldurun. Son giriş: {son:dd.MM.yyyy HH:mm}"
                : "Şifreyi değiştirmek için doldurun. Henüz giriş yapılmadı.";
        }
    }

    private void KullaniciAdiniOner()
    {
        if (!_kullaniciAdiElleDegisti)
            txtKullaniciAdi.Text = KullaniciService.KullaniciAdiOner(txtAd.Text, txtSoyad.Text);
    }

    private static OtoServis.Entities.Kullanici? HesabiGetir(int personelId)
    {
        using var db = Db.Olustur();
        return new KullaniciService(db).PersonelHesabi(personelId);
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
            var hesaplar = new KullaniciService(db);

            // Hesap bilgisi hatalıysa personel de kaydedilmesin
            hesaplar.HesapDogrula(personel.Id, txtKullaniciAdi.Text, txtSifre.Text);

            if (personel.Id == 0) servis.Ekle(personel);
            else servis.Guncelle(personel);

            hesaplar.PersonelHesabiKaydet(personel, txtKullaniciAdi.Text, txtSifre.Text);
        }, this);

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
