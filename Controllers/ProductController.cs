using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers;

[Authorize]
public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProductController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? keyword)
    {
        var query = _context.Products.Include(x => x.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x => x.ProductCode.Contains(keyword) || x.ProductName.Contains(keyword));
        }
        return View(await query.OrderBy(x => x.ProductName).ToListAsync());
    }

    public IActionResult Create()
    {
        LoadCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            return View(model);
        }
        _context.Products.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Products.FindAsync(id);
        if (item is null) return NotFound();
        LoadCategories();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product model)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            return View(model);
        }
        _context.Products.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Products.FindAsync(id);
        if (item is not null)
        {
            _context.Products.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> LowStock()
    {
        var data = await _context.Products.Include(x => x.Category)
            .Where(x => x.QuantityInStock <= x.MinimumStock)
            .OrderBy(x => x.QuantityInStock)
            .ToListAsync();
        return View(data);
    }

    private void LoadCategories()
    {
        ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(x => x.Name).ToList(), "Id", "Name");
    }
}
