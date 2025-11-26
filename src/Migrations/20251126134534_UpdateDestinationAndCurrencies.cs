using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDestinationAndCurrencies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Destinations",
                newName: "Region");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "Destinations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryName",
                table: "Destinations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Name", "Symbol" },
                values: new object[] { "ZAR", "South African Rand", "R" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "USD", 0.055m, "US Dollar", "$" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "EUR", 0.051m, "Euro", "€" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "GBP", 0.044m, "British Pound", "£" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "SAR", 0.21m, "Saudi Riyal", "﷼" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "AED", 0.20m, "UAE Dirham", "د.إ" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "INR", 4.6m, "Indian Rupee", "₹" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "PKR", 15.3m, "Pakistani Rupee", "₨" });

            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Code", "DefaultMarkup", "ExchangeRate", "IsActive", "IsBaseCurrency", "LastApiUpdate", "LastManualUpdate", "Name", "RoundingRule", "Symbol" },
                values: new object[] { 9, "EGP", 0m, 1.7m, true, false, null, null, "Egyptian Pound", 0, "E£" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "CountryName",
                table: "Destinations");

            migrationBuilder.RenameColumn(
                name: "Region",
                table: "Destinations",
                newName: "Country");

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Name", "Symbol" },
                values: new object[] { "USD", "US Dollar", "$" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "EUR", 0.92m, "Euro", "€" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "GBP", 0.79m, "British Pound", "£" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "SAR", 3.75m, "Saudi Riyal", "﷼" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "AED", 3.67m, "UAE Dirham", "د.إ" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "INR", 83.5m, "Indian Rupee", "₹" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "PKR", 278m, "Pakistani Rupee", "₨" });

            migrationBuilder.UpdateData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "ExchangeRate", "Name", "Symbol" },
                values: new object[] { "EGP", 30.9m, "Egyptian Pound", "E£" });
        }
    }
}
