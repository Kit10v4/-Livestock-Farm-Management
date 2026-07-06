/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 05_Functions.sql
   MÔ TẢ  : Tạo 5 Function tính toán
   YÊU CẦU: Chạy SAU file 01–04
   ----------------------------------------------------------------------------
   DANH SÁCH FUNCTION:
     F01 - fn_TinhTuoiVatNuoi      : tính số ngày tuổi của vật nuôi
     F02 - fn_TongThuHoachTheoLoai : tổng sản lượng 1 loại SP trong năm
     F03 - fn_DoanhThuTheoThang    : tổng doanh thu đơn hàng trong tháng
     F04 - fn_SoVatNuoiTrongKhu    : đếm số vật nuôi trong 1 khu vực
     F05 - fn_KiemTraTonKho        : kiểm tra vật tư đủ tồn kho hay không
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- F01: Tính số ngày tuổi của vật nuôi
-- ============================================================
CREATE OR ALTER FUNCTION fn_TinhTuoiVatNuoi (@MaVatNuoi INT)
RETURNS INT
AS
BEGIN
    DECLARE @NgaySinh DATE;
    DECLARE @SoNgay INT;

    SELECT @NgaySinh = NgaySinh FROM VatNuoi WHERE MaVatNuoi = @MaVatNuoi;

    IF @NgaySinh IS NULL
        RETURN NULL;

    SET @SoNgay = DATEDIFF(DAY, @NgaySinh, GETDATE());
    RETURN @SoNgay;
END
GO

-- ============================================================
-- F02: Tổng sản lượng thu hoạch của 1 loại SP trong 1 năm
-- ============================================================
CREATE OR ALTER FUNCTION fn_TongThuHoachTheoLoai (@MaSP INT, @Nam INT)
RETURNS FLOAT
AS
BEGIN
    DECLARE @Tong FLOAT;

    SELECT @Tong = ISNULL(SUM(SoLuong), 0)
    FROM ThuHoach
    WHERE MaSP = @MaSP
      AND YEAR(NgayThuHoach) = @Nam;

    RETURN @Tong;
END
GO

-- ============================================================
-- F03: Tổng doanh thu từ đơn hàng trong 1 tháng/năm
--   Chỉ tính đơn KHÔNG bị hủy
-- ============================================================
CREATE OR ALTER FUNCTION fn_DoanhThuTheoThang (@Thang INT, @Nam INT)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @DoanhThu DECIMAL(18,2);

    SELECT @DoanhThu = ISNULL(SUM(TongTien), 0)
    FROM DonHang
    WHERE MONTH(NgayDat) = @Thang
      AND YEAR(NgayDat) = @Nam
      AND TrangThai <> N'Đã hủy';

    RETURN @DoanhThu;
END
GO

-- ============================================================
-- F04: Đếm số vật nuôi đang ở 1 khu vực
--   Chỉ đếm con còn sống (chưa bán, chưa chết)
-- ============================================================
CREATE OR ALTER FUNCTION fn_SoVatNuoiTrongKhu (@MaKhuVuc INT)
RETURNS INT
AS
BEGIN
    DECLARE @SoLuong INT;

    SELECT @SoLuong = COUNT(*)
    FROM VatNuoi
    WHERE MaKhuVuc = @MaKhuVuc
      AND TrangThai NOT IN (N'Đã bán', N'Chết');

    RETURN @SoLuong;
END
GO

-- ============================================================
-- F05: Kiểm tra vật tư có đủ tồn kho không
--   Trả về 1 (đủ) hoặc 0 (không đủ)
-- ============================================================
CREATE OR ALTER FUNCTION fn_KiemTraTonKho (@MaVatTu INT, @SoLuongCan FLOAT)
RETURNS BIT
AS
BEGIN
    DECLARE @TonKho FLOAT;
    DECLARE @KetQua BIT;

    SELECT @TonKho = SoLuongTon FROM VatTu WHERE MaVatTu = @MaVatTu;

    IF @TonKho IS NULL OR @TonKho < @SoLuongCan
        SET @KetQua = 0;
    ELSE
        SET @KetQua = 1;

    RETURN @KetQua;
END
GO


-- ============================================================
-- KIỂM TRA: chạy thử các function
-- ============================================================
PRINT N'===== Thử nghiệm Function =====';

SELECT MaVatNuoi, TenGoiTen,
       dbo.fn_TinhTuoiVatNuoi(MaVatNuoi) AS SoNgayTuoi
FROM VatNuoi;

SELECT N'Tổng trứng gà năm 2024' AS ChiTieu,
       dbo.fn_TongThuHoachTheoLoai(1, 2024) AS GiaTri;

SELECT N'Doanh thu tháng 6/2024' AS ChiTieu,
       dbo.fn_DoanhThuTheoThang(6, 2024) AS GiaTri;

SELECT MaKhuVuc, TenKhuVuc,
       dbo.fn_SoVatNuoiTrongKhu(MaKhuVuc) AS SoVatNuoi
FROM KhuVuc;

SELECT N'Cám gà đủ cho 100kg?' AS CauHoi,
       dbo.fn_KiemTraTonKho(1, 100) AS KetQua_1LaDu;
GO

PRINT N'>>> Đã tạo thành công 5 Function!';
GO