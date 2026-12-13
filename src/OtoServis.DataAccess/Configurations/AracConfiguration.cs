using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class AracConfiguration : IEntityTypeConfiguration<Arac>
{
    public void Configure(EntityTypeBuilder<Arac> builder)
    {
        builder.ToTable("Araclar");

        builder.Property(a => a.Plaka).IsRequired().HasMaxLength(15);
        builder.HasIndex(a => a.Plaka).IsUnique();   // Aynı plaka iki kez kaydedilemez

        builder.Property(a => a.Marka).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Model).IsRequired().HasMaxLength(50);
        builder.Property(a => a.SasiNo).HasMaxLength(17);

        // N araç -> 1 müşteri. Aracı olan müşteri silinemez (Restrict).
        builder.HasOne(a => a.Musteri)
               .WithMany(m => m.Araclar)
               .HasForeignKey(a => a.MusteriId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
