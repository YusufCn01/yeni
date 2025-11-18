using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class StokBarkodConfig : IEntityTypeConfiguration<StokBarkod>
    {
        public void Configure(EntityTypeBuilder<StokBarkod> builder)
        {
            builder.ToTable("StokBarkodlari");

            builder.HasKey(x => x.BarkodID);

            builder.Property(x => x.Barkod)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(x => x.StokKarti)
                .WithMany(x => x.Barkodlar)
                .HasForeignKey(x => x.StokID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
