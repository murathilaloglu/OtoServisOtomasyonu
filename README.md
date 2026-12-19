<p align="center"><img src="docs/marka/otosis-logo-yatay.png" alt="OtoSis - Oto Servis Sistemi" width="420"></p>

# OtoSis — Oto Servis Sistemi

Yapay zeka destekli oto servis yönetim uygulaması. Nesne Tabanlı Programlama dersi dönem projesi.

Müşteri, araç, servis kaydı, yapılan işlem ve kullanılan parça bilgilerini yönetir.
Danışmanın girdiği şikâyet metninden Google Gemini ile arıza ön teşhisi ve işlem/parça önerisi üretir.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / ortam | C#, .NET 10, Visual Studio 2026 |
| Arayüz | Windows Forms + DevExpress WinForms |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core (Code-First, migration) |
| Yapay zeka | Google Gemini API (HttpClient ile) |
| Raporlama | DevExpress XtraReports |

## Mimari

Katmanlı (N-Tier) mimari:

```
src/
├── OtoServis.Entities     → Varlık sınıfları (tüm katmanlar kullanır)
├── OtoServis.DataAccess   → EF Core DbContext, generic repository
├── OtoServis.Business     → İş kuralları, doğrulama, yapay zeka servisi
└── OtoServis.UI           → DevExpress arayüzü (başlangıç projesi)
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`

## Kurulum ve çalıştırma

1. Gereksinimler: Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü), .NET 10 SDK, SQL Server LocalDB, DevExpress WinForms.
2. Repoyu klonlayın ve `OtoServisOtomasyonu.slnx` dosyasını açın.
3. `src/OtoServis.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayın; Gemini API anahtarınızı yazın.
   - Anahtar ücretsiz olarak [Google AI Studio](https://aistudio.google.com/apikey) üzerinden alınır.
   - `Gemini:Model` boş bırakılırsa `gemini-flash-lite-latest` kullanılır.
   - `appsettings.Local.json` `.gitignore` içindedir; anahtar depoya gönderilmez.
4. Veritabanını oluşturun (Package Manager Console, Default project: `OtoServis.DataAccess`):
   ```
   Update-Database
   ```
5. `OtoServis.UI` projesini başlangıç projesi yapıp çalıştırın (F5).

> `appsettings.Local.json` dosyası `.gitignore` ile hariç tutulmuştur; API anahtarı ve bağlantı dizesi repoya yüklenmez.

## Geliştirici

Mustafa Murat Hilaloğlu
