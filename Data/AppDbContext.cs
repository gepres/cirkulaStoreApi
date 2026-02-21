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
                BannerUrl = "https://placehold.co/800x200/png?text=Tienda+Centro",
                Latitude = -12.0742,
                Longitude = -77.0625,
                OpenTime = "09:00",
                CloseTime = "19:00"
            },
            new Store
            {
                Id = 2,
                Name = "Tienda Norte",
                BannerUrl = "https://placehold.co/800x200/png?text=Tienda+Norte",
                Latitude = -12.0700,
                Longitude = -77.0490,
                OpenTime = "10:00",
                CloseTime = "20:30"
            },
            new Store
            {
                Id = 3,
                Name = "Tienda Sur",
                BannerUrl = "https://placehold.co/800x200/png?text=Tienda+Sur",
                Latitude = -12.0800,
                Longitude = -77.0640,
                OpenTime = "08:00",
                CloseTime = "18:00"
            }
        );
    }
}
