using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_s26126_kolokwium_poprawa.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasColumnType("nvarchar(100)");
        builder.Property(x => x.price).HasColumnType("decimal(18,2)");
        
        builder.ToTable("Product");
        
        

    }
}