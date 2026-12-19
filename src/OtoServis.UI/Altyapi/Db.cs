using OtoServis.DataAccess.Context;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Formların veritabanı bağlamını tek noktadan almasını sağlar.
/// Her işlem kendi kısa ömürlü DbContext'ini kullanır ("using var db = Db.Olustur();").
/// </summary>
public static class Db
{
    public static OtoServisDbContext Olustur() =>
        OtoServisDbContextFactory.Olustur(AppContext.BaseDirectory);
}
