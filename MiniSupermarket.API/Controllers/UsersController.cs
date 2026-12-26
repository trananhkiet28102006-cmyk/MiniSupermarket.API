using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class UsersController(SupermarketDbContext db) : ControllerBase
{
    private static readonly string[] AllowedRoles = ["Admin", "Cashier", "Warehouse"];

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await db.Users.AsNoTracking()
            .OrderBy(u => u.UserId)
            .Select(u => new
            {
                Id = u.UserId,
                u.Username,
                u.FullName,
                u.Role,
                u.Address,
                u.IsActive
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Tên đăng nhập và mật khẩu không được để trống.");

        var role = AllowedRoles.FirstOrDefault(r => r.Equals(request.Role?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (role is null)
            return BadRequest("Vai trò phải là Admin, Cashier hoặc Warehouse.");

        var user = new User
        {
            Username = request.Username.Trim(),
            PasswordHash = request.Password.Trim(),
            FullName = string.IsNullOrWhiteSpace(request.FullName) ? request.Username.Trim() : request.FullName.Trim(),
            Role = role,
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
            IsActive = true
        };

        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            return Conflict("Tên đăng nhập đã tồn tại.");
        }

        return CreatedAtAction(nameof(GetAll), new { id = user.UserId }, new
        {
            Id = user.UserId,
            user.Username,
            user.FullName,
            user.Role,
            user.Address,
            user.IsActive
        });
    }

    [HttpPut("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest? request)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound("Không tìm thấy tài khoản.");

        user.PasswordHash = string.IsNullOrWhiteSpace(request?.NewPassword) ? "123456" : request.NewPassword.Trim();
        await db.SaveChangesAsync();
        return Ok(new { message = $"Đã đặt lại mật khẩu cho {user.Username} thành công." });
    }

    [HttpPut("{id:int}/toggle-lock")]
    public async Task<IActionResult> ToggleLock(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound("Không tìm thấy tài khoản.");

        if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            return BadRequest("Không thể tự khóa tài khoản đang đăng nhập.");

        user.IsActive = !user.IsActive;
        await db.SaveChangesAsync();
        return Ok(new { Id = user.UserId, user.Username, user.IsActive });
    }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Cashier";
    public string? Address { get; set; }
}

public class ResetPasswordRequest
{
    public string? NewPassword { get; set; }
}
