using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class FixAgencySettingsDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "SecondaryColor",
                value: "#064E3B");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "SecondaryColor",
                value: "#6366F1");
        }
    }
}
