using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmSuatChieu
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Button btnDong = null!;

        private Panel pnlNoiDung = null!;

        private Panel grpThongTin = null!;
        private Label lblTieuDeThongTin = null!;
        private Label lblMaSuat = null!;
        private TextBox txtMaSuat = null!;
        private Label lblPhim = null!;
        private ComboBox cbbPhim = null!;
        private Label lblPhong = null!;
        private ComboBox cbbPhong = null!;
        private Label lblNgayChieu = null!;
        private DateTimePicker dtpNgayChieu = null!;
        private Label lblGioBatDau = null!;
        private DateTimePicker dtpGioBatDau = null!;
        private Label lblGioKetThuc = null!;
        private TextBox txtGioKetThucDuKien = null!;
        private Label lblGiaVe = null!;
        private TextBox txtGiaVe = null!;

        private Panel pnlTacVu = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private Button btnKiemThuThuatToan = null!;

        private Panel grpLoc = null!;
        private Label lblLocPhim = null!;
        private ComboBox cbbLocPhim = null!;
        private CheckBox chkLocNgay = null!;
        private DateTimePicker dtpLocNgay = null!;
        private Button btnLoc = null!;
        private Button btnHienTatCa = null!;
        private Button btnXuatHtml = null!;

        private Panel pnlKhungBang = null!;
        private DataGridView dgvSuatChieu = null!;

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
            this.lblMaSuat = new Label();
            this.txtMaSuat = new TextBox();
            this.lblPhim = new Label();
            this.cbbPhim = new ComboBox();
            this.lblPhong = new Label();
            this.cbbPhong = new ComboBox();
            this.lblNgayChieu = new Label();
            this.dtpNgayChieu = new DateTimePicker();
            this.lblGioBatDau = new Label();
            this.dtpGioBatDau = new DateTimePicker();
            this.lblGioKetThuc = new Label();
            this.txtGioKetThucDuKien = new TextBox();
            this.lblGiaVe = new Label();
            this.txtGiaVe = new TextBox();

            this.pnlTacVu = new Panel();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.btnKiemThuThuatToan = new Button();

            this.grpLoc = new Panel();
            this.lblLocPhim = new Label();
            this.cbbLocPhim = new ComboBox();
            this.chkLocNgay = new CheckBox();
            this.dtpLocNgay = new DateTimePicker();
            this.btnLoc = new Button();
            this.btnHienTatCa = new Button();
            this.btnXuatHtml = new Button();

            this.pnlKhungBang = new Panel();
            this.dgvSuatChieu = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlTacVu.SuspendLayout();
            this.grpLoc.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuatChieu)).BeginInit();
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
            this.lblTieuDe.Text = "Quản lý suất chiếu phim";

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(950, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(90, 34);
            this.btnDong.TabIndex = 12;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // pnlNoiDung
            this.pnlNoiDung.BackColor = mauNenChinh;
            this.pnlNoiDung.Controls.Add(this.pnlKhungBang);
            this.pnlNoiDung.Controls.Add(this.grpLoc);
            this.pnlNoiDung.Controls.Add(this.pnlTacVu);
            this.pnlNoiDung.Controls.Add(this.grpThongTin);
            this.pnlNoiDung.Dock = DockStyle.Fill;
            this.pnlNoiDung.Location = new Point(0, 58);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new Padding(20, 16, 20, 20);
            this.pnlNoiDung.Size = new Size(1060, 632);

            // grpThongTin
            this.grpThongTin.BackColor = Color.White;
            this.grpThongTin.Dock = DockStyle.Top;
            this.grpThongTin.Location = new Point(20, 16);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new Padding(20, 14, 20, 16);
            this.grpThongTin.Size = new Size(1020, 166);
            this.grpThongTin.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeThongTin.AutoSize = true;
            this.lblTieuDeThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = mauChuChinh;
            this.lblTieuDeThongTin.Location = new Point(20, 12);
            this.lblTieuDeThongTin.Text = "Thông tin lịch suất chiếu";

            // Hàng 1: Mã suất | Bộ phim | Phòng chiếu
            this.lblMaSuat.AutoSize = true;
            this.lblMaSuat.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblMaSuat.ForeColor = mauChuPhu;
            this.lblMaSuat.Location = new Point(20, 44);
            this.lblMaSuat.Text = "Mã suất";

            this.txtMaSuat.BackColor = mauNenChinh;
            this.txtMaSuat.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtMaSuat.ForeColor = mauChuChinh;
            this.txtMaSuat.Location = new Point(20, 64);
            this.txtMaSuat.Name = "txtMaSuat";
            this.txtMaSuat.ReadOnly = true;
            this.txtMaSuat.Size = new Size(120, 25);
            this.txtMaSuat.TabStop = false;

            this.lblPhim.AutoSize = true;
            this.lblPhim.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblPhim.ForeColor = mauChuPhu;
            this.lblPhim.Location = new Point(158, 44);
            this.lblPhim.Text = "Bộ phim";

            this.cbbPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbPhim.Font = new Font("Segoe UI", 9.75F);
            this.cbbPhim.Location = new Point(158, 64);
            this.cbbPhim.Name = "cbbPhim";
            this.cbbPhim.Size = new Size(510, 25);
            this.cbbPhim.TabIndex = 0;
            this.cbbPhim.SelectedIndexChanged += new System.EventHandler(this.ThayDoiPhimHoacGio_Changed);

            this.lblPhong.AutoSize = true;
            this.lblPhong.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblPhong.ForeColor = mauChuPhu;
            this.lblPhong.Location = new Point(686, 44);
            this.lblPhong.Text = "Phòng chiếu";

            this.cbbPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbPhong.Font = new Font("Segoe UI", 9.75F);
            this.cbbPhong.Location = new Point(686, 64);
            this.cbbPhong.Name = "cbbPhong";
            this.cbbPhong.Size = new Size(312, 25);
            this.cbbPhong.TabIndex = 1;

            // Hàng 2: Ngày chiếu | Giờ bắt đầu | Giờ KT dự kiến (+15p) | Giá vé (đ)
            this.lblNgayChieu.AutoSize = true;
            this.lblNgayChieu.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblNgayChieu.ForeColor = mauChuPhu;
            this.lblNgayChieu.Location = new Point(20, 102);
            this.lblNgayChieu.Text = "Ngày chiếu";

            this.dtpNgayChieu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayChieu.Font = new Font("Segoe UI", 9.75F);
            this.dtpNgayChieu.Format = DateTimePickerFormat.Custom;
            this.dtpNgayChieu.Location = new Point(20, 122);
            this.dtpNgayChieu.Name = "dtpNgayChieu";
            this.dtpNgayChieu.Size = new Size(156, 25);
            this.dtpNgayChieu.TabIndex = 2;

            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblGioBatDau.ForeColor = mauChuPhu;
            this.lblGioBatDau.Location = new Point(194, 102);
            this.lblGioBatDau.Text = "Giờ bắt đầu";

            this.dtpGioBatDau.CustomFormat = "HH:mm:ss";
            this.dtpGioBatDau.Font = new Font("Segoe UI", 9.75F);
            this.dtpGioBatDau.Format = DateTimePickerFormat.Custom;
            this.dtpGioBatDau.Location = new Point(194, 122);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new Size(140, 25);
            this.dtpGioBatDau.TabIndex = 3;
            this.dtpGioBatDau.ValueChanged += new System.EventHandler(this.ThayDoiPhimHoacGio_Changed);

            this.lblGioKetThuc.AutoSize = true;
            this.lblGioKetThuc.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblGioKetThuc.ForeColor = mauChuPhu;
            this.lblGioKetThuc.Location = new Point(352, 102);
            this.lblGioKetThuc.Text = "Giờ kết thúc dự kiến (+15p dọn rạp)";

            this.txtGioKetThucDuKien.BackColor = mauNenChinh;
            this.txtGioKetThucDuKien.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.txtGioKetThucDuKien.ForeColor = Color.FromArgb(21, 128, 61);
            this.txtGioKetThucDuKien.Location = new Point(352, 122);
            this.txtGioKetThucDuKien.Name = "txtGioKetThucDuKien";
            this.txtGioKetThucDuKien.ReadOnly = true;
            this.txtGioKetThucDuKien.Size = new Size(316, 25);
            this.txtGioKetThucDuKien.TabStop = false;

            this.lblGiaVe.AutoSize = true;
            this.lblGiaVe.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblGiaVe.ForeColor = mauChuPhu;
            this.lblGiaVe.Location = new Point(686, 102);
            this.lblGiaVe.Text = "Giá vé (đ)";

            this.txtGiaVe.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtGiaVe.Location = new Point(686, 122);
            this.txtGiaVe.Name = "txtGiaVe";
            this.txtGiaVe.Size = new Size(312, 25);
            this.txtGiaVe.TabIndex = 4;

            this.grpThongTin.Controls.AddRange(new Control[]
            {
                this.lblTieuDeThongTin,
                this.lblMaSuat, this.txtMaSuat,
                this.lblPhim, this.cbbPhim,
                this.lblPhong, this.cbbPhong,
                this.lblNgayChieu, this.dtpNgayChieu,
                this.lblGioBatDau, this.dtpGioBatDau,
                this.lblGioKetThuc, this.txtGioKetThucDuKien,
                this.lblGiaVe, this.txtGiaVe
            });

            // pnlTacVu (Nhóm nút CRUD Quản lý — tự ẩn gọn khi ở chế độ cheDoChiXem)
            this.pnlTacVu.BackColor = mauNenChinh;
            this.pnlTacVu.Dock = DockStyle.Top;
            this.pnlTacVu.Location = new Point(20, 182);
            this.pnlTacVu.Name = "pnlTacVu";
            this.pnlTacVu.Padding = new Padding(0, 10, 0, 2);
            this.pnlTacVu.Size = new Size(1020, 48);

            this.btnThem.Location = new Point(0, 10);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(134, 34);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm suất chiếu";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new Point(142, 10);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(116, 34);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new Point(266, 10);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(124, 34);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa suất chiếu";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Location = new Point(398, 10);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(104, 34);
            this.btnLamMoi.TabIndex = 8;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.btnKiemThuThuatToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKiemThuThuatToan.Location = new Point(768, 10);
            this.btnKiemThuThuatToan.Name = "btnKiemThuThuatToan";
            this.btnKiemThuThuatToan.Size = new Size(252, 34);
            this.btnKiemThuThuatToan.TabIndex = 9;
            this.btnKiemThuThuatToan.Text = "Kiểm thử thuật toán xung đột (6 ca)";
            this.btnKiemThuThuatToan.Click += new System.EventHandler(this.btnKiemThuThuatToan_Click);

            this.pnlTacVu.Controls.AddRange(new Control[]
            {
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi, this.btnKiemThuThuatToan
            });

            // grpLoc (Thanh lọc theo Phim / Ngày & Xuất HTML)
            this.grpLoc.BackColor = mauNenChinh;
            this.grpLoc.Dock = DockStyle.Top;
            this.grpLoc.Location = new Point(20, 230);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Padding = new Padding(0, 10, 0, 10);
            this.grpLoc.Size = new Size(1020, 54);

            this.lblLocPhim.AutoSize = true;
            this.lblLocPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblLocPhim.ForeColor = mauChuPhu;
            this.lblLocPhim.Location = new Point(0, 18);
            this.lblLocPhim.Text = "Lọc theo phim:";

            this.cbbLocPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbLocPhim.Font = new Font("Segoe UI", 9.5F);
            this.cbbLocPhim.Location = new Point(98, 14);
            this.cbbLocPhim.Name = "cbbLocPhim";
            this.cbbLocPhim.Size = new Size(280, 25);

            this.chkLocNgay.AutoSize = true;
            this.chkLocNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkLocNgay.ForeColor = mauChuPhu;
            this.chkLocNgay.Location = new Point(394, 17);
            this.chkLocNgay.Name = "chkLocNgay";
            this.chkLocNgay.Text = "Lọc ngày:";
            this.chkLocNgay.UseVisualStyleBackColor = true;
            this.chkLocNgay.CheckedChanged += new System.EventHandler(this.chkLocNgay_CheckedChanged);

            this.dtpLocNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpLocNgay.Enabled = false;
            this.dtpLocNgay.Font = new Font("Segoe UI", 9.5F);
            this.dtpLocNgay.Format = DateTimePickerFormat.Custom;
            this.dtpLocNgay.Location = new Point(482, 14);
            this.dtpLocNgay.Name = "dtpLocNgay";
            this.dtpLocNgay.Size = new Size(118, 25);

            this.btnLoc.Location = new Point(612, 10);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new Size(94, 34);
            this.btnLoc.Text = "Lọc dữ liệu";
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);

            this.btnHienTatCa.Location = new Point(714, 10);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new Size(94, 34);
            this.btnHienTatCa.Text = "Hiện tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);

            this.btnXuatHtml.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXuatHtml.Location = new Point(880, 10);
            this.btnXuatHtml.Name = "btnXuatHtml";
            this.btnXuatHtml.Size = new Size(140, 34);
            this.btnXuatHtml.Text = "Xuất lịch HTML";
            this.btnXuatHtml.Click += new System.EventHandler(this.btnXuatHtml_Click);

            this.grpLoc.Controls.AddRange(new Control[]
            {
                this.lblLocPhim, this.cbbLocPhim,
                this.chkLocNgay, this.dtpLocNgay,
                this.btnLoc, this.btnHienTatCa, this.btnXuatHtml
            });

            // pnlKhungBang + dgvSuatChieu
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvSuatChieu);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Location = new Point(20, 284);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Size = new Size(1020, 328);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvSuatChieu.AllowUserToAddRows = false;
            this.dgvSuatChieu.AllowUserToDeleteRows = false;
            this.dgvSuatChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuatChieu.Dock = DockStyle.Fill;
            this.dgvSuatChieu.MultiSelect = false;
            this.dgvSuatChieu.Name = "dgvSuatChieu";
            this.dgvSuatChieu.ReadOnly = true;
            this.dgvSuatChieu.CellClick += new DataGridViewCellEventHandler(this.dgvSuatChieu_CellClick);

            // frmSuatChieu
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1060, 690);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSuatChieu";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý suất chiếu phim";
            this.Load += new System.EventHandler(this.frmSuatChieu_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlTacVu.ResumeLayout(false);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuatChieu)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
