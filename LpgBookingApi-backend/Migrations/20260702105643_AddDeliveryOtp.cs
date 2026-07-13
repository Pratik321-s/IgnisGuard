using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LpgBookingApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryOtp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryOtp",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryOtp",
                table: "Bookings");
        }
    }
}
