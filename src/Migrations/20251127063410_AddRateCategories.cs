using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddRateCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RateCategoryId",
                table: "RoomRates",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RateCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ForType = table.Column<int>(type: "INTEGER", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateCategories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RateCategories",
                columns: new[] { "Id", "Capacity", "Code", "Description", "ForType", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, null, "ECO", null, 1, true, "Economy Class", 1 },
                    { 2, null, "PRM", null, 1, true, "Premium Economy", 2 },
                    { 3, null, "BUS", null, 1, true, "Business Class", 3 },
                    { 4, null, "FST", null, 1, true, "First Class", 4 },
                    { 5, null, "ADT", "12+ years", 2, true, "Adult", 1 },
                    { 6, null, "CHD", "2-11 years", 2, true, "Child", 2 },
                    { 7, null, "INF", "0-2 years", 2, true, "Infant", 3 },
                    { 8, null, "SNR", "60+ years", 2, true, "Senior", 4 },
                    { 9, null, "PVT", "Exclusive private tour", 2, true, "Private Tour", 5 },
                    { 10, 3, "SDN", "Standard sedan car", 3, true, "Sedan", 1 },
                    { 11, 5, "SUV", "Sport utility vehicle", 3, true, "SUV", 2 },
                    { 12, 7, "VAN", "Passenger van", 3, true, "Van", 3 },
                    { 13, 14, "MNB", "Mini coach", 3, true, "Minibus", 4 },
                    { 14, 45, "BUS", "Full-size coach bus", 3, true, "Coach", 5 },
                    { 15, 3, "LUX", "Premium luxury vehicle", 3, true, "Luxury", 6 },
                    { 16, null, "STD", "Normal processing (5-7 days)", 4, true, "Standard", 1 },
                    { 17, null, "EXP", "Fast processing (2-3 days)", 4, true, "Express", 2 },
                    { 18, null, "URG", "Rush processing (24-48 hours)", 4, true, "Urgent", 3 },
                    { 19, null, "VIP", "Premium concierge service", 4, true, "VIP Service", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_RateCategoryId",
                table: "RoomRates",
                column: "RateCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_RateCategories_ForType_Code",
                table: "RateCategories",
                columns: new[] { "ForType", "Code" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomRates_RateCategories_RateCategoryId",
                table: "RoomRates",
                column: "RateCategoryId",
                principalTable: "RateCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomRates_RateCategories_RateCategoryId",
                table: "RoomRates");

            migrationBuilder.DropTable(
                name: "RateCategories");

            migrationBuilder.DropIndex(
                name: "IX_RoomRates_RateCategoryId",
                table: "RoomRates");

            migrationBuilder.DropColumn(
                name: "RateCategoryId",
                table: "RoomRates");
        }
    }
}
