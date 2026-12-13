using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("Musteriler");

        builder.Property(m => m.Ad).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Telefon).IsRequired().HasMaxLength(20);
        builder.Property(m => m.Eposta).HasMaxLength(100);
        builder.Property(m => m.Adres).HasMaxLength(250);

        builder.Ignore(m => m.AdSoyad);
    }
}
