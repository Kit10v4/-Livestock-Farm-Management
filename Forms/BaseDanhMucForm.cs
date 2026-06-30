using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyTrangTrai.Data;

namespace QuanLyTrangTrai.Forms
{
    /// <summary>
    /// Form cơ sở cho các bảng danh mục đơn giản (CRUD trực tiếp).
    /// Các form con chỉ cần khai báo: tên bảng, khóa chính, danh sách cột.
    /// </summary>
    public class BaseDanhMucForm : Form
    {
        protected DataGridView grid;
        protected Panel pnlInput;
        protected Button btnThem, btnSua, btnXoa, btnLamMoi;

        private string _tenBang;
        private string _khoaChinh;
        private (string Cot, string Nhan, bool BatBuoc)[] _cols;
        private TextBox[] _inputs;

        public BaseDanhMucForm(string tieuDe, string tenBang, string khoaChinh,
            (string Cot, string Nhan, bool BatBuoc)[] cols)
        {
            _tenBang = tenBang;
            _khoaChinh = khoaChinh;
            _cols = cols;
            BuildUI(tieuDe);
            LoadData();
        }

        private void BuildUI(string tieuDe)
        {
            this.Text = tieuDe;
            this.Size = new Size(850, 580);
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = tieuDe.ToUpper(),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 92, 153),
                Location = new Point(20, 15),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Panel nhập liệu — sinh động theo số cột
            pnlInput = new Panel { Location = new Point(20, 50), Size = new Size(800, 40 * _cols.Length + 10) };
            _inputs = new TextBox[_cols.Length];
            for (int i = 0; i < _cols.Length; i++)
            {
                var lbl = new Label { Text = _cols[i].Nhan + (_cols[i].BatBuoc ? " *" : "") + ":", Location = new Point(10, 10 + i * 40), AutoSize = true };
                _inputs[i] = new TextBox { Location = new Point(160, 7 + i * 40), Size = new Size(250, 25) };
                pnlInput.Controls.Add(lbl);
                pnlInput.Controls.Add(_inputs[i]);
            }
            this.Controls.Add(pnlInput);

            int btnY = 60 + 40 * _cols.Length + 15;

