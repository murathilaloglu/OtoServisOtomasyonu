using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class KullaniciConfiguration : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> builder)
    {
        builder.ToTable("Kullanicilar");

        builder.Property(k => k.KullaniciAdi).IsRequired().HasMaxLength(50);
        builder.HasIndex(k => k.KullaniciAdi).IsUnique();   // aynı kullanıcı adı iki kez olamaz

        builder.Property(k => k.SifreOzeti).IsRequired().HasMaxLength(200);
        builder.Property(k => k.Rol).HasConversion<int>();

        // Personel silinirse kullanıcı kaydı kalır, yalnızca bağlantı kopar
        builder.HasOne(k => k.Personel)
               .WithMany()
               .HasForeignKey(k => k.PersonelId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.Ignore(k => k.GorunenAd);
        builder.Ignore(k => k.RolMetni);
    }
}
