using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddRateCardRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RateCardActivationMode",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RateCardAutoArchiveExpired",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RateCardOverlapHandling",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RateCardRequireValidityDates",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RateCardActivationMode", "RateCardAutoArchiveExpired", "RateCardOverlapHandling", "RateCardRequireValidityDates" },
                values: new object[] { 0, false, 0, false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RateCardActivationMode",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "RateCardAutoArchiveExpired",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "RateCardOverlapHandling",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "RateCardRequireValidityDates",
                table: "AgencySettings");
        }
    }
}
