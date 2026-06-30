using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ElectronicsStore.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Baskets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Baskets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Baskets_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BasketItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasketId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasketItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BasketItems_Baskets_BasketId",
                        column: x => x.BasketId,
                        principalTable: "Baskets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BasketItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderLines_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderLines_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "CreatedAt", "Email", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "thabo@example.com", "Thabo Mokoena" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nomsa@example.com", "Nomsa Dlamini" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "james@example.com", "James van der Berg" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "lerato@example.com", "Lerato Khumalo" },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sipho@example.com", "Sipho Nkosi" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "Name", "Sku", "UnitPrice" },
                values: new object[,]
                {
                    { 1, "Smart LED television", "Samsung 55\" 4K TV", "TV-SAM-55", 12999.00m },
                    { 2, "Mirrorless digital camera", "Sony Alpha Camera", "CAM-SNY-A7", 24999.00m },
                    { 3, "Bluetooth portable radio", "JBL Portable Radio", "RAD-JBL-01", 1499.00m },
                    { 4, "2.1 channel soundbar", "LG Soundbar", "AUD-LG-SB", 3999.00m },
                    { 5, "Entry-level DSLR", "Canon DSLR Camera", "CAM-CAN-DS", 8999.00m },
                    { 6, "Compact HD TV", "Hisense 32\" TV", "TV-HIS-32", 3499.00m },
                    { 7, "AM/FM tabletop radio", "Panasonic Radio", "RAD-PAN-02", 899.00m },
                    { 8, "Waterproof action cam", "GoPro Action Camera", "CAM-GOP-11", 5999.00m },
                    { 9, "Portable speaker", "Philips Bluetooth Speaker", "AUD-PHI-BT", 1299.00m },
                    { 10, "Premium QLED display", "TCL 65\" QLED TV", "TV-TCL-65", 18999.00m },
                    { 11, "Full-frame mirrorless", "Nikon Mirrorless Camera", "CAM-NIK-Z", 32999.00m },
                    { 12, "Noise-cancelling headphones", "Bose Headphones", "AUD-BOS-NC", 4999.00m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerId", "OrderDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 2, new DateTime(2026, 4, 5, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 3, new DateTime(2026, 4, 8, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 1, new DateTime(2026, 4, 12, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 4, new DateTime(2026, 4, 15, 16, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 5, new DateTime(2026, 4, 20, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 2, new DateTime(2026, 4, 22, 13, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, 3, new DateTime(2026, 4, 28, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 1, new DateTime(2026, 5, 2, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, 2, new DateTime(2026, 5, 6, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, 3, new DateTime(2026, 5, 10, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, 4, new DateTime(2026, 5, 14, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, 5, new DateTime(2026, 5, 18, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, 1, new DateTime(2026, 5, 22, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, 2, new DateTime(2026, 5, 25, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, 3, new DateTime(2026, 5, 30, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, 4, new DateTime(2026, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, 5, new DateTime(2026, 6, 5, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, 1, new DateTime(2026, 6, 8, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, 2, new DateTime(2026, 6, 12, 13, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, 3, new DateTime(2026, 6, 15, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 22, 4, new DateTime(2026, 6, 18, 16, 0, 0, 0, DateTimeKind.Utc) },
                    { 23, 5, new DateTime(2026, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 24, 1, new DateTime(2026, 6, 25, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 25, 2, new DateTime(2026, 6, 28, 9, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "OrderLines",
                columns: new[] { "Id", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 15, 12999.00m },
                    { 2, 2, 1, 8, 12999.00m },
                    { 3, 3, 3, 25, 1499.00m },
                    { 4, 4, 6, 12, 3499.00m },
                    { 5, 5, 2, 3, 24999.00m },
                    { 6, 6, 3, 30, 1499.00m },
                    { 7, 7, 7, 18, 899.00m },
                    { 8, 8, 1, 5, 12999.00m },
                    { 9, 9, 10, 6, 18999.00m },
                    { 10, 10, 3, 40, 1499.00m },
                    { 11, 11, 8, 22, 5999.00m },
                    { 12, 12, 1, 20, 12999.00m },
                    { 13, 13, 6, 15, 3499.00m },
                    { 14, 14, 9, 50, 1299.00m },
                    { 15, 15, 4, 7, 3999.00m },
                    { 16, 16, 3, 12, 1499.00m },
                    { 17, 17, 1, 25, 12999.00m },
                    { 18, 18, 3, 35, 1499.00m },
                    { 19, 19, 12, 10, 4999.00m },
                    { 20, 20, 6, 28, 3499.00m },
                    { 21, 21, 8, 14, 5999.00m },
                    { 22, 22, 10, 4, 18999.00m },
                    { 23, 23, 1, 10, 12999.00m },
                    { 24, 24, 9, 45, 1299.00m },
                    { 25, 25, 3, 20, 1499.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasketItems_BasketId_ProductId",
                table: "BasketItems",
                columns: new[] { "BasketId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BasketItems_ProductId",
                table: "BasketItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Baskets_CustomerId",
                table: "Baskets",
                column: "CustomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_OrderId",
                table: "OrderLines",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_ProductId",
                table: "OrderLines",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderDate",
                table: "Orders",
                column: "OrderDate");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasketItems");

            migrationBuilder.DropTable(
                name: "OrderLines");

            migrationBuilder.DropTable(
                name: "Baskets");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
