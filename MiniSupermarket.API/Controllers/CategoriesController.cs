using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Warehouse")]
[Route("api/[controller]")]
public class CategoriesController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Category>> GetAll() =>
        await db.Categories.AsNoTracking().OrderBy(x => x.CategoryId).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> Get(int id)
    {
        var item = await db.Categories.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Category>>> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return BadRequest("Vui lòng nhập từ khóa.");
        keyword = keyword.Trim();
        return await db.Categories.AsNoTracking()
            .Where(x => x.CategoryName.Contains(keyword))
            .OrderBy(x => x.CategoryId).ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Category item)
    {
        item.CategoryId = 0;
        db.Categories.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.CategoryId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category item)
    {
        if (id != item.CategoryId) return BadRequest("Mã không khớp.");
        var existing = await db.Categories.FindAsync(id);
        if (existing is null) return NotFound();
        db.Entry(existing).CurrentValues.SetValues(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Categories.FindAsync(id);
        if (item is null) return NotFound();
        db.Categories.Remove(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1451 })
        {
            return Conflict("Nhóm hàng đang có sản phẩm.");
        }
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Quản trị Snack Box" });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Quầy thu ngân Snack Box" });
}
