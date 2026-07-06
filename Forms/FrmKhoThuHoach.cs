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

            Action load = () =>
            {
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
    //  - DEMO DIRTY READ: lưới đọc ở mức READ UNCOMMITTED nên thấy được dữ liệu
    //    chưa commit của giao tác khác (đơn hàng đang giữ 15s).
    //  - DEMO NON-REPEATABLE READ: nút "Đọc lặp lại" đọc tồn 1 sản phẩm 2 lần
    //    cách nhau 15s trong CÙNG một giao tác; nếu giữa 2 lần có giao tác khác
    //    commit thay đổi (vd Ghi nhận thu hoạch) thì 2 lần đọc khác nhau.
    // ============================================================
    public class FrmTonKhoSanPham : Form
    {
        private DataGridView grid;
        private ComboBox cboSP;
        private TextBox txtLog;
        private Button btnRefresh, btnDocLap;

        public FrmTonKhoSanPham()
        {
            BuildUI();
            LoadCombo();
            LoadGrid();
        }

        private void BuildUI()
        {
            this.Text = "Tồn kho sản phẩm";
            this.Size = new Size(720, 720);
            this.BackColor = Color.White;

            var lbl = new Label { Text = "TỒN KHO SẢN PHẨM", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(31, 92, 153), Location = new Point(20, 15), AutoSize = true };
            btnRefresh = new Button { Text = "Làm mới", Location = new Point(580, 15), Size = new Size(100, 30), FlatStyle = FlatStyle.Flat };
            btnRefresh.Click += (s, e) => LoadGrid();

            grid = new DataGridView { Location = new Point(20, 55), Size = new Size(660, 320), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, Font = new Font("Segoe UI", 9) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 92, 153);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            var grp = new GroupBox
            {

                Location = new Point(20, 385),
                Size = new Size(660, 70),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 92, 153)
            };
            grp.Controls.Add(new Label { Text = "Sản phẩm:", Location = new Point(12, 30), AutoSize = true, Font = new Font("Segoe UI", 9) });
            cboSP = new ComboBox { Location = new Point(85, 27), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            grp.Controls.Add(cboSP);
            btnDocLap = new Button { Text = "Đọc lặp lại (15s)", Location = new Point(400, 25), Size = new Size(240, 30), BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnDocLap.Click += BtnDocLap_Click;
            grp.Controls.Add(btnDocLap);

            txtLog = new TextBox
            {
                Location = new Point(20, 465),
                Size = new Size(660, 200),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Consolas", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            this.Controls.AddRange(new Control[] { lbl, btnRefresh, grid, grp, txtLog });
        }

        private void LoadCombo()
        {
            var dt = DBHelper.ExecuteQuery("SELECT MaSP, TenSP FROM SanPham ORDER BY MaSP");
            cboSP.DataSource = dt;
            cboSP.DisplayMember = "TenSP";
            cboSP.ValueMember = "MaSP";
        }

        // Lưới đọc ở READ UNCOMMITTED để phục vụ demo Dirty Read.
        private void LoadGrid() => grid.DataSource = DBHelper.ExecuteQuery(
            "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; SELECT * FROM vw_TonKhoSanPham;");

        // DEMO NON-REPEATABLE READ: đọc tồn 2 lần cách 15s trong cùng 1 giao tác (READ COMMITTED).
        private async void BtnDocLap_Click(object sender, EventArgs e)
        {
            if (cboSP.SelectedValue == null) { MessageBox.Show("Chọn một sản phẩm!"); return; }
            int ma = Convert.ToInt32(cboSP.SelectedValue);
            string ten = cboSP.Text;

            AppendLog("── Đọc lặp lại (Non-repeatable Read) ──");
            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var tr = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    double r1 = ReadTon(conn, tr, ma);
                    AppendLog($"Đọc lần 1: tồn '{ten}' = {r1}");
                    AppendLog($"Giữ 15s — HÃY dùng 'Ghi nhận thu hoạch' để commit thay đổi tồn '{ten}' lúc này.");

                    await Task.Delay(15000);

                    double r2 = ReadTon(conn, tr, ma);
                    tr.Commit();
                    AppendLog($"Đọc lần 2: tồn '{ten}' = {r2}");
                    AppendLog(r1 == r2
                        ? "2 lần đọc GIỐNG nhau (không có ai thay đổi & commit)."
                        : $">>> NON-REPEATABLE READ: 2 lần đọc KHÁC nhau ({r1} ≠ {r2}).");
                }
                LoadGrid();
            }
            catch (Exception ex) { AppendLog("Lỗi: " + ex.Message); }
        }

        private static double ReadTon(SqlConnection conn, SqlTransaction tr, int maSP)
        {
            using (var cmd = new SqlCommand("SELECT SoLuongTon FROM SanPham WHERE MaSP=@m", conn, tr))
            {
                cmd.Parameters.AddWithValue("@m", maSP);
                return Convert.ToDouble(cmd.ExecuteScalar());
            }
        }

        private void AppendLog(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}";
            if (txtLog.InvokeRequired)
                txtLog.BeginInvoke(new Action(() => txtLog.AppendText(line + Environment.NewLine)));
            else
                txtLog.AppendText(line + Environment.NewLine);
        }
    }

    // ============================================================
    // FORM NHẬP KHO
    //  - DEMO LOST UPDATE: khi bấm "Lưu phiếu nhập", hệ thống ĐỌC tồn kho hiện
    //    tại -> chờ 15 giây -> GHI ĐÈ tồn = (giá trị đã đọc) + số lượng nhập.
    //    Trong 15 giây đó, nếu bạn tạo & lưu thêm phiếu khác trên CÙNG vật tư,
    //    cả hai phiếu cùng đọc tồn cũ rồi ghi đè nhau -> một lần nhập BỊ MẤT.
    //  - UI không bị treo trong lúc chờ (dùng await Task.Delay) nên bạn vẫn thao
    //    tác được để tự tạo xung đột.
    // ============================================================
    public class FrmNhapKho : Form
    {
        private const int DELAY_MS = 15000;   // thời gian chờ ~15s trước khi ghi

        private ComboBox cboNCC, cboVatTu;
        private NumericUpDown numSoLuong, numDonGia;
        private DataGridView gridGioHang;
        private Button btnThemDong, btnXoaDong, btnLuuPhieu;
        private DataTable dtGioHang;
        private TextBox txtLog;
        private int _phieuCounter;

        public FrmNhapKho()
        {
            BuildUI();
            LoadCombo();
        }

        private void BuildUI()
        {
            this.Text = "Nhập kho vật tư";
            this.Size = new Size(900, 790);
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

            var note = new Label
            {

                Location = new Point(20, 545),
                Size = new Size(850, 40),
                ForeColor = Color.FromArgb(150, 60, 0),
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };

            txtLog = new TextBox
            {
                Location = new Point(20, 590),
                Size = new Size(850, 155),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Consolas", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            this.Controls.AddRange(new Control[] { btnXoaDong, btnLuuPhieu, note, txtLog });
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

        // DEMO LOST UPDATE: ĐỌC tồn -> chờ 15s -> GHI ĐÈ tồn = (đã đọc) + số lượng nhập.
        // Ghi kiểu tuyệt đối (SET) dựa trên giá trị đã đọc trước khi chờ, nên nếu có
        // phiếu khác xen vào trong 15s thì một lần cập nhật sẽ bị mất.
        private async void BtnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) { MessageBox.Show("Chưa có mặt hàng nào trong phiếu!"); return; }

            int id = ++_phieuCounter;

            // Chụp lại các mặt hàng của phiếu này, rồi XÓA giỏ để bạn nhập phiếu MỚI ngay trong lúc chờ.
            var items = new List<(int Ma, string Ten, double SoLuong, double TonDaDoc)>();
            foreach (DataRow r in dtGioHang.Rows)
                items.Add((Convert.ToInt32(r["MaVatTu"]), r["TenVatTu"].ToString(), Convert.ToDouble(r["SoLuong"]), 0));
            dtGioHang.Rows.Clear();

            try
            {
                // BƯỚC 1: ĐỌC tồn kho hiện tại và giữ trong bộ nhớ
                for (int i = 0; i < items.Count; i++)
                {
                    double cur = ReadTon(items[i].Ma);
                    items[i] = (items[i].Ma, items[i].Ten, items[i].SoLuong, cur);
                    AppendLog($"Phiếu #{id}: ĐỌC tồn '{items[i].Ten}' = {cur}");
                }

                AppendLog($"Phiếu #{id}: đang lưu... chờ {DELAY_MS / 1000}s. (Hãy tạo & lưu thêm phiếu khác lúc này để tạo xung đột.)");

                // BƯỚC 2: chờ ~15s. Dùng await nên UI KHÔNG treo -> bạn vẫn lưu phiếu khác được.
                await Task.Delay(DELAY_MS);

                // BƯỚC 3: GHI ĐÈ tồn = giá trị đã đọc + số lượng nhập  (đây là chỗ có thể MẤT CẬP NHẬT)
                foreach (var it in items)
                {
                    double moi = it.TonDaDoc + it.SoLuong;
                    WriteTon(it.Ma, moi);
                    AppendLog($"Phiếu #{id}: GHI tồn '{it.Ten}' = {moi}  (đọc {it.TonDaDoc} + nhập {it.SoLuong})");
                }

                ActivityLogger.Log("Lưu phiếu", "Nhập kho");
                AppendLog($"Phiếu #{id}: ✔ đã lưu xong. (Xem 'Tồn kho vật tư' để đối chiếu.)");
            }
            catch (Exception ex) { AppendLog($"Phiếu #{id}: LỖI - {ex.Message}"); }
        }

        private static double ReadTon(int maVatTu)
            => Convert.ToDouble(DBHelper.ExecuteScalar(
                "SELECT SoLuongTon FROM VatTu WHERE MaVatTu=@m", new SqlParameter("@m", maVatTu)));

        private static void WriteTon(int maVatTu, double giaTri)
            => DBHelper.ExecuteNonQuery(
                "UPDATE VatTu SET SoLuongTon=@v WHERE MaVatTu=@m",
                new SqlParameter("@v", giaTri), new SqlParameter("@m", maVatTu));

        private void AppendLog(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}";
            if (txtLog.InvokeRequired)
                txtLog.BeginInvoke(new Action(() => txtLog.AppendText(line + Environment.NewLine)));
            else
                txtLog.AppendText(line + Environment.NewLine);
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
