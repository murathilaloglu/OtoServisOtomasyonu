using System.Net.Mail;
using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;

namespace OtoServis.Business.Services;

public class MusteriService : ServisBase<Musteri>
{
    private readonly IAracRepository _aracRepository;

    public MusteriService(OtoServisDbContext context)
        : base(new Repository<Musteri>(context))
    {
        _aracRepository = new AracRepository(context);
    }

    protected override string KayitAdi => "Müşteri";

    protected override void Dogrula(Musteri m, List<string> hatalar)
    {
        Zorunlu(m.Ad, "Ad", hatalar);
        Zorunlu(m.Soyad, "Soyad", hatalar);

        if (!TelefonGecerliMi(m.Telefon))
            hatalar.Add("Telefon 10 veya 11 haneli olmalıdır (örn. 05321234567).");

        if (!string.IsNullOrWhiteSpace(m.Eposta) && !MailAddress.TryCreate(m.Eposta, out _))
            hatalar.Add("E-posta adresi geçerli değil.");
    }

    protected override void SilmedenOnceKontrol(Musteri m)
    {
        if (_aracRepository.VarMi(a => a.MusteriId == m.Id))
            throw new IsKuraliException(
                "Bu müşteriye kayıtlı araç var. Önce araçlarını silin veya başka müşteriye aktarın.");
    }

    /// <summary>Ad, soyad veya telefona göre arama.</summary>
    public List<Musteri> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return GetirTumu();
        metin = metin.Trim();
        return Repository.Bul(m => m.Ad.Contains(metin) ||
                                   m.Soyad.Contains(metin) ||
                                   m.Telefon.Contains(metin));
    }
}
