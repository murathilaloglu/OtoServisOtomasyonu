using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;
using OtoServis.Entities.Enums;

namespace OtoServis.Business.Services;

/// <summary>Ana sayfadaki gösterge paneli için hesaplanan özet bilgiler.</summary>
public record OzetBilgi(
    int AcikIsEmri,
    int KritikStok,
    decimal BuAyCiro,
    int MusteriSayisi,
    Dictionary<ServisDurumu, int> DurumDagilimi,
    List<ServisKaydi> SonKayitlar);

/// <summary>
/// Gösterge paneli hesaplamaları. Rakamlar arayüzde değil burada hesaplanır;
/// arayüz yalnızca gösterir (katmanlı mimari).
/// </summary>
public class OzetService
{
    public const int KritikStokEsigi = 5;

    private readonly IServisKaydiRepository _servisRepository;
    private readonly IRepository<Parca> _parcaRepository;
    private readonly IRepository<Musteri> _musteriRepository;

    public OzetService(OtoServisDbContext context)
    {
        _servisRepository = new ServisKaydiRepository(context);
        _parcaRepository = new Repository<Parca>(context);
        _musteriRepository = new Repository<Musteri>(context);
    }

    public OzetBilgi Getir()
    {
        var tumKayitlar = _servisRepository.GetirTumu();   // en yeniden eskiye sıralı

        var acikDurumlar = new[] { ServisDurumu.Beklemede, ServisDurumu.Islemde, ServisDurumu.Tamamlandi };
        var acikIsEmri = tumKayitlar.Count(k => acikDurumlar.Contains(k.Durum));

        var ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var buAyCiro = _servisRepository
            .TeslimEdilenler(ayBasi, ayBasi.AddMonths(1))
            .Sum(k => k.GenelToplam);

        var dagilim = tumKayitlar
            .GroupBy(k => k.Durum)
            .ToDictionary(g => g.Key, g => g.Count());

        return new OzetBilgi(
            AcikIsEmri: acikIsEmri,
            KritikStok: _parcaRepository.Bul(p => p.StokMiktari <= KritikStokEsigi).Count,
            BuAyCiro: buAyCiro,
            MusteriSayisi: _musteriRepository.GetirTumu().Count,
            DurumDagilimi: dagilim,
            SonKayitlar: tumKayitlar.Take(8).ToList());
    }
}
