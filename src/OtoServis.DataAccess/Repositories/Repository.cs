using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.Entities.Common;

namespace OtoServis.DataAccess.Repositories;

/// <summary>
/// IRepository'nin genel (generic) uygulaması. Tek bir sınıf,
/// Musteri, Arac, Parca... tüm varlıklar için çalışır.
/// Metotlar virtual: özel repository'ler ihtiyaç halinde davranışı değiştirebilir.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly OtoServisDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(OtoServisDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual T? GetirById(int id) => DbSet.Find(id);

    public virtual List<T> GetirTumu() => DbSet.ToList();

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul) => DbSet.Where(kosul).ToList();

    public virtual bool VarMi(Expression<Func<T, bool>> kosul) => DbSet.Any(kosul);

    public virtual void Ekle(T entity) => DbSet.Add(entity);

    public virtual void Guncelle(T entity) => DbSet.Update(entity);

    public virtual void Sil(T entity) => DbSet.Remove(entity);

    public int Kaydet() => Context.SaveChanges();
}
