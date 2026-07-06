using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyTrangTrai.Data;
using QuanLyTrangTrai.Models;

namespace QuanLyTrangTrai.Forms
{
    /// <summary>
    /// Form chính — chứa menu điều hướng đến các chức năng.
    /// Phân quyền: một số menu chỉ Admin mới thấy.
    /// </summary>
    public class FrmMain : Form
    {
        private MenuStrip menuStrip;
        private Panel pnlContent;
        private Label lblWelcome;
        private StatusStrip statusStrip;
        private ListBox lstNhatKy;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Hệ thống Quản lý Trang trại Vật nuôi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ===== MENU =====
            menuStrip = new MenuStrip();
            menuStrip.Font = new Font("Segoe UI", 10);
            menuStrip.BackColor = Color.FromArgb(31, 92, 153);
            menuStrip.ForeColor = Color.White;

            // Menu Vật nuôi
            var mnuVatNuoi = new ToolStripMenuItem("Vật nuôi & Khu vực");
            mnuVatNuoi.DropDownItems.Add("Danh sách vật nuôi", null, (s, e) => OpenForm(new FrmVatNuoi()));
            mnuVatNuoi.DropDownItems.Add("Quản lý khu vực", null, (s, e) => OpenForm(new FrmKhuVuc()));

            // Menu Chăm sóc & Sức khỏe
            var mnuChamSoc = new ToolStripMenuItem("Chăm sóc & Sức khỏe");
            mnuChamSoc.DropDownItems.Add("Lịch chăm sóc", null, (s, e) => OpenForm(new FrmLichChamSoc()));
            mnuChamSoc.DropDownItems.Add("Hồ sơ bệnh án", null, (s, e) => OpenForm(new FrmBenhAn()));
            mnuChamSoc.DropDownItems.Add("Tiêm phòng", null, (s, e) => OpenForm(new FrmTiemPhong()));

            // Menu Kho vật tư
            var mnuKho = new ToolStripMenuItem("Kho vật tư");
            mnuKho.DropDownItems.Add("Tồn kho vật tư", null, (s, e) => OpenForm(new FrmTonKhoVatTu()));
            mnuKho.DropDownItems.Add("Nhập kho", null, (s, e) => OpenForm(new FrmNhapKho()));

            // Menu Thu hoạch & Bán hàng
            var mnuBanHang = new ToolStripMenuItem("Thu hoạch & Bán hàng");
            mnuBanHang.DropDownItems.Add("Ghi nhận thu hoạch", null, (s, e) => OpenForm(new FrmThuHoach()));
            mnuBanHang.DropDownItems.Add("Tồn kho sản phẩm", null, (s, e) => OpenForm(new FrmTonKhoSanPham()));
            mnuBanHang.DropDownItems.Add("Tạo đơn hàng", null, (s, e) => OpenForm(new FrmDonHang()));

            // Menu Quản trị (chỉ Admin)
            var mnuQuanTri = new ToolStripMenuItem("Quản trị");
            mnuQuanTri.DropDownItems.Add("Quản lý nhân viên", null, (s, e) => OpenForm(new FrmNhanVien()));
            mnuQuanTri.DropDownItems.Add("Quản lý khách hàng", null, (s, e) => OpenForm(new FrmKhachHang()));
            mnuQuanTri.DropDownItems.Add("Quản lý nhà cung cấp", null, (s, e) => OpenForm(new FrmNhaCungCap()));
            mnuQuanTri.Enabled = Session.IsAdmin;   // phân quyền

            // Menu Tài khoản
            var mnuTaiKhoan = new ToolStripMenuItem("Tài khoản");
            mnuTaiKhoan.DropDownItems.Add("Đăng xuất", null, (s, e) => DangXuat());
            mnuTaiKhoan.DropDownItems.Add("Thoát", null, (s, e) => Application.Exit());

            menuStrip.Items.AddRange(new ToolStripItem[] {
                mnuVatNuoi, mnuChamSoc, mnuKho, mnuBanHang, mnuQuanTri, mnuTaiKhoan
            });

