/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 02_InsertData.sql
   MÔ TẢ  : Chèn dữ liệu mẫu cho các bảng nền
   YÊU CẦU: Chạy SAU file 01_CreateTables.sql
   ----------------------------------------------------------------------------
   LƯU Ý  : File này CHỈ insert dữ liệu nền (danh mục + dữ liệu gốc).
            Dữ liệu phát sinh tồn kho (ChiTietNhap, ThuHoach, ChiTietDonHang)
            sẽ được insert ở bước SAU khi đã tạo Trigger, để tồn kho tự
            cập nhật đúng. Xem cuối file.
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- 1. KhuVuc — Khu vực chăn nuôi
-- ============================================================
INSERT INTO KhuVuc (TenKhuVuc, DienTich, LoaiKhuVuc) VALUES
(N'Chuồng gà A',      200,  N'Chuồng'),
(N'Chuồng heo B',     350,  N'Chuồng'),
(N'Chuồng bò C',      500,  N'Chuồng'),
(N'Đồng cỏ D',        2000, N'Đồng cỏ'),
(N'Ao vịt E',         800,  N'Ao'),
(N'Khu cách ly F',    100,  N'Chuồng');
GO

-- ============================================================
-- 2. LoaiVatNuoi — Phân loại vật nuôi
-- ============================================================
INSERT INTO LoaiVatNuoi (TenLoai, MoTa) VALUES
(N'Gà',  N'Gà thịt và gà đẻ trứng'),
(N'Heo', N'Heo thịt'),
(N'Bò',  N'Bò sữa và bò thịt'),
(N'Vịt', N'Vịt đẻ trứng'),
(N'Dê',  N'Dê thịt');
GO

-- ============================================================
-- 3. NhanVien — Nhân viên trang trại
-- ============================================================
INSERT INTO NhanVien (HoTen, ChucVu, SoDienThoai) VALUES
(N'Nguyễn Văn An',   N'Quản lý trại',     N'0901111111'),
(N'Trần Thị Bình',   N'Bác sĩ thú y',     N'0902222222'),
(N'Lê Văn Cường',    N'Công nhân',        N'0903333333'),
(N'Phạm Thị Dung',   N'Công nhân',        N'0904444444'),
(N'Hoàng Văn Em',    N'Thủ kho',          N'0905555555');
GO

-- ============================================================
-- 4. TaiKhoan — Tài khoản đăng nhập (mật khẩu nên hash ở app)
--    Ở đây để chuỗi mẫu cho dễ test
-- ============================================================
INSERT INTO TaiKhoan (Username, MatKhau, Quyen, MaNV, TrangThai) VALUES
(N'admin',   N'admin123',   N'Admin',     1, 1),
(N'thuy',    N'thuy123',    N'NhanVien',  2, 1),
(N'cuong',   N'cuong123',   N'NhanVien',  3, 1),
(N'thukho',  N'kho123',     N'NhanVien',  5, 1);
GO

-- ============================================================
-- 5. NhaCungCap — Nhà cung cấp vật tư
-- ============================================================
INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai) VALUES
(N'Công ty TĂCN Hòa Phát',  N'KCN Tân Bình, TP.HCM',   N'02811112222'),
(N'Thuốc thú y Vemedim',    N'Cần Thơ',                N'02933334444'),
(N'Cửa hàng dụng cụ Minh',  N'Quận 12, TP.HCM',        N'02855556666');
GO

-- ============================================================
-- 6. VatTu — Danh mục vật tư (SoLuongTon để DEFAULT 0,
--    sẽ tăng qua nghiệp vụ nhập kho)
-- ============================================================
INSERT INTO VatTu (TenVatTu, LoaiVatTu, DonVi) VALUES
(N'Cám gà',              N'Thức ăn', N'kg'),
(N'Cám heo',             N'Thức ăn', N'kg'),
(N'Cỏ khô',              N'Thức ăn', N'kg'),
(N'Vaccine cúm gia cầm', N'Thuốc',   N'liều'),
(N'Vaccine lở mồm',      N'Thuốc',   N'liều'),
(N'Thuốc kháng sinh',    N'Thuốc',   N'lọ'),
(N'Máng ăn',             N'Dụng cụ', N'cái');
GO

-- ============================================================
-- 7. SanPham — Danh mục sản phẩm đầu ra (SoLuongTon DEFAULT 0,
--    sẽ tăng qua nghiệp vụ thu hoạch)
-- ============================================================
INSERT INTO SanPham (TenSP, DonVi) VALUES
(N'Trứng gà',  N'quả'),
(N'Trứng vịt', N'quả'),
(N'Sữa bò',    N'lít'),
(N'Thịt heo',  N'kg'),
(N'Thịt gà',   N'kg');
GO

-- ============================================================
-- 8. KhachHang — Khách hàng
-- ============================================================
INSERT INTO KhachHang (TenKH, DiaChi, SoDienThoai) VALUES
(N'Siêu thị CoopMart',    N'Quận 1, TP.HCM',      N'0911111111'),
(N'Chợ đầu mối Bình Điền', N'Quận 8, TP.HCM',      N'0922222222'),
(N'Nhà hàng Hương Quê',    N'Quận 3, TP.HCM',      N'0933333333'),
(N'Khách lẻ',              N'Vãng lai',            N'0944444444');
GO

