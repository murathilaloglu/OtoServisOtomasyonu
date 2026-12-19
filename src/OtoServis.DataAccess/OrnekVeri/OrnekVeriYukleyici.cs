using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Personeller;

namespace OtoServis.DataAccess.OrnekVeri;

/// <summary>
/// Sunum ve test için gerçekçi örnek veri ekler: müşteriler, araçlar, ustalar ve
/// son günlere yayılmış, farklı durumlarda iş emirleri. Kullanılan parçalar stoktan düşülür.
/// Aynı plaka zaten varsa o kısım atlanır; yani iki kez çalıştırmak veriyi çoğaltmaz.
/// </summary>
public static class OrnekVeriYukleyici
{
    public static int Yukle(OtoServisDbContext db)
    {
        if (db.Araclar.Any(a => a.Plaka == "34KLM482"))
            return 0;   // daha önce yüklenmiş

        var bugun = DateTime.Today;

        // ---- Personel ----
        var danisman = db.ServisDanismanlari.OrderBy(d => d.Id).FirstOrDefault()
                       ?? Ekle(db, new ServisDanismani { Ad = "Ayşe", Soyad = "Demir", Telefon = "05334445566" });
        var ustaFren = db.Ustalar.OrderBy(u => u.Id).FirstOrDefault()
                       ?? Ekle(db, new Usta { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05321112233", UzmanlikAlani = "Fren" });
        var ustaMotor = Ekle(db, new Usta { Ad = "Kemal", Soyad = "Aksoy", Telefon = "05387776655", UzmanlikAlani = "Motor", IseBaslamaTarihi = bugun.AddYears(-6) });
        var ustaElektrik = Ekle(db, new Usta { Ad = "Oğuz", Soyad = "Er", Telefon = "05069998877", UzmanlikAlani = "Elektrik / Elektronik", IseBaslamaTarihi = bugun.AddYears(-3) });

        // ---- Müşteri ve araçlar ----
        Arac Arac(string ad, string soyad, string tel, string eposta, string plaka, string marka, string model, int yil)
        {
            var m = Ekle(db, new Musteri { Ad = ad, Soyad = soyad, Telefon = tel, Eposta = eposta });
            return Ekle(db, new Arac { Musteri = m, Plaka = plaka, Marka = marka, Model = model, Yil = yil });
        }

        var passat = Arac("Zeynep", "Arslan", "05321234567", "zeynep.arslan@ornek.com", "34KLM482", "Volkswagen", "Passat", 2018);
        var corolla = Arac("Burak", "Öztürk", "05447654321", "burak.ozturk@ornek.com", "06BRK906", "Toyota", "Corolla", 2021);
        var egea = Arac("Selin", "Aydın", "05553219876", "selin.aydin@ornek.com", "35SLN350", "Fiat", "Egea", 2020);
        var i20 = Arac("Emre", "Çelik", "05056667788", "emre.celik@ornek.com", "23ACE456", "Hyundai", "i20", 2017);
        var peugeot = Arac("Hande", "Koç", "05339871234", "hande.koc@ornek.com", "44HK440", "Peugeot", "3008", 2022);
        var bmw = Arac("Can", "Yıldız", "05412345678", "can.yildiz@ornek.com", "21CY210", "BMW", "320i", 2019);

        // ---- Parçalar (katalogda yoksa eklenir) ----
        Parca P(string kod, string ad, int stok, decimal fiyat) =>
            db.Parcalar.FirstOrDefault(p => p.ParcaKodu == kod)
            ?? Ekle(db, new Parca { ParcaKodu = kod, Ad = ad, StokMiktari = stok, BirimFiyat = fiyat });

        var onBalata = P("FRN-BLT-001", "Ön Fren Balatası", 12, 1250);
        var yagFiltre = P("YAG-FLT-002", "Yağ Filtresi", 6, 350);
        var onDisk = P("FRN-DSK-003", "Ön Fren Diski", 8, 1800);
        var arkaBalata = P("FRN-BLT-004", "Arka Fren Balatası", 10, 950);
        var motorYagi = P("YAG-MTR-005", "Motor Yağı 5W-30 (4 L)", 15, 1400);
        var havaFiltre = P("FLT-HVA-006", "Hava Filtresi", 12, 400);
        var polenFiltre = P("FLT-PLN-007", "Polen Filtresi", 12, 300);
        var rotBasi = P("ROT-BAS-008", "Rot Başı", 6, 650);
        var buji = P("ATS-BJI-009", "Buji (Takım)", 9, 1100);
        var aku = P("ELK-AKU-010", "Akü 12V 60Ah", 4, 3200);
        db.SaveChanges();

        // ---- İş emirleri ----
        void IsEmri(Arac arac, Usta? usta, ServisDurumu durum, DateTime giris, double teslimSaatSonra, int km, string sikayet,
                    (string Aciklama, decimal Ucret)[] islemler, (Parca Parca, int Adet)[] parcalar)
        {
            var kayit = new ServisKaydi
            {
                Arac = arac, Danisman = danisman, Usta = usta, Durum = durum,
                GirisTarihi = giris, Kilometre = km, SikayetMetni = sikayet,
                TeslimTarihi = durum == ServisDurumu.TeslimEdildi ? giris.AddHours(teslimSaatSonra) : null
            };
            foreach (var (aciklama, ucret) in islemler)
                kayit.Islemler.Add(new ServisIslem { Aciklama = aciklama, Ucret = ucret });

            foreach (var (parca, adet) in parcalar)
            {
                kayit.KullanilanParcalar.Add(new ServisParca { Parca = parca, Adet = adet, BirimFiyat = parca.BirimFiyat });
                if (durum != ServisDurumu.IptalEdildi)
                    parca.StokMiktari = Math.Max(0, parca.StokMiktari - adet);
            }
            db.ServisKayitlari.Add(kayit);
        }

        var b = ServisDurumu.TeslimEdildi;

        // Son günlerde teslim edilenler (gösterge panelindeki 7 günlük ciro grafiği için)
        IsEmri(passat, ustaMotor, b, bugun.AddDays(-6).AddHours(9), 6, 98_400, "Periyodik bakım zamanı geldi, motor yağı değişecek.",
            [("Periyodik bakım", 1000)], [(motorYagi, 1), (yagFiltre, 1), (havaFiltre, 1)]);
        IsEmri(corolla, ustaElektrik, b, bugun.AddDays(-5).AddHours(10), 5, 41_200, "Klima yeterince soğutmuyor.",
            [("Klima gazı dolumu ve kaçak testi", 1500)], []);
        IsEmri(egea, ustaFren, b, bugun.AddDays(-4).AddHours(8.5), 4, 63_900, "Fren yaparken arkadan sürtünme sesi geliyor.",
            [("Arka balata değişimi", 800)], [(arkaBalata, 1)]);
        IsEmri(i20, ustaFren, b, bugun.AddDays(-3).AddHours(11), 5, 132_500, "Yüksek hızda direksiyon titriyor, araç sağa çekiyor.",
            [("Rot başı değişimi", 600), ("Ön düzen ayarı", 900)], [(rotBasi, 2)]);
        IsEmri(peugeot, ustaElektrik, b, bugun.AddDays(-2).AddHours(13), 3, 22_700, "Klima çalışınca kötü koku geliyor.",
            [("Klima bakımı ve dezenfeksiyon", 700)], [(polenFiltre, 1)]);
        IsEmri(bmw, ustaFren, b, bugun.AddDays(-1).AddHours(9), 7, 87_300, "Fren pedalı sertleşti, frenlemede titreme var.",
            [("Ön balata ve disk değişimi", 1500)], [(onDisk, 2), (onBalata, 1)]);

        // Bugün serviste olanlar
        IsEmri(corolla, null, ServisDurumu.Beklemede, bugun.AddHours(9.5), 0, 41_850, "Motor arıza lambası yandı, rölantide tekleme var.",
            [], []);
        IsEmri(peugeot, ustaElektrik, ServisDurumu.Islemde, bugun.AddHours(8.75), 0, 22_950, "Akü çabuk bitiyor, sabahları zor çalışıyor.",
            [("Akü ve şarj sistemi testi", 500)], [(aku, 1)]);
        IsEmri(egea, ustaMotor, ServisDurumu.Islemde, bugun.AddDays(-1).AddHours(15), 0, 64_100, "Motor yağı eksiltiyor, egzozdan mavi duman.",
            [("Motor yağ kaçağı tespiti", 1200)], []);
        IsEmri(i20, ustaMotor, ServisDurumu.Tamamlandi, bugun.AddHours(8), 0, 132_650, "60.000 km periyodik bakım ve buji değişimi.",
            [("Periyodik bakım", 1000), ("Buji değişimi", 400)], [(motorYagi, 1), (yagFiltre, 1), (buji, 1)]);

        // Müşterinin vazgeçtiği bir iş (iptal)
        IsEmri(bmw, null, ServisDurumu.IptalEdildi, bugun.AddDays(-4).AddHours(14), 0, 86_900, "Cam suyu motoru çalışmıyor.",
            [], []);

        return db.SaveChanges();
    }

    private static T Ekle<T>(OtoServisDbContext db, T varlik) where T : class
    {
        db.Set<T>().Add(varlik);
        return varlik;
    }
}
