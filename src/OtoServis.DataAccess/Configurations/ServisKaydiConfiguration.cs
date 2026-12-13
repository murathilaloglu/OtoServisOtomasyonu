using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities;

namespace OtoServis.DataAccess.Configurations;

public class ServisKaydiConfiguration : IEntityTypeConfiguration<ServisKaydi>
{
    public void Configure(EntityTypeBuilder<ServisKaydi> builder)
    {
        builder.ToTable("ServisKayitlari");

        builder.Property(s => s.SikayetMetni).IsRequired().HasMaxLength(1000);
        // AiOnTeshis uzunluk sınırı olmadan nvarchar(max) olarak kalır.

        builder.HasOne(s => s.Arac)
               .WithMany(a => a.ServisKayitlari)
               .HasForeignKey(s => s.AracId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Danisman)
               .WithMany(d => d.AcilanServisler)
               .HasForeignKey(s => s.DanismanId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Usta)
               .WithMany(u => u.UstlenilenServisler)
               .HasForeignKey(s => s.UstaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(s => s.IscilikToplami);
        builder.Ignore(s => s.ParcaToplami);
        builder.Ignore(s => s.GenelToplam);
    }
}
