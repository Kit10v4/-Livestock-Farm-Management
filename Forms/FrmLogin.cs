using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;
using QuanLyTrangTrai.Models;

namespace QuanLyTrangTrai.Forms
{
    /// <summary>
    /// Form đăng nhập — gọi Stored Procedure sp_DangNhap.
    /// Lưu ý: mật khẩu ở đây gửi thẳng (plain text) cho khớp dữ liệu mẫu.
    /// Khi triển khai thật nên hash mật khẩu trước khi gửi.
    /// </summary>
    public class FrmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private CheckBox chkShowPass;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng nhập - Quản lý Trang trại";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ TRANG TRẠI",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 92, 153),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 25),
                Size = new Size(360, 35)
            };

            lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(40, 90), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtUsername = new TextBox { Location = new Point(160, 87), Size = new Size(200, 28), Font = new Font("Segoe UI", 10) };

            lblPass = new Label { Text = "Mật khẩu:", Location = new Point(40, 135), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPassword = new TextBox { Location = new Point(160, 132), Size = new Size(200, 28), Font = new Font("Segoe UI", 10), UseSystemPasswordChar = true };

            chkShowPass = new CheckBox { Text = "Hiện mật khẩu", Location = new Point(160, 165), AutoSize = true, Font = new Font("Segoe UI", 8) };
            chkShowPass.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;

            btnLogin = new Button
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(160, 200),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(31, 92, 153),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;

            // Cho phép nhấn Enter để đăng nhập
            this.AcceptButton = btnLogin;

            this.Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, chkShowPass, btnLogin });

            // Gợi ý tài khoản mẫu
            var lblHint = new Label
            {
                Text = "Tài khoản mẫu: admin / admin123",
                Location = new Point(40, 250),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };
            this.Controls.Add(lblHint);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DBHelper.ExecuteStoredProcedureQuery("sp_DangNhap",
                    new SqlParameter("@Username", username),
                    new SqlParameter("@MatKhau", password));

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    Session.MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]);
                    Session.Username = row["Username"].ToString();
                    Session.Quyen = row["Quyen"].ToString();
                    Session.HoTen = row["HoTen"]?.ToString();
                    Session.ChucVu = row["ChucVu"]?.ToString();

                    ActivityLogger.Log("Đăng nhập", "Hệ thống");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
