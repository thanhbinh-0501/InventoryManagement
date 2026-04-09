using InventoryManagement.Data;
using InventoryManagement.Services;
using InventoryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers;

[Authorize]
public class GoodsReceiptController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly InventoryService _inventoryService;

    public GoodsReceiptController(ApplicationDbContext context, InventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _context.GoodsReceipts.Include(x => x.Supplier).Include(x => x.Details).ThenInclude(x => x.Product)
            .OrderByDescending(x => x.CreatedDate).ToListAsync();
        return View(data);
    }

    public IActionResult Create()
    {
        var vm = new GoodsReceiptCreateViewModel();
        LoadSelections(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoodsReceiptCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadSelections(model);
            return View(model);
        }

        var ok = await _inventoryService.ImportProductAsync(model.SupplierId, model.ProductId, model.Quantity, model.UnitPrice, User.Identity?.Name ?? "System", model.Note);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Không thể nhập kho.");
            LoadSelections(model);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    private void LoadSelections(GoodsReceiptCreateViewModel vm)
    {
        vm.Suppliers = _context.Suppliers.OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
        vm.Products = _context.Products.OrderBy(x => x.ProductName).Select(x => new SelectListItem(x.ProductName, x.Id.ToString())).ToList();
    }
}
