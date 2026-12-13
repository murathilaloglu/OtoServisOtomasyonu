using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class ServisIslemConfiguration : IEntityTypeConfiguration<ServisIslem>
{
    public void Configure(EntityTypeBuilder<ServisIslem> builder)
    {
        builder.ToTable("ServisIslemleri");

        builder.Property(i => i.Aciklama).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Ucret).HasPrecision(18, 2);

        // İşlemler servis kaydının parçasıdır: kayıt silinirse işlemleri de silinir (Cascade).
        builder.HasOne(i => i.ServisKaydi)
               .WithMany(s => s.Islemler)
               .HasForeignKey(i => i.ServisKaydiId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
