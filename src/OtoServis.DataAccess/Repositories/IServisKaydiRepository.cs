using OtoServis.Entities;
using OtoServis.Entities.Enums;

namespace OtoServis.DataAccess.Repositories;

public interface IServisKaydiRepository : IRepository<ServisKaydi>
{
    /// <summary>Kaydı aracı, müşterisi, personeli, işlemleri ve parçalarıyla birlikte getirir.</summary>
    ServisKaydi? GetirDetayli(int id);
    List<ServisKaydi> DurumaGoreGetir(ServisDurumu durum);
    List<ServisKaydi> AracaGoreGetir(int aracId);

    /// <summary>Verilen tarih aralığında teslim edilen kayıtlar (tutar hesabı için işlem ve parçalarıyla).</summary>
    List<ServisKaydi> TeslimEdilenler(DateTime baslangic, DateTime bitis);
}
