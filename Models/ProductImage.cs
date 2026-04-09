using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class ProductImage
{
    [Key]
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Required, StringLength(255)]
    public string ImagePath { get; set; } = string.Empty;
}
