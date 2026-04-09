# TEST GUIDE - Inventory Management

Tai lieu test nhanh de demo/bai nop mon ASP.NET.

## A. Dieu kien truoc khi test
- Da cai .NET SDK 8
- SQL Server dang chay
- Connection string hop le trong `appsettings.Development.json` hoac `appsettings.json`

## B. Khoi dong he thong
```bash
dotnet restore
dotnet build
dotnet run
```

Mo trinh duyet:
- [http://localhost:5000](http://localhost:5000)

## C. Tai khoan test
- Admin: `admin@inventory.local` / `123456`
- Staff: `staff@inventory.local` / `123456`

## D. Checklist testcase

### 1) Dang nhap / phan quyen
- [ ] Dang nhap bang Admin thanh cong
- [ ] Dang nhap bang Staff thanh cong
- [ ] Staff truy cap duoc module `WarehouseManager`

### 2) Search + filter + pagination
- [ ] Tim theo ma SP (`SP001`) cho ket qua
- [ ] Tim theo ten san pham cho ket qua
- [ ] Loc theo danh muc hoat dong dung
- [ ] Doi page size (5/10/20/50) hoat dong dung

### 3) Upload anh san pham
- [ ] Upload file `.jpg/.jpeg/.png/.webp` thanh cong
- [ ] Duong dan anh hien thi tren danh sach san pham
- [ ] Upload file sai dinh dang bi chan

### 4) Nhap kho
- [ ] Tao phieu nhap voi so luong hop le
- [ ] Ton kho tang sau khi nhap
- [ ] Lich su giao dich co ban ghi `IMPORT`

### 5) Xuat kho
- [ ] Tao phieu xuat voi so luong hop le
- [ ] Ton kho giam sau khi xuat
- [ ] Neu xuat qua ton, he thong bao loi
- [ ] Lich su giao dich co ban ghi `EXPORT`

### 6) Ton kho theo ngay
- [ ] Chon ngay hien tai, so lieu ton hien thi dung
- [ ] Chon ngay trong qua khu, so lieu thay doi dung logic

## E. Test API (JSON, khong can dang nhap)
Project co san 2 endpoint de kiem tra nhanh:
- `GET /api/DiagnosticsApi/health`
- `GET /api/DiagnosticsApi/db`

Mo file `api-tests.http` (REST Client) hoac dung trinh duyet/curl khi app dang chay.

Luu y: URL cong phu thuoc cach chay:
- `run.bat` / `ASPNETCORE_URLS`: thuong `http://localhost:5000`
- Visual Studio: xem `Properties/launchSettings.json` (`applicationUrl`)

## F. Tieu chi hoan thanh
- Build khong loi
- Goi duoc `GET /api/DiagnosticsApi/health` tra ve JSON `status: ok`
- Dang nhap duoc bang 2 tai khoan mau
- Chay qua it nhat 1 lan nhap kho + 1 lan xuat kho
- Xem duoc lich su va ton kho theo ngay
