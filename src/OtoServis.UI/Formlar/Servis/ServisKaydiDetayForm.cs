using DevExpress.XtraEditors;
using OtoServis.Business.Maliyet;
using OtoServis.Business.Services;
using OtoServis.Business.YapayZeka;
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
    // Grid satırları: Id ekranda görünmez, düzenle/kaldır işlemlerinde kullanılır
    private sealed record IslemSatiri(int Id, string Aciklama, decimal Ucret);
    private sealed record ParcaSatiri(int Id, string ParcaKodu, string Ad, int Adet, decimal BirimFiyat, decimal ToplamTutar, int Stok);

    private readonly int _kayitId;

    // Kırmızı başlık bandındaki etiketler
    private LabelControl _bantBaslik = null!;
    private LabelControl _bantAlt = null!;
    private LabelControl _durumRozeti = null!;

    public ServisKaydiDetayForm(int kayitId)
    {
        InitializeComponent();
        _kayitId = kayitId;
        GridYardimci.OdaktaTumunuSec(spnUcret, spnAdet);
        GorunumuAyarla();

        // Eklenen kalemler: çöp kutusu ile kaldırma, çift tıkla düzenleme
        GridYardimci.KaldirSutunuHazirla(viewIslemler, satir => IslemKaldir((IslemSatiri)satir));
        GridYardimci.KaldirSutunuHazirla(viewParcalar, satir => ParcaKaldir((ParcaSatiri)satir));
        viewIslemler.DoubleClick += (_, _) => { if (viewIslemler.GetFocusedRow() is IslemSatiri i) IslemDuzenle(i); };
        viewParcalar.DoubleClick += (_, _) => { if (viewParcalar.GetFocusedRow() is ParcaSatiri p) ParcaDuzenle(p); };
    }

    private void GorunumuAyarla()
    {
        // Kart görünümü: gri sayfa zemini üzerinde beyaz kartlar, başlıklarda marka simgeleri
        Appearance.BackColor = KartRenkleri.Sayfa;
        Appearance.Options.UseBackColor = true;
        foreach (var (grup, simge) in new (GroupControl, DevExpress.Utils.Svg.SvgImage)[]
                 {
                     (grpBilgi, Simgeler.IsEmri), (grpIslemler, Simgeler.Servis), (grpParcalar, Simgeler.Parca),
                     (grpAkis, Simgeler.Personel), (grpTutar, Simgeler.Para), (grpAi, Simgeler.Rapor)
                 })
        {
            grup.GroupStyle = DevExpress.Utils.GroupStyle.Card;
            grup.AppearanceCaption.Font = new Font("Segoe UI Semibold", 10f);
            grup.AppearanceCaption.ForeColor = KartRenkleri.Koyu;
            grup.AppearanceCaption.Options.UseFont = true;
            grup.AppearanceCaption.Options.UseForeColor = true;
            grup.CaptionImageOptions.SvgImage = simge;
            grup.CaptionImageOptions.SvgImageSize = new Size(16, 16);
            grup.CaptionImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
        }

        SayfaStili.Buton(btnIslemEkle, Simgeler.Ekle);
        SayfaStili.Buton(btnParcaEkle, Simgeler.Ekle);
        SayfaStili.Buton(btnUstaAta, Simgeler.Personel);
        SayfaStili.Buton(btnIslemeAl, Simgeler.Ileri);
        SayfaStili.Buton(btnTamamla, Simgeler.Onayla);
        SayfaStili.Buton(btnTeslimEt, Simgeler.Arac);
        SayfaStili.Buton(btnIptalEt, Simgeler.Vazgec);
        SayfaStili.AnaButon(btnAiTeshis, Simgeler.BeyazYapayZeka);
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

        // Kırmızı bant araç ve müşteriyi zaten gösteriyor: bilgi kutusu küçülür,
        // pencere ekrana sığacak şekilde sıkılaştırılır.
        grpBilgi.Height = 118;
        lblBilgi.Location = new Point(14, 34);
        lblBilgi.Size = new Size(940, 78);
        lblDurum.Visible = false;

        grpIslemler.Top = grpParcalar.Top = 138;
        grpIslemler.Height = grpParcalar.Height = 240;
        gridIslemler.Height = gridParcalar.Height = 164;

        grpAkis.Top = grpTutar.Top = 386;

        grpAi.Top = 514;
        grpAi.Height = 140;
        memoAi.Height = 96;

        ClientSize = new Size(1000, 666);

        // Esc ile pencere kapansın
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        SayfaStili.GridStili(viewIslemler);
        SayfaStili.GridStili(viewParcalar);
        viewIslemler.RowHeight = viewParcalar.RowHeight = 28;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        BantOlustur();
        SecimListeleriniYukle();
        Yukle();
    }

    private void BantOlustur()
    {
        var bant = SayfaStili.KirmiziBantEkle(this, "İş Emri", "", 70);
        _bantBaslik = (LabelControl)bant.Controls[0];
        _bantAlt = (LabelControl)bant.Controls[1];

        // Sağda beyaz zemin üzerinde renkli durum rozeti
        _durumRozeti = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(150, 34),
            Location = new Point(ClientSize.Width - 150 - 24, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _durumRozeti.Appearance.BackColor = Color.White;
        _durumRozeti.Appearance.Font = new Font("Segoe UI Semibold", 12f);
        _durumRozeti.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        _durumRozeti.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        _durumRozeti.Appearance.Options.UseBackColor = true;
        bant.Controls.Add(_durumRozeti);

        // Rozetin solunda: servis fişini yazdırma / PDF olarak kaydetme
        var btnFis = new SimpleButton
        {
            Text = "Servis Fişi",
            Size = new Size(150, 34),
            Location = new Point(_durumRozeti.Left - 150 - 12, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        btnFis.ImageOptions.SvgImage = Simgeler.Yazdir;
        btnFis.ImageOptions.SvgImageSize = new Size(18, 18);
        btnFis.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
        btnFis.Appearance.BackColor = Color.White;
        btnFis.Appearance.ForeColor = Marka.Kirmizi;
        btnFis.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
        btnFis.Appearance.Options.UseBackColor = true;
        btnFis.Appearance.Options.UseForeColor = true;
        btnFis.Appearance.Options.UseFont = true;
        btnFis.Click += (_, _) => FisGoster();
        bant.Controls.Add(btnFis);
    }

    /// <summary>
    /// Servis fişini yazdırma önizlemesinde açar. Önizlemeden yazdırılabilir
    /// veya PDF / Excel / resim olarak kaydedilebilir.
    /// </summary>
    private void FisGoster() => Ui.Calistir(() =>
    {
        ServisKaydi kayit;
        using (var db = Db.Olustur())
            kayit = new ServisKaydiService(db).GetirDetayli(_kayitId);

        using var rapor = new OtoServis.UI.Raporlar.ServisFisiRaporu(kayit);
        using var onizleme = new DevExpress.XtraReports.UI.ReportPrintTool(rapor);
        onizleme.ShowRibbonPreviewDialog(this, DevExpress.LookAndFeel.UserLookAndFeel.Default);
    }, this);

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
            $"<b>Müşteri tel:</b> {k.Arac.Musteri.Telefon}     <b>Model yılı:</b> {k.Arac.Yil}<br>" +
            $"<b>Danışman:</b> {k.Danisman.AdSoyad}     <b>Usta:</b> {k.Usta?.AdSoyad ?? "Atanmadı"}<br>" +
            $"<b>Giriş:</b> {k.GirisTarihi:dd.MM.yyyy HH:mm}     <b>Kilometre:</b> {k.Kilometre:N0}" +
            (k.TeslimTarihi.HasValue ? $"     <b>Teslim:</b> {k.TeslimTarihi:dd.MM.yyyy HH:mm}" : "") + "<br>" +
            $"<b>Şikâyet:</b> {k.SikayetMetni}";

        lblDurum.Text = k.Durum.Metin();
        lblDurum.Appearance.ForeColor = k.Durum.Renk();

        _bantBaslik.Text = $"İş Emri #{k.Id}   •   {k.Arac.Plaka}";
        _bantAlt.Text = $"{k.Arac.Marka} {k.Arac.Model}  •  {k.Arac.Musteri.AdSoyad}  •  Giriş: {k.GirisTarihi:dd.MM.yyyy HH:mm}";
        _durumRozeti.Text = k.Durum.Metin();
        _durumRozeti.Appearance.ForeColor = k.Durum.Renk();

        if (k.UstaId.HasValue)
            lkpUsta.EditValue = k.UstaId.Value;

        memoAi.Text = k.AiOnTeshis ?? "";
    }

    private void ListeleriGoster(ServisKaydi k)
    {
        gridIslemler.DataSource = k.Islemler
            .Select(i => new IslemSatiri(i.Id, i.Aciklama, i.Ucret))
            .ToList();
        GridYardimci.KolonlariAyarla(viewIslemler, ("Aciklama", "İşlem"), ("Ucret", "Ücret"));
        GridYardimci.ParaBicimi(viewIslemler, "Ucret");
        GridYardimci.KaldirSutunuGoster(viewIslemler);

        gridParcalar.DataSource = k.KullanilanParcalar
            .Select(sp => new ParcaSatiri(sp.Id, sp.Parca.ParcaKodu, sp.Parca.Ad, sp.Adet, sp.BirimFiyat, sp.ToplamTutar, sp.Parca.StokMiktari))
            .ToList();
        GridYardimci.KolonlariAyarla(viewParcalar,
            ("ParcaKodu", "Kod"), ("Ad", "Parça"), ("Adet", "Adet"),
            ("BirimFiyat", "Birim Fiyat"), ("ToplamTutar", "Tutar"));
        GridYardimci.ParaBicimi(viewParcalar, "BirimFiyat", "ToplamTutar");
        GridYardimci.KaldirSutunuGoster(viewParcalar);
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

    private void IslemDuzenle(IslemSatiri satir)
    {
        if (!grpIslemler.Enabled) return;   // teslim / iptal edilmiş kayıt
        var aciklama = satir.Aciklama;
        var ucret = satir.Ucret;
        if (KalemDuzenleDialog.Islem(this, ref aciklama, ref ucret))
            IslemYap(s => s.IslemGuncelle(_kayitId, satir.Id, aciklama, ucret));
    }

    private void IslemKaldir(IslemSatiri satir)
    {
        if (Ui.Onayla($"\"{satir.Aciklama}\" işçiliği kaldırılsın mı?", this))
            IslemYap(s => s.IslemSil(_kayitId, satir.Id));
    }

    private void ParcaDuzenle(ParcaSatiri satir)
    {
        if (!grpParcalar.Enabled) return;
        var adet = satir.Adet;
        if (KalemDuzenleDialog.Adet(this, $"{satir.ParcaKodu} • {satir.Ad}", satir.Stok, ref adet) && adet != satir.Adet)
        {
            if (IslemYap(s => s.ParcaAdetGuncelle(_kayitId, satir.Id, adet)))
                SecimListeleriniYukle();   // stok miktarları değişti
        }
    }

    private void ParcaKaldir(ParcaSatiri satir)
    {
        if (!Ui.Onayla($"{satir.Ad} ({satir.Adet} adet) iş emrinden çıkarılsın mı?\nParçalar stoğa iade edilecek.", this))
            return;
        if (IslemYap(s => s.ParcaCikar(_kayitId, satir.Id)))
            SecimListeleriniYukle();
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

    /// <summary>
    /// Şikâyet metnini Gemini'ye gönderir, gelen ön teşhisi gösterir ve kayda işler.
    /// İstek internet üzerinden gittiği için async/await kullanılır: beklerken pencere donmaz.
    /// </summary>
    private async void btnAiTeshis_Click(object sender, EventArgs e)
    {
        var oncekiMetin = memoAi.Text;
        btnAiTeshis.Enabled = false;
        memoAi.Text = "Gemini şikâyeti analiz ediyor, lütfen bekleyin...";
        UseWaitCursor = true;

        try
        {
            TeshisIstegi istek;
            List<Parca> katalog;
            string bandBasligi;
            bool kayitKapali;
            using (var db = Db.Olustur())
            {
                var k = new ServisKaydiService(db).GetirDetayli(_kayitId);
                katalog = new ParcaService(db).GetirTumu();
                istek = new TeshisIstegi(k.Arac.Marka, k.Arac.Model, k.Arac.Yil, k.Kilometre, k.SikayetMetni,
                    katalog.Select(p => new KatalogParca(p.ParcaKodu, p.Ad, p.StokMiktari)).ToList());
                bandBasligi = $"İş Emri #{k.Id}  •  {k.Arac.Plaka}  •  {k.Arac.Marka} {k.Arac.Model}  •  {k.Arac.Musteri.AdSoyad}";
                kayitKapali = k.Durum is ServisDurumu.TeslimEdildi or ServisDurumu.IptalEdildi;
            }

            IAiService ai = Ayarlar.AiServisiOlustur();
            var sure = System.Diagnostics.Stopwatch.StartNew();
            var teshis = await ai.OnTeshisUretAsync(istek);
            sure.Stop();

            // Fiyatlar yapay zekâdan değil, katalogdan ve saatlik ücretten hesaplanır
            var plan = MaliyetPlani.Olustur(teshis, katalog, Ayarlar.SaatlikIscilikUcreti);

            var kayitMetni =
                $"[{DateTime.Now:dd.MM.yyyy HH:mm} • Google Gemini • {sure.Elapsed.TotalSeconds:0.0} sn]{Environment.NewLine}" +
                teshis.Metin() + Environment.NewLine + Environment.NewLine + plan.MetinOlarak();

            if (!IslemYap(s => s.AiOnTeshisKaydet(_kayitId, kayitMetni)))
            {
                memoAi.Text = oncekiMetin;
                return;
            }

            UseWaitCursor = false;
            if (plan.Kalemler.Count == 0)
                return;   // öneri yoksa plan ekranı açılmaz

            using var planFormu = new MaliyetPlaniForm(_kayitId, bandBasligi, plan, kayitKapali);
            if (planFormu.ShowDialog(this) == DialogResult.OK)
            {
                Yukle();                   // eklenen işçilik ve parçalar listelerde görünsün
                SecimListeleriniYukle();   // stok miktarları değişti
            }
        }
        catch (Exception ex)
        {
            memoAi.Text = oncekiMetin;
            Ui.Calistir(() => throw ex, this);   // ortak hata mesajı akışı
        }
        finally
        {
            UseWaitCursor = false;
            btnAiTeshis.Enabled = true;
        }
    }
}
