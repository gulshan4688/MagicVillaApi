using MagicVilla_API.Models;
using Microsoft.EntityFrameworkCore;

namespace MagicVilla_API.Data {
    public class ApplicationDbContext : DbContext{
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {
            
        }
        public DbSet<Villa> TableVilla { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Villa>().HasData(
                new Villa()
                {
                    Id = 1,
                    Name = "Royal Villa",
                    Details = "Its a Great Stay for Couple who wants to experience that royalty in the land of Rajasthan",
                    ImageUrl = "",
                    Occupancy = 5,
                    Sqft = 500,
                    Rate = 2000,
                    Amenity = "Level 8",
                    CreatedAt = DateTime.Now
                },
                new Villa()
                {
                    Id = 2,
                    Name = "Ocean Breeze Villa",
                    Details = "Luxurious beachfront villa perfect for families seeking tranquil coastal getaway with stunning sunset views",
                    ImageUrl = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800",
                    Occupancy = 8,
                    Sqft = 750,
                    Rate = 3500,
                    Amenity = "Level 10",
                    CreatedAt = DateTime.Now
                },
                new Villa()
                {
                    Id = 3,
                    Name = "Mountain Peak Retreat",
                    Details = "Cozy hillside villa offering panoramic mountain views and perfect for adventure enthusiasts and nature lovers",
                    ImageUrl = "https://images.unsplash.com/photo-1520637836862-4d197d17c47a?w=800",
                    Occupancy = 6,
                    Sqft = 650,
                    Rate = 2800,
                    Amenity = "Level 7",
                    CreatedAt = DateTime.Now
                },
                new Villa()
                {
                    Id = 4,
                    Name = "Heritage Palace Villa",
                    Details = "Traditional Indian architecture villa featuring authentic cultural experience with modern luxury amenities",
                    ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800",
                    Occupancy = 10,
                    Sqft = 900,
                    Rate = 4200,
                    Amenity = "Level 12",
                    CreatedAt = DateTime.Now
                },
                new Villa()
                {
                    Id = 5,
                    Name = "Garden Paradise Villa",
                    Details = "Serene villa surrounded by lush gardens and fruit orchards, ideal for peaceful family vacations",
                    ImageUrl = "https://images.unsplash.com/photo-1449824913935-59a10b8d2000?w=800",
                    Occupancy = 7,
                    Sqft = 600,
                    Amenity="Level 2",
                    Rate = 2200,
                    CreatedAt= DateTime.Now
                }

            );
        }
            
    }
}
