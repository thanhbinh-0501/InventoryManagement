using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models;

public class GoodsIssueDetail
{
    public int Id { get; set; }
    public int GoodsIssueId { get; set; }
    public GoodsIssue? GoodsIssue { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}
