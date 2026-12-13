using OtoServis.Entities;

namespace OtoServis.DataAccess.Repositories;

public interface IAracRepository : IRepository<Arac>
{
    List<Arac> MusteriyeGoreGetir(int musteriId);
    Arac? PlakayaGoreGetir(string plaka);
}
