<p align="center"><img src="docs/marka/otosis-logo-yatay.png" alt="OtoSis - Oto Servis Sistemi" width="420"></p>

# OtoSis — Oto Servis Sistemi

Yapay zekâ destekli oto servis yönetim uygulaması. **Nesne Tabanlı Programlama** dersi dönem projesi.

Bir oto servisin günlük işini tek ekranda toplar: müşteri ve araç kaydı, iş emri açma, ustaya atama,
yapılan işçilik ve kullanılan parçaların takibi, stok, servis fişi ve yönetim raporları.
Danışmanın yazdığı şikâyet metninden **Google Gemini** ile arıza ön teşhisi ve maliyet planı üretilir.

## Özellikler

- **Giriş ve rol bazlı yetkilendirme** — her personelin kendi hesabı vardır; Yönetici, Servis Danışmanı ve Usta rolleri farklı ekranları görür. Şifreler PBKDF2 (SHA-256, 100.000 tekrar, rastgele tuz) ile özetlenerek saklanır.
- **Ana sayfa (pano)** — açık iş emirleri, kritik stok, aylık ciro ve önceki aya göre değişim, son 7 günün ciro grafiği, iş emirlerinin durum dağılımı.
- **Müşteri, araç, parça ve personel yönetimi** — ekleme, düzenleme, silme, arama; zorunlu alan ve iş kuralı doğrulamaları.
- **İş emri (servis kaydı) akışı** — Beklemede → İşlemde → Tamamlandı → Teslim Edildi (veya İptal). Durum adımları ekranda gösterilir, her durumda yalnızca geçerli işlemler açıktır.
- **İşçilik ve parça kalemleri** — eklenen kalemler düzenlenebilir ve kaldırılabilir; parça eklenince stoktan düşer, kaldırılınca stoka geri döner.
- **Yapay zekâ ön teşhisi** — Gemini şikâyeti yorumlar, olası arızaları ve gerekli işlem/parçaları önerir. Parçalar servisin kendi kataloğundan seçilir, fiyatlar katalogdan ve saatlik işçilik ücretinden hesaplanır. Danışman maliyet planında kalemleri işaretleyip tek tıkla iş emrine ekler; müşteriye işe başlamadan tahmini tutar söylenebilir.
- **Servis fişi** — DevExpress XtraReports ile yazdırılabilir / PDF'e aktarılabilir fiş.
- **Raporlar** — dönem seçimi (bu ay, geçen ay, son 3 ay, bu yıl, tümü), ciro ve iş sayıları, personel performansı ve prim hesabı, en çok kullanılan parçalar, Excel'e aktarma.
- **Hata kaydı** — beklenmeyen hatalar kullanıcıya anlaşılır mesajla gösterilir ve günlük log dosyasına yazılır.

## Ekran görüntüleri

| Giriş | Ana sayfa |
|---|---|
| <img src="docs/ekran-goruntuleri/01-giris.png" width="420"> | <img src="docs/ekran-goruntuleri/02-ana-sayfa.png" width="420"> |

| İş emri detayı | Yapay zekâ maliyet planı |
|---|---|
| <img src="docs/ekran-goruntuleri/04-is-emri-detay.png" width="420"> | <img src="docs/ekran-goruntuleri/05-ai-maliyet-plani.png" width="420"> |

| Servis kayıtları | Usta görünümü (kendi işleri vurgulu) |
|---|---|
| <img src="docs/ekran-goruntuleri/03-servis-kayitlari.png" width="420"> | <img src="docs/ekran-goruntuleri/09-usta-gorunumu.png" width="420"> |

| Raporlar ve personel primi | Servis fişi | Yeni personel ve giriş hesabı |
|---|---|---|
| <img src="docs/ekran-goruntuleri/07-raporlar.png" width="300"> | <img src="docs/ekran-goruntuleri/06-servis-fisi.png" width="260"> | <img src="docs/ekran-goruntuleri/08-yeni-personel.png" width="200"> |

## Dokümantasyon

- **Proje raporu:** [Word](docs/rapor/OtoSis-NTP-Proje-Raporu.docx) · [PDF](docs/rapor/OtoSis-NTP-Proje-Raporu.pdf)
- **Diyagramlar:** [Sınıf (varlıklar)](docs/diyagramlar/01-sinif-varliklar.png) · [Sınıf (katmanlar)](docs/diyagramlar/02-sinif-katmanlar.png) · [Kullanım durumu](docs/diyagramlar/03-kullanim-durumu.png) · [Aktivite](docs/diyagramlar/04-aktivite.png) · [Sıralama](docs/diyagramlar/05-sira.png) · [Etkileşim](docs/diyagramlar/06-etkilesim.png) · [GANTT](docs/diyagramlar/07-gantt.png) · [ER](docs/diyagramlar/08-er.png)

