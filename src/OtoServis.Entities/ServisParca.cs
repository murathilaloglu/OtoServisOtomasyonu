using OtoServis.Entities.Common;

namespace OtoServis.Entities;

/// <summary>
/// ServisKaydi ile Parca arasındaki çoka-çok ilişkinin ara tablosu.
/// "Hangi serviste hangi parçadan kaç adet, kaç liradan kullanıldı?"
/// </summary>
public class ServisParca : BaseEntity
{
    private int _adet = 1;

    public int ServisKaydiId { get; set; }
    public ServisKaydi ServisKaydi { get; set; } = null!;

    public int ParcaId { get; set; }
    public Parca Parca { get; set; } = null!;

    /// <summary>Kapsülleme: adet sıfır ya da negatif olamaz.</summary>
    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Adet), "Adet en az 1 olmalıdır.");
            _adet = value;
        }
    }

    /// <summary>
    /// Parçanın KULLANILDIĞI ANDAKİ fiyatı. Parca.BirimFiyat ileride değişse de
    /// eski servis faturalarının tutarı bozulmasın diye ayrıca saklanır.
    /// </summary>
    public decimal BirimFiyat { get; set; }

    public decimal ToplamTutar => Adet * BirimFiyat;
}
