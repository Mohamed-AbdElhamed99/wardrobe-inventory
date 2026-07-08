using Microsoft.EntityFrameworkCore;
using WardrobeInventory.Models;

namespace WardrobeInventory.Data;

public class WardrobeDbContext : DbContext
{
    public WardrobeDbContext(DbContextOptions<WardrobeDbContext> options) : base(options)
    { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Clothes> Clothes => Set<Clothes>();
    public DbSet<OutfitLog> OutfitLogs => Set<OutfitLog>();
    public DbSet<OutfitLogClothes> OutfitLogClothes => Set<OutfitLogClothes>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Clothes>()
            .HasOne(c => c.Category)
            .WithMany(cat => cat.Clothes)
            .HasForeignKey(c => c.CategoryId);

        modelBuilder.Entity<OutfitLogClothes>()
            .HasOne(olc => olc.OutfitLog)
            .WithMany(ol => ol.OutfitLogClothes)
            .HasForeignKey(olc => olc.OutfitLogId);

        modelBuilder.Entity<OutfitLogClothes>()
            .HasOne(olc => olc.Clothes)
            .WithMany(c => c.OutfitLogClothes)
            .HasForeignKey(olc => olc.ClothesId);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }
}
