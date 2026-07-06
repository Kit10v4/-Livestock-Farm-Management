/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 04_InsertTransactionData.sql
   MÔ TẢ  : Chèn dữ liệu phát sinh tồn kho — chạy SAU khi đã tạo Trigger
   YÊU CẦU: Chạy SAU file 01, 02, 03
   ----------------------------------------------------------------------------
   Khi insert vào các bảng dưới, Trigger sẽ TỰ ĐỘNG cập nhật tồn kho:
     - PhieuNhapKho + ChiTietNhap → TR01 cộng tồn kho VatTu
     - TiemPhong                  → TR02 trừ tồn kho vaccine
     - ThuHoach                   → TR03 cộng tồn kho SanPham
     - DonHang + ChiTietDonHang   → TR04 trừ tồn SP + TR05 tính tổng tiền
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- 1. NHẬP KHO — Trigger TR01 sẽ cộng tồn kho VatTu
-- ============================================================
-- Phiếu nhập 1: từ NCC Hòa Phát (thức ăn), NV thủ kho lập
INSERT INTO PhieuNhapKho (NgayNhap, MaNCC, MaNV) VALUES ('2024-05-01', 1, 5);
DECLARE @Phieu1 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieu, MaVatTu, SoLuong, DonGia) VALUES
(@Phieu1, 1, 500, 12000),   -- Cám gà 500kg
(@Phieu1, 2, 300, 15000),   -- Cám heo 300kg
(@Phieu1, 3, 200, 8000);    -- Cỏ khô 200kg
GO

-- Phiếu nhập 2: từ NCC Vemedim (thuốc/vaccine)
INSERT INTO PhieuNhapKho (NgayNhap, MaNCC, MaNV) VALUES ('2024-05-02', 2, 5);
DECLARE @Phieu2 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieu, MaVatTu, SoLuong, DonGia) VALUES
(@Phieu2, 4, 50, 25000),    -- Vaccine cúm gia cầm 50 liều
(@Phieu2, 5, 30, 40000),    -- Vaccine lở mồm 30 liều
(@Phieu2, 6, 20, 35000);    -- Thuốc kháng sinh 20 lọ
GO

-- Phiếu nhập 3: dụng cụ
INSERT INTO PhieuNhapKho (NgayNhap, MaNCC, MaNV) VALUES ('2024-05-03', 3, 5);
DECLARE @Phieu3 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieu, MaVatTu, SoLuong, DonGia) VALUES
(@Phieu3, 7, 15, 50000);    -- Máng ăn 15 cái
GO

-- ============================================================
-- 2. TIÊM PHÒNG — Trigger TR02 sẽ trừ tồn kho vaccine
--    (Tên vaccine phải khớp TenVatTu trong bảng VatTu)
-- ============================================================
INSERT INTO TiemPhong (MaVatNuoi, LoaiVaccine, NgayTiem, NgayTiepTheo) VALUES
(1, N'Vaccine cúm gia cầm', '2024-05-10', '2024-11-10'),
(2, N'Vaccine cúm gia cầm', '2024-05-10', '2024-11-10'),
(3, N'Vaccine cúm gia cầm', '2024-05-10', '2024-11-10'),
(6, N'Vaccine lở mồm',      '2024-05-12', '2024-11-12'),
(7, N'Vaccine lở mồm',      '2024-05-12', '2024-11-12');
GO

-- ============================================================
-- 3. THU HOẠCH — Trigger TR03 sẽ cộng tồn kho SanPham
--    MaSP: 1=Trứng gà 2=Trứng vịt 3=Sữa bò 4=Thịt heo 5=Thịt gà
-- ============================================================
INSERT INTO ThuHoach (MaVatNuoi, MaSP, NgayThuHoach, SoLuong) VALUES
(1, 1, '2024-06-01', 30),    -- Gà mái 01 → 30 trứng gà
(2, 1, '2024-06-01', 28),    -- Gà mái 02 → 28 trứng gà
(8, 2, '2024-06-01', 25),    -- Vịt mái 01 → 25 trứng vịt
(9, 2, '2024-06-01', 22),    -- Vịt mái 02 → 22 trứng vịt
(6, 3, '2024-06-02', 15),    -- Bò sữa 01 → 15 lít sữa
(7, 3, '2024-06-02', 18);    -- Bò sữa 02 → 18 lít sữa
GO

-- ============================================================
-- 4. ĐƠN HÀNG — Trigger TR04 trừ tồn SP, TR05 tính tổng tiền
-- ============================================================
-- Đơn hàng 1: Siêu thị CoopMart mua trứng gà + sữa
INSERT INTO DonHang (MaKH, NgayDat) VALUES (1, '2024-06-05');
DECLARE @DH1 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietDonHang (MaDonHang, MaSP, SoLuong, DonGia) VALUES
(@DH1, 1, 40, 3500),    -- 40 trứng gà x 3500
(@DH1, 3, 20, 25000);   -- 20 lít sữa x 25000
GO

-- Đơn hàng 2: Nhà hàng Hương Quê mua trứng vịt
INSERT INTO DonHang (MaKH, NgayDat) VALUES (3, '2024-06-06');
DECLARE @DH2 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietDonHang (MaDonHang, MaSP, SoLuong, DonGia) VALUES
(@DH2, 2, 30, 4000);    -- 30 trứng vịt x 4000
GO


-- ============================================================
-- KIỂM TRA TỒN KHO SAU CÁC NGHIỆP VỤ
-- ============================================================
PRINT N'===== TỒN KHO VẬT TƯ (sau nhập kho & tiêm phòng) =====';
SELECT TenVatTu, LoaiVatTu, SoLuongTon, DonVi FROM VatTu ORDER BY MaVatTu;

PRINT N'===== TỒN KHO SẢN PHẨM (sau thu hoạch & bán hàng) =====';
SELECT TenSP, SoLuongTon, DonVi FROM SanPham ORDER BY MaSP;

PRINT N'===== TỔNG TIỀN ĐƠN HÀNG (tự tính qua Trigger TR05) =====';
SELECT MaDonHang, MaKH, NgayDat, TongTien, TrangThai FROM DonHang ORDER BY MaDonHang;
GO

/* ----------------------------------------------------------------------------
   KẾT QUẢ MONG ĐỢI:
     - Cám gà: 500, Vaccine cúm gia cầm: 50 - 3 = 47, Vaccine lở mồm: 30 - 2 = 28
     - Trứng gà: 30+28 = 58, rồi bán 40 → còn 18
     - Trứng vịt: 25+22 = 47, rồi bán 30 → còn 17
     - Sữa bò: 15+18 = 33, rồi bán 20 → còn 13
     - Đơn hàng 1 TongTien = 40*3500 + 20*25000 = 140000 + 500000 = 640000
     - Đơn hàng 2 TongTien = 30*4000 = 120000
   ---------------------------------------------------------------------------- */

PRINT N'>>> Đã chèn dữ liệu phát sinh & kiểm tra tồn kho thành công!';
GO