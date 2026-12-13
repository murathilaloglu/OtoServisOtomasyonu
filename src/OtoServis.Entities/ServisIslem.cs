using OtoServis.Entities.Common;

namespace OtoServis.Entities;

/// <summary>Servis kaydındaki işçilik kalemi. Örn: "Ön balata değişimi".</summary>
public class ServisIslem : BaseEntity
{
    public int ServisKaydiId { get; set; }
    public ServisKaydi ServisKaydi { get; set; } = null!;

    public string Aciklama { get; set; } = string.Empty;
    public decimal Ucret { get; set; }
}
