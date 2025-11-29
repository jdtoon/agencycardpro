using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddPdfTemplateSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultPdfTemplate",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PdfFontFamily",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "PdfShowFooter",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PdfShowImages",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PdfShowLogo",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PdfShowMealPlan",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DefaultPdfTemplate", "PdfFontFamily", "PdfShowFooter", "PdfShowImages", "PdfShowLogo", "PdfShowMealPlan" },
                values: new object[] { "grid", "default", true, true, true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultPdfTemplate",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "PdfFontFamily",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "PdfShowFooter",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "PdfShowImages",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "PdfShowLogo",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "PdfShowMealPlan",
                table: "AgencySettings");
        }
    }
}
