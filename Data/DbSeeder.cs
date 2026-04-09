using InventoryManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await context.Database.MigrateAsync();

        // Nâng cấp DB cũ: đã có bảng Products nhưng chưa có ProductImages (trước khi thêm entity này).
        context.Database.ExecuteSqlRaw(
            @"IF OBJECT_ID(N'[dbo].[Products]', N'U') IS NOT NULL
                AND OBJECT_ID(N'[dbo].[ProductImages]', N'U') IS NULL
              BEGIN
                  CREATE TABLE [dbo].[ProductImages] (
                      [ProductId] int NOT NULL,
                      [ImagePath] nvarchar(255) NOT NULL,
                      CONSTRAINT [PK_ProductImages] PRIMARY KEY ([ProductId]),
                      CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id]) ON DELETE CASCADE
                  );
              END");

        string[] roles = ["Admin", "Staff", "WarehouseStaff", "Manager"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = "admin@inventory.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "123456");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        var staffEmail = "staff@inventory.local";
        var staff = await userManager.FindByEmailAsync(staffEmail);
        if (staff is null)
        {
            staff = new IdentityUser
            {
                UserName = staffEmail,
                Email = staffEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(staff, "123456");
            await userManager.AddToRoleAsync(staff, "Staff");
        }

        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Điện tử" },
                new Category { Name = "Gia dụng" },
                new Category { Name = "Văn phòng phẩm" }
            );
        }

        if (!context.Suppliers.Any())
        {
            context.Suppliers.AddRange(
                new Supplier { Name = "Công ty ABC", Phone = "0900000001", Email = "abc@gmail.com", Address = "Hà Nội" },
                new Supplier { Name = "Công ty XYZ", Phone = "0900000002", Email = "xyz@gmail.com", Address = "TP.HCM" }
            );
        }

        await context.SaveChangesAsync();

        if (!context.Products.Any())
        {
            var categoryId = await context.Categories.Select(x => x.Id).FirstAsync();
            context.Products.AddRange(
                new Product
                {
                    ProductCode = "SP001",
                    ProductName = "Chuột không dây",
                    CategoryId = categoryId,
                    Unit = "Cái",
                    ImportPrice = 120000,
                    ExportPrice = 180000,
                    QuantityInStock = 50,
                    MinimumStock = 10
                },
                new Product
                {
                    ProductCode = "SP002",
                    ProductName = "Bàn phím cơ",
                    CategoryId = categoryId,
                    Unit = "Cái",
                    ImportPrice = 450000,
                    ExportPrice = 650000,
                    QuantityInStock = 20,
                    MinimumStock = 5
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
