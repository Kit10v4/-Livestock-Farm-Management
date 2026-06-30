using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;

namespace QuanLyTrangTrai.Forms
{
    // ============================================================
    // FORM LỊCH CHĂM SÓC
    // ============================================================
    public class FrmLichChamSoc : Form
    {
        private DataGridView grid;
        private ComboBox cboVatNuoi, cboNhanVien;
        private DateTimePicker dtpNgay;
        private TextBox txtMoTa;
        private Button btnThem, btnLamMoi;

        public FrmLichChamSoc()
        {
            BuildUI();
            LoadCombo();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Lịch chăm sóc";
            this.Size = new Size(900, 580);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "LỊCH CHĂM SÓC VẬT NUÔI", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            var grp = new GroupBox { Text = "Thêm lịch", Location = new Point(20, 50), Size = new Size(850, 120) };
            grp.Controls.Add(new Label { Text = "Vật nuôi:", Location = new Point(15, 30), AutoSize = true });
            cboVatNuoi = new ComboBox { Location = new Point(100, 27), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVatNuoi);

            grp.Controls.Add(new Label { Text = "Nhân viên:", Location = new Point(320, 30), AutoSize = true });
            cboNhanVien = new ComboBox { Location = new Point(410, 27), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboNhanVien);

            grp.Controls.Add(new Label { Text = "Ngày:", Location = new Point(630, 30), AutoSize = true });
            dtpNgay = new DateTimePicker { Location = new Point(700, 27), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgay);

            grp.Controls.Add(new Label { Text = "Mô tả:", Location = new Point(15, 70), AutoSize = true });
            txtMoTa = new TextBox { Location = new Point(100, 67), Size = new Size(510, 25) };
            grp.Controls.Add(txtMoTa);

            btnThem = new Button { Text = "Thêm lịch", Location = new Point(630, 65), Size = new Size(100, 30), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;
            grp.Controls.Add(btnThem);

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(740, 65), Size = new Size(90, 30), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => LoadData();
            grp.Controls.Add(btnLamMoi);

            grid = NewGrid(190);
            this.Controls.AddRange(new Control[] { lbl, grp, grid });
        }

        private DataGridView NewGrid(int top)
        {
            var g = new DataGridView { Location = new Point(20, top), Size = new Size(850, 350), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            return g;
        }

        private void LoadCombo()
        {
            var dtVN = DBHelper.ExecuteQuery("SELECT MaVatNuoi, TenGoiTen FROM VatNuoi WHERE TrangThai NOT IN (N'Đã bán', N'Chết')");
            cboVatNuoi.DataSource = dtVN; cboVatNuoi.DisplayMember = "TenGoiTen"; cboVatNuoi.ValueMember = "MaVatNuoi";

            var dtNV = DBHelper.ExecuteQuery("SELECT MaNV, HoTen FROM NhanVien");
            cboNhanVien.DataSource = dtNV; cboNhanVien.DisplayMember = "HoTen"; cboNhanVien.ValueMember = "MaNV";
        }

        private void LoadData()
        {
            grid.DataSource = DBHelper.ExecuteQuery(
                @"SELECT lcs.MaLich, vn.TenGoiTen AS VatNuoi, nv.HoTen AS NhanVien,
                         lcs.NgayThucHien, lcs.MoTa
                  FROM LichChamSoc lcs
                  JOIN VatNuoi vn ON lcs.MaVatNuoi = vn.MaVatNuoi
                  JOIN NhanVien nv ON lcs.MaNV = nv.MaNV
                  ORDER BY lcs.NgayThucHien DESC");
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboVatNuoi.SelectedValue == null || cboNhanVien.SelectedValue == null)
            { MessageBox.Show("Chọn vật nuôi và nhân viên!"); return; }

            try
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO LichChamSoc (MaVatNuoi, MaNV, NgayThucHien, MoTa) VALUES (@vn, @nv, @ngay, @mota)",
                    new SqlParameter("@vn", cboVatNuoi.SelectedValue),
                    new SqlParameter("@nv", cboNhanVien.SelectedValue),
                    new SqlParameter("@ngay", dtpNgay.Value.Date),
                    new SqlParameter("@mota", string.IsNullOrWhiteSpace(txtMoTa.Text) ? (object)DBNull.Value : txtMoTa.Text.Trim()));
                ActivityLogger.Log("Thêm", "Lịch chăm sóc");
                MessageBox.Show("Thêm lịch thành công!");
                LoadData(); txtMoTa.Clear();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }

    // ============================================================
    // FORM HỒ SƠ BỆNH ÁN — dùng SP sp_GhiNhanBenhAn & sp_CapNhatDieuTri
    // ============================================================
    public class FrmBenhAn : Form
    {
        private DataGridView grid;
        private ComboBox cboVatNuoi, cboKetQua;
        private DateTimePicker dtpNgay;
        private TextBox txtTrieuChung, txtChuanDoan;
        private Button btnGhiNhan, btnCapNhat, btnLamMoi;

        public FrmBenhAn()
        {
            BuildUI();
            LoadCombo();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Hồ sơ bệnh án";
            this.Size = new Size(950, 600);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "HỒ SƠ BỆNH ÁN", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            var grp = new GroupBox { Text = "Ghi nhận bệnh án mới", Location = new Point(20, 50), Size = new Size(900, 160) };
            grp.Controls.Add(new Label { Text = "Vật nuôi:", Location = new Point(15, 30), AutoSize = true });
            cboVatNuoi = new ComboBox { Location = new Point(110, 27), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVatNuoi);

            grp.Controls.Add(new Label { Text = "Ngày phát hiện:", Location = new Point(330, 30), AutoSize = true });
            dtpNgay = new DateTimePicker { Location = new Point(440, 27), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgay);

            grp.Controls.Add(new Label { Text = "Triệu chứng:", Location = new Point(15, 70), AutoSize = true });
            txtTrieuChung = new TextBox { Location = new Point(110, 67), Size = new Size(460, 25) };
            grp.Controls.Add(txtTrieuChung);

            grp.Controls.Add(new Label { Text = "Chẩn đoán:", Location = new Point(15, 105), AutoSize = true });
            txtChuanDoan = new TextBox { Location = new Point(110, 102), Size = new Size(460, 25) };
            grp.Controls.Add(txtChuanDoan);

            btnGhiNhan = new Button { Text = "Ghi nhận bệnh", Location = new Point(600, 65), Size = new Size(130, 35), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGhiNhan.Click += BtnGhiNhan_Click;
            grp.Controls.Add(btnGhiNhan);

            // Cập nhật điều trị
            var grp2 = new GroupBox { Text = "Cập nhật kết quả điều trị (chọn dòng bên dưới)", Location = new Point(20, 215), Size = new Size(900, 70) };
            grp2.Controls.Add(new Label { Text = "Kết quả:", Location = new Point(15, 30), AutoSize = true });
            cboKetQua = new ComboBox { Location = new Point(90, 27), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKetQua.Items.AddRange(new object[] { "Đang điều trị", "Khỏi", "Chết" });
            cboKetQua.SelectedIndex = 0;
            grp2.Controls.Add(cboKetQua);

            btnCapNhat = new Button { Text = "Cập nhật điều trị", Location = new Point(290, 25), Size = new Size(140, 30), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCapNhat.Click += BtnCapNhat_Click;
            grp2.Controls.Add(btnCapNhat);

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(440, 25), Size = new Size(90, 30), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => LoadData();
            grp2.Controls.Add(btnLamMoi);

            grid = new DataGridView { Location = new Point(20, 295), Size = new Size(900, 250), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            this.Controls.AddRange(new Control[] { lbl, grp, grp2, grid });
        }

        private void LoadCombo()
        {
            var dt = DBHelper.ExecuteQuery("SELECT MaVatNuoi, TenGoiTen FROM VatNuoi WHERE TrangThai NOT IN (N'Đã bán', N'Chết')");
            cboVatNuoi.DataSource = dt; cboVatNuoi.DisplayMember = "TenGoiTen"; cboVatNuoi.ValueMember = "MaVatNuoi";
        }

        private void LoadData()
        {
            grid.DataSource = DBHelper.ExecuteQuery("SELECT * FROM vw_LichSuBenh ORDER BY NgayPhatHien DESC");
        }

        private void BtnGhiNhan_Click(object sender, EventArgs e)
        {
            if (cboVatNuoi.SelectedValue == null) { MessageBox.Show("Chọn vật nuôi!"); return; }
            try
            {
                DBHelper.ExecuteStoredProcedure("sp_GhiNhanBenhAn",
                    new SqlParameter("@MaVatNuoi", cboVatNuoi.SelectedValue),
                    new SqlParameter("@NgayPhatHien", dtpNgay.Value.Date),
                    new SqlParameter("@TrieuChung", string.IsNullOrWhiteSpace(txtTrieuChung.Text) ? (object)DBNull.Value : txtTrieuChung.Text.Trim()),
                    new SqlParameter("@ChuanDoan", string.IsNullOrWhiteSpace(txtChuanDoan.Text) ? (object)DBNull.Value : txtChuanDoan.Text.Trim()));
                ActivityLogger.Log("Ghi nhận", "Bệnh án");
                MessageBox.Show("Ghi nhận bệnh án thành công! Vật nuôi đã chuyển trạng thái 'Đang bệnh'.");
                LoadData(); txtTrieuChung.Clear(); txtChuanDoan.Clear();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Chọn 1 bệnh án trong danh sách!"); return; }
            int maBenhAn = Convert.ToInt32(grid.SelectedRows[0].Cells["MaBenhAn"].Value);
            try
            {
                DBHelper.ExecuteStoredProcedure("sp_CapNhatDieuTri",
                    new SqlParameter("@MaBenhAn", maBenhAn),
                    new SqlParameter("@KetQua", cboKetQua.SelectedItem.ToString()));
                ActivityLogger.Log("Cập nhật điều trị", "Bệnh án");
                MessageBox.Show("Cập nhật điều trị thành công!");
                LoadData();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }

    // ============================================================
    // FORM TIÊM PHÒNG — insert vào TiemPhong, Trigger TR02 trừ vaccine
    // ============================================================
    public class FrmTiemPhong : Form
    {
        private DataGridView grid;
        private ComboBox cboVatNuoi, cboVaccine;
        private DateTimePicker dtpNgayTiem, dtpNgayTiep;
        private Button btnThem, btnLamMoi;

        public FrmTiemPhong()
        {
            BuildUI();
            LoadCombo();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Tiêm phòng";
            this.Size = new Size(900, 580);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "QUẢN LÝ TIÊM PHÒNG", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };

            var grp = new GroupBox { Text = "Ghi nhận tiêm phòng (tự trừ kho vaccine)", Location = new Point(20, 50), Size = new Size(850, 130) };
            grp.Controls.Add(new Label { Text = "Vật nuôi:", Location = new Point(15, 30), AutoSize = true });
            cboVatNuoi = new ComboBox { Location = new Point(100, 27), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVatNuoi);

            grp.Controls.Add(new Label { Text = "Vaccine:", Location = new Point(320, 30), AutoSize = true });
            cboVaccine = new ComboBox { Location = new Point(400, 27), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cboVaccine);

            grp.Controls.Add(new Label { Text = "Ngày tiêm:", Location = new Point(15, 75), AutoSize = true });
            dtpNgayTiem = new DateTimePicker { Location = new Point(100, 72), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgayTiem);

            grp.Controls.Add(new Label { Text = "Nhắc lần sau:", Location = new Point(250, 75), AutoSize = true });
            dtpNgayTiep = new DateTimePicker { Location = new Point(350, 72), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpNgayTiep);

            btnThem = new Button { Text = "Tiêm phòng", Location = new Point(620, 70), Size = new Size(110, 30), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;
            grp.Controls.Add(btnThem);

            grid = new DataGridView { Location = new Point(20, 195), Size = new Size(850, 350), ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            this.Controls.AddRange(new Control[] { lbl, grp, grid });
        }

        private void LoadCombo()
        {
            var dtVN = DBHelper.ExecuteQuery("SELECT MaVatNuoi, TenGoiTen FROM VatNuoi WHERE TrangThai NOT IN (N'Đã bán', N'Chết')");
            cboVatNuoi.DataSource = dtVN; cboVatNuoi.DisplayMember = "TenGoiTen"; cboVatNuoi.ValueMember = "MaVatNuoi";

            // Chỉ lấy vật tư loại Thuốc (vaccine). Tên phải khớp để Trigger trừ kho.
            var dtVac = DBHelper.ExecuteQuery("SELECT TenVatTu FROM VatTu WHERE LoaiVatTu = N'Thuốc'");
            cboVaccine.DataSource = dtVac; cboVaccine.DisplayMember = "TenVatTu"; cboVaccine.ValueMember = "TenVatTu";
        }

        private void LoadData()
        {
            grid.DataSource = DBHelper.ExecuteQuery(
                @"SELECT tp.MaTiem, vn.TenGoiTen AS VatNuoi, tp.LoaiVaccine,
                         tp.NgayTiem, tp.NgayTiepTheo
                  FROM TiemPhong tp JOIN VatNuoi vn ON tp.MaVatNuoi = vn.MaVatNuoi
                  ORDER BY tp.NgayTiem DESC");
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboVatNuoi.SelectedValue == null || cboVaccine.SelectedValue == null)
            { MessageBox.Show("Chọn vật nuôi và vaccine!"); return; }
            try
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO TiemPhong (MaVatNuoi, LoaiVaccine, NgayTiem, NgayTiepTheo) VALUES (@vn, @vac, @ngay, @tiep)",
                    new SqlParameter("@vn", cboVatNuoi.SelectedValue),
                    new SqlParameter("@vac", cboVaccine.SelectedValue.ToString()),
                    new SqlParameter("@ngay", dtpNgayTiem.Value.Date),
                    new SqlParameter("@tiep", dtpNgayTiep.Value.Date));
                ActivityLogger.Log("Ghi nhận", "Tiêm phòng");
                MessageBox.Show("Tiêm phòng thành công! Kho vaccine đã được trừ tự động.");
                LoadData();
            }
            catch (SqlException ex)
            {
                // Trigger TR02 sẽ THROW nếu không đủ vaccine
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
