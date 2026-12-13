using OtoServis.Entities.Common;

namespace OtoServis.Entities;

public class Musteri : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string? Eposta { get; set; }
    public string? Adres { get; set; }

    // Sadece okunabilen, hesaplanan özellik: veritabanına kolon olarak yazılmaz.
    public string AdSoyad => $"{Ad} {Soyad}";

    // 1 müşteri -> N araç
    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();
}
