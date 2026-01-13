using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingTiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PricingTierId",
                table: "Clients",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PricingTiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    DefaultMarkupPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingTiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingTiers_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PricingTiers_AspNetUsers_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_PricingTierId",
                table: "Clients",
                column: "PricingTierId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingTiers_CreatedByUserId",
                table: "PricingTiers",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingTiers_ModifiedByUserId",
                table: "PricingTiers",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingTiers_Name",
                table: "PricingTiers",
                column: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_PricingTiers_PricingTierId",
                table: "Clients",
                column: "PricingTierId",
                principalTable: "PricingTiers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_PricingTiers_PricingTierId",
                table: "Clients");

            migrationBuilder.DropTable(
                name: "PricingTiers");

            migrationBuilder.DropIndex(
                name: "IX_Clients_PricingTierId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "PricingTierId",
                table: "Clients");
        }
    }
}
