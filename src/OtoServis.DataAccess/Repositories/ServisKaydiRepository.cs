using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.Entities;
using OtoServis.Entities.Enums;

namespace OtoServis.DataAccess.Repositories;

public class ServisKaydiRepository : Repository<ServisKaydi>, IServisKaydiRepository
{
    public ServisKaydiRepository(OtoServisDbContext context) : base(context) { }

    // Liste ekranında görünecek ilişkili bilgileri tek sorguda yükler
    private IQueryable<ServisKaydi> TemelSorgu() =>
        DbSet.Include(s => s.Arac).ThenInclude(a => a.Musteri)
             .Include(s => s.Danisman)
             .Include(s => s.Usta);

    public override List<ServisKaydi> GetirTumu() =>
        TemelSorgu().OrderByDescending(s => s.GirisTarihi).ToList();

    public ServisKaydi? GetirDetayli(int id) =>
        TemelSorgu()
            .Include(s => s.Islemler)
            .Include(s => s.KullanilanParcalar).ThenInclude(sp => sp.Parca)
            .FirstOrDefault(s => s.Id == id);

    public List<ServisKaydi> DurumaGoreGetir(ServisDurumu durum) =>
        TemelSorgu().Where(s => s.Durum == durum)
                    .OrderByDescending(s => s.GirisTarihi).ToList();

    public List<ServisKaydi> AracaGoreGetir(int aracId) =>
        TemelSorgu().Where(s => s.AracId == aracId)
                    .OrderByDescending(s => s.GirisTarihi).ToList();

    public List<ServisKaydi> TeslimEdilenler(DateTime baslangic, DateTime bitis) =>
        DbSet.Include(s => s.Islemler)
             .Include(s => s.KullanilanParcalar).ThenInclude(sp => sp.Parca)
             .Where(s => s.Durum == ServisDurumu.TeslimEdildi &&
                         s.TeslimTarihi >= baslangic && s.TeslimTarihi < bitis)
             .ToList();
}
