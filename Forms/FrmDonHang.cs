using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;

namespace QuanLyTrangTrai.Forms
{
    /// <summary>
    /// Form tạo & quản lý đơn hàng.
    /// - Tạo đơn: gom giỏ hàng → XML → SP sp_TaoDonHang (Trigger trừ tồn + tính tiền)
    /// - Hủy đơn: SP sp_HuyDonHang (Trigger hoàn tồn kho)
    /// </summary>
    public class FrmDonHang : Form
    {
        private ComboBox cboKhachHang, cboSanPham;
        private NumericUpDown numSoLuong, numDonGia;
        private DataGridView gridGioHang, gridDonHang;
        private Button btnThemDong, btnXoaDong, btnTaoDon, btnHuyDon, btnLamMoi;
        private DataTable dtGioHang;
        private Label lblTongTien;

        public FrmDonHang()
        {
            BuildUI();
            LoadCombo();
            LoadDonHang();
        }

        private void BuildUI()
        {
            this.Text = "Quản lý đơn hàng";
            this.Size = new Size(1000, 720);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "TẠO ĐƠN HÀNG", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            this.Controls.Add(new Label { Text = "Khách hàng:", Location = new Point(20, 55), AutoSize = true });
            cboKhachHang = new ComboBox { Location = new Point(110, 52), Size = new Size(250, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cboKhachHang);

            // Thêm sản phẩm vào đơn
            var grp = new GroupBox { Text = "Thêm sản phẩm vào đơn", Location = new Point(20, 90), Size = new Size(950, 90) };
            grp.Controls.Add(new Label { Text = "Sản phẩm:", Location = new Point(15, 35), AutoSize = true });
            cboSanPham = new ComboBox { Location = new Point(90, 32), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged;
            grp.Controls.Add(cboSanPham);

            grp.Controls.Add(new Label { Text = "Số lượng:", Location = new Point(310, 35), AutoSize = true });
            numSoLuong = new NumericUpDown { Location = new Point(385, 32), Size = new Size(90, 25), Maximum = 100000, Minimum = 1, Value = 1 };
            grp.Controls.Add(numSoLuong);

            grp.Controls.Add(new Label { Text = "Đơn giá:", Location = new Point(490, 35), AutoSize = true });
            numDonGia = new NumericUpDown { Location = new Point(555, 32), Size = new Size(120, 25), Maximum = 100000000, Increment = 500 };
            grp.Controls.Add(numDonGia);

            btnThemDong = new Button { Text = "Thêm vào đơn", Location = new Point(690, 30), Size = new Size(130, 30), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThemDong.Click += BtnThemDong_Click;
            grp.Controls.Add(btnThemDong);

            this.Controls.AddRange(new Control[] { lbl, grp });

            // Giỏ hàng
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSP", typeof(int));
            dtGioHang.Columns.Add("TenSP", typeof(string));
            dtGioHang.Columns.Add("SoLuong", typeof(double));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");

            gridGioHang = new DataGridView { Location = new Point(20, 195), Size = new Size(950, 150), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9), DataSource = dtGioHang };
            StyleGrid(gridGioHang);
            dtGioHang.RowChanged += (s, e) => CapNhatTongTien();
            dtGioHang.RowDeleted += (s, e) => CapNhatTongTien();
            this.Controls.Add(gridGioHang);

            lblTongTien = new Label { Text = "Tổng tiền: 0 đ", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(192, 57, 43), Location = new Point(20, 350), AutoSize = true };
            this.Controls.Add(lblTongTien);

            btnXoaDong = new Button { Text = "Xóa dòng", Location = new Point(250, 348), Size = new Size(100, 30), FlatStyle = FlatStyle.Flat };
            btnXoaDong.Click += (s, e) => { if (gridGioHang.SelectedRows.Count > 0) dtGioHang.Rows.RemoveAt(gridGioHang.SelectedRows[0].Index); };

            btnTaoDon = new Button { Text = "TẠO ĐƠN HÀNG", Location = new Point(770, 345), Size = new Size(200, 40), BackColor = Color.FromArgb(30, 132, 73), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnTaoDon.Click += BtnTaoDon_Click;

            this.Controls.AddRange(new Control[] { btnXoaDong, btnTaoDon });

            // Danh sách đơn hàng đã tạo
            var lbl2 = new Label { Text = "DANH SÁCH ĐƠN HÀNG", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 400), AutoSize = true };

            gridDonHang = new DataGridView { Location = new Point(20, 430), Size = new Size(950, 180), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            StyleGrid(gridDonHang);

            btnHuyDon = new Button { Text = "Hủy đơn đã chọn", Location = new Point(20, 620), Size = new Size(150, 35), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnHuyDon.Click += BtnHuyDon_Click;

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(180, 620), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => LoadDonHang();

            this.Controls.AddRange(new Control[] { lbl2, gridDonHang, btnHuyDon, btnLamMoi });
        }

        private void StyleGrid(DataGridView g)
        {
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.EnableHeadersVisualStyles = false;
        }

        private void LoadCombo()
        {
            var dtKH = DBHelper.ExecuteQuery("SELECT MaKH, TenKH FROM KhachHang");
            cboKhachHang.DataSource = dtKH; cboKhachHang.DisplayMember = "TenKH"; cboKhachHang.ValueMember = "MaKH";

            var dtSP = DBHelper.ExecuteQuery("SELECT MaSP, TenSP, SoLuongTon FROM SanPham");
            cboSanPham.DataSource = dtSP; cboSanPham.DisplayMember = "TenSP"; cboSanPham.ValueMember = "MaSP";
        }

        private void CboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Hiển thị tồn kho hiện có của SP đang chọn (tham khảo)
            if (cboSanPham.SelectedValue == null) return;
        }

        private void BtnThemDong_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;
            dtGioHang.Rows.Add(
                Convert.ToInt32(cboSanPham.SelectedValue),
                cboSanPham.Text,
                (double)numSoLuong.Value,
                numDonGia.Value);
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtGioHang.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);
            lblTongTien.Text = $"Tổng tiền: {tong:N0} đ";
        }

        private void BtnTaoDon_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null) { MessageBox.Show("Chọn khách hàng!"); return; }
            if (dtGioHang.Rows.Count == 0) { MessageBox.Show("Chưa có sản phẩm nào trong đơn!"); return; }

