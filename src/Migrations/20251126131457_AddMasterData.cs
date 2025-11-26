using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "RoomRates");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "RoomRates",
                newName: "WeekdayRate");

            migrationBuilder.RenameColumn(
                name: "Currency",
                table: "RateCards",
                newName: "UpdatedAt");

            migrationBuilder.AddColumn<int>(
                name: "MealPlanId",
                table: "RoomRates",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomTypeId",
                table: "RoomRates",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "WeekendRate",
                table: "RoomRates",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "RateSeasons",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "RateSeasons",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ContractCurrency",
                table: "RateCards",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "RateCards",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DefaultMealPlanId",
                table: "RateCards",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RateCards",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ValidFrom",
                table: "RateCards",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ValidTo",
                table: "RateCards",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "InventoryItems",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DestinationId",
                table: "InventoryItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "InventoryItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "InventoryItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Symbol = table.Column<string>(type: "TEXT", nullable: true),
                    ExchangeRate = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    DefaultMarkup = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    RoundingRule = table.Column<int>(type: "INTEGER", nullable: false),
                    IsBaseCurrency = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastApiUpdate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastManualUpdate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Destinations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: true),
                    CoverImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destinations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ContactName = table.Column<string>(type: "TEXT", nullable: true),
                    ContactEmail = table.Column<string>(type: "TEXT", nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Code", "DefaultMarkup", "ExchangeRate", "IsActive", "IsBaseCurrency", "LastApiUpdate", "LastManualUpdate", "Name", "RoundingRule", "Symbol" },
                values: new object[,]
                {
                    { 1, "USD", 0m, 1m, true, true, null, null, "US Dollar", 0, "$" },
                    { 2, "EUR", 0m, 0.92m, true, false, null, null, "Euro", 0, "€" },
                    { 3, "GBP", 0m, 0.79m, true, false, null, null, "British Pound", 0, "£" },
                    { 4, "SAR", 0m, 3.75m, true, false, null, null, "Saudi Riyal", 0, "﷼" },
                    { 5, "AED", 0m, 3.67m, true, false, null, null, "UAE Dirham", 0, "د.إ" },
                    { 6, "INR", 0m, 83.5m, true, false, null, null, "Indian Rupee", 0, "₹" },
                    { 7, "PKR", 0m, 278m, true, false, null, null, "Pakistani Rupee", 0, "₨" },
                    { 8, "EGP", 0m, 30.9m, true, false, null, null, "Egyptian Pound", 0, "E£" }
                });

            migrationBuilder.InsertData(
                table: "MealPlans",
                columns: new[] { "Id", "Code", "Description", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "RO", "No meals included", true, "Room Only", 1 },
                    { 2, "BB", "Breakfast included", true, "Bed & Breakfast", 2 },
                    { 3, "HB", "Breakfast and dinner included", true, "Half Board", 3 },
                    { 4, "FB", "All meals included", true, "Full Board", 4 },
                    { 5, "AI", "All meals, snacks, and beverages included", true, "All Inclusive", 5 }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Description", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, null, true, "Single Room", 1 },
                    { 2, null, true, "Double Room", 2 },
                    { 3, null, true, "Twin Room", 3 },
                    { 4, null, true, "Triple Room", 4 },
                    { 5, null, true, "Quad Room", 5 },
                    { 6, null, true, "Suite", 6 },
                    { 7, null, true, "Family Room", 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_MealPlanId",
                table: "RoomRates",
                column: "MealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_RoomTypeId",
                table: "RoomRates",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RateCards_DefaultMealPlanId",
                table: "RateCards",
                column: "DefaultMealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_DestinationId",
                table: "InventoryItems",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_SupplierId",
                table: "InventoryItems",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code",
                table: "Currencies",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_Name",
                table: "Destinations",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlans_Code",
                table: "MealPlans",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_Name",
                table: "RoomTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_Name",
                table: "Suppliers",
                column: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_Destinations_DestinationId",
                table: "InventoryItems",
                column: "DestinationId",
                principalTable: "Destinations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_Suppliers_SupplierId",
                table: "InventoryItems",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RateCards_MealPlans_DefaultMealPlanId",
                table: "RateCards",
                column: "DefaultMealPlanId",
                principalTable: "MealPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomRates_MealPlans_MealPlanId",
                table: "RoomRates",
                column: "MealPlanId",
                principalTable: "MealPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomRates_RoomTypes_RoomTypeId",
                table: "RoomRates",
                column: "RoomTypeId",
                principalTable: "RoomTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_Destinations_DestinationId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_Suppliers_SupplierId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RateCards_MealPlans_DefaultMealPlanId",
                table: "RateCards");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomRates_MealPlans_MealPlanId",
                table: "RoomRates");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomRates_RoomTypes_RoomTypeId",
                table: "RoomRates");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropTable(
                name: "Destinations");

            migrationBuilder.DropTable(
                name: "MealPlans");

            migrationBuilder.DropTable(
                name: "RoomTypes");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_RoomRates_MealPlanId",
                table: "RoomRates");

            migrationBuilder.DropIndex(
                name: "IX_RoomRates_RoomTypeId",
                table: "RoomRates");

            migrationBuilder.DropIndex(
                name: "IX_RateCards_DefaultMealPlanId",
                table: "RateCards");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_DestinationId",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_SupplierId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "MealPlanId",
                table: "RoomRates");

            migrationBuilder.DropColumn(
                name: "RoomTypeId",
                table: "RoomRates");

            migrationBuilder.DropColumn(
                name: "WeekendRate",
                table: "RoomRates");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "RateSeasons");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "RateSeasons");

            migrationBuilder.DropColumn(
                name: "ContractCurrency",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "DefaultMealPlanId",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                table: "RateCards");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "DestinationId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "InventoryItems");

            migrationBuilder.RenameColumn(
                name: "WeekdayRate",
                table: "RoomRates",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "RateCards",
                newName: "Currency");

            migrationBuilder.AddColumn<string>(
                name: "RoomType",
                table: "RoomRates",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
