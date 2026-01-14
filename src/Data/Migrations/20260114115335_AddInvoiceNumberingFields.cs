using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceNumberingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumberFormat",
                table: "AgencySettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "InvoiceResetSequenceYearly",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceSequenceLastResetYear",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NextInvoiceSequence",
                table: "AgencySettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AgencySettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "InvoiceNumberFormat", "InvoiceResetSequenceYearly", "InvoiceSequenceLastResetYear", "NextInvoiceSequence" },
                values: new object[] { "{PREFIX}{YEAR}-{SEQ:4}", true, null, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InvoiceNumberFormat",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "InvoiceResetSequenceYearly",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "InvoiceSequenceLastResetYear",
                table: "AgencySettings");

            migrationBuilder.DropColumn(
                name: "NextInvoiceSequence",
                table: "AgencySettings");
        }
    }
}
