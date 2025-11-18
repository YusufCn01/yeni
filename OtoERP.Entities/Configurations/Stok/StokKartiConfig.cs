using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class StokKartiConfig : IEntityTypeConfiguration<StokKarti>
    {
        public void Configure(EntityTypeBuilder<StokKarti> builder)
        {
            builder.ToTable("StokKartlari");

            builder.HasKey(x => x.StokID);

            builder.Property(x => x.StokAdi)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.BirimID)
                .IsRequired();

            builder.HasOne(x => x.Marka)
                .WithMany()
                .HasForeignKey(x => x.MarkaID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Kategori)
                .WithMany()
                .HasForeignKey(x => x.KategoriID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.StokGrup)
                .WithMany()
                .HasForeignKey(x => x.GrupID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
