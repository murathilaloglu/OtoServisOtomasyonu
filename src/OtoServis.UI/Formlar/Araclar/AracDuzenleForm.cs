using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Araclar;

public partial class AracDuzenleForm : XtraForm
{
    private readonly Arac? _mevcut;

    public AracDuzenleForm(Arac? mevcut = null)
    {
        InitializeComponent();
        SayfaStili.DialogButonlari(btnKaydet, btnIptal);
        _mevcut = mevcut;
        GridYardimci.OdaktaTumunuSec(spnYil);
        spnYil.Properties.MaxValue = DateTime.Today.Year + 1;

        MusterileriYukle();

        if (_mevcut is null)
        {
            Text = "Yeni Araç";
            spnYil.Value = DateTime.Today.Year;
        }
        else
        {
            Text = "Araç Düzenle";
            txtPlaka.Text = _mevcut.Plaka;
            txtMarka.Text = _mevcut.Marka;
            txtModel.Text = _mevcut.Model;
            spnYil.Value = _mevcut.Yil;
            txtSasiNo.Text = _mevcut.SasiNo;
            lkpMusteri.EditValue = _mevcut.MusteriId;
        }
    }

    /// <summary>
    /// LookUpEdit, iki tablo arasındaki ilişkinin arayüzdeki karşılığı:
    /// kullanıcı müşterinin ADINI görür, arka planda müşterinin Id'si (MusteriId) seçilir.
    /// </summary>
    private void MusterileriYukle()
    {
        Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            lkpMusteri.Properties.DataSource = new MusteriService(db).GetirTumu();
        }, this);
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var arac = new Arac
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            Plaka = txtPlaka.Text,           // Arac.Plaka setter'ı biçimi düzeltir
            Marka = txtMarka.Text.Trim(),
            Model = txtModel.Text.Trim(),
            Yil = (int)spnYil.Value,
            SasiNo = string.IsNullOrWhiteSpace(txtSasiNo.Text) ? null : txtSasiNo.Text.Trim().ToUpperInvariant(),
            MusteriId = lkpMusteri.EditValue is int id ? id : 0
        };

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var servis = new AracService(db);
            if (arac.Id == 0) servis.Ekle(arac);
            else servis.Guncelle(arac);
        }, this);

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
