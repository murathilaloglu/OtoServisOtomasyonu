using OtoServis.Entities.Common;

namespace OtoServis.Entities;

/// <summary>Stoktaki yedek parça.</summary>
public class Parca : BaseEntity
{
    public string ParcaKodu { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public int StokMiktari { get; set; }
    public decimal BirimFiyat { get; set; }

    public ICollection<ServisParca> ServisKullanimlari { get; set; } = new List<ServisParca>();

    public override string ToString() => $"{ParcaKodu} - {Ad}";
}
