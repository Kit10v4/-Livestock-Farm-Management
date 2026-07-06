/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 07_StoredProcedures.sql
   MÔ TẢ  : Tạo 8 Stored Procedure nghiệp vụ — đều có Transaction + TRY/CATCH
   YÊU CẦU: Chạy SAU file 01–06
   ----------------------------------------------------------------------------
   DANH SÁCH STORED PROCEDURE:
     SP01 - sp_ThemVatNuoi      : thêm vật nuôi mới (T01)
     SP02 - sp_ChuyenKhuVuc     : chuyển vật nuôi sang khu vực khác (T02)
     SP03 - sp_GhiNhanBenhAn    : tạo bệnh án + đổi trạng thái vật nuôi (T05)
     SP04 - sp_CapNhatDieuTri   : cập nhật kết quả điều trị (T06)
     SP05 - sp_NhapKho          : tạo phiếu nhập + chi tiết (T08)
     SP06 - sp_TaoDonHang       : tạo đơn hàng + chi tiết (T11)
     SP07 - sp_HuyDonHang       : hủy đơn hàng (T12)
     SP08 - sp_DangNhap         : kiểm tra đăng nhập (cho app desktop)
   ----------------------------------------------------------------------------
   MẪU CHUNG: mọi SP đều bọc BEGIN TRY ... BEGIN CATCH, dùng BEGIN TRANSACTION
              và ROLLBACK khi có lỗi để đảm bảo tính nguyên tử (Atomicity).
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- SP01: Thêm vật nuôi mới (T01)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ThemVatNuoi
    @TenGoiTen  NVARCHAR(100),
    @NgaySinh   DATE,
    @GioiTinh   NVARCHAR(10),
    @MaLoai     INT,
    @MaKhuVuc   INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra loài tồn tại
        IF NOT EXISTS (SELECT 1 FROM LoaiVatNuoi WHERE MaLoai = @MaLoai)
            THROW 50001, N'Loại vật nuôi không tồn tại!', 1;

        -- Kiểm tra khu vực tồn tại
        IF NOT EXISTS (SELECT 1 FROM KhuVuc WHERE MaKhuVuc = @MaKhuVuc)
            THROW 50002, N'Khu vực không tồn tại!', 1;

        INSERT INTO VatNuoi (TenGoiTen, NgaySinh, GioiTinh, TrangThai, MaLoai, MaKhuVuc)
        VALUES (@TenGoiTen, @NgaySinh, @GioiTinh, N'Khỏe mạnh', @MaLoai, @MaKhuVuc);

        COMMIT TRANSACTION;
        PRINT N'Thêm vật nuôi thành công!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP02: Chuyển vật nuôi sang khu vực khác (T02)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ChuyenKhuVuc
    @MaVatNuoi   INT,
    @MaKhuVucMoi INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM VatNuoi WHERE MaVatNuoi = @MaVatNuoi)
            THROW 50003, N'Vật nuôi không tồn tại!', 1;

        IF NOT EXISTS (SELECT 1 FROM KhuVuc WHERE MaKhuVuc = @MaKhuVucMoi)
            THROW 50004, N'Khu vực đích không tồn tại!', 1;

        UPDATE VatNuoi SET MaKhuVuc = @MaKhuVucMoi WHERE MaVatNuoi = @MaVatNuoi;

        COMMIT TRANSACTION;
        PRINT N'Chuyển khu vực thành công!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP03: Ghi nhận bệnh án + đổi trạng thái vật nuôi (T05)
--   Đây là giao tác 2 bước: thêm bệnh án VÀ cập nhật trạng thái
-- ============================================================
CREATE OR ALTER PROCEDURE sp_GhiNhanBenhAn
    @MaVatNuoi    INT,
    @NgayPhatHien DATE,
    @TrieuChung   NVARCHAR(500),
    @ChuanDoan    NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM VatNuoi WHERE MaVatNuoi = @MaVatNuoi)
            THROW 50005, N'Vật nuôi không tồn tại!', 1;

        -- Bước 1: thêm hồ sơ bệnh án
        INSERT INTO BenhAn (MaVatNuoi, NgayPhatHien, TrieuChung, ChuanDoan, KetQua)
        VALUES (@MaVatNuoi, @NgayPhatHien, @TrieuChung, @ChuanDoan, N'Đang điều trị');

        -- Bước 2: cập nhật trạng thái vật nuôi
        UPDATE VatNuoi SET TrangThai = N'Đang bệnh' WHERE MaVatNuoi = @MaVatNuoi;

        COMMIT TRANSACTION;
        PRINT N'Ghi nhận bệnh án thành công!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP04: Cập nhật kết quả điều trị (T06)
