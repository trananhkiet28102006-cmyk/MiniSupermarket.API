using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedAtLeast15RowsPerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Sữa & Sữa chua", "Sữa tươi, sữa chua uống" },
                    { 7, "Mì & Thực phẩm ăn liền", "Mì ly, phở gói, cháo ăn liền" },
                    { 8, "Hạt & Ngũ cốc", "Hạt hướng dương, hạt điều, ngũ cốc" },
                    { 9, "Trái cây sấy", "Mít sấy, chuối sấy, khoai lang sấy" },
                    { 10, "Khô ăn vặt", "Khô gà, khô bò, mực rim" },
                    { 11, "Bánh tráng trộn", "Bánh tráng muối tôm, bánh tráng bơ" },
                    { 12, "Thạch & Pudding", "Thạch rau câu, pudding trái cây" },
                    { 13, "Socola & Kẹo dẻo", "Socola sữa, kẹo dẻo trái cây" },
                    { 14, "Trà & Cà phê đóng chai", "Trà đào, trà chanh, cà phê sữa" },
                    { 15, "Gia vị & Đồ chấm", "Muối tôm Tây Ninh, tương ớt, sốt me" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "15 Tăng Nhơn Phú, Phường Phước Long, TP. Hồ Chí Minh", "Phạm Minh Đức", "Vàng", "0902233445", 220 },
                    { 5, "72 Đỗ Xuân Hợp, Phường Phước Long, TP. Hồ Chí Minh", "Vũ Thị Hồng", "Bạc", "0913344557", 85 },
                    { 6, "31 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", "Đặng Quốc Khánh", "Chuẩn", "0924455668", 25 },
                    { 7, "104 Kha Vạn Cân, Phường Linh Xuân, TP. Hồ Chí Minh", "Bùi Thị Mai", "Bạc", "0935566779", 90 },
                    { 8, "58 Nguyễn Duy Trinh, Phường Long Trường, TP. Hồ Chí Minh", "Hoàng Anh Tuấn", "Vàng", "0946677880", 310 },
                    { 9, "23 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", "Đỗ Thùy Dương", "Chuẩn", "0967788991", 15 },
                    { 10, "91 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", "Ngô Đức Mạnh", "Bạc", "0978899002", 65 },
                    { 11, "17 Lý Tự Trọng, Phường Bến Thành, TP. Hồ Chí Minh", "Dương Ngọc Ánh", "Vàng", "0989900113", 180 },
                    { 12, "64 Nguyễn Trãi, Phường Chợ Quán, TP. Hồ Chí Minh", "Lý Hoàng Long", "Chuẩn", "0903344558", 30 },
                    { 13, "132 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", "Trương Mỹ Duyên", "Bạc", "0914455669", 75 },
                    { 14, "49 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", "Phan Gia Bảo", "Chuẩn", "0936677881", 20 },
                    { 15, "80 Nguyễn Thị Thập, Phường Tân Mỹ, TP. Hồ Chí Minh", "Huỳnh Thảo Nhi", "Vàng", "0971122335", 260 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Address", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 3, "12 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", "Lê Hoàng Nam", true, "123456", "Cashier", "cashier02" },
                    { 4, "88 Kha Vạn Cân, Phường Linh Xuân, TP. Hồ Chí Minh", "Phạm Thị Lan", true, "123456", "Cashier", "cashier03" },
                    { 5, "105 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", "Võ Quốc Bảo", true, "123456", "Cashier", "cashier04" },
                    { 6, "33 Nguyễn Duy Trinh, Phường Long Trường, TP. Hồ Chí Minh", "Đặng Ngọc Hân", true, "123456", "Cashier", "staff01" },
                    { 7, "56 Lã Xuân Oai, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", "Bùi Thanh Tùng", true, "123456", "Cashier", "staff02" },
                    { 8, "74 Phan Đăng Lưu, Phường Cầu Kiệu, TP. Hồ Chí Minh", "Hoàng Mỹ Linh", true, "123456", "Cashier", "staff03" },
                    { 9, "19 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", "Đỗ Gia Huy", true, "123456", "Cashier", "staff04" },
                    { 10, "210 Cách Mạng Tháng 8, Phường Nhiêu Lộc, TP. Hồ Chí Minh", "Ngô Quỳnh Như", true, "123456", "Cashier", "staff05" },
                    { 11, "62 Hai Bà Trưng, Phường Sài Gòn, TP. Hồ Chí Minh", "Dương Minh Khoa", true, "123456", "Cashier", "staff06" },
                    { 12, "95 Nguyễn Trãi, Phường Bến Thành, TP. Hồ Chí Minh", "Lý Thảo Vy", true, "123456", "Cashier", "staff07" },
                    { 13, "140 Hùng Vương, Phường Chợ Quán, TP. Hồ Chí Minh", "Trương Hữu Phúc", true, "123456", "Cashier", "staff08" },
                    { 14, "28 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", "Phan Bảo Trâm", true, "123456", "Cashier", "staff09" },
                    { 15, "50 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", "Huỳnh Tấn Đạt", true, "123456", "Admin", "manager02" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 3, 3, new DateTime(2026, 3, 17, 10, 0, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 38000m, 3 },
                    { 4, 4, new DateTime(2026, 3, 18, 11, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 45000m, 4 },
                    { 5, 5, new DateTime(2026, 3, 19, 15, 45, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 60000m, 5 },
                    { 6, 6, new DateTime(2026, 3, 20, 8, 50, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 36000m, 6 },
                    { 7, 7, new DateTime(2026, 3, 21, 16, 10, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 30000m, 7 },
                    { 8, 8, new DateTime(2026, 3, 22, 13, 30, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 44000m, 8 },
                    { 9, 9, new DateTime(2026, 3, 23, 17, 5, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 32000m, 9 },
                    { 10, 10, new DateTime(2026, 3, 24, 9, 15, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 42000m, 10 },
                    { 11, 11, new DateTime(2026, 3, 25, 10, 40, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 36000m, 11 },
                    { 12, 12, new DateTime(2026, 3, 26, 14, 50, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 50000m, 12 },
                    { 13, 13, new DateTime(2026, 3, 27, 18, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 28000m, 13 },
                    { 14, 14, new DateTime(2026, 3, 28, 12, 10, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 38000m, 14 },
                    { 15, 15, new DateTime(2026, 3, 29, 19, 0, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 42000m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 21, "893456789021", 6, 22000m, "Sữa tươi ít đường 180ml (lốc 4)", 40 },
                    { 22, "893456789022", 7, 16000m, "Mì ly tôm chua cay 65g", 65 },
                    { 23, "893456789023", 8, 14000m, "Hạt hướng dương vị dừa 100g", 50 },
                    { 24, "893456789024", 9, 18000m, "Mít sấy giòn 100g", 35 },
                    { 25, "893456789025", 10, 25000m, "Khô gà lá chanh 100g", 30 },
                    { 26, "893456789026", 11, 7000m, "Bánh tráng muối tôm 50g", 85 },
                    { 27, "893456789027", 12, 19000m, "Thạch rau câu trái cây 200g", 45 },
                    { 28, "893456789028", 13, 21000m, "Socola sữa hạnh nhân 80g", 25 },
                    { 29, "893456789029", 14, 12000m, "Trà đào cam sả 350ml", 70 },
                    { 30, "893456789030", 15, 15000m, "Muối tôm Tây Ninh 100g", 50 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 5, 3, 3, 2, 10000m },
                    { 6, 3, 18, 2, 9000m },
                    { 7, 4, 9, 4, 5000m },
                    { 8, 4, 10, 2, 12500m },
                    { 9, 5, 13, 3, 10000m },
                    { 10, 5, 14, 2, 15000m },
                    { 11, 6, 15, 2, 18000m },
                    { 12, 7, 19, 3, 10000m },
                    { 13, 8, 21, 2, 22000m },
                    { 14, 9, 22, 2, 16000m },
                    { 15, 10, 23, 3, 14000m },
                    { 16, 11, 24, 2, 18000m },
                    { 17, 12, 25, 2, 25000m },
                    { 18, 13, 26, 4, 7000m },
                    { 19, 14, 27, 2, 19000m },
                    { 20, 15, 28, 2, 21000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}
