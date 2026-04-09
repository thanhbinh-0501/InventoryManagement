using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class GoodsReceipt
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string ReceiptCode { get; set; } = string.Empty;

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Note { get; set; }

    public ICollection<GoodsReceiptDetail> Details { get; set; } = new List<GoodsReceiptDetail>();
}
