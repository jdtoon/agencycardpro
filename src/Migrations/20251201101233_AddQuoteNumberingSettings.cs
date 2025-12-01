using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddQuoteNumberingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NextQuoteSequence",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "QuoteNumberFormat",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "QuotePrefix",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "QuoteResetSequenceYearly",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "QuoteSequenceLastResetYear",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NextQuoteSequence", "QuoteNumberFormat", "QuotePrefix", "QuoteResetSequenceYearly", "QuoteSequenceLastResetYear" },
                values: new object[] { 1, "{PREFIX}-{YEAR}-{SEQ:4}", "QT", true, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NextQuoteSequence",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "QuoteNumberFormat",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "QuotePrefix",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "QuoteResetSequenceYearly",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "QuoteSequenceLastResetYear",
                table: "AgencySettings");
        }
    }
}
