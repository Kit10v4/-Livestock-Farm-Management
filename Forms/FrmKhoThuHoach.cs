using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;

namespace QuanLyTrangTrai.Forms
{
    // ============================================================
    // FORM TỒN KHO VẬT TƯ (chỉ xem - View vw_TonKhoVatTu)
    // ============================================================
    public class FrmTonKhoVatTu : Form
    {
        public FrmTonKhoVatTu()
        {
            this.Text = "Tồn kho vật tư";
            this.Size = new Size(800, 550);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "TỒN KHO VẬT TƯ", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };
            var btnRefresh = new Button { Text = "Làm mới", Location = new Point(650, 15), Size = new Size(100, 30), FlatStyle = FlatStyle.Flat };

            var grid = new DataGridView { Location = new Point(20, 55), Size = new Size(750, 450), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            Action load = () => {
                grid.DataSource = DBHelper.ExecuteQuery("SELECT * FROM vw_TonKhoVatTu");
                // Tô màu dòng sắp hết
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Cells["TinhTrang"].Value?.ToString() == "Sắp hết")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                }
            };
            btnRefresh.Click += (s, e) => load();
            this.Controls.AddRange(new Control[] { lbl, btnRefresh, grid });
            load();
        }
    }

    // ============================================================
    // FORM TỒN KHO SẢN PHẨM (chỉ xem - View vw_TonKhoSanPham)
    // ============================================================
    public class FrmTonKhoSanPham : Form
    {
        public FrmTonKhoSanPham()
        {
            this.Text = "Tồn kho sản phẩm";
            this.Size = new Size(700, 500);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "TỒN KHO SẢN PHẨM", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };
            var btnRefresh = new Button { Text = "Làm mới", Location = new Point(560, 15), Size = new Size(100, 30), FlatStyle = FlatStyle.Flat };

            var grid = new DataGridView { Location = new Point(20, 55), Size = new Size(640, 400), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            Action load = () => grid.DataSource = DBHelper.ExecuteQuery("SELECT * FROM vw_TonKhoSanPham");
            btnRefresh.Click += (s, e) => load();
            this.Controls.AddRange(new Control[] { lbl, btnRefresh, grid });
            load();
        }
    }

    // ============================================================
    // FORM NHẬP KHO — dùng SP sp_NhapKho (truyền XML nhiều mặt hàng)
    // ============================================================
    public class FrmNhapKho : Form
    {
        private ComboBox cboNCC, cboVatTu;
        private NumericUpDown numSoLuong, numDonGia;
        private DataGridView gridGioHang;
        private Button btnThemDong, btnXoaDong, btnLuuPhieu;
        private DataTable dtGioHang;

        public FrmNhapKho()
        {
            BuildUI();
            LoadCombo();
        }

        private void BuildUI()
        {
            this.Text = "Nhập kho vật tư";
            this.Size = new Size(900, 600);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "PHIẾU NHẬP KHO", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            this.Controls.Add(new Label { Text = "Nhà cung cấp:", Location = new Point(20, 60), AutoSize = true });
            cboNCC = new ComboBox { Location = new Point(130, 57), Size = new Size(250, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cboNCC);

            var grp = new GroupBox { Text = "Thêm mặt hàng vào phiếu", Location = new Point(20, 95), Size = new Size(850, 90) };
            grp.Controls.Add(new Label { Text = "Vật tư:", Location = new Point(15, 35), AutoSize = true });
            cboVatTu = new ComboBox { Location = new Point(70, 32), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVatTu);

            grp.Controls.Add(new Label { Text = "Số lượng:", Location = new Point(290, 35), AutoSize = true });
            numSoLuong = new NumericUpDown { Location = new Point(365, 32), Size = new Size(100, 25), Maximum = 100000, Minimum = 1, Value = 1 };
            grp.Controls.Add(numSoLuong);

            grp.Controls.Add(new Label { Text = "Đơn giá:", Location = new Point(480, 35), AutoSize = true });
            numDonGia = new NumericUpDown { Location = new Point(545, 32), Size = new Size(120, 25), Maximum = 100000000, Increment = 1000 };
            grp.Controls.Add(numDonGia);

            btnThemDong = new Button { Text = "Thêm vào phiếu", Location = new Point(680, 30), Size = new Size(130, 30), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThemDong.Click += BtnThemDong_Click;
            grp.Controls.Add(btnThemDong);

            this.Controls.AddRange(new Control[] { lbl, grp });

            // Giỏ hàng tạm
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaVatTu", typeof(int));
            dtGioHang.Columns.Add("TenVatTu", typeof(string));
            dtGioHang.Columns.Add("SoLuong", typeof(double));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));

            gridGioHang = new DataGridView { Location = new Point(20, 200), Size = new Size(850, 280), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9), DataSource = dtGioHang };
            gridGioHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            gridGioHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridGioHang.EnableHeadersVisualStyles = false;
            this.Controls.Add(gridGioHang);

            btnXoaDong = new Button { Text = "Xóa dòng chọn", Location = new Point(20, 495), Size = new Size(130, 35), FlatStyle = FlatStyle.Flat };
            btnXoaDong.Click += (s, e) => { if (gridGioHang.SelectedRows.Count > 0) dtGioHang.Rows.RemoveAt(gridGioHang.SelectedRows[0].Index); };

            btnLuuPhieu = new Button { Text = "LƯU PHIẾU NHẬP", Location = new Point(680, 495), Size = new Size(190, 40), BackColor = Color.FromArgb(30, 132, 73), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnLuuPhieu.Click += BtnLuuPhieu_Click;

            this.Controls.AddRange(new Control[] { btnXoaDong, btnLuuPhieu });
        }

        private void LoadCombo()
        {
            var dtNCC = DBHelper.ExecuteQuery("SELECT MaNCC, TenNCC FROM NhaCungCap");
            cboNCC.DataSource = dtNCC; cboNCC.DisplayMember = "TenNCC"; cboNCC.ValueMember = "MaNCC";

            var dtVT = DBHelper.ExecuteQuery("SELECT MaVatTu, TenVatTu FROM VatTu");
            cboVatTu.DataSource = dtVT; cboVatTu.DisplayMember = "TenVatTu"; cboVatTu.ValueMember = "MaVatTu";
        }

        private void BtnThemDong_Click(object sender, EventArgs e)
        {
            if (cboVatTu.SelectedValue == null) return;
            dtGioHang.Rows.Add(
                Convert.ToInt32(cboVatTu.SelectedValue),
                cboVatTu.Text,
                (double)numSoLuong.Value,
                numDonGia.Value);
        }

        private void BtnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) { MessageBox.Show("Chưa có mặt hàng nào trong phiếu!"); return; }

            // Tạo XML từ giỏ hàng
            var sb = new StringBuilder("<Hang>");
            foreach (DataRow r in dtGioHang.Rows)
                sb.Append($"<Item MaVatTu=\"{r["MaVatTu"]}\" SoLuong=\"{r["SoLuong"]}\" DonGia=\"{r["DonGia"]}\"/>");
            sb.Append("</Hang>");

            try
            {
                DBHelper.ExecuteStoredProcedure("sp_NhapKho",
                    new SqlParameter("@MaNCC", cboNCC.SelectedValue),
                    new SqlParameter("@MaNV", Models.Session.MaTaiKhoan == 0 ? (object)DBNull.Value : 1), // NV lập phiếu (đơn giản hóa)
                    new SqlParameter("@DanhSachHang", sb.ToString()));
                ActivityLogger.Log("Lưu phiếu", "Nhập kho");
                MessageBox.Show("Lưu phiếu nhập thành công! Tồn kho đã được cập nhật.");
                dtGioHang.Rows.Clear();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }

    // ============================================================
    // FORM THU HOẠCH — insert ThuHoach, Trigger TR03 cộng tồn SP
    // ============================================================
    public class FrmThuHoach : Form
    {
        private DataGridView grid;
        private ComboBox cboVatNuoi, cboSanPham;
        private NumericUpDown numSoLuong;
        private DateTimePicker dtpNgay;
        private Button btnThem, btnLamMoi;

        public FrmThuHoach()
        {
            BuildUI();
            LoadCombo();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Ghi nhận thu hoạch";
            this.Size = new Size(900, 580);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "GHI NHẬN THU HOẠCH", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            var grp = new GroupBox { Text = "Thu hoạch (tự cộng tồn kho sản phẩm)", Location = new Point(20, 50), Size = new Size(850, 100) };
            grp.Controls.Add(new Label { Text = "Vật nuôi:", Location = new Point(15, 35), AutoSize = true });
            cboVatNuoi = new ComboBox { Location = new Point(85, 32), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVatNuoi);

            grp.Controls.Add(new Label { Text = "Sản phẩm:", Location = new Point(280, 35), AutoSize = true });
            cboSanPham = new ComboBox { Location = new Point(355, 32), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboSanPham);

            grp.Controls.Add(new Label { Text = "Số lượng:", Location = new Point(520, 35), AutoSize = true });
            numSoLuong = new NumericUpDown { Location = new Point(595, 32), Size = new Size(90, 25), Maximum = 100000, Minimum = 1, Value = 1 };
            grp.Controls.Add(numSoLuong);

            grp.Controls.Add(new Label { Text = "Ngày:", Location = new Point(15, 70), AutoSize = true });
            dtpNgay = new DateTimePicker { Location = new Point(85, 67), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgay);

            btnThem = new Button { Text = "Ghi nhận", Location = new Point(700, 30), Size = new Size(120, 35), BackColor = Color.FromArgb(30, 132, 73), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;
            grp.Controls.Add(btnThem);

            grid = new DataGridView { Location = new Point(20, 165), Size = new Size(850, 380), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            this.Controls.AddRange(new Control[] { lbl, grp, grid });
        }

        private void LoadCombo()
        {
            var dtVN = DBHelper.ExecuteQuery("SELECT MaVatNuoi, TenGoiTen FROM VatNuoi WHERE TrangThai NOT IN (N'Đã bán', N'Chết')");
            cboVatNuoi.DataSource = dtVN; cboVatNuoi.DisplayMember = "TenGoiTen"; cboVatNuoi.ValueMember = "MaVatNuoi";

            var dtSP = DBHelper.ExecuteQuery("SELECT MaSP, TenSP FROM SanPham");
            cboSanPham.DataSource = dtSP; cboSanPham.DisplayMember = "TenSP"; cboSanPham.ValueMember = "MaSP";
        }

        private void LoadData()
        {
            grid.DataSource = DBHelper.ExecuteQuery(
                @"SELECT th.MaThuHoach, vn.TenGoiTen AS VatNuoi, sp.TenSP AS SanPham,
                         th.NgayThuHoach, th.SoLuong, sp.DonVi
                  FROM ThuHoach th
                  JOIN VatNuoi vn ON th.MaVatNuoi = vn.MaVatNuoi
                  JOIN SanPham sp ON th.MaSP = sp.MaSP
                  ORDER BY th.NgayThuHoach DESC");
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboVatNuoi.SelectedValue == null || cboSanPham.SelectedValue == null)
            { MessageBox.Show("Chọn vật nuôi và sản phẩm!"); return; }
            try
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO ThuHoach (MaVatNuoi, MaSP, NgayThuHoach, SoLuong) VALUES (@vn, @sp, @ngay, @sl)",
                    new SqlParameter("@vn", cboVatNuoi.SelectedValue),
                    new SqlParameter("@sp", cboSanPham.SelectedValue),
                    new SqlParameter("@ngay", dtpNgay.Value.Date),
                    new SqlParameter("@sl", (double)numSoLuong.Value));
                ActivityLogger.Log("Ghi nhận", "Thu hoạch");
                MessageBox.Show("Ghi nhận thu hoạch thành công! Tồn kho sản phẩm đã tăng.");
                LoadData();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}
