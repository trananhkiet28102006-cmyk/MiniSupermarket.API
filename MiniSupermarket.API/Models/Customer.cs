using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class Customer
{
    public int CustomerId { get; set; }
    [Required, StringLength(100, MinimumLength = 2)]
    public string CustomerName { get; set; } = "";
    [Required, Column(TypeName = "varchar(15)"), RegularExpression(@"^0[0-9]{9}$")]
    public string PhoneNumber { get; set; } = "";
    [StringLength(200)]
    public string? Address { get; set; }
    [Range(0, 1000000)]
    public int RewardPoints { get; set; }
    [Required, StringLength(50)]
    public string MembershipRank { get; set; } = "Chuẩn";

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
