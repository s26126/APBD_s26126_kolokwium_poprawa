using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_s26126_kolokwium_poprawa.Configurations;

public class ProductDeliveryConfiguration : IEntityTypeConfiguration<ProductDelivery>
{
    public void Configure(EntityTypeBuilder<ProductDelivery> builder)
    {
        builder.HasKey(x => new {x.ProductId, x.DeliveryId});
        
        builder.HasOne(x=> x.Product)
            .WithMany(x => x.ProductDeliveries)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x=> x.Delivery)
            .WithMany(x => x.ProductDeliveries)
            .HasForeignKey(x => x.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("Product_Delivery");
    }
}