## Kurulum paketi (setup.exe)

1. Visual Studio'da `OtoServis.UI` → **Yayımla** → `Kurulum` profili (çıktı: `kurulum/yayin/`, .NET pakete gömülü).
2. `kurulum/OtoSis.iss` dosyasını [Inno Setup](https://jrsoftware.org/isinfo.php) ile açıp **Build → Compile** (çıktı: `kurulum/cikti/OtoSis-Kurulum-1.0.exe`).
3. Kurulan uygulama ilk açılışta veritabanını kendiliğinden oluşturur. Gemini API anahtarı kurulum sırasında isteğe bağlı sorulur ve `%AppData%\OtoServisOtomasyonu\appsettings.Local.json` dosyasına yazılır; pakete konmaz.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / ortam | C#, .NET 10, Visual Studio 2026 |
| Arayüz | Windows Forms + DevExpress WinForms 26.2 |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code-First, migration) |
| Yapay zekâ | Google Gemini API (`HttpClient`, yapılandırılmış JSON çıktısı) |
| Raporlama | DevExpress XtraReports, XtraCharts |
| Sürüm kontrolü | Git / GitHub |

## Mimari

Katmanlı (N-Tier) mimari. Her katman ayrı bir proje:

```
src/
├── OtoServis.Entities     → Varlık sınıfları ve enum'lar (tüm katmanlar kullanır)
├── OtoServis.DataAccess   → EF Core DbContext, tablo yapılandırmaları, generic repository, migration'lar
├── OtoServis.Business     → İş kuralları, doğrulama, özel istisnalar, şifreleme, yapay zekâ servisi, raporlar
└── OtoServis.UI           → DevExpress arayüzü, formlar, servis fişi (başlangıç projesi)
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`. Arayüz veritabanına doğrudan erişmez; her işlem bir servis sınıfı üzerinden yapılır.

### Veritabanı (ER diyagramı)

```mermaid
erDiagram
    MUSTERI ||--o{ ARAC : sahibidir
    ARAC ||--o{ SERVIS_KAYDI : "servise gelir"
    PERSONEL ||--o{ SERVIS_KAYDI : "danisman / usta"
    SERVIS_KAYDI ||--o{ SERVIS_ISLEM : "iscilik kalemleri"
    SERVIS_KAYDI ||--o{ SERVIS_PARCA : "kullanilan parcalar"
    PARCA ||--o{ SERVIS_PARCA : "kullanilir"
    PERSONEL ||--o| KULLANICI : "giris hesabi"

    MUSTERI {
        int Id
        string Ad
        string Soyad
        string Telefon
        string Eposta
    }
    ARAC {
        int Id
        string Plaka
        string Marka
        string Model
        int Yil
        int MusteriId
    }
    PERSONEL {
        int Id
        string Ad
        string Soyad
        string PersonelTuru
        string UzmanlikAlani
        bool AktifMi
    }
    SERVIS_KAYDI {
        int Id
        int AracId
        int DanismanId
        int UstaId
        string SikayetMetni
        string AiOnTeshis
        int Durum
        datetime GirisTarihi
        datetime TeslimTarihi
    }
    SERVIS_ISLEM {
        int Id
        int ServisKaydiId
        string Aciklama
        decimal Ucret
    }
    PARCA {
        int Id
        string ParcaKodu
        string Ad
        decimal BirimFiyat
        int StokMiktari
    }
    SERVIS_PARCA {
        int Id
        int ServisKaydiId
        int ParcaId
        int Adet
        decimal BirimFiyat
    }
    KULLANICI {
        int Id
        string KullaniciAdi
        string SifreOzeti
        int Rol
        int PersonelId
    }
```

`Usta` ve `ServisDanismani` tek `Personeller` tablosunda tutulur (TPH kalıtımı, ayırıcı sütun `PersonelTuru`).

### Nesne yönelimli programlama karşılıkları

