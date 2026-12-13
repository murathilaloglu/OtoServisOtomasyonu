using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities.Personeller;

namespace OtoServis.Business.Services;

public class PersonelService : ServisBase<Personel>
{
    private readonly IRepository<Usta> _ustaRepository;
    private readonly IRepository<ServisDanismani> _danismanRepository;
    private readonly IServisKaydiRepository _servisRepository;

    public PersonelService(OtoServisDbContext context)
        : base(new Repository<Personel>(context))
    {
        _ustaRepository = new Repository<Usta>(context);
        _danismanRepository = new Repository<ServisDanismani>(context);
        _servisRepository = new ServisKaydiRepository(context);
    }

    protected override string KayitAdi => "Personel";

    protected override void Dogrula(Personel p, List<string> hatalar)
    {
        Zorunlu(p.Ad, "Ad", hatalar);
        Zorunlu(p.Soyad, "Soyad", hatalar);

        if (!TelefonGecerliMi(p.Telefon))
            hatalar.Add("Telefon 10 veya 11 haneli olmalıdır.");

        if (p.IseBaslamaTarihi > DateTime.Today)
            hatalar.Add("İşe başlama tarihi ileri bir tarih olamaz.");

        // Tür kontrolü (pattern matching): yalnızca ustalara özgü kural
        if (p is Usta usta && string.IsNullOrWhiteSpace(usta.UzmanlikAlani))
            hatalar.Add("Usta için uzmanlık alanı girilmelidir.");
    }

    protected override void SilmedenOnceKontrol(Personel p)
    {
        if (_servisRepository.VarMi(s => s.DanismanId == p.Id || s.UstaId == p.Id))
            throw new IsKuraliException(
                "Bu personelin servis kayıtları var; silmek yerine 'Pasif' yapın.");
    }

    public List<Usta> GetirAktifUstalar() => _ustaRepository.Bul(u => u.AktifMi);

    public List<ServisDanismani> GetirAktifDanismanlar() => _danismanRepository.Bul(d => d.AktifMi);

    /// <summary>
    /// Çok biçimlilik örneği: liste içinde Usta ve Danışman karışık durur,
    /// HesaplaPrim her nesnenin KENDİ türündeki sürümüyle çalışır.
    /// </summary>
    public Dictionary<Personel, decimal> PrimHesapla(Dictionary<int, decimal> personelCirolari)
    {
        var sonuc = new Dictionary<Personel, decimal>();
        foreach (var (personelId, ciro) in personelCirolari)
        {
            var personel = Getir(personelId);
            sonuc[personel] = personel.HesaplaPrim(ciro);
        }
        return sonuc;
    }
}
