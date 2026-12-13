using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class ParcaConfiguration : IEntityTypeConfiguration<Parca>
{
    public void Configure(EntityTypeBuilder<Parca> builder)
    {
        builder.ToTable("Parcalar");

        builder.Property(p => p.ParcaKodu).IsRequired().HasMaxLength(30);
        builder.HasIndex(p => p.ParcaKodu).IsUnique();

        builder.Property(p => p.Ad).IsRequired().HasMaxLength(100);
        builder.Property(p => p.BirimFiyat).HasPrecision(18, 2);
    }
}
