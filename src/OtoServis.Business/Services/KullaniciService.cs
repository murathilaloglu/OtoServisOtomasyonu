using OtoServis.Business.Exceptions;
using OtoServis.Business.Guvenlik;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Personeller;

namespace OtoServis.Business.Services;

/// <summary>Kullanıcı girişi ve ilk kurulumda varsayılan kullanıcıların oluşturulması.</summary>
public class KullaniciService
{
    private readonly IRepository<Kullanici> _kullaniciRepository;
    private readonly IRepository<Personel> _personelRepository;

    public KullaniciService(OtoServisDbContext context)
    {
        _kullaniciRepository = new Repository<Kullanici>(context);
        _personelRepository = new Repository<Personel>(context);
    }

    /// <summary>
    /// Kullanıcı adı ve şifreyi doğrular; başarılıysa kullanıcıyı (personel bilgisiyle) döndürür.
    /// Hata mesajı bilerek genel tutulur: hangi bilginin yanlış olduğu söylenmez.
    /// </summary>
    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            throw new IsKuraliException("Kullanıcı adı ve şifre girilmelidir.");

        var ad = kullaniciAdi.Trim().ToLowerInvariant();
        var kullanici = _kullaniciRepository.Bul(k => k.KullaniciAdi == ad).FirstOrDefault();

        if (kullanici is null || !SifreOzetleyici.Dogrula(sifre, kullanici.SifreOzeti))
            throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");
        if (!kullanici.AktifMi)
            throw new IsKuraliException("Bu kullanıcı hesabı pasif durumda. Yöneticinizle görüşün.");

        if (kullanici.PersonelId is int personelId)
        {
            kullanici.Personel = _personelRepository.GetirById(personelId);
            if (kullanici.Personel is { AktifMi: false })
                throw new IsKuraliException("Bu personel pasif durumda; giriş yapamaz.");
        }

