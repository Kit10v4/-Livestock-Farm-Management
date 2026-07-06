/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 06_Views.sql
   MÔ TẢ  : Tạo 6 View phục vụ các màn hình danh sách của app
   YÊU CẦU: Chạy SAU file 01–05
   ----------------------------------------------------------------------------
   DANH SÁCH VIEW:
     V01 - vw_DanhSachVatNuoi  : thông tin vật nuôi kèm tên loài, tên khu vực
     V02 - vw_TonKhoVatTu      : tồn kho vật tư hiện tại
     V03 - vw_TonKhoSanPham    : tồn kho sản phẩm hiện tại
     V04 - vw_LichSuBenh       : lịch sử bệnh án kèm thông tin vật nuôi
     V05 - vw_DonHangChiTiet   : chi tiết đơn hàng kèm tên KH, tên SP
     V06 - vw_ThuHoachTheoThang: tổng sản lượng thu hoạch theo tháng
   ----------------------------------------------------------------------------
   GỢI Ý CHO APP: mỗi View tương ứng 1 màn hình danh sách.
                  App chỉ cần: SELECT * FROM <tên_view>
   ============================================================================ */

USE QuanLyTrangTrai;
GO

-- ============================================================
-- V01: Danh sách vật nuôi đầy đủ (kèm tên loài, khu vực, tuổi)
-- ============================================================
CREATE OR ALTER VIEW vw_DanhSachVatNuoi
AS
SELECT
    vn.MaVatNuoi,
    vn.TenGoiTen,
    lvn.TenLoai,
    kv.TenKhuVuc,
    vn.GioiTinh,
    vn.NgaySinh,
    dbo.fn_TinhTuoiVatNuoi(vn.MaVatNuoi) AS SoNgayTuoi,
    vn.TrangThai
FROM VatNuoi vn
LEFT JOIN LoaiVatNuoi lvn ON vn.MaLoai = lvn.MaLoai
LEFT JOIN KhuVuc kv ON vn.MaKhuVuc = kv.MaKhuVuc;
GO

-- ============================================================
-- V02: Tồn kho vật tư
-- ============================================================
CREATE OR ALTER VIEW vw_TonKhoVatTu
AS
SELECT
    MaVatTu,
    TenVatTu,
    LoaiVatTu,
    SoLuongTon,
    DonVi,
    CASE WHEN SoLuongTon < 10 THEN N'Sắp hết'
         WHEN SoLuongTon < 50 THEN N'Trung bình'
         ELSE N'Đủ' END AS TinhTrang
FROM VatTu;
GO

-- ============================================================
-- V03: Tồn kho sản phẩm
-- ============================================================
CREATE OR ALTER VIEW vw_TonKhoSanPham
AS
SELECT
    MaSP,
    TenSP,
    SoLuongTon,
    DonVi
FROM SanPham;
GO

-- ============================================================
-- V04: Lịch sử bệnh án kèm thông tin vật nuôi
-- ============================================================
CREATE OR ALTER VIEW vw_LichSuBenh
AS
SELECT
    ba.MaBenhAn,
    vn.MaVatNuoi,
    vn.TenGoiTen,
    lvn.TenLoai,
    ba.NgayPhatHien,
    ba.TrieuChung,
    ba.ChuanDoan,
    ba.KetQua
FROM BenhAn ba
INNER JOIN VatNuoi vn ON ba.MaVatNuoi = vn.MaVatNuoi
LEFT JOIN LoaiVatNuoi lvn ON vn.MaLoai = lvn.MaLoai;
GO

-- ============================================================
-- V05: Chi tiết đơn hàng kèm tên khách hàng, tên sản phẩm
-- ============================================================
CREATE OR ALTER VIEW vw_DonHangChiTiet
AS
SELECT
    dh.MaDonHang,
    kh.TenKH,
    dh.NgayDat,
    sp.TenSP,
    ct.SoLuong,
    ct.DonGia,
    (ct.SoLuong * ct.DonGia) AS ThanhTien,
    dh.TongTien,
    dh.TrangThai
FROM DonHang dh
INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
INNER JOIN ChiTietDonHang ct ON dh.MaDonHang = ct.MaDonHang
INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP;
GO

-- ============================================================
-- V06: Tổng sản lượng thu hoạch theo tháng, theo loại sản phẩm
-- ============================================================
CREATE OR ALTER VIEW vw_ThuHoachTheoThang
AS
SELECT
    YEAR(th.NgayThuHoach) AS Nam,
    MONTH(th.NgayThuHoach) AS Thang,
    sp.TenSP,
    sp.DonVi,
    SUM(th.SoLuong) AS TongSanLuong
FROM ThuHoach th
INNER JOIN SanPham sp ON th.MaSP = sp.MaSP
GROUP BY YEAR(th.NgayThuHoach), MONTH(th.NgayThuHoach), sp.TenSP, sp.DonVi;
GO


-- ============================================================
-- KIỂM TRA: chạy thử các view
-- ============================================================
PRINT N'===== V01: Danh sách vật nuôi =====';
SELECT * FROM vw_DanhSachVatNuoi;

PRINT N'===== V02: Tồn kho vật tư =====';
SELECT * FROM vw_TonKhoVatTu;

PRINT N'===== V03: Tồn kho sản phẩm =====';
SELECT * FROM vw_TonKhoSanPham;

PRINT N'===== V05: Chi tiết đơn hàng =====';
SELECT * FROM vw_DonHangChiTiet;

PRINT N'===== V06: Thu hoạch theo tháng =====';
SELECT * FROM vw_ThuHoachTheoThang;
GO

PRINT N'>>> Đã tạo thành công 6 View!';
GO