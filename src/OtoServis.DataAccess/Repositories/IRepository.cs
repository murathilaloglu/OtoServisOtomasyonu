using System.Linq.Expressions;
using OtoServis.Entities.Common;

namespace OtoServis.DataAccess.Repositories;

/// <summary>
/// Tüm tablolar için ortak veri erişim sözleşmesi.
/// "where T : BaseEntity" kısıtı: T yalnızca BaseEntity'den türeyen bir varlık olabilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    T? GetirById(int id);
    List<T> GetirTumu();
    List<T> Bul(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);

    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(T entity);

    /// <summary>Bekleyen değişiklikleri veritabanına tek seferde yazar.</summary>
    int Kaydet();
}
