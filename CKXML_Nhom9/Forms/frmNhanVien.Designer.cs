using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Button btnDong = null!;

        private Panel pnlNoiDung = null!;

        private Panel grpThongTin = null!;
        private Label lblTieuDeThongTin = null!;
        private Label lblMaNV = null!;
        private TextBox txtMaNV = null!;
        private Label lblHoTen = null!;
        private TextBox txtHoTen = null!;
        private Label lblGioiTinh = null!;
        private RadioButton radNam = null!;
        private RadioButton radNu = null!;
        private Label lblNgaySinh = null!;
        private DateTimePicker dtpNgaySinh = null!;
        private Label lblSoDienThoai = null!;
        private TextBox txtSoDienThoai = null!;
        private Label lblChucVu = null!;
        private ComboBox cbbChucVu = null!;
        private Label lblDiaChi = null!;
        private TextBox txtDiaChi = null!;

        private Panel pnlThanhCongCu = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private Label lblTimTheo = null!;
        private ComboBox cbbTieuChiTim = null!;
        private TextBox txtTimKiem = null!;
        private Button btnTimKiem = null!;
        private Button btnHienTatCa = null!;

        private Panel pnlKhungBang = null!;
        private DataGridView dgvNhanVien = null!;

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
            this.lblMaNV = new Label();
            this.txtMaNV = new TextBox();
            this.lblHoTen = new Label();
            this.txtHoTen = new TextBox();
            this.lblGioiTinh = new Label();
            this.radNam = new RadioButton();
            this.radNu = new RadioButton();
            this.lblNgaySinh = new Label();
            this.dtpNgaySinh = new DateTimePicker();
            this.lblSoDienThoai = new Label();
            this.txtSoDienThoai = new TextBox();
            this.lblChucVu = new Label();
            this.cbbChucVu = new ComboBox();
            this.lblDiaChi = new Label();
            this.txtDiaChi = new TextBox();

            this.pnlThanhCongCu = new Panel();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.lblTimTheo = new Label();
            this.cbbTieuChiTim = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.btnHienTatCa = new Button();

            this.pnlKhungBang = new Panel();
            this.dgvNhanVien = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlThanhCongCu.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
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
            this.pnlHeader.Size = new Size(1060, 58);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Quản lý hồ sơ nhân viên";

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(950, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(90, 34);
            this.btnDong.TabIndex = 13;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // pnlNoiDung
            this.pnlNoiDung.BackColor = mauNenChinh;
            this.pnlNoiDung.Controls.Add(this.pnlKhungBang);
            this.pnlNoiDung.Controls.Add(this.pnlThanhCongCu);
            this.pnlNoiDung.Controls.Add(this.grpThongTin);
            this.pnlNoiDung.Dock = DockStyle.Fill;
            this.pnlNoiDung.Location = new Point(0, 58);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new Padding(20, 16, 20, 20);
            this.pnlNoiDung.Size = new Size(1060, 622);

            // grpThongTin
            this.grpThongTin.BackColor = Color.White;
            this.grpThongTin.Dock = DockStyle.Top;
            this.grpThongTin.Location = new Point(20, 16);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new Padding(20, 14, 20, 16);
            this.grpThongTin.Size = new Size(1020, 168);
            this.grpThongTin.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeThongTin.AutoSize = true;
            this.lblTieuDeThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = mauChuChinh;
            this.lblTieuDeThongTin.Location = new Point(20, 12);
            this.lblTieuDeThongTin.Text = "Thông tin nhân sự";

            // Hàng 1: Mã NV | Họ và tên | Giới tính | Ngày sinh
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblMaNV.ForeColor = mauChuPhu;
            this.lblMaNV.Location = new Point(20, 44);
            this.lblMaNV.Text = "Mã nhân viên";

            this.txtMaNV.BackColor = mauNenChinh;
            this.txtMaNV.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtMaNV.ForeColor = mauChuChinh;
            this.txtMaNV.Location = new Point(20, 64);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.Size = new Size(130, 25);
            this.txtMaNV.TabStop = false;

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblHoTen.ForeColor = mauChuPhu;
            this.lblHoTen.Location = new Point(168, 44);
            this.lblHoTen.Text = "Họ và tên";

            this.txtHoTen.Font = new Font("Segoe UI", 10F);
            this.txtHoTen.Location = new Point(168, 64);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new Size(380, 25);
            this.txtHoTen.TabIndex = 0;

            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblGioiTinh.ForeColor = mauChuPhu;
            this.lblGioiTinh.Location = new Point(568, 44);
            this.lblGioiTinh.Text = "Giới tính";

            this.radNam.AutoSize = true;
            this.radNam.Checked = true;
            this.radNam.Font = new Font("Segoe UI", 9.75F);
            this.radNam.Location = new Point(570, 66);
            this.radNam.Name = "radNam";
            this.radNam.TabIndex = 1;
            this.radNam.TabStop = true;
            this.radNam.Text = "Nam";
            this.radNam.UseVisualStyleBackColor = true;

            this.radNu.AutoSize = true;
            this.radNu.Font = new Font("Segoe UI", 9.75F);
            this.radNu.Location = new Point(640, 66);
            this.radNu.Name = "radNu";
            this.radNu.TabIndex = 2;
            this.radNu.Text = "Nữ";
            this.radNu.UseVisualStyleBackColor = true;

            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblNgaySinh.ForeColor = mauChuPhu;
            this.lblNgaySinh.Location = new Point(730, 44);
            this.lblNgaySinh.Text = "Ngày sinh (>= 16 tuổi)";

            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Font = new Font("Segoe UI", 9.75F);
            this.dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new Point(730, 64);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new Size(268, 25);
            this.dtpNgaySinh.TabIndex = 3;

            // Hàng 2: Số điện thoại | Chức vụ | Địa chỉ
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblSoDienThoai.ForeColor = mauChuPhu;
            this.lblSoDienThoai.Location = new Point(20, 104);
            this.lblSoDienThoai.Text = "Số điện thoại (10 số)";

            this.txtSoDienThoai.Font = new Font("Consolas", 10.25F);
            this.txtSoDienThoai.Location = new Point(20, 124);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new Size(185, 25);
            this.txtSoDienThoai.TabIndex = 4;

            this.lblChucVu.AutoSize = true;
            this.lblChucVu.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblChucVu.ForeColor = mauChuPhu;
            this.lblChucVu.Location = new Point(223, 104);
            this.lblChucVu.Text = "Chức vụ";

            this.cbbChucVu.Font = new Font("Segoe UI", 9.75F);
            this.cbbChucVu.Items.AddRange(new object[]
            {
                "Nhân viên bán vé",
                "Quản lý rạp",
                "Nhân viên soát vé",
                "Nhân viên kỹ thuật"
            });
            this.cbbChucVu.Location = new Point(223, 124);
            this.cbbChucVu.Name = "cbbChucVu";
            this.cbbChucVu.Size = new Size(255, 25);
            this.cbbChucVu.TabIndex = 5;

            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblDiaChi.ForeColor = mauChuPhu;
            this.lblDiaChi.Location = new Point(496, 104);
            this.lblDiaChi.Text = "Địa chỉ liên hệ";

            this.txtDiaChi.Font = new Font("Segoe UI", 10F);
            this.txtDiaChi.Location = new Point(496, 124);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new Size(502, 25);
            this.txtDiaChi.TabIndex = 6;

            this.grpThongTin.Controls.AddRange(new Control[]
            {
                this.lblTieuDeThongTin,
                this.lblMaNV, this.txtMaNV,
                this.lblHoTen, this.txtHoTen,
                this.lblGioiTinh, this.radNam, this.radNu,
                this.lblNgaySinh, this.dtpNgaySinh,
                this.lblSoDienThoai, this.txtSoDienThoai,
                this.lblChucVu, this.cbbChucVu,
                this.lblDiaChi, this.txtDiaChi
            });

            // pnlThanhCongCu (1 hàng gồm CRUD bên trái + Tìm kiếm XPath bên phải)
            this.pnlThanhCongCu.BackColor = mauNenChinh;
            this.pnlThanhCongCu.Dock = DockStyle.Top;
            this.pnlThanhCongCu.Location = new Point(20, 184);
            this.pnlThanhCongCu.Name = "pnlThanhCongCu";
            this.pnlThanhCongCu.Padding = new Padding(0, 12, 0, 12);
            this.pnlThanhCongCu.Size = new Size(1020, 58);

            this.btnThem.Location = new Point(0, 12);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(104, 34);
            this.btnThem.TabIndex = 7;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new Point(112, 12);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(100, 34);
            this.btnSua.TabIndex = 8;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new Point(220, 12);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(104, 34);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xóa nhân sự";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new Point(332, 12);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(94, 34);
            this.btnLamMoi.TabIndex = 10;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.lblTimTheo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTimTheo.AutoSize = true;
            this.lblTimTheo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTimTheo.ForeColor = mauChuPhu;
            this.lblTimTheo.Location = new Point(458, 20);
            this.lblTimTheo.Text = "Tìm theo:";

            this.cbbTieuChiTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cbbTieuChiTim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbTieuChiTim.Font = new Font("Segoe UI", 9.5F);
            this.cbbTieuChiTim.Items.AddRange(new object[]
            {
                "Tất cả", "Mã nhân viên", "Họ tên", "Số điện thoại", "Chức vụ"
            });
            this.cbbTieuChiTim.Location = new Point(526, 16);
            this.cbbTieuChiTim.Name = "cbbTieuChiTim";
            this.cbbTieuChiTim.Size = new Size(128, 25);
            this.cbbTieuChiTim.TabIndex = 11;

            this.txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.txtTimKiem.Font = new Font("Segoe UI", 9.75F);
            this.txtTimKiem.Location = new Point(660, 16);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Từ khóa...";
            this.txtTimKiem.Size = new Size(178, 25);
            this.txtTimKiem.TabIndex = 12;
            this.txtTimKiem.KeyDown += new KeyEventHandler(this.txtTimKiem_KeyDown);

            this.btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnTimKiem.Location = new Point(844, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(84, 34);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.btnHienTatCa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnHienTatCa.Location = new Point(934, 12);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new Size(86, 34);
            this.btnHienTatCa.Text = "Hiện tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);

            this.pnlThanhCongCu.Controls.AddRange(new Control[]
            {
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi,
                this.lblTimTheo, this.cbbTieuChiTim, this.txtTimKiem, this.btnTimKiem, this.btnHienTatCa
            });

            // pnlKhungBang + dgvNhanVien
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvNhanVien);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Location = new Point(20, 242);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Size = new Size(1020, 360);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhanVien.Dock = DockStyle.Fill;
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.CellClick += new DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);

            // frmNhanVien
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1060, 680);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmNhanVien";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý danh sách nhân viên";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlThanhCongCu.ResumeLayout(false);
            this.pnlThanhCongCu.PerformLayout();
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
