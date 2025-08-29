using ChoperApi.Entites;
using Microsoft.EntityFrameworkCore;

namespace ChoperApi.Data.Context;

public class BaseContext : DbContext
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Sales> Sales { get; set; }

    public BaseContext(DbContextOptions<BaseContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasKey(client => client.Id);
        modelBuilder.Entity<Product>().HasKey(product => product.Id);
        modelBuilder.Entity<Sales>().HasKey(sales => sales.Id);
        modelBuilder.Entity<Sales>().HasOne(sales => sales.Product)
            .WithMany(prod=>prod.Sales)
            .HasForeignKey(sale=>sale.ProductId);
        
        modelBuilder.Entity<Sales>()
            .HasOne(sales => sales.Client)
            .WithMany(client => client.Sales)
            .HasForeignKey(sale=>sale.Id);
    }
}