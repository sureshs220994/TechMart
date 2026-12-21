using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAtUtc", "Name", "Price", "Sku", "StockQuantity" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop", 55000m, "LAP-001", 25 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Wireless Mouse", 799.50m, "MOU-001", 200 },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mechanical Keyboard", 2499m, "KEY-001", 60 },
                    { new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "27-inch Monitor", 15999m, "MON-001", 10 },
                    { new Guid("66666666-6666-6666-6666-666666666666"), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Limited Edition Headset", 8999m, "HDS-001", 0 }
                });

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
                name: "Products");
        }
    }
}
