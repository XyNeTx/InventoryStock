using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryStock.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderCompletedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "WorkOrder",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "WorkOrder");
        }
    }
}
