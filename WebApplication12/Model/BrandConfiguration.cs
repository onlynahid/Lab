using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApplication12.Model
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
           builder.HasKey(b => b.Id);
              builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
              builder.Property(b => b.Country).IsRequired().HasMaxLength(100);
                builder.HasMany(b => b.models).WithOne(m => m.Brand).HasForeignKey(m => m.BrandId);

        }
    }
}
