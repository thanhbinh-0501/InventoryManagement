using InventoryManagement.Data;
using InventoryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalProducts = await _context.Products.CountAsync(),
            TotalSuppliers = await _context.Suppliers.CountAsync(),
            TotalReceipts = await _context.GoodsReceipts.CountAsync(),
            TotalIssues = await _context.GoodsIssues.CountAsync(),
            LowStockProducts = await _context.Products.CountAsync(x => x.QuantityInStock <= x.MinimumStock),
            TotalInventoryValue = await _context.Products.SumAsync(x => x.QuantityInStock * x.ImportPrice)
        };
        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
