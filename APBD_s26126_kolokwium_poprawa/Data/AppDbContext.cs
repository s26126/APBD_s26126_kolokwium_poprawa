using APBD_s26126_kolokwium_poprawa.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_s26126_kolokwium_poprawa.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set ; }
    public DbSet<Customer> Customers { get; set ; }
    public DbSet<Driver> Drivers { get; set ; }
    public DbSet<Delivery> Deliveries { get; set ; }
    public DbSet<ProductDelivery> ProductDeliveries { get; set ; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        
        base.OnModelCreating(modelBuilder);
        
        
        
    }
}