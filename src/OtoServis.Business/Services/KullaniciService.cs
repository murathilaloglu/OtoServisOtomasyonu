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
            kullanici.Personel = _personelRepository.GetirById(personelId);

        kullanici.SonGirisTarihi = DateTime.Now;
        _kullaniciRepository.Kaydet();
        return kullanici;
    }

    /// <summary>
    /// Hiç kullanıcı yoksa üç varsayılan kullanıcı oluşturur (yönetici, danışman, usta).
    /// Danışman ve usta, personel tablosundaki ilk danışman ve ilk ustaya bağlanır.
    /// </summary>
    public void VarsayilanlariOlustur()
    {
        if (_kullaniciRepository.VarMi(_ => true))
            return;

        var personeller = _personelRepository.GetirTumu();
        var danisman = personeller.OfType<ServisDanismani>().OrderBy(p => p.Id).FirstOrDefault();
        var usta = personeller.OfType<Usta>().OrderBy(p => p.Id).FirstOrDefault();

        void Ekle(string ad, string sifre, KullaniciRol rol, Personel? personel) =>
            _kullaniciRepository.Ekle(new Kullanici
            {
                KullaniciAdi = ad,
                SifreOzeti = SifreOzetleyici.Ozetle(sifre),
                Rol = rol,
                PersonelId = personel?.Id
            });

        Ekle("yonetici", "Yonetici.2026", KullaniciRol.Yonetici, null);
        if (danisman is not null) Ekle("danisman", "Danisman.2026", KullaniciRol.Danisman, danisman);
        if (usta is not null) Ekle("usta", "Usta.2026", KullaniciRol.Usta, usta);
        _kullaniciRepository.Kaydet();
    }
}