            btnThem = new Button { Text = "Thêm", Location = new Point(20, btnY), Size = new Size(90, 35), BackColor = Color.FromArgb(46, 134, 193), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += (s, e) => Them();

            btnSua = new Button { Text = "Sửa", Location = new Point(120, btnY), Size = new Size(90, 35), BackColor = Color.FromArgb(202, 111, 30), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSua.Click += (s, e) => Sua();

            btnXoa = new Button { Text = "Xóa", Location = new Point(220, btnY), Size = new Size(90, 35), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnXoa.Click += (s, e) => Xoa();

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(320, btnY), Size = new Size(90, 35), FlatStyle = FlatStyle.Flat };
            btnLamMoi.Click += (s, e) => { LoadData(); ClearInput(); };

            this.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            grid = new DataGridView
            {
                Location = new Point(20, btnY + 50),
                Size = new Size(800, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.CellClick += Grid_CellClick;
            this.Controls.Add(grid);
        }

        protected void LoadData()
        {
            try { grid.DataSource = DBHelper.ExecuteQuery($"SELECT * FROM {_tenBang}"); }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            for (int i = 0; i < _cols.Length; i++)
                _inputs[i].Text = row.Cells[_cols[i].Cot].Value?.ToString() ?? "";
        }

        private void Them()
        {
            for (int i = 0; i < _cols.Length; i++)
                if (_cols[i].BatBuoc && string.IsNullOrWhiteSpace(_inputs[i].Text))
                {
                    MessageBox.Show($"Vui lòng nhập {_cols[i].Nhan}!");
                    return;
                }

            string cols = string.Join(", ", Array.ConvertAll(_cols, c => c.Cot));
            string vals = string.Join(", ", Array.ConvertAll(_cols, c => "@" + c.Cot));
            var pars = new SqlParameter[_cols.Length];
            for (int i = 0; i < _cols.Length; i++)
                pars[i] = new SqlParameter("@" + _cols[i].Cot,
                    string.IsNullOrWhiteSpace(_inputs[i].Text) ? (object)DBNull.Value : _inputs[i].Text.Trim());

            try
            {
                DBHelper.ExecuteNonQuery($"INSERT INTO {_tenBang} ({cols}) VALUES ({vals})", pars);
                ActivityLogger.Log("Thêm", this.Text);
                MessageBox.Show("Thêm thành công!");
                LoadData(); ClearInput();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void Sua()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Chọn dòng cần sửa!"); return; }
            int id = Convert.ToInt32(grid.SelectedRows[0].Cells[_khoaChinh].Value);

            string setClause = string.Join(", ", Array.ConvertAll(_cols, c => $"{c.Cot} = @{c.Cot}"));
            var pars = new SqlParameter[_cols.Length + 1];
            for (int i = 0; i < _cols.Length; i++)
                pars[i] = new SqlParameter("@" + _cols[i].Cot,
                    string.IsNullOrWhiteSpace(_inputs[i].Text) ? (object)DBNull.Value : _inputs[i].Text.Trim());
            pars[_cols.Length] = new SqlParameter("@id", id);

            try
            {
                DBHelper.ExecuteNonQuery($"UPDATE {_tenBang} SET {setClause} WHERE {_khoaChinh} = @id", pars);
                ActivityLogger.Log("Sửa", this.Text);
                MessageBox.Show("Cập nhật thành công!");
                LoadData(); ClearInput();
            }
            catch (SqlException ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void Xoa()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Chọn dòng cần xóa!"); return; }
            int id = Convert.ToInt32(grid.SelectedRows[0].Cells[_khoaChinh].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DBHelper.ExecuteNonQuery($"DELETE FROM {_tenBang} WHERE {_khoaChinh} = @id",
                    new SqlParameter("@id", id));
                ActivityLogger.Log("Xóa", this.Text);
                MessageBox.Show("Xóa thành công!");
                LoadData(); ClearInput();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể xóa (có thể đang được tham chiếu bởi bảng khác):\n" + ex.Message);
            }
        }

        private void ClearInput()
        {
            foreach (var t in _inputs) t.Clear();
        }
    }

    // ===== CÁC FORM DANH MỤC CỤ THỂ =====

    public class FrmKhuVuc : BaseDanhMucForm
    {
        public FrmKhuVuc() : base("Quản lý Khu vực", "KhuVuc", "MaKhuVuc",
            new[] { ("TenKhuVuc", "Tên khu vực", true), ("DienTich", "Diện tích", false), ("LoaiKhuVuc", "Loại khu vực", false) })
        { }
    }

    public class FrmNhanVien : BaseDanhMucForm
    {
        public FrmNhanVien() : base("Quản lý Nhân viên", "NhanVien", "MaNV",
            new[] { ("HoTen", "Họ tên", true), ("ChucVu", "Chức vụ", false), ("SoDienThoai", "Số điện thoại", false) })
        { }
    }

    public class FrmKhachHang : BaseDanhMucForm
    {
        public FrmKhachHang() : base("Quản lý Khách hàng", "KhachHang", "MaKH",
            new[] { ("TenKH", "Tên khách hàng", true), ("DiaChi", "Địa chỉ", false), ("SoDienThoai", "Số điện thoại", false) })
        { }
    }

    public class FrmNhaCungCap : BaseDanhMucForm
    {
        public FrmNhaCungCap() : base("Quản lý Nhà cung cấp", "NhaCungCap", "MaNCC",
            new[] { ("TenNCC", "Tên NCC", true), ("DiaChi", "Địa chỉ", false), ("SoDienThoai", "Số điện thoại", false) })
        { }
    }
}
