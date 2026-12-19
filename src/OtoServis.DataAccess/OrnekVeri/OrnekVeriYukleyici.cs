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
    /// <summary>Tüm örnek veri paketlerini sırayla yükler; daha önce yüklenmiş paketler atlanır.</summary>
    public static int Yukle(OtoServisDbContext db) => Paket1(db) + Paket2(db);

    private static int Paket1(OtoServisDbContext db)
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

    /// <summary>
    /// İkinci paket: yeni parçalar, müşteriler ve son üç aya yayılmış teslimler.
    /// Raporlar ekranındaki "Geçen Ay" / "Son 3 Ay" seçenekleri ve ana sayfadaki
    /// "geçen aya göre" karşılaştırması bu verilerle anlam kazanır.
    /// </summary>
    private static int Paket2(OtoServisDbContext db)
    {
        if (db.Araclar.Any(a => a.Plaka == "16NLF160"))
            return 0;

        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);

        // ---- Personel ----
        var ayse = db.ServisDanismanlari.OrderBy(d => d.Id).First();
        var merve = Ekle(db, new ServisDanismani { Ad = "Merve", Soyad = "Kılıç", Telefon = "05372223344", IseBaslamaTarihi = bugun.AddYears(-2) });
        var ahmet = db.Ustalar.First(u => u.Ad == "Ahmet");
        var kemal = db.Ustalar.First(u => u.Ad == "Kemal");
        var oguz = db.Ustalar.First(u => u.Ad == "Oğuz");

        // ---- Yeni parçalar (bazılarının stoğu bilerek az) ----
        Parca P(string kod, string ad, int stok, decimal fiyat) =>
            db.Parcalar.FirstOrDefault(p => p.ParcaKodu == kod)
            ?? Ekle(db, new Parca { ParcaKodu = kod, Ad = ad, StokMiktari = stok, BirimFiyat = fiyat });

        var hidrolik = P("FRN-HDR-011", "Fren Hidroliği DOT4 (1 L)", 18, 450);
        var antifriz = P("SGT-ANT-012", "Antifriz (3 L)", 14, 520);
        var yakitFiltre = P("FLT-YKT-013", "Yakıt Filtresi", 9, 650);
        var amortisor = P("SSP-AMR-014", "Ön Amortisör", 6, 2900);
        var triger = P("MTR-TRG-015", "Triger Seti", 5, 5400);
        var silecek = P("GVD-SLC-016", "Silecek Takımı", 20, 480);
        var ampul = P("ELK-AMP-017", "Far Ampulü H7", 25, 220);
        var debriyaj = P("SNZ-DBR-018", "Debriyaj Seti", 4, 7800);
        var klimaGazi = P("KLM-GAZ-019", "Klima Gazı R134a (500 g)", 10, 900);
        var lastik = P("LST-205-020", "Lastik 205/55 R16", 16, 3100);

        // Mevcut parçalar
        Parca Mevcut(string kod) => db.Parcalar.First(p => p.ParcaKodu == kod);
        var onBalata = Mevcut("FRN-BLT-001");
        var onDisk = Mevcut("FRN-DSK-003");
        var arkaBalata = Mevcut("FRN-BLT-004");
        var motorYagi = Mevcut("YAG-MTR-005");
        var havaFiltre = Mevcut("FLT-HVA-006");
        var polenFiltre = Mevcut("FLT-PLN-007");
        var buji = Mevcut("ATS-BJI-009");
        db.SaveChanges();

        // ---- Müşteri ve araçlar ----
        var musteriler = new List<(Musteri M, DateTime Kayit)>();
        Arac Arac(string ad, string soyad, string tel, string plaka, string marka, string model, int yil, int kacGunOnce)
        {
            var m = Ekle(db, new Musteri { Ad = ad, Soyad = soyad, Telefon = tel, Eposta = $"{Sade(ad)}.{Sade(soyad)}@ornek.com" });
            musteriler.Add((m, bugun.AddDays(-kacGunOnce)));
            return Ekle(db, new Arac { Musteri = m, Plaka = plaka, Marka = marka, Model = model, Yil = yil });
        }

        var megane = Arac("Deniz", "Şahin", "05301112244", "16NLF160", "Renault", "Megane", 2016, 85);
        var astra = Arac("Gökhan", "Yurt", "05462223355", "27GY270", "Opel", "Astra", 2015, 78);
        var civic = Arac("Elif", "Doğan", "05313334466", "06ED606", "Honda", "Civic", 2023, 64);
        var octavia = Arac("Mert", "Polat", "05424445577", "34MP3434", "Skoda", "Octavia", 2021, 52);
        var duster = Arac("Burcu", "Tan", "05055556688", "01BT010", "Dacia", "Duster", 2019, 40);
        var transit = Arac("Okan", "Uçar", "05386667799", "63OU630", "Ford", "Transit", 2018, 33);

        // İlk paketteki araçlar da tekrar müşteri olarak gelir
        Arac Plaka(string plaka) => db.Araclar.Include(a => a.Musteri).First(a => a.Plaka == plaka);
        var passat = Plaka("34KLM482");
        var corolla = Plaka("06BRK906");
        var egea = Plaka("35SLN350");
        var i20 = Plaka("23ACE456");
        var peugeot = Plaka("44HK440");
        var bmw = Plaka("21CY210");

        // ---- Son 3 aya yayılmış teslim edilmiş işler ----
        void Teslim(Arac arac, ServisDanismani danisman, Usta usta, int kacGunOnce, double saat, int km, string sikayet,
                    (string, decimal)[] islemler, (Parca, int)[] parcalar)
        {
            var giris = bugun.AddDays(-kacGunOnce).AddHours(9 + kacGunOnce % 5);
            var kayit = new ServisKaydi
            {
                Arac = arac, Danisman = danisman, Usta = usta, Durum = ServisDurumu.TeslimEdildi,
                GirisTarihi = giris, TeslimTarihi = giris.AddHours(saat), Kilometre = km, SikayetMetni = sikayet
            };
            foreach (var (aciklama, ucret) in islemler)
                kayit.Islemler.Add(new ServisIslem { Aciklama = aciklama, Ucret = ucret });
            foreach (var (parca, adet) in parcalar)
            {
                kayit.KullanilanParcalar.Add(new ServisParca { Parca = parca, Adet = adet, BirimFiyat = parca.BirimFiyat });
                parca.StokMiktari = Math.Max(0, parca.StokMiktari - adet);
            }
            db.ServisKayitlari.Add(kayit);
        }

        // İki ay önce
        Teslim(megane, ayse, kemal, 82, 26, 142_300, "Triger kayışı değişim zamanı geldi.",
            [("Triger seti değişimi", 3500)], [(triger, 1), (antifriz, 1)]);
        Teslim(astra, merve, ahmet, 75, 8, 168_900, "Debriyaj kaçırıyor, vites geçişleri sert.",
            [("Debriyaj seti değişimi", 4000)], [(debriyaj, 1), (hidrolik, 1)]);
        Teslim(passat, ayse, kemal, 70, 5, 91_800, "Kışlık bakım ve antifriz kontrolü.",
            [("Kış bakımı", 900)], [(antifriz, 1), (silecek, 1)]);
        Teslim(civic, merve, oguz, 63, 3, 8_400, "Far ampulü yanmıyor, silecekler iz bırakıyor.",
            [("Ampul ve silecek değişimi", 300)], [(ampul, 2), (silecek, 1)]);

        // Geçen ay
        Teslim(octavia, ayse, ahmet, 50, 4, 38_200, "Lastikler aşınmış, rot balans gerekiyor.",
            [("Lastik değişimi ve rot balans", 1600)], [(lastik, 4)]);
        Teslim(duster, merve, kemal, 44, 6, 76_500, "Periyodik bakım, yakıt filtresi değişecek.",
            [("Periyodik bakım", 1000)], [(motorYagi, 1), (havaFiltre, 1), (yakitFiltre, 1)]);
        Teslim(transit, ayse, ahmet, 38, 7, 211_400, "Yük taşırken araç sekiyor, amortisörler zayıf.",
            [("Ön amortisör değişimi", 2200)], [(amortisor, 2)]);
        Teslim(bmw, merve, oguz, 34, 3, 82_100, "Klima soğutmuyor.",
            [("Klima gazı dolumu", 800)], [(klimaGazi, 1), (polenFiltre, 1)]);
        Teslim(corolla, ayse, ahmet, 30, 4, 39_600, "Fren pedalı süngerimsi.",
            [("Fren hidroliği değişimi ve hava alma", 700)], [(hidrolik, 1), (arkaBalata, 1)]);
        Teslim(egea, merve, kemal, 27, 5, 61_200, "Motor tekliyor, bujiler eski.",
            [("Buji ve ateşleme kontrolü", 600)], [(buji, 1)]);

        // Bu ayın başı (ilk paketteki son 7 günden önce)
        Teslim(i20, ayse, ahmet, 15, 6, 131_900, "Ön fren balataları bitmiş.",
            [("Ön balata değişimi", 800)], [(onBalata, 1)]);
        Teslim(peugeot, merve, oguz, 11, 2, 21_900, "Silecekler ve far ampulü.",
            [("Silecek ve ampul değişimi", 250)], [(silecek, 1), (ampul, 1)]);
        Teslim(megane, ayse, ahmet, 9, 8, 145_800, "Frenlemede titreme, diskler eğrilmiş.",
            [("Ön disk ve balata değişimi", 1500)], [(onDisk, 2), (onBalata, 1)]);

        // Bugün gelen yeni bir iş (beklemede)
        db.ServisKayitlari.Add(new ServisKaydi
        {
            Arac = transit, Danisman = merve, Durum = ServisDurumu.Beklemede,
            GirisTarihi = bugun.AddHours(10.25), Kilometre = 213_050,
            SikayetMetni = "Debriyaj pedalı yükseldi, rampada kaçırıyor."
        });

        var eklenen = db.SaveChanges();

        // Müşteri kayıt tarihleri geçmişe yayılır (SaveChanges yeni kayıtlarda tarihi "şimdi" yaptığı için sonradan güncellenir)
        foreach (var (m, kayit) in musteriler)
            m.OlusturmaTarihi = kayit;
        var ilkPaket = new (string Plaka, int GunOnce)[]
        {
            ("34KLM482", 120), ("06BRK906", 110), ("35SLN350", 95), ("23ACE456", 88), ("44HK440", 70), ("21CY210", 58)
        };
        foreach (var (plaka, gun) in ilkPaket)
            Plaka(plaka).Musteri.OlusturmaTarihi = bugun.AddDays(-gun);

        db.SaveChanges();
        return eklenen;
    }

    private static string Sade(string metin) =>
        new string(metin.ToLowerInvariant()
            .Replace('ş', 's').Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o').Replace('ç', 'c')
            .Where(char.IsLetter).ToArray());

    private static T Ekle<T>(OtoServisDbContext db, T varlik) where T : class
    {
        db.Set<T>().Add(varlik);
        return varlik;
    }
}
