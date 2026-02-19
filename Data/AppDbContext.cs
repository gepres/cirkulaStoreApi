using CirkulaStoresApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CirkulaStoresApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Store> Stores => Set<Store>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data inicial
        modelBuilder.Entity<Store>().HasData(
            new Store
            {
                Id = 1,
                Name = "Tienda Centro",
                BannerUrl = "https://via.placeholder.com/800x200?text=Tienda+Centro",
                Latitude = -34.6037,
                Longitude = -58.3816,
                OpenTime = "09:00",
                CloseTime = "19:00"
            },
            new Store
            {
                Id = 2,
                Name = "Tienda Norte",
                BannerUrl = "https://via.placeholder.com/800x200?text=Tienda+Norte",
                Latitude = -34.5500,
                Longitude = -58.4500,
                OpenTime = "10:00",
                CloseTime = "20:30"
            },
            new Store
            {
                Id = 3,
                Name = "Tienda Sur",
                BannerUrl = "https://via.placeholder.com/800x200?text=Tienda+Sur",
                Latitude = -34.6700,
                Longitude = -58.3600,
                OpenTime = "08:00",
                CloseTime = "18:00"
            }
        );
    }
}
