using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.ViewModels;

public class GoodsReceiptCreateViewModel
{
    [Required]
    public int SupplierId { get; set; }
    [Required]
    public int ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }
    [Required]
    public decimal UnitPrice { get; set; }
    public string? Note { get; set; }
    public List<SelectListItem> Suppliers { get; set; } = new();
    public List<SelectListItem> Products { get; set; } = new();
}
