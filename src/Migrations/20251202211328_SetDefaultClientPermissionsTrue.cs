using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class SetDefaultClientPermissionsTrue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Enable client permissions for all existing users (opt-out model)
            migrationBuilder.Sql("UPDATE AspNetUsers SET CanViewClients = 1, CanManageClients = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Disable client permissions
            migrationBuilder.Sql("UPDATE AspNetUsers SET CanViewClients = 0, CanManageClients = 0");
        }
    }
}