--   Nếu khỏi -> đổi trạng thái vật nuôi về 'Khỏe mạnh'
-- ============================================================
CREATE OR ALTER PROCEDURE sp_CapNhatDieuTri
    @MaBenhAn INT,
    @KetQua   NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaVatNuoi INT;
        SELECT @MaVatNuoi = MaVatNuoi FROM BenhAn WHERE MaBenhAn = @MaBenhAn;

        IF @MaVatNuoi IS NULL
            THROW 50006, N'Bệnh án không tồn tại!', 1;

        -- Cập nhật kết quả
        UPDATE BenhAn SET KetQua = @KetQua WHERE MaBenhAn = @MaBenhAn;

        -- Nếu khỏi -> vật nuôi khỏe mạnh; nếu chết -> trạng thái Chết
        IF @KetQua = N'Khỏi'
            UPDATE VatNuoi SET TrangThai = N'Khỏe mạnh' WHERE MaVatNuoi = @MaVatNuoi;
        ELSE IF @KetQua = N'Chết'
            UPDATE VatNuoi SET TrangThai = N'Chết' WHERE MaVatNuoi = @MaVatNuoi;

        COMMIT TRANSACTION;
        PRINT N'Cập nhật điều trị thành công!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP05: Nhập kho vật tư (T08)
--   Nhận danh sách hàng dạng XML để nhập nhiều mặt hàng 1 lần
--   Trigger TR01 sẽ tự cộng tồn kho
-- ============================================================
CREATE OR ALTER PROCEDURE sp_NhapKho
    @MaNCC        INT,
    @MaNV         INT,
    @DanhSachHang XML
    /* Định dạng XML:
       <Hang>
         <Item MaVatTu="1" SoLuong="100" DonGia="12000"/>
         <Item MaVatTu="2" SoLuong="50"  DonGia="15000"/>
       </Hang>
    */
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC)
            THROW 50007, N'Nhà cung cấp không tồn tại!', 1;

        -- Bước 1: tạo phiếu nhập
        INSERT INTO PhieuNhapKho (NgayNhap, MaNCC, MaNV)
        VALUES (GETDATE(), @MaNCC, @MaNV);

        DECLARE @MaPhieu INT = SCOPE_IDENTITY();

        -- Bước 2: tách XML thành các dòng chi tiết
        INSERT INTO ChiTietNhap (MaPhieu, MaVatTu, SoLuong, DonGia)
        SELECT
            @MaPhieu,
            T.Item.value('@MaVatTu', 'INT'),
            T.Item.value('@SoLuong', 'FLOAT'),
            T.Item.value('@DonGia', 'DECIMAL(15,2)')
        FROM @DanhSachHang.nodes('/Hang/Item') AS T(Item);

        COMMIT TRANSACTION;
        PRINT N'Nhập kho thành công! Mã phiếu: ' + CAST(@MaPhieu AS NVARCHAR(10));
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP06: Tạo đơn hàng (T11)
--   Trigger TR04 sẽ kiểm tra & trừ tồn kho, TR05 tính tổng tiền
--   Nếu 1 sản phẩm không đủ tồn -> Trigger báo lỗi -> rollback toàn bộ
-- ============================================================
CREATE OR ALTER PROCEDURE sp_TaoDonHang
    @MaKH      INT,
    @DanhSachSP XML
    /* Định dạng XML:
       <SanPham>
         <Item MaSP="1" SoLuong="40" DonGia="3500"/>
         <Item MaSP="3" SoLuong="20" DonGia="25000"/>
       </SanPham>
    */
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE MaKH = @MaKH)
            THROW 50008, N'Khách hàng không tồn tại!', 1;

        -- Bước 1: tạo đơn hàng (TongTien sẽ được Trigger tính sau)
        INSERT INTO DonHang (MaKH, NgayDat, TrangThai)
        VALUES (@MaKH, GETDATE(), N'Chờ xử lý');

        DECLARE @MaDonHang INT = SCOPE_IDENTITY();

        -- Bước 2: thêm chi tiết (Trigger TR04 trừ tồn, TR05 tính tiền)
        INSERT INTO ChiTietDonHang (MaDonHang, MaSP, SoLuong, DonGia)
        SELECT
            @MaDonHang,
            T.Item.value('@MaSP', 'INT'),
            T.Item.value('@SoLuong', 'FLOAT'),
            T.Item.value('@DonGia', 'DECIMAL(15,2)')
        FROM @DanhSachSP.nodes('/SanPham/Item') AS T(Item);

        COMMIT TRANSACTION;
        PRINT N'Tạo đơn hàng thành công! Mã đơn: ' + CAST(@MaDonHang AS NVARCHAR(10));
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;  -- ném lỗi (vd: "Không đủ sản phẩm") lên cho app hiển thị
    END CATCH
