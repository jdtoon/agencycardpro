using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoicePrefix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InvoicePrefix",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "InvoicePrefix",
                value: "INV-");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InvoicePrefix",
                table: "AgencySettings");
        }
    }
}
