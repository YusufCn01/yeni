using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class StokGrupConfig : IEntityTypeConfiguration<StokGrup>
    {
        public void Configure(EntityTypeBuilder<StokGrup> builder)
        {
            builder.ToTable("StokGruplari");

            builder.HasKey(x => x.GrupID);

            builder.Property(x => x.GrupAdi)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
