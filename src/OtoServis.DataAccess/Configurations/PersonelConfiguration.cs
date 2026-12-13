using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities.Personeller;

namespace OtoServis.DataAccess.Configurations;

/// <summary>
/// Kalıtım hiyerarşisi tek tabloda tutulur (TPH: Table-Per-Hierarchy).
/// "PersonelTuru" kolonu, satırın Usta mı Danışman mı olduğunu belirtir.
/// </summary>
public class PersonelConfiguration : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.ToTable("Personeller");

        builder.HasDiscriminator<string>("PersonelTuru")
               .HasValue<Usta>("Usta")
               .HasValue<ServisDanismani>("Danisman");

        builder.Property("PersonelTuru").HasMaxLength(20);

        builder.Property(p => p.Ad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Telefon).IsRequired().HasMaxLength(20);

        builder.Ignore(p => p.AdSoyad);
    }
}

public class UstaConfiguration : IEntityTypeConfiguration<Usta>
{
    public void Configure(EntityTypeBuilder<Usta> builder)
    {
        builder.Property(u => u.UzmanlikAlani).HasMaxLength(50);
    }
}
