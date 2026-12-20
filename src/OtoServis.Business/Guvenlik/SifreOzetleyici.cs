using System.Security.Cryptography;

namespace OtoServis.Business.Guvenlik;

/// <summary>
/// Şifreleri PBKDF2 (SHA-256, 100.000 tekrar) ile özetler ve doğrular.
/// Her şifreye rastgele bir "tuz" eklenir; böylece aynı şifreye sahip iki kullanıcının özeti bile farklı olur
/// ve hazır özet tablolarıyla (rainbow table) şifre bulunamaz.
/// </summary>
public static class SifreOzetleyici
{
    private const int Tekrar = 100_000;
    private const int TuzBoyutu = 16;     // bayt
    private const int OzetBoyutu = 32;    // bayt

    /// <summary>Şifreyi "tekrar.tuz.özet" biçiminde saklanacak metne çevirir.</summary>
    public static string Ozetle(string sifre)
    {
        var tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        var ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, OzetBoyutu);
        return $"{Tekrar}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(ozet)}";
    }

    /// <summary>Girilen şifrenin saklanan özetle eşleşip eşleşmediğini kontrol eder.</summary>
    public static bool Dogrula(string sifre, string saklanan)
    {
        var parcalar = saklanan.Split('.');
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out var tekrar))
            return false;

        var tuz = Convert.FromBase64String(parcalar[1]);
        var beklenen = Convert.FromBase64String(parcalar[2]);
        var hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, HashAlgorithmName.SHA256, beklenen.Length);

        // Sabit süreli karşılaştırma: sürenin ölçülmesiyle ipucu elde edilmesini (timing attack) önler
        return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
    }
}
