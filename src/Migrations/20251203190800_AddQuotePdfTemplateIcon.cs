using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddQuotePdfTemplateIcon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "QuotePdfTemplates",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Icon",
                table: "QuotePdfTemplates");
        }
    }
}
