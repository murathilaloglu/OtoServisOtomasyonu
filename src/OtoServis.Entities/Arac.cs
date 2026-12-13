using OtoServis.Entities.Common;

namespace OtoServis.Entities;

public class Arac : BaseEntity
{
    private string _plaka = string.Empty;

    /// <summary>
    /// Kapsülleme örneği: plaka hangi biçimde girilirse girilsin
    /// (" 23 abc 123 ") tek bir standart biçimde saklanır ("23ABC123").
    /// </summary>
    public string Plaka
    {
        get => _plaka;
        set => _plaka = (value ?? string.Empty).Replace(" ", "").Trim().ToUpperInvariant();
    }

    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Yil { get; set; }
    public string? SasiNo { get; set; }

    // N araç -> 1 müşteri (yabancı anahtar + gezinme özelliği)
    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; } = null!;

    // 1 araç -> N servis kaydı
    public ICollection<ServisKaydi> ServisKayitlari { get; set; } = new List<ServisKaydi>();

    public override string ToString() => $"{Plaka} - {Marka} {Model}";
}