            // ===== PANEL NỘI DUNG =====
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10)
            };

            if (Session.IsAdmin)
            {
                // Admin: thay phần trống bằng nhật ký giao tác của tất cả tài khoản.
                BuildNhatKyPanel();
            }
            else
            {
                // Tài khoản thường: giữ nguyên màn hình chào như cũ.
                lblWelcome = new Label
                {
                    Text = $"Xin chào, {Session.HoTen ?? Session.Username}!\n" +
                           $"Quyền: {Session.Quyen}\n\n" +
                           "Chọn chức năng từ menu phía trên để bắt đầu.",
                    Font = new Font("Segoe UI", 14),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlContent.Controls.Add(lblWelcome);
            }

            // ===== STATUS BAR =====
            statusStrip = new StatusStrip();
            statusStrip.Items.Add(new ToolStripStatusLabel(
                $"Đăng nhập: {Session.Username} ({Session.Quyen})"));

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(pnlContent);
            this.Controls.Add(statusStrip);
            this.Controls.Add(menuStrip);
        }

        /// <summary>
        /// Dựng panel nhật ký giao tác (chỉ Admin) — hiển thị lịch sử thao tác
        /// của tất cả tài khoản theo mẫu:
        /// [Thời gian] : [Tài khoản] đã thực hiện [thao tác] [chức năng].
        /// </summary>
        private void BuildNhatKyPanel()
        {
            var lblTieuDe = new Label
            {
                Text = $"Xin chào, {Session.HoTen ?? Session.Username} (Admin)",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 92, 153),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            var btnLamMoi = new Button
            {
                Text = "Làm mới nhật ký",
                Dock = DockStyle.Bottom,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 134, 193),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnLamMoi.Click += (s, e) => LoadNhatKy();

            lstNhatKy = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10),
                ForeColor = Color.FromArgb(40, 40, 40),
                BorderStyle = BorderStyle.FixedSingle,
                IntegralHeight = false
            };

            // Thứ tự Add quyết định layout với Dock: Fill thêm trước, Top/Bottom sau.
            pnlContent.Controls.Add(lstNhatKy);
            pnlContent.Controls.Add(lblTieuDe);
            pnlContent.Controls.Add(btnLamMoi);

            LoadNhatKy();
        }

        /// <summary>Nạp lại danh sách nhật ký từ CSDL và định dạng theo mẫu.</summary>
        private void LoadNhatKy()
        {
            if (lstNhatKy == null) return;
            try
            {
                DataTable dt = ActivityLogger.LayNhatKy();
                lstNhatKy.BeginUpdate();
                lstNhatKy.Items.Clear();
                foreach (DataRow r in dt.Rows)
                {
                    lstNhatKy.Items.Add(ActivityLogger.DinhDangDong(
                        Convert.ToDateTime(r["ThoiGian"]),
                        r["TaiKhoan"]?.ToString(),
                        r["ThaoTac"]?.ToString(),
                        r["ChucNang"]?.ToString()));
                }
                if (lstNhatKy.Items.Count == 0)
                    lstNhatKy.Items.Add("(Chưa có giao tác nào được ghi nhận)");
                lstNhatKy.EndUpdate();
            }
            catch (Exception ex)
            {
                lstNhatKy.Items.Clear();
                lstNhatKy.Items.Add("Không tải được nhật ký: " + ex.Message);
            }
        }

        /// <summary>
        /// Mở form con dạng MODELESS (không chặn) để có thể mở NHIỀU form cùng lúc
        /// trong 1 app — cần thiết cho các demo tương tranh (2 giao tác song song).
        /// </summary>
        private void OpenForm(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormClosed += (s, e) => LoadNhatKy();   // cập nhật nhật ký khi đóng
            form.Show();
        }

        private void DangXuat()
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ActivityLogger.Log("Đăng xuất", "Hệ thống");
                Session.Clear();
                Application.Restart();
            }
        }
    }
}
