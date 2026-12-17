using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Button btnDong = null!;

        private Panel pnlNoiDung = null!;

        private Panel grpThongTin = null!;
        private Label lblTieuDeThongTin = null!;
        private Label lblTenDangNhap = null!;
        private TextBox txtTenDangNhap = null!;
        private Label lblNhanVien = null!;
        private ComboBox cbbNhanVien = null!;
        private Label lblQuyenHan = null!;
        private ComboBox cbbQuyenHan = null!;
        private Label lblMatKhau = null!;
        private TextBox txtMatKhau = null!;
        private CheckBox chkHienMatKhau = null!;

        private Panel pnlTacVu = null!;
        private Button btnThem = null!;
        private Button btnDoiQuyen = null!;
        private Button btnDatLaiMatKhau = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;

        private Panel grpTimKiem = null!;
        private Label lblTimTheo = null!;
        private ComboBox cbbTieuChiTim = null!;
        private Label lblTuKhoa = null!;
        private TextBox txtTimKiem = null!;
        private Button btnTimKiem = null!;
        private Button btnHienTatCa = null!;

        private Panel pnlKhungBang = null!;
        private DataGridView dgvTaiKhoan = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTieuDe = new Label();
            this.btnDong = new Button();

            this.pnlNoiDung = new Panel();
            this.grpThongTin = new Panel();
            this.lblTieuDeThongTin = new Label();
            this.lblTenDangNhap = new Label();
            this.txtTenDangNhap = new TextBox();
            this.lblNhanVien = new Label();
            this.cbbNhanVien = new ComboBox();
            this.lblQuyenHan = new Label();
            this.cbbQuyenHan = new ComboBox();
            this.lblMatKhau = new Label();
            this.txtMatKhau = new TextBox();
            this.chkHienMatKhau = new CheckBox();

            this.pnlTacVu = new Panel();
            this.btnThem = new Button();
            this.btnDoiQuyen = new Button();
            this.btnDatLaiMatKhau = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();

            this.grpTimKiem = new Panel();
            this.lblTimTheo = new Label();
            this.cbbTieuChiTim = new ComboBox();
            this.lblTuKhoa = new Label();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.btnHienTatCa = new Button();

            this.pnlKhungBang = new Panel();
            this.dgvTaiKhoan = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlTacVu.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.SuspendLayout();

            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);

            // pnlHeader
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.btnDong);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1040, 58);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.UseMnemonic = false;
            this.lblTieuDe.Text = "Quản lý tài khoản & phân quyền";

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(930, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(90, 34);
            this.btnDong.TabIndex = 12;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // pnlNoiDung
            this.pnlNoiDung.BackColor = mauNenChinh;
            this.pnlNoiDung.Controls.Add(this.pnlKhungBang);
            this.pnlNoiDung.Controls.Add(this.grpTimKiem);
            this.pnlNoiDung.Controls.Add(this.pnlTacVu);
            this.pnlNoiDung.Controls.Add(this.grpThongTin);
            this.pnlNoiDung.Dock = DockStyle.Fill;
            this.pnlNoiDung.Location = new Point(0, 58);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new Padding(20, 16, 20, 20);
            this.pnlNoiDung.Size = new Size(1040, 622);

            // grpThongTin
            this.grpThongTin.BackColor = Color.White;
            this.grpThongTin.Dock = DockStyle.Top;
            this.grpThongTin.Location = new Point(20, 16);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new Padding(20, 14, 20, 16);
            this.grpThongTin.Size = new Size(1000, 164);
            this.grpThongTin.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeThongTin.AutoSize = true;
            this.lblTieuDeThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = mauChuChinh;
            this.lblTieuDeThongTin.Location = new Point(20, 12);
            this.lblTieuDeThongTin.UseMnemonic = false;
            this.lblTieuDeThongTin.Text = "Thông tin định danh & quyền truy cập";

            // Hàng 1: Tên đăng nhập | Nhân viên sở hữu
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblTenDangNhap.ForeColor = mauChuPhu;
            this.lblTenDangNhap.Location = new Point(20, 44);
            this.lblTenDangNhap.Text = "Tên đăng nhập (tối đa 20 ký tự)";

            this.txtTenDangNhap.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtTenDangNhap.Location = new Point(20, 64);
            this.txtTenDangNhap.MaxLength = 20;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new Size(340, 25);
            this.txtTenDangNhap.TabIndex = 0;

            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblNhanVien.ForeColor = mauChuPhu;
            this.lblNhanVien.Location = new Point(382, 44);
            this.lblNhanVien.Text = "Nhân viên sở hữu tài khoản";

            this.cbbNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbNhanVien.Font = new Font("Segoe UI", 9.75F);
            this.cbbNhanVien.Location = new Point(382, 64);
            this.cbbNhanVien.Name = "cbbNhanVien";
            this.cbbNhanVien.Size = new Size(596, 25);
            this.cbbNhanVien.TabIndex = 1;

            // Hàng 2: Quyền hạn | Mật khẩu + Hiện mật khẩu
            this.lblQuyenHan.AutoSize = true;
            this.lblQuyenHan.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblQuyenHan.ForeColor = mauChuPhu;
            this.lblQuyenHan.Location = new Point(20, 102);
            this.lblQuyenHan.Text = "Quyền hạn hệ thống";

            this.cbbQuyenHan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbQuyenHan.Font = new Font("Segoe UI", 9.75F);
            this.cbbQuyenHan.Items.AddRange(new object[]
            {
                "1 - Quản lý",
                "2 - Nhân viên"
            });
            this.cbbQuyenHan.Location = new Point(20, 122);
            this.cbbQuyenHan.Name = "cbbQuyenHan";
            this.cbbQuyenHan.Size = new Size(340, 25);
            this.cbbQuyenHan.TabIndex = 2;

            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblMatKhau.ForeColor = mauChuPhu;
            this.lblMatKhau.Location = new Point(382, 102);
            this.lblMatKhau.Text = "Mật khẩu khởi tạo / Mật khẩu đặt lại (băm SHA-256)";

            this.txtMatKhau.Font = new Font("Segoe UI", 10F);
            this.txtMatKhau.Location = new Point(382, 122);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new Size(446, 25);
            this.txtMatKhau.TabIndex = 3;
            this.txtMatKhau.UseSystemPasswordChar = true;

            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Checked = false;
            this.chkHienMatKhau.Font = new Font("Segoe UI", 9.25F);
            this.chkHienMatKhau.ForeColor = mauChuPhu;
            this.chkHienMatKhau.Location = new Point(844, 124);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.TabIndex = 4;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);

            this.grpThongTin.Controls.AddRange(new Control[]
            {
                this.lblTieuDeThongTin,
                this.lblTenDangNhap, this.txtTenDangNhap,
                this.lblNhanVien, this.cbbNhanVien,
                this.lblQuyenHan, this.cbbQuyenHan,
                this.lblMatKhau, this.txtMatKhau, this.chkHienMatKhau
            });

            // pnlTacVu
            this.pnlTacVu.BackColor = mauNenChinh;
            this.pnlTacVu.Dock = DockStyle.Top;
            this.pnlTacVu.Location = new Point(20, 180);
            this.pnlTacVu.Name = "pnlTacVu";
            this.pnlTacVu.Padding = new Padding(0, 10, 0, 2);
            this.pnlTacVu.Size = new Size(1000, 48);

            this.btnThem.Location = new Point(0, 10);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(134, 34);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm tài khoản";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnDoiQuyen.Location = new Point(142, 10);
            this.btnDoiQuyen.Name = "btnDoiQuyen";
            this.btnDoiQuyen.Size = new Size(134, 34);
            this.btnDoiQuyen.TabIndex = 6;
            this.btnDoiQuyen.Text = "Đổi quyền / NV";
            this.btnDoiQuyen.Click += new System.EventHandler(this.btnDoiQuyen_Click);

            this.btnDatLaiMatKhau.Location = new Point(284, 10);
            this.btnDatLaiMatKhau.Name = "btnDatLaiMatKhau";
            this.btnDatLaiMatKhau.Size = new Size(142, 34);
            this.btnDatLaiMatKhau.TabIndex = 7;
            this.btnDatLaiMatKhau.Text = "Đặt lại mật khẩu";
            this.btnDatLaiMatKhau.Click += new System.EventHandler(this.btnDatLaiMatKhau_Click);

            this.btnXoa.Location = new Point(434, 10);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(124, 34);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa tài khoản";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new Point(566, 10);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(104, 34);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.pnlTacVu.Controls.AddRange(new Control[]
            {
                this.btnThem, this.btnDoiQuyen, this.btnDatLaiMatKhau, this.btnXoa, this.btnLamMoi
            });

            // grpTimKiem
            this.grpTimKiem.BackColor = mauNenChinh;
            this.grpTimKiem.Dock = DockStyle.Top;
            this.grpTimKiem.Location = new Point(20, 228);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Padding = new Padding(0, 8, 0, 10);
            this.grpTimKiem.Size = new Size(1000, 52);

            this.lblTimTheo.AutoSize = true;
            this.lblTimTheo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTimTheo.ForeColor = mauChuPhu;
            this.lblTimTheo.Location = new Point(0, 16);
            this.lblTimTheo.Text = "Tìm theo:";

            this.cbbTieuChiTim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbTieuChiTim.Font = new Font("Segoe UI", 9.5F);
            this.cbbTieuChiTim.Items.AddRange(new object[]
            {
                "Tất cả", "Tên đăng nhập", "Mã nhân viên", "Quyền hạn (1 hoặc 2)"
            });
            this.cbbTieuChiTim.Location = new Point(72, 12);
            this.cbbTieuChiTim.Name = "cbbTieuChiTim";
            this.cbbTieuChiTim.Size = new Size(184, 25);

            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTuKhoa.ForeColor = mauChuPhu;
            this.lblTuKhoa.Location = new Point(272, 16);
            this.lblTuKhoa.Text = "Từ khóa:";

            this.txtTimKiem.Font = new Font("Segoe UI", 9.75F);
            this.txtTimKiem.Location = new Point(338, 12);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Nhập từ khóa tìm kiếm...";
            this.txtTimKiem.Size = new Size(340, 25);
            this.txtTimKiem.KeyDown += new KeyEventHandler(this.txtTimKiem_KeyDown);

            this.btnTimKiem.Location = new Point(690, 8);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(96, 34);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.btnHienTatCa.Location = new Point(794, 8);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new Size(98, 34);
            this.btnHienTatCa.Text = "Hiện tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);

            this.grpTimKiem.Controls.AddRange(new Control[]
            {
                this.lblTimTheo, this.cbbTieuChiTim,
                this.lblTuKhoa, this.txtTimKiem,
                this.btnTimKiem, this.btnHienTatCa
            });

            // pnlKhungBang + dgvTaiKhoan
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvTaiKhoan);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Location = new Point(20, 280);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Size = new Size(1000, 322);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTaiKhoan.Dock = DockStyle.Fill;
            this.dgvTaiKhoan.MultiSelect = false;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.CellClick += new DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);

            // frmTaiKhoan
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1040, 680);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmTaiKhoan";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý tài khoản hệ thống";
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlTacVu.ResumeLayout(false);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
