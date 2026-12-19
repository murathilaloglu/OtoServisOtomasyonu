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
    decimal GecenAyCiro,
    int MusteriSayisi,
    int BuAyYeniMusteri,
    Dictionary<ServisDurumu, int> DurumDagilimi,
    List<GunlukCiro> Son7GunCiro,
    List<Parca> KritikParcalar,
    List<ServisKaydi> SonKayitlar)
{
    /// <summary>Bu ayın cirosunun geçen aya göre yüzde değişimi; geçen ay ciro yoksa null.</summary>
    public decimal? CiroDegisimYuzdesi =>
        GecenAyCiro == 0 ? null : Math.Round((BuAyCiro - GecenAyCiro) / GecenAyCiro * 100, 0);

    public int DurumdakiSayi(ServisDurumu durum) => DurumDagilimi.GetValueOrDefault(durum);
}

/// <summary>Bir günde teslim edilen işlerin toplam tutarı.</summary>
public record GunlukCiro(DateTime Gun, decimal Tutar);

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

        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        decimal Ciro(DateTime bas, DateTime bit) =>
            _servisRepository.TeslimEdilenler(bas, bit).Sum(k => k.GenelToplam);

        // Son 7 gün: teslim edilmeyen günler de 0 ile listede yer alır (grafikte boş gün görünsün)
        var son7Gun = _servisRepository.TeslimEdilenler(bugun.AddDays(-6), bugun.AddDays(1))
            .GroupBy(k => k.TeslimTarihi!.Value.Date)
            .ToDictionary(g => g.Key, g => g.Sum(k => k.GenelToplam));
        var gunluk = Enumerable.Range(0, 7)
            .Select(i => bugun.AddDays(i - 6))
            .Select(g => new GunlukCiro(g, son7Gun.GetValueOrDefault(g)))
            .ToList();

        var kritikParcalar = _parcaRepository.Bul(p => p.StokMiktari <= KritikStokEsigi)
            .OrderBy(p => p.StokMiktari)
            .ToList();

        var musteriler = _musteriRepository.GetirTumu();

        var dagilim = tumKayitlar
            .GroupBy(k => k.Durum)
            .ToDictionary(g => g.Key, g => g.Count());

        return new OzetBilgi(
            AcikIsEmri: acikIsEmri,
            KritikStok: kritikParcalar.Count,
            BuAyCiro: Ciro(ayBasi, ayBasi.AddMonths(1)),
            GecenAyCiro: Ciro(ayBasi.AddMonths(-1), ayBasi),
            MusteriSayisi: musteriler.Count,
            BuAyYeniMusteri: musteriler.Count(m => m.OlusturmaTarihi >= ayBasi),
            DurumDagilimi: dagilim,
            Son7GunCiro: gunluk,
            KritikParcalar: kritikParcalar,
            SonKayitlar: tumKayitlar.Take(8).ToList());
    }
}