            var sb = new StringBuilder("<SanPham>");
            foreach (DataRow r in dtGioHang.Rows)
                sb.Append($"<Item MaSP=\"{r["MaSP"]}\" SoLuong=\"{r["SoLuong"]}\" DonGia=\"{r["DonGia"]}\"/>");
            sb.Append("</SanPham>");

            try
            {
                DBHelper.ExecuteStoredProcedure("sp_TaoDonHang",
                    new SqlParameter("@MaKH", cboKhachHang.SelectedValue),
                    new SqlParameter("@DanhSachSP", sb.ToString()));
                ActivityLogger.Log("Tạo", "Đơn hàng");
                MessageBox.Show("Tạo đơn hàng thành công! Tồn kho đã được trừ.");
                dtGioHang.Rows.Clear();
                LoadDonHang();
                LoadCombo(); // cập nhật lại tồn kho
            }
            catch (SqlException ex)
            {
                // Trigger TR04 THROW nếu không đủ tồn → toàn bộ rollback
                MessageBox.Show("Không thể tạo đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDonHang()
        {
            gridDonHang.DataSource = DBHelper.ExecuteQuery(
                @"SELECT dh.MaDonHang, kh.TenKH AS KhachHang, dh.NgayDat,
                         dh.TongTien, dh.TrangThai
                  FROM DonHang dh JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                  ORDER BY dh.MaDonHang DESC");
        }

        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            if (gridDonHang.SelectedRows.Count == 0) { MessageBox.Show("Chọn đơn hàng cần hủy!"); return; }
            int maDon = Convert.ToInt32(gridDonHang.SelectedRows[0].Cells["MaDonHang"].Value);

            if (MessageBox.Show($"Hủy đơn hàng #{maDon}? Tồn kho sẽ được hoàn lại.", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DBHelper.ExecuteStoredProcedure("sp_HuyDonHang",
                    new SqlParameter("@MaDonHang", maDon));
                ActivityLogger.Log("Hủy", $"Đơn hàng #{maDon}");
                MessageBox.Show("Hủy đơn thành công! Tồn kho đã được hoàn lại.");
                LoadDonHang();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
