using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
        model.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh tuổi thơ", Description = "Bánh tai heo, bánh gấu" },
            new Category { CategoryId = 2, CategoryName = "Kẹo truyền thống", Description = "Kẹo kéo, kẹo dừa" },
            new Category { CategoryId = 3, CategoryName = "Snack giòn", Description = "Bim bim, tăm cay" },
            new Category { CategoryId = 4, CategoryName = "Đồ ăn chua ngọt", Description = "Ô mai, me ngào đường" },
            new Category { CategoryId = 5, CategoryName = "Nước giải khát", Description = "Sữa đậu nành, nước sâm" });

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
            new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Trà bí đao 330ml", Price = 8000m, StockQuantity = 55, CategoryId = 5 });

        var customers = model.Entity<Customer>();
        customers.HasIndex(c => c.PhoneNumber).IsUnique();
        customers.Property(c => c.RewardPoints).HasDefaultValue(0);
        customers.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        customers.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", RewardPoints = 10 });
    }
}
