using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedSnackBoxProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893456789001", 1, 12000m, "Bánh tai heo 100g", 60 },
                    { 2, "893456789002", 1, 8000m, "Bánh gấu nhân sữa 50g", 80 },
                    { 3, "893456789003", 1, 10000m, "Bánh quế cuộn 60g", 45 },
                    { 4, "893456789004", 1, 5000m, "Bánh ống gạo 40g", 55 },
                    { 5, "893456789005", 2, 4000m, "Kẹo kéo đậu phộng 30g", 90 },
                    { 6, "893456789006", 2, 15000m, "Kẹo dừa 100g", 50 },
                    { 7, "893456789007", 2, 10000m, "Kẹo lạc 80g", 40 },
                    { 8, "893456789008", 2, 9000m, "Kẹo mè xửng 60g", 18 },
                    { 9, "893456789009", 3, 5000m, "Bim bim cua 30g", 100 },
                    { 10, "893456789010", 3, 12500m, "Snack khoai tây 60g", 70 },
                    { 11, "893456789011", 3, 7000m, "Snack tôm 40g", 60 },
                    { 12, "893456789012", 3, 8000m, "Bắp rang bơ 50g", 35 },
                    { 13, "893456789013", 4, 10000m, "Ô mai xí muội 50g", 50 },
                    { 14, "893456789014", 4, 15000m, "Me ngào đường 100g", 45 },
                    { 15, "893456789015", 4, 18000m, "Xoài dẻo muối ớt 80g", 20 },
                    { 16, "893456789016", 4, 12000m, "Cóc sấy chua ngọt 60g", 30 },
                    { 17, "893456789017", 5, 6000m, "Sữa đậu nành 200ml", 75 },
                    { 18, "893456789018", 5, 9000m, "Nước sâm 330ml", 40 },
                    { 19, "893456789019", 5, 10000m, "Soda kem 320ml", 60 },
                    { 20, "893456789020", 5, 8000m, "Trà bí đao 330ml", 55 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);
        }
    }
}
