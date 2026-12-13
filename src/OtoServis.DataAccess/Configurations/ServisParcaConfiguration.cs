using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class ServisParcaConfiguration : IEntityTypeConfiguration<ServisParca>
{
    public void Configure(EntityTypeBuilder<ServisParca> builder)
    {
        builder.ToTable("ServisParcalari");

        builder.Property(sp => sp.BirimFiyat).HasPrecision(18, 2);

        // Aynı servis kaydına aynı parça iki ayrı satır olarak eklenemez; adet artırılır.
        builder.HasIndex(sp => new { sp.ServisKaydiId, sp.ParcaId }).IsUnique();

        builder.HasOne(sp => sp.ServisKaydi)
               .WithMany(s => s.KullanilanParcalar)
               .HasForeignKey(sp => sp.ServisKaydiId)
               .OnDelete(DeleteBehavior.Cascade);

        // Bir serviste kullanılmış parça stoktan silinemez.
        builder.HasOne(sp => sp.Parca)
               .WithMany(p => p.ServisKullanimlari)
               .HasForeignKey(sp => sp.ParcaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(sp => sp.ToplamTutar);
    }
}
