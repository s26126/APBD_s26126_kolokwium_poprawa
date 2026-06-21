using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_s26126_kolokwium_poprawa.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {

        builder.HasKey(x => x.Id);
        builder.Property(x => x.FirstName).HasColumnType("nvarchar(100)");
        builder.Property(x => x.LastName).HasColumnType("nvarchar(100)");
        builder.Property(x => x.DateOfBirth).HasColumnType("datetime");

        builder.ToTable("Customer");

        builder.HasData(new List<Customer>
        {
            new Customer() {Id = 1, FirstName = "Jan", LastName = "Kowalski", DateOfBirth = DateTime.Now},
            new Customer() { Id = 2, FirstName = "Anna", LastName = "Nowak", DateOfBirth = DateTime.Now}
        });
    }
}
