using System;
using System.Windows.Forms;
using QuanLyTrangTrai.Forms;

namespace QuanLyTrangTrai
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mở form đăng nhập trước
            using (var login = new FrmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    // Đăng nhập thành công → mở form chính
                    Application.Run(new FrmMain());
                }
            }
        }
    }
}
