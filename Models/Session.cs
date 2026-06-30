using System;

namespace QuanLyTrangTrai.Models
{
    /// <summary>
    /// Lưu thông tin người dùng đang đăng nhập (dùng chung toàn app).
    /// Phục vụ phân quyền: Admin thấy tất cả, NhanVien bị giới hạn.
    /// </summary>
    public static class Session
    {
        public static int MaTaiKhoan { get; set; }
        public static string Username { get; set; }
        public static string Quyen { get; set; }       // "Admin" hoặc "NhanVien"
        public static string HoTen { get; set; }
        public static string ChucVu { get; set; }

        public static bool IsAdmin => Quyen == "Admin";

        public static void Clear()
        {
            MaTaiKhoan = 0;
            Username = null;
            Quyen = null;
            HoTen = null;
            ChucVu = null;
        }
    }
}
