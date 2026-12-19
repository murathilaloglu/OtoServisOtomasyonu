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
        SayfaStili.ListeSayfasi(this, "Servis Kayıtları", "Tüm iş emirleri. Detayını açmak için satıra çift tıklayın.",
            panelUst, gridView, btnYeni, btnDuzenle, btnSil, btnYenile);
        gridView.CustomColumnDisplayText += gridView_CustomColumnDisplayText;
        gridView.RowCellStyle += gridView_RowCellStyle;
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
            gridControl.DataSource = new ServisKaydiService(db).GetirTumu();
        }, this);
    }

    /// <summary>Durum kolonunda enum adı yerine Türkçe metin gösterilir (Islemde → İşlemde).</summary>
    private void gridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column.FieldName == "Durum" && e.Value is ServisDurumu durum)
            e.DisplayText = durum.Metin();
    }

    /// <summary>Durum hücresi duruma göre renklendirilir.</summary>
    private void gridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != "Durum") return;
        if (gridView.GetRow(e.RowHandle) is ServisKaydi kayit)
        {
            e.Appearance.ForeColor = kayit.Durum.Renk();
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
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
