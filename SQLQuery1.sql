/* ============================================================================
   DỰ ÁN  : QUẢN LÝ TRANG TRẠI VẬT NUÔI
   FILE   : 01_CreateTables.sql
   MÔ TẢ  : Tạo database và toàn bộ 16 bảng theo đúng thứ tự phụ thuộc
   CÔNG CỤ: Microsoft SQL Server Management Studio (SSMS) - T-SQL
   ----------------------------------------------------------------------------
   THỨ TỰ TẠO BẢNG:
     Bước 1: Database
     Bước 2: Bảng độc lập (không FK)  - KhuVuc, LoaiVatNuoi, NhanVien,
                                         NhaCungCap, VatTu, SanPham, KhachHang
     Bước 3: Bảng phụ thuộc cấp 1      - VatNuoi, TaiKhoan, PhieuNhapKho, DonHang
     Bước 4: Bảng phụ thuộc cấp 2      - LichChamSoc, BenhAn, TiemPhong,
                                         ThuHoach, ChiTietNhap, ChiTietDonHang
   ============================================================================ */

-- ============================================================
-- BƯỚC 1: TẠO DATABASE
-- ============================================================
USE master;
GO

-- Xóa database cũ nếu tồn tại (tiện cho việc chạy lại từ đầu)
IF DB_ID('QuanLyTrangTrai') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyTrangTrai SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyTrangTrai;
END
GO

CREATE DATABASE QuanLyTrangTrai;
GO

USE QuanLyTrangTrai;
GO


-- ============================================================
-- BƯỚC 2: CÁC BẢNG ĐỘC LẬP (không có khóa ngoại)
-- ============================================================

-- ----- 2.1. Bảng KhuVuc -------------------------------------
CREATE TABLE KhuVuc (
    MaKhuVuc    INT IDENTITY(1,1) PRIMARY KEY,
    TenKhuVuc   NVARCHAR(100) NOT NULL,
    DienTich    FLOAT,
    LoaiKhuVuc  NVARCHAR(50)
);
GO

-- ----- 2.2. Bảng LoaiVatNuoi --------------------------------
CREATE TABLE LoaiVatNuoi (
    MaLoai   INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai  NVARCHAR(100) NOT NULL,
    MoTa     NVARCHAR(255)
);
GO

-- ----- 2.3. Bảng NhanVien -----------------------------------
CREATE TABLE NhanVien (
    MaNV         INT IDENTITY(1,1) PRIMARY KEY,
    HoTen        NVARCHAR(100) NOT NULL,
    ChucVu       NVARCHAR(50),
    SoDienThoai  NVARCHAR(15) UNIQUE
);
GO

-- ----- 2.4. Bảng NhaCungCap ---------------------------------
CREATE TABLE NhaCungCap (
    MaNCC        INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC       NVARCHAR(100) NOT NULL,
    DiaChi       NVARCHAR(255),
    SoDienThoai  NVARCHAR(15)
);
GO

-- ----- 2.5. Bảng VatTu --------------------------------------
CREATE TABLE VatTu (
    MaVatTu     INT IDENTITY(1,1) PRIMARY KEY,
    TenVatTu    NVARCHAR(100) NOT NULL,
    LoaiVatTu   NVARCHAR(50),
    DonVi       NVARCHAR(20),
    SoLuongTon  FLOAT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0)
);
GO

-- ----- 2.6. Bảng SanPham ------------------------------------
CREATE TABLE SanPham (
    MaSP        INT IDENTITY(1,1) PRIMARY KEY,
    TenSP       NVARCHAR(100) NOT NULL,
    DonVi       NVARCHAR(20),
    SoLuongTon  FLOAT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0)
);
GO

-- ----- 2.7. Bảng KhachHang ----------------------------------
CREATE TABLE KhachHang (
    MaKH         INT IDENTITY(1,1) PRIMARY KEY,
    TenKH        NVARCHAR(100) NOT NULL,
    DiaChi       NVARCHAR(255),
    SoDienThoai  NVARCHAR(15)
);
GO


-- ============================================================
-- BƯỚC 3: BẢNG PHỤ THUỘC CẤP 1 (FK trỏ đến bảng bước 2)
-- ============================================================

-- ----- 3.1. Bảng VatNuoi ------------------------------------
CREATE TABLE VatNuoi (
    MaVatNuoi   INT IDENTITY(1,1) PRIMARY KEY,
    TenGoiTen   NVARCHAR(100),
    NgaySinh    DATE,
    GioiTinh    NVARCHAR(10) CHECK (GioiTinh IN (N'Đực', N'Cái', N'Chưa xác định')),
    TrangThai   NVARCHAR(50) NOT NULL DEFAULT N'Khỏe mạnh'
                CHECK (TrangThai IN (N'Khỏe mạnh', N'Đang bệnh', N'Đã bán', N'Chết')),
    MaLoai      INT,
    MaKhuVuc    INT,
    CONSTRAINT FK_VatNuoi_LoaiVatNuoi FOREIGN KEY (MaLoai)
        REFERENCES LoaiVatNuoi(MaLoai),
    CONSTRAINT FK_VatNuoi_KhuVuc FOREIGN KEY (MaKhuVuc)
        REFERENCES KhuVuc(MaKhuVuc)
);
GO

-- ----- 3.2. Bảng TaiKhoan (đăng nhập / phân quyền) ----------
CREATE TABLE TaiKhoan (
    MaTaiKhoan  INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau     NVARCHAR(255) NOT NULL,   -- lưu chuỗi đã hash từ app
    Quyen       NVARCHAR(20) NOT NULL DEFAULT N'NhanVien'
                CHECK (Quyen IN (N'Admin', N'NhanVien')),
    MaNV        INT,
    TrangThai   BIT NOT NULL DEFAULT 1,   -- 1 = kích hoạt, 0 = khóa
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV)
        REFERENCES NhanVien(MaNV)
);
GO

