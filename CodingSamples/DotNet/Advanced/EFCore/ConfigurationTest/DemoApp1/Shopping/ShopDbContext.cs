using Microsoft.EntityFrameworkCore;

namespace DemoApp.Shopping;

public class ShopDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Counter> Counters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=iitdac.met.edu;Database=appdb;User Id=dac;Password=metiit;Trust Server Certificate=True");
    }
}