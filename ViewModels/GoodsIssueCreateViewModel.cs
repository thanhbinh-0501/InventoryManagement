using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.ViewModels;

public class GoodsIssueCreateViewModel
{
    [Required]
    public int ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }
    [Required]
    public decimal UnitPrice { get; set; }
    public string? Note { get; set; }
    public List<SelectListItem> Products { get; set; } = new();
}
