using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;

namespace OtoServis.Business.Services;

public class ParcaService : ServisBase<Parca>
{
    private readonly IRepository<ServisParca> _servisParcaRepository;

    public ParcaService(OtoServisDbContext context)
        : base(new Repository<Parca>(context))
    {
        _servisParcaRepository = new Repository<ServisParca>(context);
    }

    protected override string KayitAdi => "Parça";

    protected override void Dogrula(Parca p, List<string> hatalar)
    {
        Zorunlu(p.ParcaKodu, "Parça kodu", hatalar);
        Zorunlu(p.Ad, "Parça adı", hatalar);

        if (p.StokMiktari < 0)
            hatalar.Add("Stok miktarı negatif olamaz.");
        if (p.BirimFiyat <= 0)
            hatalar.Add("Birim fiyat sıfırdan büyük olmalıdır.");

        if (!string.IsNullOrWhiteSpace(p.ParcaKodu) &&
            Repository.VarMi(x => x.ParcaKodu == p.ParcaKodu && x.Id != p.Id))
            hatalar.Add($"{p.ParcaKodu} kodlu bir parça zaten kayıtlı.");
    }

    protected override void SilmedenOnceKontrol(Parca p)
    {
        if (_servisParcaRepository.VarMi(sp => sp.ParcaId == p.Id))
            throw new IsKuraliException("Bu parça geçmiş servislerde kullanılmış; silinemez.");
    }

    /// <summary>Stoğu belirtilen eşiğin altına düşmüş parçalar.</summary>
    public List<Parca> KritikStoktakiler(int esik = 5) =>
        Repository.Bul(p => p.StokMiktari <= esik);
}
