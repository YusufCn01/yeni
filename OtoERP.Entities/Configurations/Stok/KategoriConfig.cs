using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class KategoriConfig : IEntityTypeConfiguration<Kategori>
    {
        public void Configure(EntityTypeBuilder<Kategori> builder)
        {
            builder.ToTable("Kategoriler");

            builder.HasKey(x => x.KategoriID);

            builder.Property(x => x.KategoriAdi)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
