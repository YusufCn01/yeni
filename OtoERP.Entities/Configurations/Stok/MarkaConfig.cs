using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoERP.Entities.Stok;

namespace OtoERP.Entities.Configurations.Stok
{
    public class MarkaConfig : IEntityTypeConfiguration<Marka>
    {
        public void Configure(EntityTypeBuilder<Marka> builder)
        {
            builder.ToTable("Markalar");

            builder.HasKey(x => x.MarkaID);

            builder.Property(x => x.MarkaAdi)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
