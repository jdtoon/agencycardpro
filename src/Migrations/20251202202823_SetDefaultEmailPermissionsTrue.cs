using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class SetDefaultEmailPermissionsTrue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update all existing users to have email permissions enabled by default
            migrationBuilder.Sql("UPDATE AspNetUsers SET CanSendEmail = 1, CanViewEmailHistory = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert to false
            migrationBuilder.Sql("UPDATE AspNetUsers SET CanSendEmail = 0, CanViewEmailHistory = 0");
        }
    }
}
