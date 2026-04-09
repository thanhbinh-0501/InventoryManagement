using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string ProductCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required, StringLength(20)]
    public string Unit { get; set; } = "Cái";

    [Column(TypeName = "decimal(18,2)")]
    public decimal ImportPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ExportPrice { get; set; }

    public int QuantityInStock { get; set; }
    public int MinimumStock { get; set; }
}
