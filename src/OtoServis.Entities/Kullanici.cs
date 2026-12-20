using OtoServis.Entities.Common;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Personeller;

namespace OtoServis.Entities;

/// <summary>
/// Uygulamaya giriş yapan kullanıcı. Şifre hiçbir zaman düz metin tutulmaz;
/// yalnızca tuzlanmış (salt) PBKDF2 özeti saklanır.
/// </summary>
public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>"iterasyon.tuz.özet" biçiminde şifre özeti (Base64).</summary>
    public string SifreOzeti { get; set; } = string.Empty;

    public KullaniciRol Rol { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime? SonGirisTarihi { get; set; }

    /// <summary>Danışman ve usta kullanıcılar personel kaydına bağlanır (yönetici için boş olabilir).</summary>
    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public string GorunenAd => Personel?.AdSoyad ?? KullaniciAdi;

    public string RolMetni => Rol switch
    {
        KullaniciRol.Yonetici => "Yönetici",
        KullaniciRol.Danisman => "Servis Danışmanı",
        KullaniciRol.Usta => "Usta",
        _ => Rol.ToString()
    };
}
