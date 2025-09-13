using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MagicVilla_API.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 13, 19, 2, 38, 292, DateTimeKind.Local).AddTicks(4411));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 13, 19, 2, 38, 292, DateTimeKind.Local).AddTicks(4426));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 13, 19, 2, 38, 292, DateTimeKind.Local).AddTicks(4428));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 13, 19, 2, 38, 292, DateTimeKind.Local).AddTicks(4430));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amenity", "CreatedAt" },
                values: new object[] { "Level 2", new DateTime(2025, 9, 13, 19, 2, 38, 292, DateTimeKind.Local).AddTicks(4432) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "TableVilla",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amenity", "CreatedAt" },
                values: new object[] { "Level 6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "TableVilla",
                columns: new[] { "Id", "Amenity", "CreatedAt", "Details", "ImageUrl", "Name", "Occupancy", "Rate", "Sqft", "UpdatedAt" },
                values: new object[,]
                {
                    { 6, "Level 15", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Contemporary designed villa with smart home features and premium facilities for tech-savvy travelers", "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800", "Modern Luxury Villa", 4, 5000.0, 800, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Level 9", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Romantic lakefront villa offering private dock access and water sports activities for couples and small groups", "https://images.unsplash.com/photo-1558618666-fcd25c4cd6c4?w=800", "Lakeside Charm Villa", 5, 3200.0, 550, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Level 5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unique desert villa providing authentic Rajasthani hospitality with camel safari arrangements", "https://images.unsplash.com/photo-1469474968028-56623f02e42e?w=800", "Desert Oasis Villa", 6, 1800.0, 450, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Level 8", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eco-friendly treehouse villa nestled in dense forest offering wildlife viewing and nature walks", "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=800", "Forest Canopy Villa", 4, 2500.0, 400, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Level 11", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spacious farmhouse villa with organic gardens and traditional cooking experiences for large families", "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800", "Countryside Manor Villa", 12, 3800.0, 1000, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Level 13", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Boutique villa perched on hilltop offering spectacular valley views and wine tasting experiences", "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800", "Sunset Valley Villa", 3, 4500.0, 350, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }
    }
}
