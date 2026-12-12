using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

public class Product
{
    public int ProductId { get; set; }
    [Required, StringLength(50)]
    public string Barcode { get; set; } = "";
    [Required, StringLength(150)]
    public string ProductName { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được âm.")]
    public decimal Price { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm.")]
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
