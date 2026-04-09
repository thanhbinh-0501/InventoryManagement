using System.ComponentModel.DataAnnotations;
using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers;

[Authorize(Roles = "Admin,Staff,WarehouseStaff,Manager")]
public class WarehouseManagerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private const int DefaultPageSize = 10;

    public WarehouseManagerController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Products(string? keyword, int? categoryId, int page = 1, int pageSize = DefaultPageSize)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, 50);

        var query = _context.Products
            .Include(x => x.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x =>
                x.ProductCode.Contains(keyword) ||
                x.ProductName.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        var totalItems = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.ProductName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ProductListItemVm
            {
                Id = x.Id,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                CategoryName = x.Category != null ? x.Category.Name : "N/A",
                Unit = x.Unit,
                QuantityInStock = x.QuantityInStock
            })
            .ToListAsync();

        var imageMap = await _context.ProductImages
            .AsNoTracking()
            .Where(x => items.Select(i => i.Id).Contains(x.ProductId))
            .ToDictionaryAsync(x => x.ProductId, x => x.ImagePath);

        foreach (var item in items)
        {
            if (imageMap.TryGetValue(item.Id, out var imagePath))
            {
                item.ImagePath = imagePath;
            }
        }

        var vm = new ProductPageVm
        {
            Items = items,
            Keyword = keyword,
            CategoryId = categoryId,
            Categories = await _context.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View("Products", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UploadProductImage(int productId, IFormFile? image)
    {
        if (image is null || image.Length == 0)
        {
            TempData["Error"] = "Vui long chon anh.";
            return RedirectToAction(nameof(Products));
        }

        var productExists = await _context.Products.AnyAsync(x => x.Id == productId);
        if (!productExists)
        {
            return NotFound();
        }

        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowed.Contains(ext))
        {
            TempData["Error"] = "Chi ho tro jpg, jpeg, png, webp.";
            return RedirectToAction(nameof(Products));
        }

        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadsRoot);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadsRoot, fileName);
        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        var relativePath = $"/uploads/products/{fileName}";
        var oldRecord = await _context.ProductImages.FirstOrDefaultAsync(x => x.ProductId == productId);
        if (oldRecord is null)
        {
            _context.ProductImages.Add(new ProductImage
            {
                ProductId = productId,
                ImagePath = relativePath
            });
        }
        else
        {
            oldRecord.ImagePath = relativePath;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Upload anh thanh cong.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public IActionResult Import()
    {
        LoadStockSelections();
        return View("Import", new StockMovementVm { MovementDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(StockMovementVm vm)
    {
        if (!ModelState.IsValid)
        {
            LoadStockSelections();
            return View("Import", vm);
        }

        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == vm.ProductId);
        if (product is null)
        {
            ModelState.AddModelError(nameof(vm.ProductId), "San pham khong ton tai.");
            LoadStockSelections();
            return View("Import", vm);
        }

        var selectedSupplierId = vm.SupplierId ?? await _context.Suppliers.Select(x => (int?)x.Id).FirstOrDefaultAsync();
        if (!selectedSupplierId.HasValue)
        {
            ModelState.AddModelError(nameof(vm.SupplierId), "He thong chua co nha cung cap.");
            LoadStockSelections();
            return View("Import", vm);
        }

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var receipt = new GoodsReceipt
            {
                ReceiptCode = $"PN{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..50],
                SupplierId = selectedSupplierId.Value,
                CreatedBy = User.Identity?.Name ?? "System",
                CreatedDate = vm.MovementDate,
                Note = vm.Note,
                Details = new List<GoodsReceiptDetail>
                {
                    new()
                    {
                        ProductId = vm.ProductId,
                        Quantity = vm.Quantity,
                        UnitPrice = vm.UnitPrice
                    }
                }
            };

            product.QuantityInStock += vm.Quantity;
            _context.GoodsReceipts.Add(receipt);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync();
            ModelState.AddModelError(string.Empty, "Nhap kho that bai (co the trung ma phieu). Thu lai.");
            LoadStockSelections();
            return View("Import", vm);
        }
        catch
        {
            await tx.RollbackAsync();
            ModelState.AddModelError(string.Empty, "Nhap kho that bai.");
            LoadStockSelections();
            return View("Import", vm);
        }

        TempData["Success"] = "Nhap kho thanh cong.";
        return RedirectToAction(nameof(History));
    }

    [HttpGet]
    public IActionResult Export()
    {
        LoadStockSelections();
        return View("Export", new StockMovementVm { MovementDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Export(StockMovementVm vm)
    {
        if (!ModelState.IsValid)
        {
            LoadStockSelections();
            return View("Export", vm);
        }

        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == vm.ProductId);
        if (product is null)
        {
            ModelState.AddModelError(nameof(vm.ProductId), "San pham khong ton tai.");
            LoadStockSelections();
            return View("Export", vm);
        }

        if (product.QuantityInStock < vm.Quantity)
        {
            ModelState.AddModelError(nameof(vm.Quantity), $"Ton kho hien tai chi con {product.QuantityInStock}.");
            LoadStockSelections();
            return View("Export", vm);
        }

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var issue = new GoodsIssue
            {
                IssueCode = $"PX{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..50],
                CreatedBy = User.Identity?.Name ?? "System",
                CreatedDate = vm.MovementDate,
                Note = vm.Note,
                Details = new List<GoodsIssueDetail>
                {
                    new()
                    {
                        ProductId = vm.ProductId,
                        Quantity = vm.Quantity,
                        UnitPrice = vm.UnitPrice
                    }
                }
            };

            product.QuantityInStock -= vm.Quantity;
            _context.GoodsIssues.Add(issue);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            ModelState.AddModelError(string.Empty, "Xuat kho that bai.");
            LoadStockSelections();
            return View("Export", vm);
        }

        TempData["Success"] = "Xuat kho thanh cong.";
        return RedirectToAction(nameof(History));
    }

    [HttpGet]
    public async Task<IActionResult> History(DateTime? fromDate, DateTime? toDate)
    {
        var from = (fromDate ?? DateTime.Today.AddDays(-30)).Date;
        var to = (toDate ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

        var imports = await _context.GoodsReceiptDetails
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.GoodsReceipt)
            .Where(x => x.GoodsReceipt != null && x.GoodsReceipt.CreatedDate >= from && x.GoodsReceipt.CreatedDate <= to)
            .Select(x => new TransactionVm
            {
                ProductId = x.ProductId,
                ProductName = x.Product != null ? x.Product.ProductName : "N/A",
                Type = "IMPORT",
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TransactedAt = x.GoodsReceipt != null ? x.GoodsReceipt.CreatedDate : DateTime.MinValue,
                CreatedBy = x.GoodsReceipt != null ? x.GoodsReceipt.CreatedBy : "N/A",
                Note = x.GoodsReceipt != null ? x.GoodsReceipt.Note : string.Empty
            })
            .ToListAsync();

        var exports = await _context.GoodsIssueDetails
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.GoodsIssue)
            .Where(x => x.GoodsIssue != null && x.GoodsIssue.CreatedDate >= from && x.GoodsIssue.CreatedDate <= to)
            .Select(x => new TransactionVm
            {
                ProductId = x.ProductId,
                ProductName = x.Product != null ? x.Product.ProductName : "N/A",
                Type = "EXPORT",
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TransactedAt = x.GoodsIssue != null ? x.GoodsIssue.CreatedDate : DateTime.MinValue,
                CreatedBy = x.GoodsIssue != null ? x.GoodsIssue.CreatedBy : "N/A",
                Note = x.GoodsIssue != null ? x.GoodsIssue.Note : string.Empty
            })
            .ToListAsync();

        var vm = new HistoryVm
        {
            FromDate = from.Date,
            ToDate = to.Date,
            Items = imports
                .Concat(exports)
                .OrderByDescending(x => x.TransactedAt)
                .ThenBy(x => x.ProductName)
                .ToList()
        };
        return View("History", vm);
    }

    [HttpGet]
    public async Task<IActionResult> StockByDate(DateTime? date)
    {
        var targetDate = (date ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

        var products = await _context.Products.AsNoTracking()
            .OrderBy(x => x.ProductName)
            .ToListAsync();

        var importSummary = await _context.GoodsReceiptDetails
            .AsNoTracking()
            .Include(x => x.GoodsReceipt)
            .Where(x => x.GoodsReceipt != null && x.GoodsReceipt.CreatedDate <= targetDate)
            .GroupBy(x => x.ProductId)
            .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Qty);

        var exportSummary = await _context.GoodsIssueDetails
            .AsNoTracking()
            .Include(x => x.GoodsIssue)
            .Where(x => x.GoodsIssue != null && x.GoodsIssue.CreatedDate <= targetDate)
            .GroupBy(x => x.ProductId)
            .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Qty);

        var rows = products.Select(p =>
        {
            importSummary.TryGetValue(p.Id, out var imported);
            exportSummary.TryGetValue(p.Id, out var exported);
            return new StockByDateItemVm
            {
                ProductId = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                Imported = imported,
                Exported = exported,
                Balance = imported - exported
            };
        }).ToList();

        var vm = new StockByDateVm
        {
            Date = targetDate.Date,
            Items = rows
        };

        return View("StockByDate", vm);
    }

    private void LoadStockSelections()
    {
        ViewBag.Products = _context.Products
            .OrderBy(x => x.ProductName)
            .Select(x => new SelectListItem($"{x.ProductName} ({x.ProductCode}) - Ton: {x.QuantityInStock}", x.Id.ToString()))
            .ToList();

        ViewBag.Suppliers = _context.Suppliers
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()))
            .ToList();
    }
}

public class ProductPageVm
{
    public List<ProductListItemVm> Items { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
}

public class ProductListItemVm
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public string? ImagePath { get; set; }
}

public class StockMovementVm
{
    [Required]
    public int ProductId { get; set; }

    public int? SupplierId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, 999_999_999)]
    public decimal UnitPrice { get; set; }

    public DateTime MovementDate { get; set; }
    public string? Note { get; set; }
}

public class HistoryVm
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<TransactionVm> Items { get; set; } = new();
}

public class TransactionVm
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime TransactedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public class StockByDateVm
{
    public DateTime Date { get; set; }
    public List<StockByDateItemVm> Items { get; set; } = new();
}

public class StockByDateItemVm
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Imported { get; set; }
    public int Exported { get; set; }
    public int Balance { get; set; }
}
