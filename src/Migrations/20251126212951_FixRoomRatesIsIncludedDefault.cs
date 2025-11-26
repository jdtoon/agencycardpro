using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class FixRoomRatesIsIncludedDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix existing RoomRates that defaulted to IsIncluded = false (0)
            // This should have been true (1) by default
            migrationBuilder.Sql("UPDATE RoomRates SET IsIncluded = 1 WHERE IsIncluded = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No rollback needed - we don't want to set them back to false
        }
    }
}
