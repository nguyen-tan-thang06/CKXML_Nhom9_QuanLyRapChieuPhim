using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmPhongChieu
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Button btnDong = null!;

        private Panel pnlNoiDung = null!;

        private Panel grpThongTin = null!;
        private Label lblTieuDeThongTin = null!;
        private Label lblMaPhong = null!;
        private TextBox txtMaPhong = null!;
        private Label lblTenPhong = null!;
        private TextBox txtTenPhong = null!;
        private Label lblSoHang = null!;
        private TextBox txtSoHang = null!;
        private Label lblSoCot = null!;
        private TextBox txtSoCot = null!;
        private Label lblTongSoGhe = null!;
        private TextBox txtTongSoGhe = null!;
        private Label lblGhiChu = null!;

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
        private DataGridView dgvPhongChieu = null!;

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
            this.lblMaPhong = new Label();
            this.txtMaPhong = new TextBox();
            this.lblTenPhong = new Label();
            this.txtTenPhong = new TextBox();
            this.lblSoHang = new Label();
            this.txtSoHang = new TextBox();
            this.lblSoCot = new Label();
            this.txtSoCot = new TextBox();
            this.lblTongSoGhe = new Label();
            this.txtTongSoGhe = new TextBox();
            this.lblGhiChu = new Label();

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
            this.dgvPhongChieu = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlThanhCongCu.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongChieu)).BeginInit();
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
            this.pnlHeader.Size = new Size(1020, 58);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Quản lý phòng chiếu";

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(910, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(90, 34);
            this.btnDong.TabIndex = 9;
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
            this.pnlNoiDung.Size = new Size(1020, 602);

            // grpThongTin (Card thông tin phòng chiếu nền trắng viền mảnh)
            this.grpThongTin.BackColor = Color.White;
            this.grpThongTin.Dock = DockStyle.Top;
            this.grpThongTin.Location = new Point(20, 16);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new Padding(20, 16, 20, 16);
            this.grpThongTin.Size = new Size(980, 134);
            this.grpThongTin.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeThongTin.AutoSize = true;
            this.lblTieuDeThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = mauChuChinh;
            this.lblTieuDeThongTin.Location = new Point(20, 14);
            this.lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            this.lblTieuDeThongTin.Text = "Thông tin cấu hình phòng chiếu";

            // Cột 1: Mã phòng
            this.lblMaPhong.AutoSize = true;
            this.lblMaPhong.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblMaPhong.ForeColor = mauChuPhu;
            this.lblMaPhong.Location = new Point(20, 48);
            this.lblMaPhong.Text = "Mã phòng";

            this.txtMaPhong.BackColor = mauNenChinh;
            this.txtMaPhong.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtMaPhong.ForeColor = mauChuChinh;
            this.txtMaPhong.Location = new Point(20, 70);
            this.txtMaPhong.Name = "txtMaPhong";
            this.txtMaPhong.ReadOnly = true;
            this.txtMaPhong.Size = new Size(110, 25);
            this.txtMaPhong.TabStop = false;

            // Cột 2: Tên phòng chiếu
            this.lblTenPhong.AutoSize = true;
            this.lblTenPhong.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblTenPhong.ForeColor = mauChuPhu;
            this.lblTenPhong.Location = new Point(148, 48);
            this.lblTenPhong.Text = "Tên phòng chiếu";

            this.txtTenPhong.Font = new Font("Segoe UI", 10F);
            this.txtTenPhong.Location = new Point(148, 70);
            this.txtTenPhong.Name = "txtTenPhong";
            this.txtTenPhong.Size = new Size(330, 25);
            this.txtTenPhong.TabIndex = 0;

            // Cột 3: Số hàng (1-26)
            this.lblSoHang.AutoSize = true;
            this.lblSoHang.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblSoHang.ForeColor = mauChuPhu;
            this.lblSoHang.Location = new Point(496, 48);
            this.lblSoHang.Text = "Số hàng (1-26)";

            this.txtSoHang.Font = new Font("Segoe UI", 10F);
            this.txtSoHang.Location = new Point(496, 70);
            this.txtSoHang.Name = "txtSoHang";
            this.txtSoHang.Size = new Size(118, 25);
            this.txtSoHang.TabIndex = 1;
            this.txtSoHang.TextChanged += new System.EventHandler(this.txtSoHangSoCot_TextChanged);

            // Cột 4: Số cột (1-30)
            this.lblSoCot.AutoSize = true;
            this.lblSoCot.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblSoCot.ForeColor = mauChuPhu;
            this.lblSoCot.Location = new Point(632, 48);
            this.lblSoCot.Text = "Số cột (1-30)";

            this.txtSoCot.Font = new Font("Segoe UI", 10F);
            this.txtSoCot.Location = new Point(632, 70);
            this.txtSoCot.Name = "txtSoCot";
            this.txtSoCot.Size = new Size(118, 25);
            this.txtSoCot.TabIndex = 2;
            this.txtSoCot.TextChanged += new System.EventHandler(this.txtSoHangSoCot_TextChanged);

            // Cột 5: Tổng số ghế
            this.lblTongSoGhe.AutoSize = true;
            this.lblTongSoGhe.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblTongSoGhe.ForeColor = mauChuPhu;
            this.lblTongSoGhe.Location = new Point(768, 48);
            this.lblTongSoGhe.Text = "Tổng số ghế (= Hàng x Cột)";

            this.txtTongSoGhe.BackColor = mauNenChinh;
            this.txtTongSoGhe.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtTongSoGhe.ForeColor = Color.FromArgb(21, 128, 61);
            this.txtTongSoGhe.Location = new Point(768, 70);
            this.txtTongSoGhe.Name = "txtTongSoGhe";
            this.txtTongSoGhe.ReadOnly = true;
            this.txtTongSoGhe.Size = new Size(190, 25);
            this.txtTongSoGhe.TabStop = false;

            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblGhiChu.ForeColor = mauChuPhu;
            this.lblGhiChu.Location = new Point(20, 105);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Text = "Lưu ý: Không thể thay đổi kích thước hàng/cột đối với phòng đã phát sinh vé bán ra.";

            this.grpThongTin.Controls.AddRange(new Control[]
            {
                this.lblTieuDeThongTin,
                this.lblMaPhong, this.txtMaPhong,
                this.lblTenPhong, this.txtTenPhong,
                this.lblSoHang, this.txtSoHang,
                this.lblSoCot, this.txtSoCot,
                this.lblTongSoGhe, this.txtTongSoGhe,
                this.lblGhiChu
            });

            // pnlThanhCongCu (1 hàng gồm CRUD bên trái + Tìm kiếm XPath bên phải)
            this.pnlThanhCongCu.BackColor = mauNenChinh;
            this.pnlThanhCongCu.Dock = DockStyle.Top;
            this.pnlThanhCongCu.Location = new Point(20, 150);
            this.pnlThanhCongCu.Name = "pnlThanhCongCu";
            this.pnlThanhCongCu.Padding = new Padding(0, 12, 0, 12);
            this.pnlThanhCongCu.Size = new Size(980, 58);

            this.btnThem.Location = new Point(0, 12);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(102, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new Point(110, 12);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(98, 34);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new Point(216, 12);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(92, 34);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa phòng";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new Point(316, 12);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(92, 34);
            this.btnLamMoi.TabIndex = 6;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.lblTimTheo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTimTheo.AutoSize = true;
            this.lblTimTheo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTimTheo.ForeColor = mauChuPhu;
            this.lblTimTheo.Location = new Point(432, 20);
            this.lblTimTheo.Text = "Tìm theo:";

            this.cbbTieuChiTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cbbTieuChiTim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbTieuChiTim.Font = new Font("Segoe UI", 9.5F);
            this.cbbTieuChiTim.Items.AddRange(new object[]
            {
                "Tất cả", "Mã phòng", "Tên phòng chiếu"
            });
            this.cbbTieuChiTim.Location = new Point(500, 16);
            this.cbbTieuChiTim.Name = "cbbTieuChiTim";
            this.cbbTieuChiTim.Size = new Size(126, 25);
            this.cbbTieuChiTim.TabIndex = 7;

            this.txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.txtTimKiem.Font = new Font("Segoe UI", 9.75F);
            this.txtTimKiem.Location = new Point(632, 16);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Từ khóa...";
            this.txtTimKiem.Size = new Size(168, 25);
            this.txtTimKiem.TabIndex = 8;
            this.txtTimKiem.KeyDown += new KeyEventHandler(this.txtTimKiem_KeyDown);

            this.btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnTimKiem.Location = new Point(806, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(82, 34);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.btnHienTatCa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnHienTatCa.Location = new Point(894, 12);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new Size(86, 34);
            this.btnHienTatCa.Text = "Hiện tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);

            this.pnlThanhCongCu.Controls.AddRange(new Control[]
            {
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi,
                this.lblTimTheo, this.cbbTieuChiTim, this.txtTimKiem, this.btnTimKiem, this.btnHienTatCa
            });

            // pnlKhungBang + dgvPhongChieu
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvPhongChieu);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Location = new Point(20, 208);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Size = new Size(980, 374);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvPhongChieu.AllowUserToAddRows = false;
            this.dgvPhongChieu.AllowUserToDeleteRows = false;
            this.dgvPhongChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhongChieu.Dock = DockStyle.Fill;
            this.dgvPhongChieu.MultiSelect = false;
            this.dgvPhongChieu.Name = "dgvPhongChieu";
            this.dgvPhongChieu.ReadOnly = true;
            this.dgvPhongChieu.CellClick += new DataGridViewCellEventHandler(this.dgvPhongChieu_CellClick);

            // frmPhongChieu
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1020, 660);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmPhongChieu";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý danh sách phòng chiếu";
            this.Load += new System.EventHandler(this.frmPhongChieu_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlThanhCongCu.ResumeLayout(false);
            this.pnlThanhCongCu.PerformLayout();
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongChieu)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
