using InventoryManagement.Data;
using InventoryManagement.Services;
using InventoryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers;

[Authorize]
public class GoodsIssueController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly InventoryService _inventoryService;

    public GoodsIssueController(ApplicationDbContext context, InventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _context.GoodsIssues.Include(x => x.Details).ThenInclude(x => x.Product)
            .OrderByDescending(x => x.CreatedDate).ToListAsync();
        return View(data);
    }

    public IActionResult Create()
    {
        var vm = new GoodsIssueCreateViewModel();
        LoadSelections(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoodsIssueCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadSelections(model);
            return View(model);
        }

        var result = await _inventoryService.ExportProductAsync(model.ProductId, model.Quantity, model.UnitPrice, User.Identity?.Name ?? "System", model.Note);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            LoadSelections(model);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    private void LoadSelections(GoodsIssueCreateViewModel vm)
    {
        vm.Products = _context.Products.OrderBy(x => x.ProductName)
            .Select(x => new SelectListItem($"{x.ProductName} - Tồn: {x.QuantityInStock}", x.Id.ToString()))
            .ToList();
    }
}
