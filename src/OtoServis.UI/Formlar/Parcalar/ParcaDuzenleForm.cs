using DevExpress.XtraEditors;
using OtoServis.Business.Services;
using OtoServis.Entities;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Parcalar;

public partial class ParcaDuzenleForm : XtraForm
{
    private readonly Parca? _mevcut;

    public ParcaDuzenleForm(Parca? mevcut = null)
    {
        InitializeComponent();
        SayfaStili.DialogButonlari(btnKaydet, btnIptal);
        _mevcut = mevcut;
        GridYardimci.OdaktaTumunuSec(spnStok, spnFiyat);

        if (_mevcut is null)
        {
            Text = "Yeni Parça";
        }
        else
        {
            Text = "Parça Düzenle";
            txtKod.Text = _mevcut.ParcaKodu;
            txtAd.Text = _mevcut.Ad;
            spnStok.Value = _mevcut.StokMiktari;
            spnFiyat.Value = _mevcut.BirimFiyat;
        }
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var parca = new Parca
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            ParcaKodu = txtKod.Text.Trim().ToUpperInvariant(),
            Ad = txtAd.Text.Trim(),
            StokMiktari = (int)spnStok.Value,
            BirimFiyat = spnFiyat.Value
        };

        var basarili = Ui.Calistir(() =>
        {
            using var db = Db.Olustur();
            var servis = new ParcaService(db);
            if (parca.Id == 0) servis.Ekle(parca);
            else servis.Guncelle(parca);
        }, this);

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
