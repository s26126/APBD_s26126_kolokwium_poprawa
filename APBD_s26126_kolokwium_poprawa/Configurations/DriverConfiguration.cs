using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_s26126_kolokwium_poprawa.Configurations;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FirstName).HasColumnType("nvarchar(100)");
        builder.Property(x => x.LastName).HasColumnType("nvarchar(100)");
        builder.Property(x => x.LicenseNumber).HasColumnType("nvarchar(17)");

        builder.ToTable("Driver");
        
    }
}