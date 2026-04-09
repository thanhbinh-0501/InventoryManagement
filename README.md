# Inventory Management - ASP.NET Core MVC

Do an mon ASP.NET: he thong quan ly kho viet bang **ASP.NET Core MVC + C# + EF Core + SQL Server**.

## 1) Chuc nang da hoan thanh
- CRUD san pham (them/sua/xoa/xem)
- Search + filter danh muc + pagination
- Nhap kho / xuat kho tach rieng
- Lich su giao dich kho theo ngay
- Bao cao ton kho theo ngay
- Upload anh san pham
- Login + role (Admin, Staff, WarehouseStaff, Manager)
- Validation co ban + routing MVC day du

## 2) Cong nghe su dung
- .NET 8 (ASP.NET Core MVC)
- Entity Framework Core + SQL Server
- ASP.NET Core Identity
- Razor Views + Bootstrap 5

## 3) Tai khoan mau
- Admin: `admin@inventory.local` / `123456`
- Staff: `staff@inventory.local` / `123456`

## 4) Huong dan chay nhanh (de nop bai)
1. Mo thu muc project:
   - `InventoryManagement`
2. Cau hinh ket noi SQL Server:
   - Development: da co san trong `appsettings.Development.json` (DB: `InventoryManagementDb_Mvc2026`)
   - Neu can, sua `ConnectionStrings:DefaultConnection` trong `appsettings.json`
3. Chay lenh (hoac double-click `run.bat` trong thu muc project):
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
4. Truy cap:
   - [http://localhost:5000](http://localhost:5000)

Luu y:
- Seeder tu dong chay khi app khoi dong (`DbSeeder.SeedAsync`).
- Migration nam trong `Data/Migrations`.

## 5) Cau truc thu muc quan trong
- `Controllers/`: xu ly request, bao gom `WarehouseManagerController`
- `Models/`: entity du lieu
- `Data/`: `ApplicationDbContext`, `DbSeeder`, migration
- `Services/`: nghiep vu kho co ban
- `Views/`: giao dien Razor MVC

## 6) Mo ta module nang cao
- Trang tong hop kho: `WarehouseManager/Products`
- Nhap kho: `WarehouseManager/Import`
- Xuat kho: `WarehouseManager/Export`
- Lich su giao dich: `WarehouseManager/History`
- Ton kho theo ngay: `WarehouseManager/StockByDate`

## 7) Kich ban demo de bao ve
1. Dang nhap bang admin.
2. Vao `Kho nang cao`, tim kiem san pham, doi page size.
3. Upload anh cho 1 san pham.
4. Thuc hien 1 phieu nhap kho.
5. Thuc hien 1 phieu xuat kho.
6. Vao lich su giao dich kiem tra du lieu.
7. Vao ton kho theo ngay de doi so lieu den mot ngay bat ky.