-- ----- 3.3. Bảng PhieuNhapKho -------------------------------
CREATE TABLE PhieuNhapKho (
    MaPhieu   INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap  DATE NOT NULL DEFAULT GETDATE(),
    MaNCC     INT,
    MaNV      INT,
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC)
        REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNV)
        REFERENCES NhanVien(MaNV)
);
GO

-- ----- 3.4. Bảng DonHang ------------------------------------
CREATE TABLE DonHang (
    MaDonHang  INT IDENTITY(1,1) PRIMARY KEY,
    MaKH       INT,
    NgayDat    DATE NOT NULL DEFAULT GETDATE(),
    TongTien   DECIMAL(15,2) NOT NULL DEFAULT 0,
    TrangThai  NVARCHAR(50) NOT NULL DEFAULT N'Chờ xử lý'
               CHECK (TrangThai IN (N'Chờ xử lý', N'Đang giao', N'Hoàn thành', N'Đã hủy')),
    CONSTRAINT FK_DonHang_KhachHang FOREIGN KEY (MaKH)
        REFERENCES KhachHang(MaKH)
);
GO


-- ============================================================
-- BƯỚC 4: BẢNG PHỤ THUỘC CẤP 2 (FK trỏ đến bảng bước 3)
-- ============================================================

-- ----- 4.1. Bảng LichChamSoc --------------------------------
CREATE TABLE LichChamSoc (
    MaLich        INT IDENTITY(1,1) PRIMARY KEY,
    MaVatNuoi     INT,
    MaNV          INT,
    NgayThucHien  DATE NOT NULL,
    MoTa          NVARCHAR(500),
    CONSTRAINT FK_LichChamSoc_VatNuoi FOREIGN KEY (MaVatNuoi)
        REFERENCES VatNuoi(MaVatNuoi),
    CONSTRAINT FK_LichChamSoc_NhanVien FOREIGN KEY (MaNV)
        REFERENCES NhanVien(MaNV)
);
GO

-- ----- 4.2. Bảng BenhAn -------------------------------------
CREATE TABLE BenhAn (
    MaBenhAn      INT IDENTITY(1,1) PRIMARY KEY,
    MaVatNuoi     INT,
    NgayPhatHien  DATE NOT NULL,
    TrieuChung    NVARCHAR(500),
    ChuanDoan     NVARCHAR(255),
    KetQua        NVARCHAR(100),
    CONSTRAINT FK_BenhAn_VatNuoi FOREIGN KEY (MaVatNuoi)
        REFERENCES VatNuoi(MaVatNuoi)
);
GO

-- ----- 4.3. Bảng TiemPhong ----------------------------------
CREATE TABLE TiemPhong (
    MaTiem        INT IDENTITY(1,1) PRIMARY KEY,
    MaVatNuoi     INT,
    LoaiVaccine   NVARCHAR(100) NOT NULL,
    NgayTiem      DATE NOT NULL,
    NgayTiepTheo  DATE,
    CONSTRAINT FK_TiemPhong_VatNuoi FOREIGN KEY (MaVatNuoi)
        REFERENCES VatNuoi(MaVatNuoi)
);
GO

-- ----- 4.4. Bảng ThuHoach -----------------------------------
CREATE TABLE ThuHoach (
    MaThuHoach    INT IDENTITY(1,1) PRIMARY KEY,
    MaVatNuoi     INT,
    MaSP          INT,
    NgayThuHoach  DATE NOT NULL,
    SoLuong       FLOAT NOT NULL CHECK (SoLuong > 0),
    CONSTRAINT FK_ThuHoach_VatNuoi FOREIGN KEY (MaVatNuoi)
        REFERENCES VatNuoi(MaVatNuoi),
    CONSTRAINT FK_ThuHoach_SanPham FOREIGN KEY (MaSP)
        REFERENCES SanPham(MaSP)
);
GO

-- ----- 4.5. Bảng ChiTietNhap (khóa chính kép) ---------------
CREATE TABLE ChiTietNhap (
    MaPhieu   INT NOT NULL,
    MaVatTu   INT NOT NULL,
    SoLuong   FLOAT NOT NULL CHECK (SoLuong > 0),
    DonGia    DECIMAL(15,2) CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietNhap PRIMARY KEY (MaPhieu, MaVatTu),
    CONSTRAINT FK_ChiTietNhap_PhieuNhap FOREIGN KEY (MaPhieu)
        REFERENCES PhieuNhapKho(MaPhieu),
    CONSTRAINT FK_ChiTietNhap_VatTu FOREIGN KEY (MaVatTu)
        REFERENCES VatTu(MaVatTu)
);
GO

-- ----- 4.6. Bảng ChiTietDonHang (khóa chính kép) ------------
CREATE TABLE ChiTietDonHang (
    MaDonHang  INT NOT NULL,
    MaSP       INT NOT NULL,
    SoLuong    FLOAT NOT NULL CHECK (SoLuong > 0),
    DonGia     DECIMAL(15,2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaDonHang, MaSP),
    CONSTRAINT FK_ChiTietDH_DonHang FOREIGN KEY (MaDonHang)
        REFERENCES DonHang(MaDonHang),
    CONSTRAINT FK_ChiTietDH_SanPham FOREIGN KEY (MaSP)
        REFERENCES SanPham(MaSP)
);
GO


-- ============================================================
-- KIỂM TRA: liệt kê tất cả bảng đã tạo
-- ============================================================
SELECT TABLE_NAME AS [Danh sách bảng đã tạo]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

PRINT N'>>> Đã tạo thành công database QuanLyTrangTrai với 16 bảng!';
GO