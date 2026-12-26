using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(SupermarketDbContext db) : ControllerBase
{
    [HttpPost("checkout")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        if (request.Items is null || request.Items.Count == 0)
            return BadRequest("Giỏ hàng đang trống.");

        var cashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername)
            ? User.Identity?.Name
            : request.CashierUsername.Trim();

        var cashier = await db.Users.FirstOrDefaultAsync(u => u.Username == cashierUsername);
        if (cashier is null)
            return BadRequest("Không tìm thấy tài khoản nhân viên thu ngân.");

        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            var phone = request.CustomerPhone.Trim();
            customer = await db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId);

        var orderDetails = new List<OrderDetail>();
        decimal totalAmount = 0m;

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
                return BadRequest("Số lượng sản phẩm phải lớn hơn 0.");

            if (!products.TryGetValue(item.ProductId, out var product))
                return BadRequest($"Không tìm thấy sản phẩm ID = {item.ProductId}.");

            if (product.StockQuantity < item.Quantity)
                return BadRequest($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho.");

            product.StockQuantity -= item.Quantity;
            var unitPrice = product.Price;
            totalAmount += unitPrice * item.Quantity;

            orderDetails.Add(new OrderDetail
            {
                ProductId = product.ProductId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });
        }

        if (request.CashReceived is null || request.CashReceived < totalAmount)
            return BadRequest("Tiền khách đưa chưa đủ để thanh toán.");

        var order = new Order
        {
            OrderDate = DateTime.Now,
            TotalAmount = totalAmount,
            Status = "Hoàn thành",
            UserId = cashier.UserId,
            CustomerId = customer?.CustomerId,
            OrderDetails = orderDetails
        };

        db.Orders.Add(order);

        if (customer is not null)
        {
            customer.RewardPoints += (int)(totalAmount / 1000m);
            if (customer.RewardPoints >= 150) customer.MembershipRank = "Vàng";
            else if (customer.RewardPoints >= 50) customer.MembershipRank = "Bạc";
        }

        await db.SaveChangesAsync();

        return Ok(new
        {
            order.OrderId,
            order.OrderDate,
            order.TotalAmount,
            CustomerName = customer?.CustomerName ?? "Khách vãng lai"
        });
    }

    [HttpGet("quick-report")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> QuickReport([FromQuery] DateTime? date)
    {
        var query = db.Orders.AsNoTracking().AsQueryable();

        if (date.HasValue)
        {
            var start = date.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(o => o.OrderDate >= start && o.OrderDate < end);
        }

        var orderIds = await query.Select(o => o.OrderId).ToListAsync();
        var totalOrders = orderIds.Count;
        var totalRevenue = totalOrders == 0 ? 0m : await query.SumAsync(o => o.TotalAmount);

        string bestSeller = "Chưa có dữ liệu";
        int bestSellerQty = 0;

        if (orderIds.Count > 0)
        {
            var top = await db.OrderDetails.AsNoTracking()
                .Where(od => orderIds.Contains(od.OrderId))
                .GroupBy(od => new { od.ProductId, ProductName = od.Product!.ProductName })
                .Select(g => new { g.Key.ProductName, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .FirstOrDefaultAsync();

            if (top is not null)
            {
                bestSeller = top.ProductName;
                bestSellerQty = top.Qty;
            }
        }

        return Ok(new
        {
            Date = date?.ToString("yyyy-MM-dd") ?? "Tất cả",
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            BestSellerProduct = bestSeller,
            BestSellerQuantity = bestSellerQty
        });
    }
}

public class CheckoutRequest
{
    public decimal? CashReceived { get; set; }
    public string? CashierUsername { get; set; }
    public string? CustomerPhone { get; set; }
    public List<CheckoutItemDto> Items { get; set; } = new();
}

public class CheckoutItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
