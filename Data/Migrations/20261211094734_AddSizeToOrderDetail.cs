using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSizeToOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "OrderDetail",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Size",
                table: "OrderDetail");
        }
    }
}
