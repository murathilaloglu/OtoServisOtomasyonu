namespace OtoServis.Entities.Common;

/// <summary>
/// Tüm varlıkların ortak atası. Soyut (abstract) olduğu için tek başına
/// nesnesi oluşturulamaz; yalnızca kalıtım yoluyla kullanılır.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime? GuncellemeTarihi { get; set; }
}
