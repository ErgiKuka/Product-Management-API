using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Product_Management_API.Migrations
{
    /// <inheritdoc />
    public partial class FixesOnOrderAndOrderItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_OrderItems_OrderItemsOrderItemId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_OrderItems_OrderItemsOrderItemId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_OrderItemsOrderItemId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderItemsOrderItemId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderItemsOrderItemId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OrderItemsOrderItemId",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderItemsOrderItemId",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderItemsOrderItemId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_OrderItemsOrderItemId",
                table: "Product",
                column: "OrderItemsOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderItemsOrderItemId",
                table: "Orders",
                column: "OrderItemsOrderItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_OrderItems_OrderItemsOrderItemId",
                table: "Orders",
                column: "OrderItemsOrderItemId",
                principalTable: "OrderItems",
                principalColumn: "OrderItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_OrderItems_OrderItemsOrderItemId",
                table: "Product",
                column: "OrderItemsOrderItemId",
                principalTable: "OrderItems",
                principalColumn: "OrderItemId");
        }
    }
}
