using System.Text.RegularExpressions;
using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;

namespace OtoServis.Business.Services;

public class AracService : ServisBase<Arac>
{
    // Türk plakası: 01-81 il kodu + 1-3 harf + 2-4 rakam (örn. 23ABC123, 34A1234)
    private static readonly Regex PlakaDeseni =
        new(@"^(0[1-9]|[1-7][0-9]|8[01])[A-Z]{1,3}[0-9]{2,4}$");

    private readonly IAracRepository _aracRepository;
    private readonly IRepository<Musteri> _musteriRepository;
    private readonly IServisKaydiRepository _servisRepository;

    public AracService(OtoServisDbContext context) : this(new AracRepository(context), context) { }

    private AracService(AracRepository aracRepository, OtoServisDbContext context)
        : base(aracRepository)
    {
        _aracRepository = aracRepository;
        _musteriRepository = new Repository<Musteri>(context);
        _servisRepository = new ServisKaydiRepository(context);
    }

    protected override string KayitAdi => "Araç";

    protected override void Dogrula(Arac a, List<string> hatalar)
    {
        // Plaka, Arac sınıfının setter'ında zaten büyük harfe ve boşluksuz hale getirildi.
        if (string.IsNullOrWhiteSpace(a.Plaka))
            hatalar.Add("Plaka boş bırakılamaz.");
        else if (!PlakaDeseni.IsMatch(a.Plaka))
            hatalar.Add("Plaka biçimi geçersiz (örn. 23 ABC 123).");
        else if (_aracRepository.VarMi(x => x.Plaka == a.Plaka && x.Id != a.Id))
            hatalar.Add($"{a.Plaka} plakalı bir araç zaten kayıtlı.");

        Zorunlu(a.Marka, "Marka", hatalar);
        Zorunlu(a.Model, "Model", hatalar);

        var buYil = DateTime.Today.Year;
        if (a.Yil < 1950 || a.Yil > buYil + 1)
            hatalar.Add($"Model yılı 1950 ile {buYil + 1} arasında olmalıdır.");

        if (a.MusteriId <= 0 || !_musteriRepository.VarMi(m => m.Id == a.MusteriId))
            hatalar.Add("Aracın sahibi olan müşteriyi seçin.");
    }

    protected override void SilmedenOnceKontrol(Arac a)
    {
        if (_servisRepository.VarMi(s => s.AracId == a.Id))
            throw new IsKuraliException("Bu aracın servis geçmişi var; silinemez.");
    }

    public List<Arac> MusteriyeGoreGetir(int musteriId) => _aracRepository.MusteriyeGoreGetir(musteriId);

    public Arac? PlakayaGoreBul(string plaka) => _aracRepository.PlakayaGoreGetir(plaka);
}
