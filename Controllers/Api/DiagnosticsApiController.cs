using InventoryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticsApiController : ControllerBase
{
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
        => Ok(new { status = "ok", utc = DateTime.UtcNow });

    /// <summary>
    /// Kiem tra ket noi DB + dem so ban ghi (de test nhanh, khong can dang nhap).
    /// </summary>
    [HttpGet("db")]
    [AllowAnonymous]
    public async Task<IActionResult> DbCheck([FromServices] ApplicationDbContext db)
    {
        var canConnect = await db.Database.CanConnectAsync();
        if (!canConnect)
            return Ok(new { canConnect = false, message = "Khong ket noi duoc SQL Server." });

        var products = await db.Products.CountAsync();
        var categories = await db.Categories.CountAsync();
        return Ok(new
        {
            canConnect = true,
            products,
            categories,
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
        });
    }
}
