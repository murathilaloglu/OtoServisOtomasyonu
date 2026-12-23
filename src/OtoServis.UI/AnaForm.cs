using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar.AnaSayfa;
using OtoServis.UI.Formlar.Araclar;
using OtoServis.UI.Formlar.Musteriler;
using OtoServis.UI.Formlar.Parcalar;
using OtoServis.UI.Formlar.Personeller;
using OtoServis.UI.Formlar.Raporlar;
using OtoServis.UI.Formlar.Servis;

namespace OtoServis.UI;

/// <summary>
/// Ana pencere (Fluent Design): solda simgeli menü, sağda içerik alanı.
/// Sayfalar bir kez oluşturulur, sonraki açılışlarda yalnızca öne getirilip yenilenir.
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    private readonly Dictionary<Type, Form> _sayfalar = new();

    /// <summary>Kullanıcı "Çıkış Yap" ile kapattıysa true: program giriş ekranına döner.</summary>
    public bool CikisYapildi { get; private set; }

    public AnaForm()
    {
        InitializeComponent();

        Text = Oturum.Kullanici is null
            ? Marka.PencereBasligi
            : $"{Marka.PencereBasligi}   —   {Oturum.Kullanici.GorunenAd} ({Oturum.Kullanici.RolMetni})";
        IconOptions.SvgImage = Marka.Logo;

        elmAnaSayfa.ImageOptions.SvgImage = Simgeler.AnaSayfa;
        elmServis.ImageOptions.SvgImage = Simgeler.Servis;
        elmMusteriler.ImageOptions.SvgImage = Simgeler.Musteri;
        elmAraclar.ImageOptions.SvgImage = Simgeler.Arac;
        elmParcalar.ImageOptions.SvgImage = Simgeler.Parca;
        elmPersonel.ImageOptions.SvgImage = Simgeler.Personel;

        // Raporlar menüsü kodla eklenir
        var elmRaporlar = new AccordionControlElement { Text = "Raporlar", Style = ElementStyle.Item };
        elmRaporlar.ImageOptions.SvgImage = Simgeler.Rapor;
        elmRaporlar.Click += (_, _) => SayfaAc<RaporlarForm>();
        accordionControl.Elements.Add(elmRaporlar);

        // Oturumu kapatıp giriş ekranına dönme
        var elmCikis = new AccordionControlElement { Text = "Çıkış Yap", Style = ElementStyle.Item };
        elmCikis.ImageOptions.SvgImage = Simgeler.Vazgec;
        elmCikis.Click += (_, _) =>
        {
            if (!Ui.Onayla("Oturum kapatılsın mı?", this)) return;
            CikisYapildi = true;
            Close();
        };
        accordionControl.Elements.Add(elmCikis);

        // Menü simgeleri temaya göre yeniden renklendirilmesin: hepsi marka kırmızısında kalsın
        foreach (var eleman in new[] { elmAnaSayfa, elmServis, elmMusteriler, elmAraclar, elmParcalar, elmPersonel, elmRaporlar, elmCikis })
            eleman.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;

        // Rol bazlı menü: personel ve raporlar yalnızca yöneticiye;
        // usta yalnızca kendi iş emirlerini ve parça listesini görür.
        elmPersonel.Visible = elmRaporlar.Visible = Oturum.YoneticiMi;
        if (Oturum.UstaMi)
            elmAnaSayfa.Visible = elmMusteriler.Visible = elmAraclar.Visible = false;
    }

    protected override void OnLoad(EventArgs e)
    {
        // İlk açılışta pencere büyütülürken ve ana sayfa yerleşirken oluşan kaymayı göstermemek için
        // pencere görünmez başlar; içerik tamamen çizildikten sonra (OnShown) görünür yapılır.
        Opacity = 0;
        base.OnLoad(e);
        if (Oturum.UstaMi)
        {
            accordionControl.SelectedElement = elmServis;
            SayfaAc<ServisKaydiListeForm>();
        }
        else
        {
            accordionControl.SelectedElement = elmAnaSayfa;
            SayfaAc<AnaSayfaForm>();
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        PerformLayout();
        Refresh();
        Opacity = 1;
    }

    /// <summary>
    /// Generic metot: istenen sayfayı içerik alanında gösterir.
    /// İlk seferde oluşturur; sonraki seferlerde yeniden gösterir ve IYenilenebilir ise verisini tazeler.
    /// Diğer sayfalar gizlenir: üst üste duran sayfalardan alttakinin yeniden çizimi
    /// (ör. ana sayfa grafikleri) üstteki sayfanın üzerine taşmasın.
    /// </summary>
    private void SayfaAc<TSayfa>() where TSayfa : Form, new()
    {
        fluentDesignFormContainer.SuspendLayout();
        try
        {
            if (!_sayfalar.TryGetValue(typeof(TSayfa), out var sayfa) || sayfa.IsDisposed)
            {
                sayfa = new TSayfa
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                _sayfalar[typeof(TSayfa)] = sayfa;
                fluentDesignFormContainer.Controls.Add(sayfa);
            }
            else if (sayfa is IYenilenebilir yenilenebilir)
            {
                yenilenebilir.Yenile();
            }

            foreach (var diger in _sayfalar.Values)
                if (!ReferenceEquals(diger, sayfa) && !diger.IsDisposed)
                    diger.Hide();

            sayfa.Show();
            sayfa.BringToFront();
        }
        finally
        {
            fluentDesignFormContainer.ResumeLayout(true);
        }
        fluentDesignFormContainer.Invalidate(true);
    }

    private void elmAnaSayfa_Click(object sender, EventArgs e) => SayfaAc<AnaSayfaForm>();
    private void elmServis_Click(object sender, EventArgs e) => SayfaAc<ServisKaydiListeForm>();
    private void elmMusteriler_Click(object sender, EventArgs e) => SayfaAc<MusteriListeForm>();
    private void elmAraclar_Click(object sender, EventArgs e) => SayfaAc<AracListeForm>();
    private void elmParcalar_Click(object sender, EventArgs e) => SayfaAc<ParcaListeForm>();
    private void elmPersonel_Click(object sender, EventArgs e) => SayfaAc<PersonelListeForm>();
}
