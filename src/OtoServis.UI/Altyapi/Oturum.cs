using OtoServis.Entities;
using OtoServis.Entities.Enums;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Giriş yapmış kullanıcının bilgileri ve yetki kısayolları.
/// Ekranlar "kim giriş yaptı, ne görebilir?" sorusunun cevabını buradan alır.
/// </summary>
public static class Oturum
{
    public static Kullanici? Kullanici { get; private set; }

    public static void Baslat(Kullanici kullanici) => Kullanici = kullanici;
    public static void Kapat() => Kullanici = null;

    public static KullaniciRol Rol => Kullanici?.Rol ?? KullaniciRol.Yonetici;
    public static bool YoneticiMi => Rol == KullaniciRol.Yonetici;
    public static bool UstaMi => Rol == KullaniciRol.Usta;
    public static int? PersonelId => Kullanici?.PersonelId;

    /// <summary>Selamlamada kullanılacak ad (personelse adı, değilse kullanıcı adı).</summary>
    public static string KisaAd => Kullanici?.Personel?.Ad ?? Kullanici?.RolMetni ?? "";
}
