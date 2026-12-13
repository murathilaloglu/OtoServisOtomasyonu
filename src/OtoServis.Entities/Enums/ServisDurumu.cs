namespace OtoServis.Entities.Enums;

/// <summary>
/// Bir servis kaydının yaşam döngüsündeki aşamalar.
/// Veritabanında sayı (int) olarak saklanır.
/// </summary>
public enum ServisDurumu
{
    Beklemede = 0,
    Islemde = 1,
    Tamamlandi = 2,
    TeslimEdildi = 3,
    IptalEdildi = 4
}
