using Microsoft.EntityFrameworkCore;
using OtoServis.Entities;
using OtoServis.Entities.Common;
using OtoServis.Entities.Personeller;

namespace OtoServis.DataAccess.Context;

/// <summary>
/// Uygulama ile veritabanı arasındaki köprü. Her DbSet bir tabloyu temsil eder.
/// </summary>
public class OtoServisDbContext : DbContext
{
    public OtoServisDbContext(DbContextOptions<OtoServisDbContext> options) : base(options)
    {
    }

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Arac> Araclar => Set<Arac>();

    // Personel, Usta ve ServisDanismani aynı "Personeller" tablosunda tutulur (TPH).
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Usta> Ustalar => Set<Usta>();
    public DbSet<ServisDanismani> ServisDanismanlari => Set<ServisDanismani>();

    public DbSet<ServisKaydi> ServisKayitlari => Set<ServisKaydi>();
    public DbSet<ServisIslem> ServisIslemleri => Set<ServisIslem>();
    public DbSet<Parca> Parcalar => Set<Parca>();
    public DbSet<ServisParca> ServisParcalari => Set<ServisParca>();

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurations klasöründeki IEntityTypeConfiguration<T> sınıflarının
        // hepsini tek satırda bulup uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OtoServisDbContext).Assembly);
    }

    /// <summary>
    /// Kayıt güncellenirken GuncellemeTarihi'ni otomatik doldurur.
    /// Tüm varlıklar BaseEntity'den türediği için tek yerde çözülür.
    /// </summary>
    public override int SaveChanges()
    {
        TarihleriGuncelle();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        TarihleriGuncelle();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void TarihleriGuncelle()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.OlusturmaTarihi = DateTime.Now;
            else if (entry.State == EntityState.Modified)
                entry.Entity.GuncellemeTarihi = DateTime.Now;
        }
    }
}
