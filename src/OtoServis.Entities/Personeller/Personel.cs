using OtoServis.Entities.Common;

namespace OtoServis.Entities.Personeller;

/// <summary>
/// Soyut personel sınıfı. Ortak bilgiler burada; her personel türü
/// unvanını ve prim hesabını kendine göre belirler (çok biçimlilik).
/// </summary>
public abstract class Personel : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public DateTime IseBaslamaTarihi { get; set; } = DateTime.Today;
    public bool AktifMi { get; set; } = true;

    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>Her alt sınıf kendi unvanını vermek ZORUNDA (abstract).</summary>
    public abstract string Unvan { get; }

    /// <summary>
    /// Varsayılan prim oranı %1. Alt sınıflar isterse değiştirebilir (virtual).
    /// </summary>
    public virtual decimal HesaplaPrim(decimal servisTutari) => servisTutari * 0.01m;

    public override string ToString() => $"{AdSoyad} ({Unvan})";
}
