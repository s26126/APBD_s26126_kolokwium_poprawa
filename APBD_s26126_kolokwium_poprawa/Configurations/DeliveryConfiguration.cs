using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_s26126_kolokwium_poprawa.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Date).HasColumnType("datetime");
        
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Deliveries)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Driver)
            .WithMany(x => x.Deliveries)
            .HasForeignKey(x => x.DriverId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("Delivery");

    }
}