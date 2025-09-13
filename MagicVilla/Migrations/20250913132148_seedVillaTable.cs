using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MagicVilla_API.Migrations
{
    /// <inheritdoc />
    public partial class seedVillaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TableVilla",
                columns: new[] { "Id", "Amenity", "CreatedAt", "Details", "ImageUrl", "Name", "Occupancy", "Rate", "Sqft", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Level 8", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Its a Great Stay for Couple who wants to experience that royalty in the land of Rajasthan", "", "Royal Villa", 5, 2000.0, 500, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Level 10", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luxurious beachfront villa perfect for families seeking tranquil coastal getaway with stunning sunset views", "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800", "Ocean Breeze Villa", 8, 3500.0, 750, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Level 7", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy hillside villa offering panoramic mountain views and perfect for adventure enthusiasts and nature lovers", "https://images.unsplash.com/photo-1520637836862-4d197d17c47a?w=800", "Mountain Peak Retreat", 6, 2800.0, 650, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Level 12", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Traditional Indian architecture villa featuring authentic cultural experience with modern luxury amenities", "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800", "Heritage Palace Villa", 10, 4200.0, 900, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Level 6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Serene villa surrounded by lush gardens and fruit orchards, ideal for peaceful family vacations", "https://images.unsplash.com/photo-1449824913935-59a10b8d2000?w=800", "Garden Paradise Villa", 7, 2200.0, 600, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Level 15", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Contemporary designed villa with smart home features and premium facilities for tech-savvy travelers", "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800", "Modern Luxury Villa", 4, 5000.0, 800, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Level 9", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Romantic lakefront villa offering private dock access and water sports activities for couples and small groups", "https://images.unsplash.com/photo-1558618666-fcd25c4cd6c4?w=800", "Lakeside Charm Villa", 5, 3200.0, 550, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Level 5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unique desert villa providing authentic Rajasthani hospitality with camel safari arrangements", "https://images.unsplash.com/photo-1469474968028-56623f02e42e?w=800", "Desert Oasis Villa", 6, 1800.0, 450, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Level 8", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eco-friendly treehouse villa nestled in dense forest offering wildlife viewing and nature walks", "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=800", "Forest Canopy Villa", 4, 2500.0, 400, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Level 11", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spacious farmhouse villa with organic gardens and traditional cooking experiences for large families", "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800", "Countryside Manor Villa", 12, 3800.0, 1000, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Level 13", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Boutique villa perched on hilltop offering spectacular valley views and wine tasting experiences", "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800", "Sunset Valley Villa", 3, 4500.0, 350, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