END
GO

-- ============================================================
-- SP07: Hủy đơn hàng (T12)
--   Không cho hủy đơn đã hoàn thành
--   Trigger TR06 sẽ tự hoàn lại tồn kho khi TrangThai = 'Đã hủy'
-- ============================================================
CREATE OR ALTER PROCEDURE sp_HuyDonHang
    @MaDonHang INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThaiHienTai NVARCHAR(50);
        SELECT @TrangThaiHienTai = TrangThai FROM DonHang WHERE MaDonHang = @MaDonHang;

        IF @TrangThaiHienTai IS NULL
            THROW 50009, N'Đơn hàng không tồn tại!', 1;

        IF @TrangThaiHienTai = N'Hoàn thành'
            THROW 50010, N'Không thể hủy đơn hàng đã hoàn thành!', 1;

        IF @TrangThaiHienTai = N'Đã hủy'
            THROW 50011, N'Đơn hàng này đã bị hủy trước đó!', 1;

        -- Đổi trạng thái -> Trigger TR06 tự hoàn tồn kho
        UPDATE DonHang SET TrangThai = N'Đã hủy' WHERE MaDonHang = @MaDonHang;

        COMMIT TRANSACTION;
        PRINT N'Hủy đơn hàng thành công! Tồn kho đã được hoàn lại.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP08: Đăng nhập (cho app desktop)
--   Trả về thông tin tài khoản nếu đúng, NULL nếu sai
--   Lưu ý: so sánh mật khẩu đã hash (app hash trước khi gọi)
-- ============================================================
CREATE OR ALTER PROCEDURE sp_DangNhap
    @Username NVARCHAR(50),
    @MatKhau  NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        tk.MaTaiKhoan,
        tk.Username,
        tk.Quyen,
        nv.HoTen,
        nv.ChucVu
    FROM TaiKhoan tk
    LEFT JOIN NhanVien nv ON tk.MaNV = nv.MaNV
    WHERE tk.Username = @Username
      AND tk.MatKhau = @MatKhau
      AND tk.TrangThai = 1;
END
GO


-- ============================================================
-- KIỂM TRA: chạy thử vài Stored Procedure
-- ============================================================
PRINT N'===== Thử SP01: Thêm vật nuôi mới =====';
EXEC sp_ThemVatNuoi N'Gà mái 03', '2024-04-01', N'Cái', 1, 1;

PRINT N'===== Thử SP08: Đăng nhập =====';
EXEC sp_DangNhap N'admin', N'admin123';

PRINT N'===== Thử SP06: Tạo đơn hàng (mua 10 trứng gà) =====';
DECLARE @xml XML = N'<SanPham><Item MaSP="1" SoLuong="10" DonGia="3500"/></SanPham>';
EXEC sp_TaoDonHang @MaKH = 2, @DanhSachSP = @xml;

PRINT N'===== Thử nghiệm rollback: tạo đơn vượt tồn kho =====';
BEGIN TRY
    DECLARE @xml2 XML = N'<SanPham><Item MaSP="1" SoLuong="99999" DonGia="3500"/></SanPham>';
    EXEC sp_TaoDonHang @MaKH = 2, @DanhSachSP = @xml2;
END TRY
BEGIN CATCH
    PRINT N'>>> Đã rollback đúng! Lỗi: ' + ERROR_MESSAGE();
END CATCH
GO

PRINT N'>>> Đã tạo thành công 8 Stored Procedure!';
GO