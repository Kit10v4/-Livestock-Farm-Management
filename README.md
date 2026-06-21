# HƯỚNG DẪN CHẠY APP QUẢN LÝ TRANG TRẠI (C# WinForms)

## 1. Yêu cầu môi trường

- **Visual Studio 2022** (hoặc mới hơn) — bản Community miễn phí là đủ
- **.NET 8.0 SDK** (cài kèm Visual Studio, chọn workload ".NET Desktop Development")
- **SQL Server** đã chạy file SQL tạo CSDL (01 → 07)

## 2. Cấu trúc thư mục

```
QuanLyTrangTrai_App/
├── QuanLyTrangTrai.csproj      → file project
├── Program.cs                   → điểm khởi động (mở form đăng nhập)
├── Data/
│   └── DBHelper.cs              → lớp kết nối CSDL dùng chung
├── Models/
│   └── Session.cs               → lưu thông tin user đăng nhập
└── Forms/
    ├── FrmLogin.cs              → đăng nhập (gọi sp_DangNhap)
    ├── FrmMain.cs               → form chính + menu + phân quyền
    ├── FrmVatNuoi.cs            → quản lý vật nuôi
    ├── BaseDanhMucForm.cs       → CRUD danh mục (khu vực, NV, KH, NCC)
    ├── FrmSucKhoe.cs            → lịch chăm sóc, bệnh án, tiêm phòng
    ├── FrmKhoThuHoach.cs        → tồn kho, nhập kho, thu hoạch
    └── FrmDonHang.cs            → tạo & hủy đơn hàng
```

## 3. Các bước chạy

### Bước 1: Chuẩn bị CSDL
Mở SSMS, chạy lần lượt 7 file SQL theo thứ tự:
```
01_CreateTables.sql
02_InsertData.sql
03_Triggers.sql
04_InsertTransactionData.sql
05_Functions.sql
06_Views.sql
07_StoredProcedures.sql
```

### Bước 2: Sửa chuỗi kết nối
Mở file `Data/DBHelper.cs`, sửa dòng `ConnectionString` cho khớp máy bạn:

```csharp
// Nếu dùng SQL Server Express:
@"Server=localhost\SQLEXPRESS;Database=QuanLyTrangTrai;Integrated Security=True;TrustServerCertificate=True;"

// Nếu dùng SQL Server bản đầy đủ:
@"Server=localhost;Database=QuanLyTrangTrai;Integrated Security=True;TrustServerCertificate=True;"

// Nếu dùng tài khoản SQL (sa):
@"Server=localhost;Database=QuanLyTrangTrai;User Id=sa;Password=MAT_KHAU_CUA_BAN;TrustServerCertificate=True;"
```

> Để biết tên Server: mở SSMS, xem ô "Server name" lúc đăng nhập.

### Bước 3: Mở project và chạy
1. Mở Visual Studio → **Open a project or solution** → chọn `QuanLyTrangTrai.csproj`
2. Visual Studio tự khôi phục package `Microsoft.Data.SqlClient` (cần mạng lần đầu)
3. Nhấn **F5** để chạy

### Bước 4: Đăng nhập
Tài khoản mẫu (đã có trong file 02_InsertData.sql):

| Username | Mật khẩu | Quyền |
|----------|----------|-------|
| admin    | admin123 | Admin (thấy tất cả menu) |
| thuy     | thuy123  | NhanVien |
| cuong    | cuong123 | NhanVien |

## 4. Các chức năng

| Menu | Chức năng | Đối tượng SQL gọi tới |
|------|-----------|----------------------|
| Vật nuôi & Khu vực | Thêm, chuyển khu vực | `sp_ThemVatNuoi`, `sp_ChuyenKhuVuc`, `vw_DanhSachVatNuoi` |
| Chăm sóc & Sức khỏe | Lịch chăm sóc, bệnh án, tiêm phòng | `sp_GhiNhanBenhAn`, `sp_CapNhatDieuTri`, Trigger TR02 |
| Kho vật tư | Tồn kho, nhập kho | `sp_NhapKho`, `vw_TonKhoVatTu`, Trigger TR01 |
| Thu hoạch & Bán hàng | Thu hoạch, tạo/hủy đơn | `sp_TaoDonHang`, `sp_HuyDonHang`, Trigger TR03–TR06 |
| Quản trị (chỉ Admin) | NV, KH, NCC | CRUD trực tiếp |

## 5. Điểm nhấn về CSDL trong app

- **App "mỏng"**: toàn bộ logic nghiệp vụ nằm ở SQL (SP/Trigger), app chỉ gọi xuống.
- **Transaction**: khi tạo đơn hàng vượt tồn kho, Trigger báo lỗi → SP rollback → app hiện thông báo, dữ liệu không bị sai.
- **Phân quyền**: menu "Quản trị" chỉ bật khi đăng nhập bằng tài khoản Admin.
- **Tồn kho tự động**: nhập kho/thu hoạch/bán hàng đều để Trigger cập nhật tồn kho, app không tự tính.

## 6. Lỗi thường gặp

| Lỗi | Nguyên nhân | Cách sửa |
|-----|-------------|----------|
| "Lỗi kết nối CSDL" | Sai ConnectionString | Sửa lại Server trong DBHelper.cs |
| "Cannot open database" | Chưa chạy file SQL tạo CSDL | Chạy file 01–07 trong SSMS |
| Tiếng Việt bị lỗi font | Thiếu N'...' trong SQL | File SQL đã có sẵn, không lo |
| "Không đủ sản phẩm" khi bán | Tồn kho thật sự không đủ | Đúng nghiệp vụ — nhập thêm hoặc thu hoạch |
"# -Livestock-Farm-Management" 
