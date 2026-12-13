using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Repositories;

/// <summary>
/// Araçlara özel sorgular. Generic Repository'den kalıtım alır,
/// GetirTumu'yu override ederek araç sahibini (Musteri) de yükler.
/// </summary>
public class AracRepository : Repository<Arac>, IAracRepository
{
    public AracRepository(OtoServisDbContext context) : base(context) { }

    public override List<Arac> GetirTumu() =>
        DbSet.Include(a => a.Musteri)
             .OrderBy(a => a.Plaka)
             .ToList();

    public List<Arac> MusteriyeGoreGetir(int musteriId) =>
        DbSet.Where(a => a.MusteriId == musteriId).ToList();

    public Arac? PlakayaGoreGetir(string plaka)
    {
        // Arama da kayıtla aynı biçime getirilir: " 23 abc 123 " -> "23ABC123"
        var normal = plaka.Replace(" ", "").Trim().ToUpperInvariant();
        return DbSet.Include(a => a.Musteri).FirstOrDefault(a => a.Plaka == normal);
    }
}