-- ============================================================
-- 9. VatNuoi — Vật nuôi (FK đến LoaiVatNuoi & KhuVuc)
--    MaLoai: 1=Gà 2=Heo 3=Bò 4=Vịt 5=Dê
--    MaKhuVuc: 1=ChuồngGàA 2=ChuồngHeoB 3=ChuồngBòC 4=ĐồngCỏD 5=AoVịtE
-- ============================================================
INSERT INTO VatNuoi (TenGoiTen, NgaySinh, GioiTinh, TrangThai, MaLoai, MaKhuVuc) VALUES
(N'Gà mái 01',  '2024-01-15', N'Cái',  N'Khỏe mạnh', 1, 1),
(N'Gà mái 02',  '2024-01-15', N'Cái',  N'Khỏe mạnh', 1, 1),
(N'Gà trống 01','2024-01-10', N'Đực',  N'Khỏe mạnh', 1, 1),
(N'Heo nái 01', '2023-06-20', N'Cái',  N'Khỏe mạnh', 2, 2),
(N'Heo thịt 01','2024-03-01', N'Đực',  N'Đang bệnh', 2, 2),
(N'Bò sữa 01',  '2022-05-10', N'Cái',  N'Khỏe mạnh', 3, 3),
(N'Bò sữa 02',  '2022-08-15', N'Cái',  N'Khỏe mạnh', 3, 4),
(N'Vịt mái 01', '2024-02-01', N'Cái',  N'Khỏe mạnh', 4, 5),
(N'Vịt mái 02', '2024-02-01', N'Cái',  N'Khỏe mạnh', 4, 5),
(N'Dê 01',      '2023-11-11', N'Đực',  N'Khỏe mạnh', 5, 4);
GO

-- ============================================================
-- 10. LichChamSoc — Lịch chăm sóc
-- ============================================================
INSERT INTO LichChamSoc (MaVatNuoi, MaNV, NgayThucHien, MoTa) VALUES
(1, 3, '2024-06-01', N'Cho ăn cám, vệ sinh chuồng'),
(4, 3, '2024-06-01', N'Cho ăn, tắm rửa'),
(6, 4, '2024-06-02', N'Vắt sữa buổi sáng'),
(7, 4, '2024-06-02', N'Vắt sữa buổi sáng'),
(5, 2, '2024-06-03', N'Kiểm tra sức khỏe, theo dõi bệnh');
GO

-- ============================================================
-- 11. BenhAn — Hồ sơ bệnh án
-- ============================================================
INSERT INTO BenhAn (MaVatNuoi, NgayPhatHien, TrieuChung, ChuanDoan, KetQua) VALUES
(5, '2024-06-03', N'Bỏ ăn, sốt, ho', N'Viêm phổi', N'Đang điều trị'),
(2, '2024-05-20', N'Rụng lông, giảm đẻ', N'Thiếu dinh dưỡng', N'Khỏi');
GO

-- ============================================================
-- 12. TiemPhong — Lịch sử tiêm phòng
--     (LƯU Ý: sẽ trừ tồn kho vaccine khi có Trigger TR02,
--      nên phần này hãy chạy SAU khi tạo Trigger + nhập kho.
--      Tạm thời comment lại, mở khi tới bước Trigger.)
-- ============================================================
-- INSERT INTO TiemPhong (MaVatNuoi, LoaiVaccine, NgayTiem, NgayTiepTheo) VALUES
-- (1, N'Vaccine cúm gia cầm', '2024-04-01', '2024-10-01'),
-- (6, N'Vaccine lở mồm',      '2024-04-05', '2024-10-05');
-- GO


/* ============================================================================
   PHẦN DỮ LIỆU PHÁT SINH TỒN KHO — CHẠY SAU KHI ĐÃ TẠO TRIGGER
   ----------------------------------------------------------------------------
   Các bảng dưới đây sẽ kích hoạt Trigger cập nhật tồn kho:
     - ChiTietNhap     → Trigger TR01 cộng tồn kho VatTu
     - ThuHoach        → Trigger TR03 cộng tồn kho SanPham
     - ChiTietDonHang  → Trigger TR04 trừ tồn kho SanPham
   Vì vậy KHÔNG insert ở đây. Sau khi chạy file Trigger (03_Triggers.sql),
   ta sẽ chạy file 02b_InsertTransactionData.sql riêng để tồn kho tự đúng.
   ============================================================================ */


-- ============================================================
-- KIỂM TRA: đếm số dòng mỗi bảng vừa insert
-- ============================================================
SELECT N'KhuVuc'      AS Bang, COUNT(*) AS SoDong FROM KhuVuc
UNION ALL SELECT N'LoaiVatNuoi', COUNT(*) FROM LoaiVatNuoi
UNION ALL SELECT N'NhanVien',    COUNT(*) FROM NhanVien
UNION ALL SELECT N'TaiKhoan',    COUNT(*) FROM TaiKhoan
UNION ALL SELECT N'NhaCungCap',  COUNT(*) FROM NhaCungCap
UNION ALL SELECT N'VatTu',       COUNT(*) FROM VatTu
UNION ALL SELECT N'SanPham',     COUNT(*) FROM SanPham
UNION ALL SELECT N'KhachHang',   COUNT(*) FROM KhachHang
UNION ALL SELECT N'VatNuoi',     COUNT(*) FROM VatNuoi
UNION ALL SELECT N'LichChamSoc', COUNT(*) FROM LichChamSoc
UNION ALL SELECT N'BenhAn',      COUNT(*) FROM BenhAn;
GO

PRINT N'>>> Đã chèn dữ liệu mẫu nền thành công!';
GO