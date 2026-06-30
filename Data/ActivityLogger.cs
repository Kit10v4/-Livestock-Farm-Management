using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Models;

namespace QuanLyTrangTrai.Data
{
    /// <summary>
    /// Ghi & đọc nhật ký giao tác (audit log) của toàn app.
    /// Mẫu log: [Thời gian] : [Tài khoản] đã thực hiện [thao tác] [chức năng].
    /// Bảng NhatKyHoatDong được tạo tự động lần đầu nếu chưa tồn tại.
    /// Mọi lỗi ghi log đều được nuốt để không làm gián đoạn nghiệp vụ chính.
    /// </summary>
    public static class ActivityLogger
    {
        private static bool _ensured;

        /// <summary>Tạo bảng nhật ký nếu chưa có (chỉ chạy 1 lần mỗi phiên).</summary>
        private static void EnsureTable()
        {
            if (_ensured) return;
            DBHelper.ExecuteNonQuery(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'NhatKyHoatDong')
                CREATE TABLE NhatKyHoatDong (
                    MaNhatKy  INT IDENTITY(1,1) PRIMARY KEY,
                    ThoiGian  DATETIME       NOT NULL DEFAULT GETDATE(),
                    TaiKhoan  NVARCHAR(100)  NULL,
                    ThaoTac   NVARCHAR(100)  NULL,
                    ChucNang  NVARCHAR(200)  NULL
                );");
            _ensured = true;
        }

        /// <summary>
        /// Ghi một dòng nhật ký: tài khoản đang đăng nhập đã thực hiện
        /// <paramref name="thaoTac"/> trên <paramref name="chucNang"/>.
        /// </summary>
        public static void Log(string thaoTac, string chucNang)
        {
            try
            {
                EnsureTable();
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO NhatKyHoatDong (TaiKhoan, ThaoTac, ChucNang) VALUES (@tk, @tt, @cn)",
                    new SqlParameter("@tk", (object)(Session.Username ?? "(ẩn danh)")),
                    new SqlParameter("@tt", (object)(thaoTac ?? "")),
                    new SqlParameter("@cn", (object)(chucNang ?? "")));
            }
            catch
            {
                // Ghi log thất bại không được phép ảnh hưởng tới thao tác nghiệp vụ.
            }
        }

        /// <summary>
        /// Lấy nhật ký gần đây nhất (mặc định 200 dòng), mới nhất lên đầu.
        /// </summary>
        public static DataTable LayNhatKy(int soDong = 200)
        {
            EnsureTable();
            return DBHelper.ExecuteQuery(
                $"SELECT TOP ({soDong}) ThoiGian, TaiKhoan, ThaoTac, ChucNang " +
                "FROM NhatKyHoatDong ORDER BY MaNhatKy DESC");
        }

        /// <summary>Định dạng 1 dòng theo mẫu yêu cầu.</summary>
        public static string DinhDangDong(DateTime thoiGian, string taiKhoan, string thaoTac, string chucNang)
        {
            return $"[{thoiGian:dd/MM/yyyy HH:mm:ss}] : [{taiKhoan}] đã thực hiện {thaoTac} {chucNang}";
        }
    }
}
