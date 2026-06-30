using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;

namespace QuanLyTrangTrai.Forms
{
    /// <summary>
    /// Form quản lý vật nuôi — đọc từ View vw_DanhSachVatNuoi,
    /// thêm mới qua Stored Procedure sp_ThemVatNuoi.
    /// </summary>
    public class FrmVatNuoi : Form
    {
        private DataGridView grid;
        private ComboBox cboLoai, cboKhuVuc, cboGioiTinh;
        private TextBox txtTen;
        private DateTimePicker dtpNgaySinh;
        private Button btnThem, btnXoa, btnLamMoi, btnChuyenKhu;

        public FrmVatNuoi()
        {
            InitializeComponent();
            LoadCombo();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Vật nuôi";
            this.Size = new Size(950, 600);
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "DANH SÁCH VẬT NUÔI",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 92, 153),
                Location = new Point(20, 15),
                AutoSize = true
            };

            // ===== Khu vực nhập liệu =====
            var grp = new GroupBox
            {
                Text = "Thông tin vật nuôi",
                Location = new Point(20, 50),
                Size = new Size(900, 130),
                Font = new Font("Segoe UI", 9)
            };

            grp.Controls.Add(new Label { Text = "Tên gọi:", Location = new Point(15, 30), AutoSize = true });
            txtTen = new TextBox { Location = new Point(110, 27), Size = new Size(180, 25) };
            grp.Controls.Add(txtTen);

            grp.Controls.Add(new Label { Text = "Loài:", Location = new Point(310, 30), AutoSize = true });
            cboLoai = new ComboBox { Location = new Point(370, 27), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboLoai);

            grp.Controls.Add(new Label { Text = "Khu vực:", Location = new Point(540, 30), AutoSize = true });
            cboKhuVuc = new ComboBox { Location = new Point(620, 27), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboKhuVuc);

            grp.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(15, 70), AutoSize = true });
            cboGioiTinh = new ComboBox { Location = new Point(110, 67), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new object[] { "Đực", "Cái", "Chưa xác định" });
            cboGioiTinh.SelectedIndex = 0;
            grp.Controls.Add(cboGioiTinh);

            grp.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(310, 70), AutoSize = true });
            dtpNgaySinh = new DateTimePicker { Location = new Point(370, 67), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgaySinh);

            // ===== Nút chức năng =====
            btnThem = new Button { Text = "Thêm mới", Location = new Point(20, 190), Size = new Size(100, 35), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;

            btnChuyenKhu = new Button { Text = "Chuyển khu vực", Location = new Point(130, 190), Size = new Size(130, 35), BackColor = Color.FromArgb(202, 111, 30), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnChuyenKhu.Click += BtnChuyenKhu_Click;

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(270, 190), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => { LoadData(); ClearInput(); };

            // ===== Lưới dữ liệu =====
            grid = new DataGridView
            {
                Location = new Point(20, 240),
                Size = new Size(900, 310),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            this.Controls.AddRange(new Control[] { lblTitle, grp, btnThem, btnChuyenKhu, btnLamMoi, grid });
        }

        private void LoadCombo()
        {
            // Load loài vật nuôi
            DataTable dtLoai = DBHelper.ExecuteQuery("SELECT MaLoai, TenLoai FROM LoaiVatNuoi");
            cboLoai.DataSource = dtLoai;
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";

            // Load khu vực
            DataTable dtKhu = DBHelper.ExecuteQuery("SELECT MaKhuVuc, TenKhuVuc FROM KhuVuc");
            cboKhuVuc.DataSource = dtKhu;
            cboKhuVuc.DisplayMember = "TenKhuVuc";
            cboKhuVuc.ValueMember = "MaKhuVuc";
        }

        private void LoadData()
        {
            try
            {
                grid.DataSource = DBHelper.ExecuteQuery("SELECT * FROM vw_DanhSachVatNuoi ORDER BY MaVatNuoi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên gọi!");
                return;
            }

            try
            {
                DBHelper.ExecuteStoredProcedure("sp_ThemVatNuoi",
                    new SqlParameter("@TenGoiTen", txtTen.Text.Trim()),
                    new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                    new SqlParameter("@GioiTinh", cboGioiTinh.SelectedItem.ToString()),
                    new SqlParameter("@MaLoai", cboLoai.SelectedValue),
                    new SqlParameter("@MaKhuVuc", cboKhuVuc.SelectedValue));

                ActivityLogger.Log("Thêm", "Vật nuôi");
                MessageBox.Show("Thêm vật nuôi thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInput();
            }
            catch (SqlException ex)
            {
                // Hiển thị lỗi từ THROW trong Stored Procedure
                MessageBox.Show("Lỗi: " + ex.Message, "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnChuyenKhu_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 vật nuôi trong danh sách!");
                return;
            }

            int maVatNuoi = Convert.ToInt32(grid.SelectedRows[0].Cells["MaVatNuoi"].Value);
            int maKhuVucMoi = Convert.ToInt32(cboKhuVuc.SelectedValue);

            try
            {
                DBHelper.ExecuteStoredProcedure("sp_ChuyenKhuVuc",
                    new SqlParameter("@MaVatNuoi", maVatNuoi),
                    new SqlParameter("@MaKhuVucMoi", maKhuVucMoi));

                ActivityLogger.Log("Chuyển khu vực", "Vật nuôi");
                MessageBox.Show("Chuyển khu vực thành công!");
                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            txtTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Now;
        }
    }
}
