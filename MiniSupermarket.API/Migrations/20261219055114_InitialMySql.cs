using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialMySql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CategoryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Barcode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProductName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh tuổi thơ", "Bánh tai heo, bánh gấu" },
                    { 2, "Kẹo truyền thống", "Kẹo kéo, kẹo dừa" },
                    { 3, "Snack giòn", "Bim bim, tăm cay" },
                    { 4, "Đồ ăn chua ngọt", "Ô mai, me ngào đường" },
                    { 5, "Nước giải khát", "Sữa đậu nành, nước sâm" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, null, "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, null, "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, null, "Lê Văn C", "Chuẩn", "0983344556", 10 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
