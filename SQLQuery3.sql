/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 03_Triggers.sql
   MÔ TẢ  : Tạo 7 Trigger tự động hóa tồn kho, tổng tiền, cảnh báo
   YÊU CẦU: Chạy SAU file 01 và 02
   ----------------------------------------------------------------------------
   DANH SÁCH TRIGGER:
     TR01 - trg_CapNhatTonKhoNhap   : ChiTietNhap   AFTER INSERT  → cộng tồn VatTu
     TR02 - trg_TruTonKhoTiemPhong  : TiemPhong     AFTER INSERT  → trừ tồn vaccine
     TR03 - trg_CapNhatTonKhoSP     : ThuHoach      AFTER INSERT  → cộng tồn SanPham
     TR04 - trg_TruTonKhoSP         : ChiTietDonHang AFTER INSERT → trừ tồn SanPham
     TR05 - trg_TinhTongTien        : ChiTietDonHang AFTER INS/UPD/DEL → tính TongTien
     TR06 - trg_HoanTonKhoHuy       : DonHang       AFTER UPDATE  → hoàn tồn khi hủy
     TR07 - trg_CanhBaoTonKhoThap   : VatTu         AFTER UPDATE  → cảnh báo tồn thấp
   ----------------------------------------------------------------------------
   GHI CHÚ KỸ THUẬT:
     - Trigger trong SQL Server kích hoạt theo TỪNG CÂU LỆNH, không theo từng dòng.
       Vì vậy bảng ảo "inserted" / "deleted" có thể chứa NHIỀU dòng.
       => Luôn xử lý theo tập hợp (set-based), KHÔNG dùng biến đơn lẻ.
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- TR01: Cộng tồn kho VatTu khi nhập kho
-- ============================================================
CREATE OR ALTER TRIGGER trg_CapNhatTonKhoNhap
ON ChiTietNhap
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE vt
    SET vt.SoLuongTon = vt.SoLuongTon + i.TongSoLuong
    FROM VatTu vt
    INNER JOIN (
        SELECT MaVatTu, SUM(SoLuong) AS TongSoLuong
        FROM inserted
        GROUP BY MaVatTu
    ) i ON vt.MaVatTu = i.MaVatTu;
END
GO