        kullanici.SonGirisTarihi = DateTime.Now;
        _kullaniciRepository.Kaydet();
        return kullanici;
    }

    /// <summary>Yalnızca hesabı olmayan mevcut personele açılışta otomatik açılan hesapların geçici şifresi.</summary>
    public const string VarsayilanSifre = "OtoSis.2026";

    /// <summary>Personelin hesabı (yoksa null).</summary>
    public Kullanici? PersonelHesabi(int personelId) =>
        _kullaniciRepository.Bul(k => k.PersonelId == personelId).FirstOrDefault();

    /// <summary>PersonelId → kullanıcı adı eşlemesi (personel listesinde gösterilir).</summary>
    public Dictionary<int, string> PersonelKullaniciAdlari() =>
        _kullaniciRepository.Bul(k => k.PersonelId != null)
            .ToDictionary(k => k.PersonelId!.Value, k => k.KullaniciAdi);

    /// <summary>"Ahmet", "Yılmaz" → "ahmet.yilmaz"</summary>
    public static string KullaniciAdiOner(string ad, string soyad) => $"{Sade(ad)}.{Sade(soyad)}".Trim('.');

    /// <summary>
    /// Hesap bilgilerini kaydetmeden önce kontrol eder; personel kaydı yarım kalmasın diye
    /// arayüz bunu personeli kaydetmeden önce çağırır.
    /// </summary>
    public void HesapDogrula(int personelId, string kullaniciAdi, string? sifre)
    {
        var hatalar = new List<string>();
        var ad = (kullaniciAdi ?? "").Trim().ToLowerInvariant();

        if (!System.Text.RegularExpressions.Regex.IsMatch(ad, "^[a-z0-9._]{3,50}$"))
            hatalar.Add("Kullanıcı adı 3-50 karakter olmalı; yalnızca küçük harf, rakam, nokta ve alt çizgi içerebilir (ör. ahmet.yilmaz).");
        else if (_kullaniciRepository.VarMi(k => k.KullaniciAdi == ad && k.PersonelId != personelId))
            hatalar.Add($"\"{ad}\" kullanıcı adı başka bir hesapta kullanılıyor.");

        // Yeni hesabın ilk şifresini yönetici belirler; mevcut hesapta boş şifre "değiştirme" demektir
        if (string.IsNullOrEmpty(sifre) && PersonelHesabi(personelId) is null)
            hatalar.Add("Yeni hesap için ilk şifre belirlenmelidir.");
        else if (!string.IsNullOrEmpty(sifre) && sifre.Length < 6)
            hatalar.Add("Şifre en az 6 karakter olmalıdır.");

        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);
    }

    /// <summary>
    /// Personelin hesabını oluşturur ya da günceller. Rol personelin türünden gelir;
    /// pasif personelin hesabı da pasif olur (giriş yapamaz).
    /// Yeni hesapta ilk şifreyi yönetici belirler; mevcut hesapta şifre boş bırakılırsa değişmez.
    /// </summary>
    public void PersonelHesabiKaydet(Personel personel, string kullaniciAdi, string? sifre)
    {
        HesapDogrula(personel.Id, kullaniciAdi, sifre);
        var ad = kullaniciAdi.Trim().ToLowerInvariant();

        var hesap = PersonelHesabi(personel.Id);
        if (hesap is null)
        {
            _kullaniciRepository.Ekle(new Kullanici
            {
                KullaniciAdi = ad,
                SifreOzeti = SifreOzetleyici.Ozetle(sifre!),
                Rol = RolBul(personel),
                PersonelId = personel.Id,
                AktifMi = personel.AktifMi
            });
        }
        else
        {
            hesap.KullaniciAdi = ad;
            hesap.Rol = RolBul(personel);
            hesap.AktifMi = personel.AktifMi;
            if (!string.IsNullOrEmpty(sifre))
                hesap.SifreOzeti = SifreOzetleyici.Ozetle(sifre);
        }
        _kullaniciRepository.Kaydet();
    }

    /// <summary>
    /// Açılışta çağrılır: yönetici hesabı yoksa oluşturur, hesabı olmayan her personele
    /// "ad.soyad" kullanıcı adıyla hesap açar. Eski ortak "usta" / "danisman" hesapları
    /// bağlı oldukları kişinin kendi hesabına dönüştürülür.
    /// </summary>
    public void HesaplariTamamla()
    {
        if (!_kullaniciRepository.VarMi(k => k.Rol == KullaniciRol.Yonetici))
            _kullaniciRepository.Ekle(new Kullanici
            {
                KullaniciAdi = "yonetici",
                SifreOzeti = SifreOzetleyici.Ozetle("Yonetici.2026"),
                Rol = KullaniciRol.Yonetici
            });

        var kullanilan = _kullaniciRepository.GetirTumu().Select(k => k.KullaniciAdi).ToHashSet();

        foreach (var personel in _personelRepository.GetirTumu())
        {
            var hesap = PersonelHesabi(personel.Id);
            if (hesap is not null && hesap.KullaniciAdi is not ("usta" or "danisman"))
                continue;   // kendi hesabı zaten var

            var ad = BosAdBul(KullaniciAdiOner(personel.Ad, personel.Soyad), kullanilan);
            kullanilan.Add(ad);

            if (hesap is null)
            {
                _kullaniciRepository.Ekle(new Kullanici
                {
                    KullaniciAdi = ad,
                    SifreOzeti = SifreOzetleyici.Ozetle(VarsayilanSifre),
                    Rol = RolBul(personel),
                    PersonelId = personel.Id,
                    AktifMi = personel.AktifMi
                });
            }
            else
            {
                kullanilan.Remove(hesap.KullaniciAdi);
                hesap.KullaniciAdi = ad;
                hesap.SifreOzeti = SifreOzetleyici.Ozetle(VarsayilanSifre);
            }
        }
        _kullaniciRepository.Kaydet();
    }

    private static KullaniciRol RolBul(Personel personel) =>
        personel is Usta ? KullaniciRol.Usta : KullaniciRol.Danisman;

    private static string BosAdBul(string aday, ISet<string> kullanilan)
    {
        var ad = aday;
        for (var i = 2; kullanilan.Contains(ad); i++)
            ad = $"{aday}{i}";
        return ad;
    }

    private static string Sade(string metin) =>
        new string((metin ?? "").Trim().ToLower(new System.Globalization.CultureInfo("tr-TR"))
            .Replace('ş', 's').Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o').Replace('ç', 'c')
            .Where(c => char.IsAsciiLetterOrDigit(c)).ToArray());
}
