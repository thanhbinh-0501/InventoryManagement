using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class GoodsIssue
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string IssueCode { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Note { get; set; }

    public ICollection<GoodsIssueDetail> Details { get; set; } = new List<GoodsIssueDetail>();
}
