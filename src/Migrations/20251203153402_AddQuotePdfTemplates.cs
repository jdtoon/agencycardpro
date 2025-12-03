using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddQuotePdfTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanManageTemplates",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "QuotePdfTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    TemplateDefinition = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "{}"),
                    ThumbnailBase64 = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotePdfTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuotePdfTemplates_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_QuotePdfTemplates_AspNetUsers_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuotePdfTemplates_CreatedByUserId",
                table: "QuotePdfTemplates",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotePdfTemplates_IsActive",
                table: "QuotePdfTemplates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_QuotePdfTemplates_IsSystem",
                table: "QuotePdfTemplates",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_QuotePdfTemplates_ModifiedByUserId",
                table: "QuotePdfTemplates",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotePdfTemplates_SortOrder",
                table: "QuotePdfTemplates",
                column: "SortOrder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuotePdfTemplates");

            migrationBuilder.DropColumn(
                name: "CanManageTemplates",
                table: "AspNetUsers");
        }
    }
}
