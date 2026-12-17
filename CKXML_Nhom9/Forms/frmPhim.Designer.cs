using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmPhim
    {
        private System.ComponentModel.IContainer components = null;

        // Thanh công cụ trên cùng 1 hàng: Tiêu đề + Tìm kiếm + Thêm/Sửa/Xóa/Làm mới/Đóng
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private ComboBox cbbTieuChiTim = null!;
        private TextBox txtTimKiem = null!;
        private Button btnTimKiem = null!;
        private Button btnHienTatCa = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private Button btnDong = null!;

        // Bố cục chính 2 cột: Trái 62% (DataGridView) | Phải 38% (Chi tiết + Poster 2:3)
        private TableLayoutPanel tblBoCucChinh = null!;
        private Panel pnlKhungBang = null!;
        private DataGridView dgvPhim = null!;

        private Panel pnlChiTiet = null!;
        private Label lblTieuDeChiTiet = null!;
        private Panel pnlKhungAnh = null!;
        private PictureBox picApPhich = null!;
        private Button btnChonAnh = null!;

        private Label lblMaPhim = null!;
        private TextBox txtMaPhim = null!;
        private Label lblThoiLuong = null!;
        private TextBox txtThoiLuong = null!;
        private Label lblDaoDien = null!;
        private TextBox txtDaoDien = null!;
        private Label lblTenPhim = null!;
        private TextBox txtTenPhim = null!;
        private Label lblTheLoai = null!;
        private TextBox txtTheLoai = null!;
        private Label lblApPhich = null!;
        private TextBox txtApPhich = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && picApPhich?.Image != null)
            {
                picApPhich.Image.Dispose();
                picApPhich.Image = null;
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTieuDe = new Label();
            this.cbbTieuChiTim = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.btnHienTatCa = new Button();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.btnDong = new Button();

            this.tblBoCucChinh = new TableLayoutPanel();
            this.pnlKhungBang = new Panel();
            this.dgvPhim = new DataGridView();

            this.pnlChiTiet = new Panel();
            this.lblTieuDeChiTiet = new Label();
            this.pnlKhungAnh = new Panel();
            this.picApPhich = new PictureBox();
            this.btnChonAnh = new Button();

            this.lblMaPhim = new Label();
            this.txtMaPhim = new TextBox();
            this.lblThoiLuong = new Label();
            this.txtThoiLuong = new TextBox();
            this.lblDaoDien = new Label();
            this.txtDaoDien = new TextBox();
            this.lblTenPhim = new Label();
            this.txtTenPhim = new TextBox();
            this.lblTheLoai = new Label();
            this.txtTheLoai = new TextBox();
            this.lblApPhich = new Label();
            this.txtApPhich = new TextBox();

            this.pnlHeader.SuspendLayout();
            this.tblBoCucChinh.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhim)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            this.pnlKhungAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picApPhich)).BeginInit();
            this.SuspendLayout();

            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);

            // =====================================================
            // 1. THANH TRÊN CÙNG GỌN TRÊN 1 HÀNG
            // =====================================================
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.btnDong);
            this.pnlHeader.Controls.Add(this.btnLamMoi);
            this.pnlHeader.Controls.Add(this.btnXoa);
            this.pnlHeader.Controls.Add(this.btnSua);
            this.pnlHeader.Controls.Add(this.btnThem);
            this.pnlHeader.Controls.Add(this.btnHienTatCa);
            this.pnlHeader.Controls.Add(this.btnTimKiem);
            this.pnlHeader.Controls.Add(this.txtTimKiem);
            this.pnlHeader.Controls.Add(this.cbbTieuChiTim);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1240, 64);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Quản lý phim";

            this.cbbTieuChiTim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbTieuChiTim.Font = new Font("Segoe UI", 9.5F);
            this.cbbTieuChiTim.Items.AddRange(new object[]
            {
                "Tất cả", "Mã phim", "Tên phim", "Thể loại", "Đạo diễn"
            });
            this.cbbTieuChiTim.Location = new Point(182, 19);
            this.cbbTieuChiTim.Name = "cbbTieuChiTim";
            this.cbbTieuChiTim.Size = new Size(112, 25);
            this.cbbTieuChiTim.TabIndex = 0;

            this.txtTimKiem.Font = new Font("Segoe UI", 9.75F);
            this.txtTimKiem.Location = new Point(302, 19);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Nhập từ khóa tìm kiếm...";
            this.txtTimKiem.Size = new Size(204, 25);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.KeyDown += new KeyEventHandler(this.txtTimKiem_KeyDown);

            this.btnTimKiem.Location = new Point(514, 15);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(84, 34);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.btnHienTatCa.Location = new Point(604, 15);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Size = new Size(88, 34);
            this.btnHienTatCa.TabIndex = 3;
            this.btnHienTatCa.Text = "Hiện tất cả";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);

            this.btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnThem.Location = new Point(744, 15);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(96, 34);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSua.Location = new Point(848, 15);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(92, 34);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXoa.Location = new Point(948, 15);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(84, 34);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLamMoi.Location = new Point(1040, 15);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(92, 34);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(1140, 15);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(80, 34);
            this.btnDong.TabIndex = 8;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // =====================================================
            // 2. BỐ CỤC CHÍNH 2 CỘT: 62% TRÁI (GRID) | 38% PHẢI (CHI TIẾT)
            // =====================================================
            this.tblBoCucChinh.BackColor = mauNenChinh;
            this.tblBoCucChinh.ColumnCount = 2;
            this.tblBoCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            this.tblBoCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            this.tblBoCucChinh.Controls.Add(this.pnlKhungBang, 0, 0);
            this.tblBoCucChinh.Controls.Add(this.pnlChiTiet, 1, 0);
            this.tblBoCucChinh.Dock = DockStyle.Fill;
            this.tblBoCucChinh.Location = new Point(0, 64);
            this.tblBoCucChinh.Name = "tblBoCucChinh";
            this.tblBoCucChinh.Padding = new Padding(20, 16, 20, 20);
            this.tblBoCucChinh.RowCount = 1;
            this.tblBoCucChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tblBoCucChinh.Size = new Size(1240, 636);

            // Cột trái (62%): DataGridView
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvPhim);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Margin = new Padding(0, 0, 14, 0);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvPhim.AllowUserToAddRows = false;
            this.dgvPhim.AllowUserToDeleteRows = false;
            this.dgvPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhim.Dock = DockStyle.Fill;
            this.dgvPhim.MultiSelect = false;
            this.dgvPhim.Name = "dgvPhim";
            this.dgvPhim.ReadOnly = true;
            this.dgvPhim.TabIndex = 0;
            this.dgvPhim.CellClick += new DataGridViewCellEventHandler(this.dgvPhim_CellClick);

            // Cột phải (38%): Panel chi tiết + Poster tỷ lệ chuẩn 2:3 (152 x 228)
            this.pnlChiTiet.BackColor = Color.White;
            this.pnlChiTiet.Controls.Add(this.txtApPhich);
            this.pnlChiTiet.Controls.Add(this.lblApPhich);
            this.pnlChiTiet.Controls.Add(this.txtTheLoai);
            this.pnlChiTiet.Controls.Add(this.lblTheLoai);
            this.pnlChiTiet.Controls.Add(this.txtTenPhim);
            this.pnlChiTiet.Controls.Add(this.lblTenPhim);
            this.pnlChiTiet.Controls.Add(this.txtDaoDien);
            this.pnlChiTiet.Controls.Add(this.lblDaoDien);
            this.pnlChiTiet.Controls.Add(this.txtThoiLuong);
            this.pnlChiTiet.Controls.Add(this.lblThoiLuong);
            this.pnlChiTiet.Controls.Add(this.txtMaPhim);
            this.pnlChiTiet.Controls.Add(this.lblMaPhim);
            this.pnlChiTiet.Controls.Add(this.btnChonAnh);
            this.pnlChiTiet.Controls.Add(this.pnlKhungAnh);
            this.pnlChiTiet.Controls.Add(this.lblTieuDeChiTiet);
            this.pnlChiTiet.Dock = DockStyle.Fill;
            this.pnlChiTiet.Margin = new Padding(0);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Padding = new Padding(20);
            this.pnlChiTiet.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeChiTiet.AutoSize = true;
            this.lblTieuDeChiTiet.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.lblTieuDeChiTiet.ForeColor = mauChuChinh;
            this.lblTieuDeChiTiet.Location = new Point(20, 18);
            this.lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            this.lblTieuDeChiTiet.Text = "Thông tin chi tiết bộ phim";

            // Khung ảnh tỷ lệ 2:3 (152 x 228)
            this.pnlKhungAnh.BackColor = Color.FromArgb(239, 236, 230);
            this.pnlKhungAnh.Controls.Add(this.picApPhich);
            this.pnlKhungAnh.Location = new Point(20, 52);
            this.pnlKhungAnh.Name = "pnlKhungAnh";
            this.pnlKhungAnh.Padding = new Padding(1);
            this.pnlKhungAnh.Size = new Size(152, 228);
            this.pnlKhungAnh.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.picApPhich.BackColor = Color.FromArgb(239, 236, 230);
            this.picApPhich.Dock = DockStyle.Fill;
            this.picApPhich.Name = "picApPhich";
            this.picApPhich.SizeMode = PictureBoxSizeMode.Zoom;

            this.btnChonAnh.Location = new Point(20, 288);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new Size(152, 34);
            this.btnChonAnh.TabIndex = 6;
            this.btnChonAnh.Text = "Chọn áp phích...";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);

            // Các trường bên phải khung ảnh
            this.lblMaPhim.AutoSize = true;
            this.lblMaPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblMaPhim.ForeColor = mauChuPhu;
            this.lblMaPhim.Location = new Point(190, 52);
            this.lblMaPhim.Name = "lblMaPhim";
            this.lblMaPhim.Text = "Mã phim (tự động)";

            this.txtMaPhim.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtMaPhim.BackColor = mauNenChinh;
            this.txtMaPhim.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.txtMaPhim.ForeColor = mauChuChinh;
            this.txtMaPhim.Location = new Point(190, 74);
            this.txtMaPhim.Name = "txtMaPhim";
            this.txtMaPhim.ReadOnly = true;
            this.txtMaPhim.Size = new Size(246, 25);
            this.txtMaPhim.TabStop = false;

            this.lblThoiLuong.AutoSize = true;
            this.lblThoiLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblThoiLuong.ForeColor = mauChuPhu;
            this.lblThoiLuong.Location = new Point(190, 120);
            this.lblThoiLuong.Name = "lblThoiLuong";
            this.lblThoiLuong.Text = "Thời lượng (phút)";

            this.txtThoiLuong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtThoiLuong.Font = new Font("Segoe UI", 10F);
            this.txtThoiLuong.Location = new Point(190, 142);
            this.txtThoiLuong.Name = "txtThoiLuong";
            this.txtThoiLuong.Size = new Size(246, 25);
            this.txtThoiLuong.TabIndex = 3;

            this.lblDaoDien.AutoSize = true;
            this.lblDaoDien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDaoDien.ForeColor = mauChuPhu;
            this.lblDaoDien.Location = new Point(190, 188);
            this.lblDaoDien.Name = "lblDaoDien";
            this.lblDaoDien.Text = "Đạo diễn";

            this.txtDaoDien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtDaoDien.Font = new Font("Segoe UI", 10F);
            this.txtDaoDien.Location = new Point(190, 210);
            this.txtDaoDien.Name = "txtDaoDien";
            this.txtDaoDien.Size = new Size(246, 25);
            this.txtDaoDien.TabIndex = 4;

            // Các trường trải rộng toàn chiều ngang thẻ chi tiết phía dưới
            this.lblTenPhim.AutoSize = true;
            this.lblTenPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTenPhim.ForeColor = mauChuPhu;
            this.lblTenPhim.Location = new Point(20, 342);
            this.lblTenPhim.Name = "lblTenPhim";
            this.lblTenPhim.Text = "Tên bộ phim";

            this.txtTenPhim.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtTenPhim.Font = new Font("Segoe UI", 10F);
            this.txtTenPhim.Location = new Point(20, 364);
            this.txtTenPhim.Name = "txtTenPhim";
            this.txtTenPhim.Size = new Size(416, 25);
            this.txtTenPhim.TabIndex = 1;

            this.lblTheLoai.AutoSize = true;
            this.lblTheLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTheLoai.ForeColor = mauChuPhu;
            this.lblTheLoai.Location = new Point(20, 412);
            this.lblTheLoai.Name = "lblTheLoai";
            this.lblTheLoai.Text = "Thể loại";

            this.txtTheLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtTheLoai.Font = new Font("Segoe UI", 10F);
            this.txtTheLoai.Location = new Point(20, 434);
            this.txtTheLoai.Name = "txtTheLoai";
            this.txtTheLoai.Size = new Size(416, 25);
            this.txtTheLoai.TabIndex = 2;

            this.lblApPhich.AutoSize = true;
            this.lblApPhich.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblApPhich.ForeColor = mauChuPhu;
            this.lblApPhich.Location = new Point(20, 482);
            this.lblApPhich.Name = "lblApPhich";
            this.lblApPhich.Text = "Đường dẫn áp phích tương đối";

            this.txtApPhich.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtApPhich.Font = new Font("Segoe UI", 9.75F);
            this.txtApPhich.Location = new Point(20, 504);
            this.txtApPhich.Name = "txtApPhich";
            this.txtApPhich.Size = new Size(416, 25);
            this.txtApPhich.TabIndex = 5;
            this.txtApPhich.Leave += new System.EventHandler(this.txtApPhich_Leave);

            // frmPhim
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1240, 700);
            this.Controls.Add(this.tblBoCucChinh);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new Size(1180, 640);
            this.Name = "frmPhim";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý danh mục phim";
            this.Load += new System.EventHandler(this.frmPhim_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhim)).EndInit();
            this.pnlKhungAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picApPhich)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            this.tblBoCucChinh.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
