using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    [Migration("20251218090000_RemoveGranularUserPermissions")]
    public partial class RemoveGranularUserPermissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanManageInventory",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageAllRateCards",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanDeleteRateCards",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageAllQuotes",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanDeleteQuotes",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanAccessSettings",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageMasterData",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageUsers",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanSendEmail",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanViewEmailHistory",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanViewClients",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageClients",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CanManageTemplates",
                table: "AspNetUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanManageInventory",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageAllRateCards",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteRateCards",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageAllQuotes",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteQuotes",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanAccessSettings",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageMasterData",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageUsers",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // These previously defaulted to true (opt-out model)
            migrationBuilder.AddColumn<bool>(
                name: "CanSendEmail",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanViewEmailHistory",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanViewClients",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageClients",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageTemplates",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);
        }
    }
}
