using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Services;

public class InventoryService
{
    private readonly ApplicationDbContext _context;

    public InventoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ImportProductAsync(int supplierId, int productId, int quantity, decimal unitPrice, string createdBy, string? note)
    {
        if (quantity <= 0) return false;

        var product = await _context.Products.FindAsync(productId);
        if (product is null) return false;

        var receipt = new GoodsReceipt
        {
            ReceiptCode = $"PN{DateTime.Now:yyyyMMddHHmmss}",
            SupplierId = supplierId,
            CreatedBy = createdBy,
            Note = note,
            Details = new List<GoodsReceiptDetail>
            {
                new GoodsReceiptDetail
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = unitPrice
                }
            }
        };

        product.QuantityInStock += quantity;
        product.ImportPrice = unitPrice;

        _context.GoodsReceipts.Add(receipt);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> ExportProductAsync(int productId, int quantity, decimal unitPrice, string createdBy, string? note)
    {
        if (quantity <= 0) return (false, "Số lượng xuất phải lớn hơn 0.");

        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == productId);
        if (product is null) return (false, "Sản phẩm không tồn tại.");
        if (product.QuantityInStock < quantity) return (false, "Số lượng tồn kho không đủ.");

        var issue = new GoodsIssue
        {
            IssueCode = $"PX{DateTime.Now:yyyyMMddHHmmss}",
            CreatedBy = createdBy,
            Note = note,
            Details = new List<GoodsIssueDetail>
            {
                new GoodsIssueDetail
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = unitPrice
                }
            }
        };

        product.QuantityInStock -= quantity;

        _context.GoodsIssues.Add(issue);
        await _context.SaveChangesAsync();
        return (true, "Xuất kho thành công.");
    }
}
