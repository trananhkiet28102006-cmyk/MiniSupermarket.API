using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Cashier")]
[Route("api/[controller]")]
public class CustomersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Customer>> GetAll() =>
        await db.Customers.AsNoTracking().OrderBy(x => x.CustomerId).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> Get(int id)
    {
        var item = await db.Customers.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("phone/{phone}")]
    public async Task<ActionResult<Customer>> GetByPhone(string phone)
    {
        var item = await db.Customers.AsNoTracking()
            .FirstOrDefaultAsync(x => x.PhoneNumber == phone.Trim());
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Customer>>> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return BadRequest("Vui lòng nhập từ khóa.");
        keyword = keyword.Trim();
        return await db.Customers.AsNoTracking()
            .Where(x => x.CustomerName.Contains(keyword) || x.PhoneNumber.Contains(keyword))
            .OrderBy(x => x.CustomerId).ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer item)
    {
        item.CustomerId = 0;
        if (!User.IsInRole("Admin"))
        {
            item.RewardPoints = 0;
            item.MembershipRank = "Chuẩn";
        }
        db.Customers.Add(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            return Conflict("Số điện thoại đã được sử dụng.");
        }
        return CreatedAtAction(nameof(Get), new { id = item.CustomerId }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer item)
    {
        if (id != item.CustomerId) return BadRequest("Mã không khớp.");
        var existing = await db.Customers.FindAsync(id);
        if (existing is null) return NotFound();
        existing.CustomerName = item.CustomerName;
        existing.PhoneNumber = item.PhoneNumber;
        existing.Address = item.Address;
        if (User.IsInRole("Admin"))
        {
            existing.RewardPoints = item.RewardPoints;
            existing.MembershipRank = item.MembershipRank;
        }
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            return Conflict("Số điện thoại đã được sử dụng.");
        }
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Customers.FindAsync(id);
        if (item is null) return NotFound();
        db.Customers.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
