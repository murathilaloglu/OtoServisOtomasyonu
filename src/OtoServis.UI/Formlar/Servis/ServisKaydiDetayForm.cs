using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Servis;

/// <summary>
/// Bir servis kaydının tüm iş akışının yürütüldüğü ekran:
/// usta atama, işçilik ve parça ekleme, durum değiştirme, tutar özeti.
/// </summary>
public partial class ServisKaydiDetayForm : XtraForm
{
    private readonly int _kayitId;

    public ServisKaydiDetayForm(int kayitId)
    {
        InitializeComponent();
        _kayitId = kayitId;
        GridYardimci.OdaktaTumunuSec(spnUcret, spnAdet);
        GorunumuAyarla();
    }

    private void GorunumuAyarla()
    {
        SayfaStili.Buton(btnIslemEkle, Simgeler.Ekle);
        SayfaStili.Buton(btnParcaEkle, Simgeler.Ekle);
        SayfaStili.Buton(btnUstaAta, Simgeler.Personel);
        SayfaStili.Buton(btnIslemeAl, Simgeler.Ileri);
        SayfaStili.Buton(btnTamamla, Simgeler.Onayla);
        SayfaStili.Buton(btnTeslimEt, Simgeler.Arac);
        SayfaStili.Buton(btnIptalEt, Simgeler.Vazgec);
        SayfaStili.AnaButon(btnAiTeshis, Simgeler.YapayZeka);
        btnAiTeshis.Size = new Size(200, 40);

        // Satır içi butonlar kutularla aynı yükseklikte ve tasarımdaki genişlikte kalsın
        foreach (var b in new[] { btnIslemEkle, btnParcaEkle, btnUstaAta })
            b.Height = 26;
        btnIslemEkle.Width = 98;
        btnParcaEkle.Width = 138;
        btnUstaAta.Width = 118;

        // Durum butonları grubun genişliğine eşit dağıtılsın
        var x = 10;
        foreach (var b in new[] { btnIslemeAl, btnTamamla, btnTeslimEt, btnIptalEt })
        {
            b.SetBounds(x, 72, 112, 34);
            x += 116;
        }

        SayfaStili.GridStili(viewIslemler);
        SayfaStili.GridStili(viewParcalar);
        viewIslemler.RowHeight = viewParcalar.RowHeight = 28;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SecimListeleriniYukle();
        Yukle();
    }

