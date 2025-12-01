using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Home_Fashion.Migrations
{
    /// <inheritdoc />
    public partial class ff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orders_products_prductId",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_orders_prductId",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "prductId",
                table: "orders");

            migrationBuilder.CreateIndex(
                name: "IX_orders_productId",
                table: "orders",
                column: "productId");

            migrationBuilder.AddForeignKey(
                name: "FK_orders_products_productId",
                table: "orders",
                column: "productId",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orders_products_productId",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_orders_productId",
                table: "orders");

            migrationBuilder.AddColumn<int>(
                name: "prductId",
                table: "orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_orders_prductId",
                table: "orders",
                column: "prductId");

            migrationBuilder.AddForeignKey(
                name: "FK_orders_products_prductId",
                table: "orders",
                column: "prductId",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
