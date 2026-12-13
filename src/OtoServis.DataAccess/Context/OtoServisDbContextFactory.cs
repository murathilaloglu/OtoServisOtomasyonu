using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace OtoServis.DataAccess.Context;

/// <summary>
/// DbContext'i bağlantı dizesiyle birlikte oluşturan tek yer.
/// - Add-Migration / Update-Database komutları bu sınıfı otomatik bulur (IDesignTimeDbContextFactory).
/// - Uygulama çalışırken de Olustur(...) metodu kullanılır.
/// </summary>
public class OtoServisDbContextFactory : IDesignTimeDbContextFactory<OtoServisDbContext>
{
    // appsettings.Local.json bulunamazsa kullanılacak yerel geliştirme veritabanı.
    // LocalDB Windows oturumuyla bağlandığı için içinde parola yoktur.
    private const string VarsayilanBaglanti =
        "Server=(localdb)\\MSSQLLocalDB;Database=OtoServisDb;Trusted_Connection=True;TrustServerCertificate=True";

    // Migration komutları çalışırken EF Core bu metodu çağırır.
    // O sırada çalışma klasörü başlangıç projesinin (OtoServis.UI) klasörüdür.
    public OtoServisDbContext CreateDbContext(string[] args)
        => Olustur(Directory.GetCurrentDirectory());

    /// <summary>Verilen klasördeki appsettings.Local.json'u okuyarak DbContext oluşturur.</summary>
    public static OtoServisDbContext Olustur(string ayarKlasoru)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(ayarKlasoru)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .Build();

        var baglanti = config.GetConnectionString("OtoServisDb");
        if (string.IsNullOrWhiteSpace(baglanti))
            baglanti = VarsayilanBaglanti;

        var options = new DbContextOptionsBuilder<OtoServisDbContext>()
            .UseSqlServer(baglanti)
            .Options;

        return new OtoServisDbContext(options);
    }
}
