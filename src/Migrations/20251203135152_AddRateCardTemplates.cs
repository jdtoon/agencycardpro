using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddRateCardTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RateCardTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ForType = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SeasonsJson = table.Column<string>(type: "TEXT", nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateCardTemplates", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RateCardTemplates",
                columns: new[] { "Id", "CreatedAt", "Description", "ForType", "IsSystem", "Name", "SeasonsJson" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Peak, High, Shoulder, and Low seasons - typical for most hotels", 0, true, "4-Season Standard", "[\r\n    {\"name\":\"Peak Season\",\"monthStart\":12,\"dayStart\":15,\"monthEnd\":1,\"dayEnd\":10,\"sortOrder\":1,\"notes\":\"Christmas/New Year period\"},\r\n    {\"name\":\"High Season\",\"monthStart\":6,\"dayStart\":15,\"monthEnd\":8,\"dayEnd\":31,\"sortOrder\":2,\"notes\":\"Winter peak (Southern Hemisphere)\"},\r\n    {\"name\":\"Shoulder Season\",\"monthStart\":9,\"dayStart\":1,\"monthEnd\":11,\"dayEnd\":30,\"sortOrder\":3,\"notes\":\"Moderate demand period\"},\r\n    {\"name\":\"Low Season\",\"monthStart\":2,\"dayStart\":1,\"monthEnd\":5,\"dayEnd\":31,\"sortOrder\":4,\"notes\":\"Off-peak rates\"}\r\n]" },
                    { 2, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Peak and Regular seasons - for resorts with simple pricing", 0, true, "2-Season Simple", "[\r\n    {\"name\":\"Peak Season\",\"monthStart\":12,\"dayStart\":1,\"monthEnd\":2,\"dayEnd\":28,\"sortOrder\":1,\"notes\":\"High demand period\"},\r\n    {\"name\":\"Regular Season\",\"monthStart\":3,\"dayStart\":1,\"monthEnd\":11,\"dayEnd\":30,\"sortOrder\":2,\"notes\":\"Standard rates\"}\r\n]" },
                    { 3, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Single rate all year - for properties with static pricing", 0, true, "Year-Round Fixed", "[\r\n    {\"name\":\"Standard Rate\",\"monthStart\":1,\"dayStart\":1,\"monthEnd\":12,\"dayEnd\":31,\"sortOrder\":1,\"notes\":\"Fixed rate throughout the year\"}\r\n]" },
                    { 4, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Green, Shoulder, High, Peak, and Festive - typical for African lodges", 0, true, "Safari Lodge (5-Season)", "[\r\n    {\"name\":\"Festive Season\",\"monthStart\":12,\"dayStart\":20,\"monthEnd\":1,\"dayEnd\":5,\"sortOrder\":1,\"notes\":\"Christmas & New Year premium\"},\r\n    {\"name\":\"Peak Season\",\"monthStart\":7,\"dayStart\":1,\"monthEnd\":10,\"dayEnd\":31,\"sortOrder\":2,\"notes\":\"Dry season - best wildlife viewing\"},\r\n    {\"name\":\"High Season\",\"monthStart\":6,\"dayStart\":1,\"monthEnd\":6,\"dayEnd\":30,\"sortOrder\":3,\"notes\":\"Early dry season\"},\r\n    {\"name\":\"Shoulder Season\",\"monthStart\":11,\"dayStart\":1,\"monthEnd\":12,\"dayEnd\":19,\"sortOrder\":4,\"notes\":\"Transition period\"},\r\n    {\"name\":\"Green Season\",\"monthStart\":1,\"dayStart\":6,\"monthEnd\":5,\"dayEnd\":31,\"sortOrder\":5,\"notes\":\"Rainy season - lower rates\"}\r\n]" },
                    { 5, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Economy, Business, and First Class tiers", 1, true, "3-Class Airline", "[\r\n    {\"name\":\"Economy Class\",\"sortOrder\":1},\r\n    {\"name\":\"Business Class\",\"sortOrder\":2},\r\n    {\"name\":\"First Class\",\"sortOrder\":3}\r\n]" },
                    { 6, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Economy only with fare types", 1, true, "Budget Airline", "[\r\n    {\"name\":\"Basic Economy\",\"sortOrder\":1,\"notes\":\"No baggage, no changes\"},\r\n    {\"name\":\"Standard Economy\",\"sortOrder\":2,\"notes\":\"Includes baggage\"},\r\n    {\"name\":\"Flex Economy\",\"sortOrder\":3,\"notes\":\"Changeable/refundable\"}\r\n]" },
                    { 7, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard adult and child rates", 2, true, "Adult/Child Pricing", "[\r\n    {\"name\":\"Adult\",\"sortOrder\":1,\"notes\":\"12+ years\"},\r\n    {\"name\":\"Child\",\"sortOrder\":2,\"notes\":\"2-11 years\"},\r\n    {\"name\":\"Infant\",\"sortOrder\":3,\"notes\":\"0-2 years (usually free)\"}\r\n]" },
                    { 8, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Shared group vs private tour options", 2, true, "Group Tour Pricing", "[\r\n    {\"name\":\"Shared Group - Adult\",\"sortOrder\":1},\r\n    {\"name\":\"Shared Group - Child\",\"sortOrder\":2},\r\n    {\"name\":\"Private Tour (per person)\",\"sortOrder\":3},\r\n    {\"name\":\"Private Tour (per vehicle)\",\"sortOrder\":4}\r\n]" },
                    { 9, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard vehicle types from sedan to coach", 3, true, "Vehicle Fleet", "[\r\n    {\"name\":\"Sedan (1-3 pax)\",\"sortOrder\":1},\r\n    {\"name\":\"SUV (1-5 pax)\",\"sortOrder\":2},\r\n    {\"name\":\"Van (1-7 pax)\",\"sortOrder\":3},\r\n    {\"name\":\"Minibus (8-14 pax)\",\"sortOrder\":4},\r\n    {\"name\":\"Coach (15-45 pax)\",\"sortOrder\":5}\r\n]" },
                    { 10, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Premium and luxury vehicle options", 3, true, "Luxury Transfers", "[\r\n    {\"name\":\"Executive Sedan\",\"sortOrder\":1,\"notes\":\"Mercedes E-Class or similar\"},\r\n    {\"name\":\"Luxury SUV\",\"sortOrder\":2,\"notes\":\"Range Rover or similar\"},\r\n    {\"name\":\"VIP Van\",\"sortOrder\":3,\"notes\":\"Mercedes V-Class or similar\"},\r\n    {\"name\":\"Limousine\",\"sortOrder\":4,\"notes\":\"Stretch limo\"}\r\n]" },
                    { 11, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard, Express, and Urgent processing tiers", 4, true, "Visa Processing", "[\r\n    {\"name\":\"Standard Processing\",\"sortOrder\":1,\"notes\":\"5-7 working days\"},\r\n    {\"name\":\"Express Processing\",\"sortOrder\":2,\"notes\":\"2-3 working days\"},\r\n    {\"name\":\"Urgent Processing\",\"sortOrder\":3,\"notes\":\"24-48 hours\"}\r\n]" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RateCardTemplates");
        }
    }
}
