using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(SupermarketDbContext db, SymmetricSecurityKey signingKey) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { success = false, message = "Vui lòng nhập tên đăng nhập và mật khẩu!" });

        var username = request.Username.Trim();
        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == request.Password);

        if (user is null)
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        if (!user.IsActive)
            return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = "Tài khoản đã bị khóa!" });

        var token = GenerateJwtToken(user.Username, user.Role);
        return Ok(new
        {
            success = true,
            token,
            role = user.Role,
            username = user.Username,
            fullName = user.FullName
        });
    }

    private string GenerateJwtToken(string username, string role)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = "SnackBox.API",
            Audience = "SnackBox.WinForms",
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
