using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Servis;

public partial class ServisKaydiListeForm : XtraForm, IYenilenebilir
{
    public ServisKaydiListeForm()
    {
        InitializeComponent();
        SayfaStili.ListeSayfasi(this, "Servis Kayıtları",
            Oturum.UstaMi ? "İşleme alınmış tüm iş emirleri. Size atananlar kırmızı zeminle vurgulanır."
                          : "Tüm iş emirleri. Detayını açmak için satıra çift tıklayın.",
            panelUst, gridView, btnYeni, btnDuzenle, btnSil, btnYenile);

        // Usta iş emri açamaz ve silemez; kendisine atanan işler vurgulanır
        if (Oturum.UstaMi)
        {
            gridView.RowStyle += (_, e) =>
            {
                if (gridView.GetRow(e.RowHandle) is ServisKaydi k && k.UstaId == Oturum.PersonelId)
                {
                    e.Appearance.BackColor = Marka.AcikKirmizi;
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
                    e.HighPriority = true;
                }
            };
            btnYeni.Visible = btnSil.Visible = false;
            btnDuzenle.Left = btnYeni.Left;
            btnYenile.Left = btnDuzenle.Right + 8;
        }
        gridView.CustomColumnDisplayText += gridView_CustomColumnDisplayText;
        GridYardimci.DurumRozeti(gridView);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yukle();
        GridYardimci.KolonlariAyarla(gridView,
            ("Id", "İş Emri No"),
            ("GirisTarihi", "Giriş"),
            ("Arac.Plaka", "Plaka"),
            ("Arac.Musteri.AdSoyad", "Müşteri"),
            ("SikayetMetni", "Şikâyet"),
            ("Danisman.AdSoyad", "Danışman"),
            ("Usta.AdSoyad", "Usta"),
            ("Durum", "Durum"),
            ("TeslimTarihi", "Teslim"));

        gridView.Columns.ColumnByFieldName("Durum").MinWidth = 120;

        var giris = gridView.Columns.ColumnByFieldName("GirisTarihi");
        if (giris is not null)
        {
            giris.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            giris.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }
    }

    private void Yukle()
    {
        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var kayitlar = new ServisKaydiService(db).GetirTumu();
            // Usta, henüz işleme alınmamış (Beklemede) kayıtlar dışındaki tüm iş emirlerini görür
            if (Oturum.UstaMi)
                kayitlar = kayitlar.Where(k => k.Durum != ServisDurumu.Beklemede).ToList();
            gridControl.DataSource = kayitlar;
        }, this);
    }

    /// <summary>Durum kolonunda enum adı yerine Türkçe metin gösterilir (Islemde → İşlemde).</summary>
    private void gridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column.FieldName == "Durum" && e.Value is ServisDurumu durum)
            e.DisplayText = durum.Metin();
    }

    private ServisKaydi? SeciliKayit => gridView.GetFocusedRow() as ServisKaydi;

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new ServisKaydiYeniForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        Yukle();
        // Kayıt açıldıktan sonra doğrudan detay ekranına geçilir
        DetayAc(form.OlusanKayitId);
    }

    private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiAc();
    private void gridView_DoubleClick(object sender, EventArgs e) => SeciliyiAc();
    private void btnYenile_Click(object sender, EventArgs e) => Yukle();

    private void SeciliyiAc()
    {
        if (SeciliKayit is null) { Ui.Bilgi("Lütfen listeden bir servis kaydı seçin.", this); return; }
        DetayAc(SeciliKayit.Id);
    }

    private void DetayAc(int kayitId)
    {
        using var form = new ServisKaydiDetayForm(kayitId);
        form.ShowDialog(this);
        Yukle();   // Detayda yapılan değişiklikler listeye yansısın
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        var kayit = SeciliKayit;
        if (kayit is null) { Ui.Bilgi("Lütfen silinecek kaydı seçin.", this); return; }
        if (!Ui.Onayla($"#{kayit.Id} numaralı servis kaydı silinsin mi?\nKullanılan parçalar stoğa iade edilecek.", this))
            return;

        if (Ui.Calistir(() =>
            {
                using var db = Db.Olustur();
                new ServisKaydiService(db).Sil(kayit.Id);
            }, this))
            Yukle();
    }

    /// <summary>Menüden tekrar açıldığında listeyi tazeler.</summary>
    public void Yenile() => Yukle();
}
