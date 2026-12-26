using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(u => u.Username).IsUnique();
        model.Entity<User>().Property(u => u.IsActive).HasDefaultValue(true);
        model.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin01", PasswordHash = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", Address = "20 Tăng Nhơn Phú, Phường Phước Long, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 2, Username = "admin02", PasswordHash = "123456", FullName = "Trần Giám Đốc", Role = "Admin", Address = "45 Đỗ Xuân Hợp, Phường Phước Long, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", Address = "12 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", Address = "88 Kha Vạn Cân, Phường Linh Xuân, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", Address = "105 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", Address = "33 Nguyễn Duy Trinh, Phường Long Trường, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", Address = "56 Lã Xuân Oai, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 8, Username = "ware01", PasswordHash = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", Address = "74 Phan Đăng Lưu, Phường Cầu Kiệu, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 9, Username = "ware02", PasswordHash = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", Address = "19 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 10, Username = "ware03", PasswordHash = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", Address = "210 Cách Mạng Tháng 8, Phường Nhiêu Lộc, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 11, Username = "ware04", PasswordHash = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", Address = "62 Hai Bà Trưng, Phường Sài Gòn, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 12, Username = "admin_backup", PasswordHash = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", Address = "95 Nguyễn Trãi, Phường Bến Thành, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 13, Username = "cashier06", PasswordHash = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", Address = "140 Hùng Vương, Phường Chợ Quán, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 14, Username = "ware05", PasswordHash = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", Address = "28 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", IsActive = true },
            new User { UserId = 15, Username = "supervisor", PasswordHash = "123456", FullName = "Mai Giám Sát", Role = "Admin", Address = "50 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", IsActive = true });

        model.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
        model.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh tuổi thơ", Description = "Bánh tai heo, bánh gấu" },
            new Category { CategoryId = 2, CategoryName = "Kẹo truyền thống", Description = "Kẹo kéo, kẹo dừa" },
            new Category { CategoryId = 3, CategoryName = "Snack giòn", Description = "Bim bim, tăm cay" },
            new Category { CategoryId = 4, CategoryName = "Đồ ăn chua ngọt", Description = "Ô mai, me ngào đường" },
            new Category { CategoryId = 5, CategoryName = "Nước giải khát", Description = "Sữa đậu nành, nước sâm" },
            new Category { CategoryId = 6, CategoryName = "Sữa & Sữa chua", Description = "Sữa tươi, sữa chua uống" },
            new Category { CategoryId = 7, CategoryName = "Mì & Thực phẩm ăn liền", Description = "Mì ly, phở gói, cháo ăn liền" },
            new Category { CategoryId = 8, CategoryName = "Hạt & Ngũ cốc", Description = "Hạt hướng dương, hạt điều, ngũ cốc" },
            new Category { CategoryId = 9, CategoryName = "Trái cây sấy", Description = "Mít sấy, chuối sấy, khoai lang sấy" },
            new Category { CategoryId = 10, CategoryName = "Khô ăn vặt", Description = "Khô gà, khô bò, mực rim" },
            new Category { CategoryId = 11, CategoryName = "Bánh tráng trộn", Description = "Bánh tráng muối tôm, bánh tráng bơ" },
            new Category { CategoryId = 12, CategoryName = "Thạch & Pudding", Description = "Thạch rau câu, pudding trái cây" },
            new Category { CategoryId = 13, CategoryName = "Socola & Kẹo dẻo", Description = "Socola sữa, kẹo dẻo trái cây" },
            new Category { CategoryId = 14, CategoryName = "Trà & Cà phê đóng chai", Description = "Trà đào, trà chanh, cà phê sữa" },
            new Category { CategoryId = 15, CategoryName = "Gia vị & Đồ chấm", Description = "Muối tôm Tây Ninh, tương ớt, sốt me" });

        model.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Bánh tai heo 100g", Price = 12000m, StockQuantity = 60, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Bánh gấu nhân sữa 50g", Price = 8000m, StockQuantity = 80, CategoryId = 1 },
            new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Bánh quế cuộn 60g", Price = 10000m, StockQuantity = 45, CategoryId = 1 },
            new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Bánh ống gạo 40g", Price = 5000m, StockQuantity = 55, CategoryId = 1 },
            new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Kẹo kéo đậu phộng 30g", Price = 4000m, StockQuantity = 90, CategoryId = 2 },
            new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Kẹo dừa 100g", Price = 15000m, StockQuantity = 50, CategoryId = 2 },
            new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Kẹo lạc 80g", Price = 10000m, StockQuantity = 40, CategoryId = 2 },
            new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Kẹo mè xửng 60g", Price = 9000m, StockQuantity = 18, CategoryId = 2 },
            new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Bim bim cua 30g", Price = 5000m, StockQuantity = 100, CategoryId = 3 },
            new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Snack khoai tây 60g", Price = 12500m, StockQuantity = 70, CategoryId = 3 },
            new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Snack tôm 40g", Price = 7000m, StockQuantity = 60, CategoryId = 3 },
            new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Bắp rang bơ 50g", Price = 8000m, StockQuantity = 35, CategoryId = 3 },
            new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Ô mai xí muội 50g", Price = 10000m, StockQuantity = 50, CategoryId = 4 },
            new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Me ngào đường 100g", Price = 15000m, StockQuantity = 45, CategoryId = 4 },
            new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Xoài dẻo muối ớt 80g", Price = 18000m, StockQuantity = 20, CategoryId = 4 },
            new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Cóc sấy chua ngọt 60g", Price = 12000m, StockQuantity = 30, CategoryId = 4 },
            new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Sữa đậu nành 200ml", Price = 6000m, StockQuantity = 75, CategoryId = 5 },
            new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Nước sâm 330ml", Price = 9000m, StockQuantity = 40, CategoryId = 5 },
            new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Soda kem 320ml", Price = 10000m, StockQuantity = 60, CategoryId = 5 },
            new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Trà bí đao 330ml", Price = 8000m, StockQuantity = 55, CategoryId = 5 },
            new Product { ProductId = 21, Barcode = "893456789021", ProductName = "Sữa tươi ít đường 180ml (lốc 4)", Price = 22000m, StockQuantity = 40, CategoryId = 6 },
            new Product { ProductId = 22, Barcode = "893456789022", ProductName = "Mì ly tôm chua cay 65g", Price = 16000m, StockQuantity = 65, CategoryId = 7 },
            new Product { ProductId = 23, Barcode = "893456789023", ProductName = "Hạt hướng dương vị dừa 100g", Price = 14000m, StockQuantity = 50, CategoryId = 8 },
            new Product { ProductId = 24, Barcode = "893456789024", ProductName = "Mít sấy giòn 100g", Price = 18000m, StockQuantity = 35, CategoryId = 9 },
            new Product { ProductId = 25, Barcode = "893456789025", ProductName = "Khô gà lá chanh 100g", Price = 25000m, StockQuantity = 30, CategoryId = 10 },
            new Product { ProductId = 26, Barcode = "893456789026", ProductName = "Bánh tráng muối tôm 50g", Price = 7000m, StockQuantity = 85, CategoryId = 11 },
            new Product { ProductId = 27, Barcode = "893456789027", ProductName = "Thạch rau câu trái cây 200g", Price = 19000m, StockQuantity = 45, CategoryId = 12 },
            new Product { ProductId = 28, Barcode = "893456789028", ProductName = "Socola sữa hạnh nhân 80g", Price = 21000m, StockQuantity = 25, CategoryId = 13 },
            new Product { ProductId = 29, Barcode = "893456789029", ProductName = "Trà đào cam sả 350ml", Price = 12000m, StockQuantity = 70, CategoryId = 14 },
            new Product { ProductId = 30, Barcode = "893456789030", ProductName = "Muối tôm Tây Ninh 100g", Price = 15000m, StockQuantity = 50, CategoryId = 15 });

        var customers = model.Entity<Customer>();
        customers.HasIndex(c => c.PhoneNumber).IsUnique();
        customers.Property(c => c.RewardPoints).HasDefaultValue(0);
        customers.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        customers.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "120 Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "88 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
            new Customer { CustomerId = 4, CustomerName = "Phạm Minh Đức", PhoneNumber = "0902233445", Address = "15 Tăng Nhơn Phú, Phường Phước Long, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 220 },
            new Customer { CustomerId = 5, CustomerName = "Vũ Thị Hồng", PhoneNumber = "0913344557", Address = "72 Đỗ Xuân Hợp, Phường Phước Long, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 85 },
            new Customer { CustomerId = 6, CustomerName = "Đặng Quốc Khánh", PhoneNumber = "0924455668", Address = "31 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 25 },
            new Customer { CustomerId = 7, CustomerName = "Bùi Thị Mai", PhoneNumber = "0935566779", Address = "104 Kha Vạn Cân, Phường Linh Xuân, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 90 },
            new Customer { CustomerId = 8, CustomerName = "Hoàng Anh Tuấn", PhoneNumber = "0946677880", Address = "58 Nguyễn Duy Trinh, Phường Long Trường, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 310 },
            new Customer { CustomerId = 9, CustomerName = "Đỗ Thùy Dương", PhoneNumber = "0967788991", Address = "23 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
            new Customer { CustomerId = 10, CustomerName = "Ngô Đức Mạnh", PhoneNumber = "0978899002", Address = "91 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 65 },
            new Customer { CustomerId = 11, CustomerName = "Dương Ngọc Ánh", PhoneNumber = "0989900113", Address = "17 Lý Tự Trọng, Phường Bến Thành, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 180 },
            new Customer { CustomerId = 12, CustomerName = "Lý Hoàng Long", PhoneNumber = "0903344558", Address = "64 Nguyễn Trãi, Phường Chợ Quán, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 30 },
            new Customer { CustomerId = 13, CustomerName = "Trương Mỹ Duyên", PhoneNumber = "0914455669", Address = "132 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 75 },
            new Customer { CustomerId = 14, CustomerName = "Phan Gia Bảo", PhoneNumber = "0936677881", Address = "49 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 20 },
            new Customer { CustomerId = 15, CustomerName = "Huỳnh Thảo Nhi", PhoneNumber = "0971122335", Address = "80 Nguyễn Thị Thập, Phường Tân Mỹ, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 260 });

        model.Entity<Order>().HasOne(o => o.User).WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Order>().HasOne(o => o.Customer).WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.SetNull);
        model.Entity<Order>().HasData(
            new Order { OrderId = 1, OrderDate = new DateTime(2026, 3, 15, 9, 30, 0), TotalAmount = 48000m, Status = "Hoàn thành", UserId = 2, CustomerId = 1 },
            new Order { OrderId = 2, OrderDate = new DateTime(2026, 3, 16, 14, 15, 0), TotalAmount = 42000m, Status = "Hoàn thành", UserId = 2, CustomerId = 2 },
            new Order { OrderId = 3, OrderDate = new DateTime(2026, 3, 17, 10, 0, 0), TotalAmount = 38000m, Status = "Hoàn thành", UserId = 3, CustomerId = 3 },
            new Order { OrderId = 4, OrderDate = new DateTime(2026, 3, 18, 11, 20, 0), TotalAmount = 45000m, Status = "Hoàn thành", UserId = 4, CustomerId = 4 },
            new Order { OrderId = 5, OrderDate = new DateTime(2026, 3, 19, 15, 45, 0), TotalAmount = 60000m, Status = "Hoàn thành", UserId = 5, CustomerId = 5 },
            new Order { OrderId = 6, OrderDate = new DateTime(2026, 3, 20, 8, 50, 0), TotalAmount = 36000m, Status = "Hoàn thành", UserId = 6, CustomerId = 6 },
            new Order { OrderId = 7, OrderDate = new DateTime(2026, 3, 21, 16, 10, 0), TotalAmount = 30000m, Status = "Hoàn thành", UserId = 7, CustomerId = 7 },
            new Order { OrderId = 8, OrderDate = new DateTime(2026, 3, 22, 13, 30, 0), TotalAmount = 44000m, Status = "Hoàn thành", UserId = 8, CustomerId = 8 },
            new Order { OrderId = 9, OrderDate = new DateTime(2026, 3, 23, 17, 5, 0), TotalAmount = 32000m, Status = "Hoàn thành", UserId = 9, CustomerId = 9 },
            new Order { OrderId = 10, OrderDate = new DateTime(2026, 3, 24, 9, 15, 0), TotalAmount = 42000m, Status = "Hoàn thành", UserId = 10, CustomerId = 10 },
            new Order { OrderId = 11, OrderDate = new DateTime(2026, 3, 25, 10, 40, 0), TotalAmount = 36000m, Status = "Hoàn thành", UserId = 11, CustomerId = 11 },
            new Order { OrderId = 12, OrderDate = new DateTime(2026, 3, 26, 14, 50, 0), TotalAmount = 50000m, Status = "Hoàn thành", UserId = 12, CustomerId = 12 },
            new Order { OrderId = 13, OrderDate = new DateTime(2026, 3, 27, 18, 20, 0), TotalAmount = 28000m, Status = "Hoàn thành", UserId = 13, CustomerId = 13 },
            new Order { OrderId = 14, OrderDate = new DateTime(2026, 3, 28, 12, 10, 0), TotalAmount = 38000m, Status = "Hoàn thành", UserId = 14, CustomerId = 14 },
            new Order { OrderId = 15, OrderDate = new DateTime(2026, 3, 29, 19, 0, 0), TotalAmount = 42000m, Status = "Hoàn thành", UserId = 15, CustomerId = 15 });

        model.Entity<OrderDetail>().HasOne(od => od.Order).WithMany(o => o.OrderDetails)
            .HasForeignKey(od => od.OrderId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<OrderDetail>().HasOne(od => od.Product).WithMany()
            .HasForeignKey(od => od.ProductId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 12000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 3, UnitPrice = 8000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 6, Quantity = 2, UnitPrice = 15000m },
            new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 17, Quantity = 2, UnitPrice = 6000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 3, Quantity = 2, UnitPrice = 10000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 18, Quantity = 2, UnitPrice = 9000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 9, Quantity = 4, UnitPrice = 5000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 10, Quantity = 2, UnitPrice = 12500m },
            new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 13, Quantity = 3, UnitPrice = 10000m },
            new OrderDetail { OrderDetailId = 10, OrderId = 5, ProductId = 14, Quantity = 2, UnitPrice = 15000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 6, ProductId = 15, Quantity = 2, UnitPrice = 18000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 19, Quantity = 3, UnitPrice = 10000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 21, Quantity = 2, UnitPrice = 22000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 22, Quantity = 2, UnitPrice = 16000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 10, ProductId = 23, Quantity = 3, UnitPrice = 14000m },
            new OrderDetail { OrderDetailId = 16, OrderId = 11, ProductId = 24, Quantity = 2, UnitPrice = 18000m },
            new OrderDetail { OrderDetailId = 17, OrderId = 12, ProductId = 25, Quantity = 2, UnitPrice = 25000m },
            new OrderDetail { OrderDetailId = 18, OrderId = 13, ProductId = 26, Quantity = 4, UnitPrice = 7000m },
            new OrderDetail { OrderDetailId = 19, OrderId = 14, ProductId = 27, Quantity = 2, UnitPrice = 19000m },
            new OrderDetail { OrderDetailId = 20, OrderId = 15, ProductId = 28, Quantity = 2, UnitPrice = 21000m });
    }
}
