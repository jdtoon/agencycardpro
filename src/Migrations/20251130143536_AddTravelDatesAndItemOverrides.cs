using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class AddTravelDatesAndItemOverrides : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FilterByTravelDates",
                table: "Quotes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ItemOverrides",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "TravelEndDate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "TravelStartDate",
                table: "Quotes",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilterByTravelDates",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "ItemOverrides",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "TravelEndDate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "TravelStartDate",
                table: "Quotes");
        }
    }
}
