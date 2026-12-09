using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStripeCheckoutSessionToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StripeCheckoutSessionId",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StripeCheckoutSessionId",
                table: "Order");
        }
    }
}