-- ============================================================
-- TR02: Trừ tồn kho vaccine khi tiêm phòng
--   Liên kết theo TÊN: LoaiVaccine (TiemPhong) = TenVatTu (VatTu)
--   Kiểm tra đủ tồn kho, nếu không đủ -> báo lỗi và rollback
-- ============================================================
CREATE OR ALTER TRIGGER trg_TruTonKhoTiemPhong
ON TiemPhong
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra tồn kho có đủ không
    IF EXISTS (
        SELECT 1
        FROM VatTu vt
        INNER JOIN (
            SELECT LoaiVaccine, COUNT(*) AS SoLieu
            FROM inserted
            GROUP BY LoaiVaccine
        ) i ON vt.TenVatTu = i.LoaiVaccine
        WHERE vt.SoLuongTon < i.SoLieu
    )
    BEGIN
        RAISERROR (N'Không đủ vaccine trong kho để tiêm phòng!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Trừ tồn kho (mỗi lần tiêm = 1 liều)
    UPDATE vt
    SET vt.SoLuongTon = vt.SoLuongTon - i.SoLieu
    FROM VatTu vt
    INNER JOIN (
        SELECT LoaiVaccine, COUNT(*) AS SoLieu
        FROM inserted
        GROUP BY LoaiVaccine
    ) i ON vt.TenVatTu = i.LoaiVaccine;
END
GO

-- ============================================================
-- TR03: Cộng tồn kho SanPham khi thu hoạch
-- ============================================================
CREATE OR ALTER TRIGGER trg_CapNhatTonKhoSP
ON ThuHoach
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE sp
    SET sp.SoLuongTon = sp.SoLuongTon + i.TongSoLuong
    FROM SanPham sp
    INNER JOIN (
        SELECT MaSP, SUM(SoLuong) AS TongSoLuong
        FROM inserted
        GROUP BY MaSP
    ) i ON sp.MaSP = i.MaSP;
END
GO

-- ============================================================
-- TR04: Trừ tồn kho SanPham khi thêm chi tiết đơn hàng
--   Kiểm tra đủ tồn kho trước khi trừ
-- ============================================================
CREATE OR ALTER TRIGGER trg_TruTonKhoSP
ON ChiTietDonHang
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra tồn kho có đủ không
    IF EXISTS (
        SELECT 1
        FROM SanPham sp
        INNER JOIN (
            SELECT MaSP, SUM(SoLuong) AS TongSoLuong
            FROM inserted
            GROUP BY MaSP
        ) i ON sp.MaSP = i.MaSP
        WHERE sp.SoLuongTon < i.TongSoLuong
    )
    BEGIN
        RAISERROR (N'Không đủ sản phẩm trong kho để bán!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Trừ tồn kho
    UPDATE sp
    SET sp.SoLuongTon = sp.SoLuongTon - i.TongSoLuong
    FROM SanPham sp
    INNER JOIN (
        SELECT MaSP, SUM(SoLuong) AS TongSoLuong
        FROM inserted
        GROUP BY MaSP
    ) i ON sp.MaSP = i.MaSP;
END
GO

-- ============================================================
-- TR05: Tính lại TongTien của DonHang khi chi tiết thay đổi
--   Xử lý cả INSERT, UPDATE, DELETE
-- ============================================================
CREATE OR ALTER TRIGGER trg_TinhTongTien
ON ChiTietDonHang
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Gom tất cả MaDonHang bị ảnh hưởng (từ cả inserted và deleted)
    ;WITH DonHangAnhHuong AS (
        SELECT MaDonHang FROM inserted
        UNION
        SELECT MaDonHang FROM deleted
    )
    UPDATE dh
    SET dh.TongTien = ISNULL((
        SELECT SUM(ct.SoLuong * ct.DonGia)
        FROM ChiTietDonHang ct
        WHERE ct.MaDonHang = dh.MaDonHang
    ), 0)
    FROM DonHang dh
    WHERE dh.MaDonHang IN (SELECT MaDonHang FROM DonHangAnhHuong);
END
GO

-- ============================================================
-- TR06: Hoàn lại tồn kho SanPham khi đơn hàng bị hủy
--   Chỉ kích hoạt khi TrangThai chuyển sang 'Đã hủy'
-- ============================================================
CREATE OR ALTER TRIGGER trg_HoanTonKhoHuy
ON DonHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý đơn vừa chuyển sang 'Đã hủy' (trước đó chưa hủy)
    IF UPDATE(TrangThai)
    BEGIN
        UPDATE sp
        SET sp.SoLuongTon = sp.SoLuongTon + ct.TongSoLuong
        FROM SanPham sp
        INNER JOIN (
            SELECT ct.MaSP, SUM(ct.SoLuong) AS TongSoLuong
            FROM ChiTietDonHang ct
            INNER JOIN inserted i ON ct.MaDonHang = i.MaDonHang
            INNER JOIN deleted  d ON d.MaDonHang  = i.MaDonHang
            WHERE i.TrangThai = N'Đã hủy'
              AND d.TrangThai <> N'Đã hủy'
            GROUP BY ct.MaSP
        ) ct ON sp.MaSP = ct.MaSP;
    END
END
GO

-- ============================================================
-- TR07: Cảnh báo khi tồn kho vật tư xuống thấp (< 10 đơn vị)
--   Chỉ in thông báo (PRINT), không chặn giao dịch
-- ============================================================
CREATE OR ALTER TRIGGER trg_CanhBaoTonKhoThap
ON VatTu
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CanhBao NVARCHAR(MAX) = N'';

    SELECT @CanhBao = @CanhBao + N'  - ' + TenVatTu
                      + N' (còn ' + CAST(SoLuongTon AS NVARCHAR(20)) + N' ' + ISNULL(DonVi,N'') + N')' + CHAR(13)
    FROM inserted
    WHERE SoLuongTon < 10;

    IF LEN(@CanhBao) > 0
        PRINT N'>>> CẢNH BÁO TỒN KHO THẤP:' + CHAR(13) + @CanhBao;
END
GO


-- ============================================================
-- KIỂM TRA: liệt kê các trigger đã tạo
-- ============================================================
SELECT name AS [Trigger đã tạo], OBJECT_NAME(parent_id) AS [Trên bảng]
FROM sys.triggers
WHERE is_ms_shipped = 0
ORDER BY name;
GO

PRINT N'>>> Đã tạo thành công 7 Trigger!';
GO