using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class StokHareketConfig : IEntityTypeConfiguration<StokHareket>
    {
        public void Configure(EntityTypeBuilder<StokHareket> builder)
        {
            builder.ToTable("StokHareketleri");

            builder.HasKey(x => x.HareketID);

            builder.HasOne(x => x.StokKarti)
                .WithMany(x => x.Hareketler)
                .HasForeignKey(x => x.StokID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