    /// <summary>Usta ve parça seçim listelerini doldurur.</summary>
    private void SecimListeleriniYukle()
    {
        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();

            lkpUsta.Properties.DataSource = new PersonelService(db).GetirAktifUstalar()
                .Select(u => new { u.Id, u.AdSoyad, u.UzmanlikAlani })
                .ToList();

            lkpParca.Properties.DataSource = new ParcaService(db).GetirTumu()
                .Select(p => new { p.Id, p.ParcaKodu, p.Ad, Stok = p.StokMiktari, Fiyat = p.BirimFiyat })
                .ToList();
        }, this);
    }

    /// <summary>Kaydı veritabanından yeniden okur ve ekranın tamamını günceller.</summary>
    private void Yukle()
    {
        ServisKaydi? kayit = null;
        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            kayit = new ServisKaydiService(db).GetirDetayli(_kayitId);
        }, this);

        if (!basarili || kayit is null)
        {
            Close();
            return;
        }

        BilgileriGoster(kayit);
        ListeleriGoster(kayit);
        TutarlariGoster(kayit);
        DurumaGoreAyarla(kayit);
    }

    private void BilgileriGoster(ServisKaydi k)
    {
        Text = $"Servis Kaydı #{k.Id} - {k.Arac.Plaka}";

        lblBilgi.Text =
            $"<b>Araç:</b> {k.Arac.Plaka}  ({k.Arac.Marka} {k.Arac.Model}, {k.Arac.Yil})<br>" +
            $"<b>Müşteri:</b> {k.Arac.Musteri.AdSoyad}  •  {k.Arac.Musteri.Telefon}<br>" +
            $"<b>Danışman:</b> {k.Danisman.AdSoyad}     <b>Usta:</b> {k.Usta?.AdSoyad ?? "Atanmadı"}<br>" +
            $"<b>Giriş:</b> {k.GirisTarihi:dd.MM.yyyy HH:mm}     <b>Kilometre:</b> {k.Kilometre:N0}" +
            (k.TeslimTarihi.HasValue ? $"     <b>Teslim:</b> {k.TeslimTarihi:dd.MM.yyyy HH:mm}" : "") + "<br>" +
            $"<b>Şikâyet:</b> {k.SikayetMetni}";

        lblDurum.Text = k.Durum.Metin();
        lblDurum.Appearance.ForeColor = k.Durum.Renk();

        if (k.UstaId.HasValue)
            lkpUsta.EditValue = k.UstaId.Value;

        memoAi.Text = k.AiOnTeshis ?? "";
    }

    private void ListeleriGoster(ServisKaydi k)
    {
        gridIslemler.DataSource = k.Islemler
            .Select(i => new { i.Aciklama, i.Ucret })
            .ToList();
        GridYardimci.KolonlariAyarla(viewIslemler, ("Aciklama", "İşlem"), ("Ucret", "Ücret"));
        GridYardimci.ParaBicimi(viewIslemler, "Ucret");

        gridParcalar.DataSource = k.KullanilanParcalar
            .Select(sp => new { sp.Parca.ParcaKodu, sp.Parca.Ad, sp.Adet, sp.BirimFiyat, sp.ToplamTutar })
            .ToList();
        GridYardimci.KolonlariAyarla(viewParcalar,
            ("ParcaKodu", "Kod"), ("Ad", "Parça"), ("Adet", "Adet"),
            ("BirimFiyat", "Birim Fiyat"), ("ToplamTutar", "Tutar"));
        GridYardimci.ParaBicimi(viewParcalar, "BirimFiyat", "ToplamTutar");
    }

    private void TutarlariGoster(ServisKaydi k)
    {
        lblTutar.Text =
            $"İşçilik:  {k.IscilikToplami:c2}<br>" +
            $"Parça:  {k.ParcaToplami:c2}<br>" +
            $"<size=+4><b>Genel Toplam:  {k.GenelToplam:c2}</b></size>";
    }

    /// <summary>
    /// Butonlar yalnızca o durumda anlamlıysa aktif olur. Asıl kontrol yine
    /// Business katmanında; burada kullanıcıyı yanlış tıklamadan koruyoruz.
    /// </summary>
    private void DurumaGoreAyarla(ServisKaydi k)
    {
        var kapali = k.Durum is ServisDurumu.TeslimEdildi or ServisDurumu.IptalEdildi;

        grpIslemler.Enabled = !kapali;
        grpParcalar.Enabled = !kapali;
        lkpUsta.Enabled = btnUstaAta.Enabled = !kapali;

        btnIslemeAl.Enabled = k.Durum == ServisDurumu.Beklemede;
        btnTamamla.Enabled = k.Durum == ServisDurumu.Islemde;
        btnTeslimEt.Enabled = k.Durum == ServisDurumu.Tamamlandi;
        btnIptalEt.Enabled = !kapali;
    }

    // ---------------- Kullanıcı işlemleri ----------------

    private void btnUstaAta_Click(object sender, EventArgs e)
    {
        if (lkpUsta.EditValue is not int ustaId)
        {
            Ui.Bilgi("Lütfen bir usta seçin.", this);
            return;
        }
        IslemYap(s => s.UstaAta(_kayitId, ustaId));
    }

    private void btnIslemEkle_Click(object sender, EventArgs e)
    {
        if (IslemYap(s => s.IslemEkle(_kayitId, txtIslem.Text, spnUcret.Value)))
        {
            txtIslem.Text = "";
            spnUcret.Value = 0;
        }
    }

    private void btnParcaEkle_Click(object sender, EventArgs e)
    {
        if (lkpParca.EditValue is not int parcaId)
        {
            Ui.Bilgi("Lütfen bir parça seçin.", this);
            return;
        }

        if (IslemYap(s => s.ParcaEkle(_kayitId, parcaId, (int)spnAdet.Value)))
        {
            spnAdet.Value = 1;
            SecimListeleriniYukle();   // Stok miktarları değişti
        }
    }

    private void btnIslemeAl_Click(object sender, EventArgs e) => DurumDegistir(ServisDurumu.Islemde);
    private void btnTamamla_Click(object sender, EventArgs e) => DurumDegistir(ServisDurumu.Tamamlandi);
    private void btnTeslimEt_Click(object sender, EventArgs e) => DurumDegistir(ServisDurumu.TeslimEdildi);

    private void btnIptalEt_Click(object sender, EventArgs e)
    {
        if (Ui.Onayla("Servis kaydı iptal edilsin mi?\nKullanılan parçalar stoğa iade edilecek.", this))
            DurumDegistir(ServisDurumu.IptalEdildi);
    }

    private void DurumDegistir(ServisDurumu yeniDurum) =>
        IslemYap(s => s.DurumDegistir(_kayitId, yeniDurum));

    /// <summary>
    /// Her işlem için ortak akış: yeni bağlam aç → servisi çağır → hata varsa göster → ekranı yenile.
    /// Action&lt;ServisKaydiService&gt; parametresi sayesinde "ne yapılacağı" dışarıdan verilir.
    /// </summary>
    private bool IslemYap(Action<ServisKaydiService> islem)
    {
        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            islem(new ServisKaydiService(db));
        }, this);

        if (basarili) Yukle();
        return basarili;
    }

    private void btnAiTeshis_Click(object sender, EventArgs e) =>
        Ui.Bilgi("Gemini ile ön teşhis bir sonraki adımda eklenecek.", this);
}