| Kavram | Projedeki yeri |
|---|---|
| Sınıf / nesne, kapsülleme | Tüm varlıklar; `ServisKaydi.GenelToplam` gibi hesaplanan, yalnızca okunur özellikler; `Arac.Plaka` setter'ında biçim düzeltme |
| Kalıtım | `BaseEntity` → tüm varlıklar; `Personel` (abstract) → `Usta`, `ServisDanismani` |
| Çok biçimlilik | `Personel.HesaplaPrim()` — usta %5, danışman %2; rapor ekranı türü bilmeden çağırır |
| Soyut sınıf / arayüz | `Personel`, `ServisBase<T>` (şablon metot), `IRepository<T>`, `IAiService` |
| Generic yapılar | `Repository<T>`, `ServisBase<T>`, koleksiyonlar ve LINQ |
| İstisna yönetimi | `IsKuraliException`, `DogrulamaException`, `KayitBulunamadiException`, `AiServisException`; arayüzde tek noktadan `try/catch` |
| Katmanlı mimari | Entities / DataAccess / Business / UI projeleri |

## Kurulum ve çalıştırma

1. **Gereksinimler:** Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü), .NET 10 SDK, SQL Server LocalDB, DevExpress WinForms 26.2.
2. Repoyu klonlayın ve `OtoServisOtomasyonu.slnx` dosyasını açın.
3. `src/OtoServis.UI/appsettings.example.json` dosyasını aynı klasöre **`appsettings.Local.json`** adıyla kopyalayın ve Gemini API anahtarınızı yazın.
   - Anahtar ücretsiz olarak [Google AI Studio](https://aistudio.google.com/apikey) üzerinden alınır.
   - `Gemini:Model` boş bırakılırsa `gemini-flash-lite-latest` kullanılır.
   - `Servis:SaatlikIscilikUcreti` maliyet planındaki işçilik hesabında kullanılır.
4. `OtoServis.UI` projesini başlangıç projesi yapıp çalıştırın (F5). Veritabanı ilk açılışta otomatik oluşturulur (migration'lar uygulanır); yönetici hesabı ve her personel için giriş hesabı hazırlanır.
5. *(İsteğe bağlı, elle)* Paket Yöneticisi Konsolu'nda *Default project:* `OtoServis.DataAccess` seçip `Update-Database`.
6. *(İsteğe bağlı)* Örnek veri için çıktı klasörüne (`bin/Debug/net10.0-windows/`) boş bir `ornek-veri.yukle` dosyası koyup uygulamayı başlatın; veritabanı boşsa müşteri, araç, parça ve son üç aya yayılmış iş emirleri eklenir.

> **Güvenlik:** `appsettings.Local.json` `.gitignore` ile hariç tutulur; API anahtarı ve bağlantı dizesi repoya yüklenmez.

## Kullanıcılar ve roller

Yeni personeli yönetici **Personel** ekranından ekler; kullanıcı adı ad-soyaddan önerilir (`ad.soyad`), ilk şifreyi yönetici belirler.
Örnek veriyle gelen hesaplar:

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Yönetici | `yonetici` | `Yonetici.2026` |
| Usta | `ahmet.yilmaz`, `selim.sayin`, `kemal.aksoy`, `oguz.er` | `OtoSis.2026` |
| Servis Danışmanı | `ayse.demir`, `elif.burcak`, `merve.kilic` | `OtoSis.2026` |

| Ekran / işlem | Yönetici | Danışman | Usta |
|---|:-:|:-:|:-:|
| Ana sayfa, müşteriler, araçlar | ✓ | ✓ | – |
| İş emri açma, usta atama, teslim / iptal | ✓ | ✓ | – |
| İş emirlerini görme, işlem ve parça ekleme | ✓ | ✓ | ✓ (Beklemede hariç; kendi işleri vurgulu) |
| Parçalar | ✓ | ✓ | yalnızca görüntüleme |
| Personel ve hesaplar, raporlar | ✓ | – | – |

> Bu hesaplar demo amaçlıdır; gerçek kullanımda şifreler personel ekranından değiştirilmelidir.

## Notlar

- DevExpress deneme (trial) sürümü kullanıldığı için servis fişinin üstünde deneme filigranı görünür.
- Projenin geliştirilmesinde yapay zekâ asistanından (Claude) kod yazma, hata ayıklama ve tasarım konusunda yardım alınmıştır; mimari kararlar, testler ve son kontroller geliştirici tarafından yapılmıştır.

## Geliştirici

Mustafa Murat Hilaloğlu — Yazılım Mühendisliği, Fırat Üniversitesi
