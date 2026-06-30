using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyTrangTrai.Data
{
    /// <summary>
    /// Lớp kết nối CSDL dùng chung cho toàn app.
    /// Tất cả thao tác với SQL Server đều đi qua đây.
    /// </summary>
    public static class DBHelper
    {
        // ====== CHUỖI KẾT NỐI ======
        // Sửa lại "Server" cho khớp máy bạn:
        //   - SQL Server mặc định:        Server=localhost
        //   - SQL Express:                Server=localhost\\SQLEXPRESS
        //   - Dùng tài khoản Windows:     Integrated Security=True
        //   - Dùng tài khoản SQL (sa):    User Id=sa;Password=matkhau;
        private static readonly string ConnectionString =
            @"Server=DESKTOP-18KQFU2\SQLSERVER;Database=QuanLyTrangTrai;User Id=sa;Password=nhk@3636;Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>Tạo và mở một kết nối mới.</summary>
        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Chạy câu lệnh trả về dữ liệu (SELECT / View) → DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// Chạy Stored Procedure trả về dữ liệu → DataTable.
        /// </summary>
        public static DataTable ExecuteStoredProcedureQuery(string spName, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// Chạy Stored Procedure không trả về dữ liệu (INSERT/UPDATE/DELETE).
        /// Trả về số dòng bị ảnh hưởng. Ném SqlException nếu SP báo lỗi (THROW).
        /// </summary>
        public static int ExecuteStoredProcedure(string spName, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Chạy câu lệnh SQL trực tiếp không trả về dữ liệu.
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Lấy 1 giá trị đơn (COUNT, SUM, 1 ô...).
        /// </summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Kiểm tra kết nối CSDL có hoạt động không.</summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    message = "Kết nối thành công!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Lỗi kết nối: " + ex.Message;
                return false;
            }
        }
    }
}
