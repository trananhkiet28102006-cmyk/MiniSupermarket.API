using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Warehouse,Cashier")]
[Route("api/[controller]")]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetAll([FromQuery] string? barcode, [FromQuery] int? categoryId)
    {
        var query = db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(barcode))
        {
            var kw = barcode.Trim();
            query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var list = await query
            .OrderBy(p => p.ProductId)
            .Select(p => new
            {
                p.ProductId,
                p.Barcode,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("categories")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetCategoryOptions() =>
        Ok(await db.Categories.AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .Select(c => new { c.CategoryId, c.CategoryName })
            .ToListAsync());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.ProductId == id)
            .Select(p => new
            {
                p.ProductId,
                p.Barcode,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            })
            .FirstOrDefaultAsync();

        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var code = barcode.Trim();
        var item = await db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.Barcode == code)
            .Select(p => new
            {
                p.ProductId,
                p.Barcode,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            })
            .FirstOrDefaultAsync();

        return item is null ? NotFound("Không tìm thấy sản phẩm với mã vạch này.") : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Product item)
    {
        item.ProductId = 0;
        item.Category = null;
        db.Products.Add(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            return Conflict("Mã vạch sản phẩm đã tồn tại.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1452 })
        {
            return BadRequest("Nhóm hàng không tồn tại.");
        }

        return CreatedAtAction(nameof(Get), new { id = item.ProductId }, item);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Product item)
    {
        if (id != item.ProductId) return BadRequest("Mã sản phẩm không khớp.");
        var existing = await db.Products.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Barcode = item.Barcode.Trim();
        existing.ProductName = item.ProductName.Trim();
        existing.Price = item.Price;
        existing.StockQuantity = item.StockQuantity;
        existing.CategoryId = item.CategoryId;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            return Conflict("Mã vạch sản phẩm đã tồn tại.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1452 })
        {
            return BadRequest("Nhóm hàng không tồn tại.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item is null) return NotFound();

        db.Products.Remove(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1451 })
        {
            return Conflict("Sản phẩm đã có trong hóa đơn, không thể xóa.");
        }

        return NoContent();
    }
}
