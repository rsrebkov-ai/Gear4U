using Gear4U.Models;
using Microsoft.EntityFrameworkCore;

namespace Gear4U.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GearItem> GearItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GearItem>().HasData(
                new GearItem
                {
                    Id = 1,
                    Name = "Fender Stratocaster",
                    Category = "Electric Guitar",
                    Price = 799.00m,
                    Description = "A classic electric guitar with bright tone and legendary style.",
                    Brand = "Fender",
                    SellerName = "Gear 4 U",
                    Condition = "New",
                    ImageUrl = "/images/products/stratocaster.jpg",
                    IsStoreListing = true
                },
                new GearItem
                {
                    Id = 2,
                    Name = "Gibson Les Paul",
                    Category = "Electric Guitar",
                    Price = 1199.00m,
                    Description = "Warm tone, strong sustain, and a timeless rock feel.",
                    Brand = "Gibson",
                    SellerName = "Gear 4 U",
                    Condition = "New",
                    ImageUrl = "/images/products/lespaul.jpg",
                    IsStoreListing = true
                },
                new GearItem
                {
                    Id = 3,
                    Name = "Marshall MG15",
                    Category = "Amplifier",
                    Price = 180.00m,
                    Description = "A compact practice amp with strong sound for daily use.",
                    Brand = "Marshall",
                    SellerName = "Gear 4 U",
                    Condition = "New",
                    ImageUrl = "/images/products/marshall-mg15.jpg",
                    IsStoreListing = true
                },
                new GearItem
                {
                    Id = 4,
                    Name = "Boss DS-1",
                    Category = "Effect Pedal",
                    Price = 65.00m,
                    Description = "One of the most famous distortion pedals ever made.",
                    Brand = "Boss",
                    SellerName = "Gear 4 U",
                    Condition = "New",
                    ImageUrl = "/images/products/boss-ds1.jpg",
                    IsStoreListing = true
                }
            );
        }
    }
}