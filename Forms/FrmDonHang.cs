using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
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
        private TextBox txtLog;

        private const int DELAY_MS = 15000;   // giữ giao tác ~15s để demo Dirty Read

        public FrmDonHang()
        {
            BuildUI();
            LoadCombo();
            LoadDonHang();
        }

        private void BuildUI()
        {
            this.Text = "Quản lý đơn hàng";
            this.Size = new Size(1000, 900);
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

            var note = new Label
            {

                Location = new Point(20, 665),
                Size = new Size(950, 40),
                ForeColor = Color.FromArgb(150, 60, 0),
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };

            txtLog = new TextBox
            {
                Location = new Point(20, 710),
                Size = new Size(950, 140),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Consolas", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            this.Controls.AddRange(new Control[] { note, txtLog });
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

        // DEMO DIRTY READ + DEADLOCK.
        //  - Với MỖI sản phẩm trong đơn: KHÓA (trừ tồn, chưa commit) rồi GIỮ 15s trước
        //    khi sang sản phẩm kế tiếp. Cuối cùng ROLLBACK -> tồn trở lại giá trị cũ.
        //  - Dirty Read: trong lúc giữ khóa, form 'Tồn kho sản phẩm' (READ UNCOMMITTED)
        //    đọc thấy tồn đã bị trừ = dữ liệu rác.
        //  - Deadlock: mở 2 form Tạo đơn, mỗi đơn 2 sản phẩm theo THỨ TỰ NGƯỢC nhau
        //    (đơn 1: A rồi B; đơn 2: B rồi A), bấm lần lượt trong 15s -> hai đơn khóa
        //    chéo -> SQL Server phát hiện deadlock, rollback 1 giao tác 'nạn nhân' (1205).
        private async void BtnTaoDon_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null) { MessageBox.Show("Chọn khách hàng!"); return; }
            if (dtGioHang.Rows.Count == 0) { MessageBox.Show("Chưa có sản phẩm nào trong đơn!"); return; }

            // Chụp danh sách sản phẩm rồi xóa giỏ
            var items = new List<(int Ma, string Ten, double SoLuong)>();
            foreach (DataRow r in dtGioHang.Rows)
                items.Add((Convert.ToInt32(r["MaSP"]), r["TenSP"].ToString(), Convert.ToDouble(r["SoLuong"])));
            dtGioHang.Rows.Clear();

            AppendLog("── TẠO ĐƠN (demo Dirty Read / Deadlock) ──");
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    // Khóa lần lượt TỪNG sản phẩm, GIỮ 15s giữa mỗi lần khóa.
                    foreach (var it in items)
                    {
                        AppendLog($"Xin khóa & trừ tồn '{it.Ten}'...");
                        using (var cmd = new SqlCommand(
                            "UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl WHERE MaSP=@m", conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@sl", it.SoLuong);
                            cmd.Parameters.AddWithValue("@m", it.Ma);
                            cmd.ExecuteNonQuery();   // <- có thể DEADLOCK ở đây nếu sản phẩm đang bị đơn khác giữ
                        }
                        AppendLog($"✔ Đã KHÓA '{it.Ten}' (trừ {it.SoLuong}, chưa commit). Giữ {DELAY_MS / 1000}s — mở đơn/form khác lúc này.");
                        await Task.Delay(DELAY_MS);
                    }

                    // ROLLBACK -> tồn kho trở về giá trị cũ
                    tr.Rollback();
                    AppendLog("ROLLBACK — tồn kho đã trở về giá trị cũ. (Số đọc lúc giữ khóa là RÁC = Dirty Read.)");
                }
            }
            catch (SqlException ex) when (ex.Number == 1205)
            {
                AppendLog("✖ Đơn này BỊ CHỌN LÀM NẠN NHÂN deadlock (lỗi 1205) → SQL Server đã tự rollback.");
            }
            catch (Exception ex) { AppendLog("Lỗi: " + ex.Message); }
        }

        private void AppendLog(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}";
            if (txtLog.InvokeRequired)
                txtLog.BeginInvoke(new Action(() => txtLog.AppendText(line + Environment.NewLine)));
            else
                txtLog.AppendText(line + Environment.NewLine);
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
