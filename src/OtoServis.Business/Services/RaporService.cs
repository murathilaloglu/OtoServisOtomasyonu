using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;
using OtoServis.Entities.Personeller;

namespace OtoServis.Business.Services;

/// <summary>Seçilen dönemin genel özeti.</summary>
public record DonemOzeti(int IsSayisi, decimal Ciro, decimal IscilikToplami, decimal ParcaToplami, decimal ToplamPrim)
{
    public decimal OrtalamaIsTutari => IsSayisi == 0 ? 0 : Ciro / IsSayisi;
}

/// <summary>Bir personelin dönem içindeki performansı ve hak ettiği prim.</summary>
public record PersonelPerformansi(string AdSoyad, string Unvan, int IsSayisi, decimal Ciro, decimal PrimOrani, decimal Prim);

/// <summary>Dönem içinde en çok kullanılan parçalar.</summary>
public record ParcaKullanimi(string ParcaKodu, string Ad, int Adet, decimal Tutar);

/// <summary>
/// Raporlar ekranının hesaplamaları. Yalnızca teslim edilmiş (tamamlanıp ödemesi alınmış) işler sayılır.
/// </summary>
public class RaporService
{
    private readonly IServisKaydiRepository _servisRepository;
    private readonly IRepository<Personel> _personelRepository;

    public RaporService(OtoServisDbContext context)
    {
        _servisRepository = new ServisKaydiRepository(context);
        _personelRepository = new Repository<Personel>(context);
    }

    public DonemOzeti Ozet(DateTime baslangic, DateTime bitis)
    {
        var isler = _servisRepository.TeslimEdilenler(baslangic, bitis);
        return new DonemOzeti(
            IsSayisi: isler.Count,
            Ciro: isler.Sum(k => k.GenelToplam),
            IscilikToplami: isler.Sum(k => k.IscilikToplami),
            ParcaToplami: isler.Sum(k => k.ParcaToplami),
            ToplamPrim: PersonelPerformanslari(baslangic, bitis).Sum(p => p.Prim));
    }

    /// <summary>
    /// Her personelin dönemde katıldığı işler ve primi.
    /// Prim, personelin kendi HesaplaPrim() metoduyla hesaplanır (polimorfizm):
    /// aynı çağrı ustada %5, danışmanda %2, diğer personelde %1 sonuç verir;
    /// burada personelin türüne bakan bir if/switch yoktur.
    /// </summary>
    public List<PersonelPerformansi> PersonelPerformanslari(DateTime baslangic, DateTime bitis)
    {
        var isler = _servisRepository.TeslimEdilenler(baslangic, bitis);

        return _personelRepository.GetirTumu()
            .Select(personel =>
            {
                var katildigi = isler.Where(k => k.UstaId == personel.Id || k.DanismanId == personel.Id).ToList();
                var ciro = katildigi.Sum(k => k.GenelToplam);
                return new PersonelPerformansi(
                    personel.AdSoyad,
                    personel.Unvan,
                    katildigi.Count,
                    ciro,
                    PrimOrani: personel.HesaplaPrim(100m),   // 100 ₺ üzerinden: yüzde oranı
                    Prim: personel.HesaplaPrim(ciro));
            })
            .OrderByDescending(p => p.Prim)
            .ToList();
    }

    public List<ParcaKullanimi> EnCokKullanilanParcalar(DateTime baslangic, DateTime bitis, int adet = 6) =>
        _servisRepository.TeslimEdilenler(baslangic, bitis)
            .SelectMany(k => k.KullanilanParcalar)
            .GroupBy(sp => sp.ParcaId)
            .Select(g => new ParcaKullanimi(g.First().Parca.ParcaKodu, g.First().Parca.Ad, g.Sum(sp => sp.Adet), g.Sum(sp => sp.ToplamTutar)))
            .OrderByDescending(p => p.Adet)
            .ThenByDescending(p => p.Tutar)
            .Take(adet)
            .ToList();
}
