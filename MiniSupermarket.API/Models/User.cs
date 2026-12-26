
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class User
{
    public int UserId { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = "";

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(30)]
    public string Role { get; set; } = "Cashier";

    [StringLength(200)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
