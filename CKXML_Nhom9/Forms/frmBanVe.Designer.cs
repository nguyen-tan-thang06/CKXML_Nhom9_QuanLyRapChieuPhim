using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmBanVe
    {
        private System.ComponentModel.IContainer components = null;

        // Thanh tiêu đề trên cùng
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Label lblNhanVien = null!;
        private Button btnDong = null!;

        // Bố cục chính 2 cột: Trái 68% (Chọn suất + Sơ đồ ghế) | Phải 32% (Tóm tắt vé)
        private TableLayoutPanel tblBoCucChinh = null!;

        // Cột trái (68%)
        private Panel pnlCotTrai = null!;
        private Panel pnlThanhChonSuat = null!;
        private TableLayoutPanel tblBoLocSuat = null!;
        private Panel pnlOChonPhim = null!;
        private Label lblPhim = null!;
        private ComboBox cbbPhim = null!;
        private Panel pnlOChonNgay = null!;
        private Label lblNgayChieu = null!;
        private ComboBox cbbNgayChieu = null!;
        private Panel pnlOChonSuat = null!;
        private Label lblSuatChieu = null!;
        private ComboBox cbbSuatChieu = null!;

        private Panel pnlKhungSoDo = null!;
        private Panel pnlManHinhVaChuThich = null!;
        private Panel pnlManHinhCong = null!;
        private Panel pnlChuThich = null!;
        private Panel pnlMauTrong = null!;
        private Label lblChuThichTrong = null!;
        private Panel pnlMauDangChon = null!;
        private Label lblChuThichDangChon = null!;
        private Panel pnlMauDaBan = null!;
        private Label lblChuThichDaBan = null!;
        private Label lblThongTinPhong = null!;
        private Panel pnlVungChuaGhe = null!;

        // Cột phải (32%) - Tóm tắt vé nền trắng viền mảnh
        private Panel pnlTomTatVe = null!;
        private Label lblTieuDeTomTat = null!;
        private Panel pnlThongTinPhimSuat = null!;
        private PictureBox picPosterPhim = null!;
        private Label lblTenPhimTomTat = null!;
        private Label lblTheLoaiTomTat = null!;
        private Label lblPhongChieuTomTat = null!;
        private Label lblGioChieuTomTat = null!;

        private Panel pnlChiTietThanhToan = null!;
        private Label lblGiaVeTitle = null!;
        private Label lblGiaVe = null!;
        private Label lblGheTitle = null!;
        private Panel pnlVienGheDangChon = null!;
        private TextBox txtGheDangChon = null!;

        private Panel pnlChanThanhToan = null!;
        private Label lblTongTienTitle = null!;
        private Label lblTongTien = null!;
        private Button btnXacNhanBanVe = null!;
        private Button btnBoChon = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (picPosterPhim?.Image != null)
                {
                    picPosterPhim.Image.Dispose();
                    picPosterPhim.Image = null;
                }
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTieuDe = new Label();
            this.lblNhanVien = new Label();
            this.btnDong = new Button();

            this.tblBoCucChinh = new TableLayoutPanel();
            this.pnlCotTrai = new Panel();
            this.pnlThanhChonSuat = new Panel();
            this.tblBoLocSuat = new TableLayoutPanel();
            this.pnlOChonPhim = new Panel();
            this.lblPhim = new Label();
            this.cbbPhim = new ComboBox();
            this.pnlOChonNgay = new Panel();
            this.lblNgayChieu = new Label();
            this.cbbNgayChieu = new ComboBox();
            this.pnlOChonSuat = new Panel();
            this.lblSuatChieu = new Label();
            this.cbbSuatChieu = new ComboBox();

            this.pnlKhungSoDo = new Panel();
            this.pnlManHinhVaChuThich = new Panel();
            this.pnlManHinhCong = new Panel();
            this.pnlChuThich = new Panel();
            this.pnlMauTrong = new Panel();
            this.lblChuThichTrong = new Label();
            this.pnlMauDangChon = new Panel();
            this.lblChuThichDangChon = new Label();
            this.pnlMauDaBan = new Panel();
            this.lblChuThichDaBan = new Label();
            this.lblThongTinPhong = new Label();
            this.pnlVungChuaGhe = new Panel();

            this.pnlTomTatVe = new Panel();
            this.lblTieuDeTomTat = new Label();
            this.pnlThongTinPhimSuat = new Panel();
            this.picPosterPhim = new PictureBox();
            this.lblTenPhimTomTat = new Label();
            this.lblTheLoaiTomTat = new Label();
            this.lblPhongChieuTomTat = new Label();
            this.lblGioChieuTomTat = new Label();

            this.pnlChiTietThanhToan = new Panel();
            this.lblGiaVeTitle = new Label();
            this.lblGiaVe = new Label();
            this.lblGheTitle = new Label();
            this.pnlVienGheDangChon = new Panel();
            this.txtGheDangChon = new TextBox();

            this.pnlChanThanhToan = new Panel();
            this.lblTongTienTitle = new Label();
            this.lblTongTien = new Label();
            this.btnXacNhanBanVe = new Button();
            this.btnBoChon = new Button();

            this.pnlHeader.SuspendLayout();
            this.tblBoCucChinh.SuspendLayout();
            this.pnlCotTrai.SuspendLayout();
            this.pnlThanhChonSuat.SuspendLayout();
            this.tblBoLocSuat.SuspendLayout();
            this.pnlOChonPhim.SuspendLayout();
            this.pnlOChonNgay.SuspendLayout();
            this.pnlOChonSuat.SuspendLayout();
            this.pnlKhungSoDo.SuspendLayout();
            this.pnlManHinhVaChuThich.SuspendLayout();
            this.pnlChuThich.SuspendLayout();
            this.pnlTomTatVe.SuspendLayout();
            this.pnlThongTinPhimSuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPosterPhim)).BeginInit();
            this.pnlChiTietThanhToan.SuspendLayout();
            this.pnlVienGheDangChon.SuspendLayout();
            this.pnlChanThanhToan.SuspendLayout();
            this.SuspendLayout();

            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);
            Color mauNhanDo = Color.FromArgb(185, 28, 28);

            // =====================================================
            // 1. HEADER TRÊN CÙNG (#FFFFFF, VIỀN DƯỚI 1PX #E5E2DC)
            // =====================================================
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.btnDong);
            this.pnlHeader.Controls.Add(this.lblNhanVien);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1220, 58);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 13);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new Size(275, 30);
            this.lblTieuDe.UseMnemonic = false;
            this.lblTieuDe.Text = "Bán vé & Sơ đồ ghế chiếu";

            this.lblNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblNhanVien.AutoSize = false;
            this.lblNhanVien.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            this.lblNhanVien.ForeColor = mauChuPhu;
            this.lblNhanVien.Location = new Point(740, 18);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new Size(355, 22);
            this.lblNhanVien.Text = "NV bán vé: --";
            this.lblNhanVien.TextAlign = ContentAlignment.MiddleRight;

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(1108, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(92, 34);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // =====================================================
            // 2. BỐ CỤC CHÍNH 2 CỘT (68% TRÁI - 32% PHẢI)
            // =====================================================
            this.tblBoCucChinh.BackColor = mauNenChinh;
            this.tblBoCucChinh.ColumnCount = 2;
            this.tblBoCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            this.tblBoCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            this.tblBoCucChinh.Controls.Add(this.pnlCotTrai, 0, 0);
            this.tblBoCucChinh.Controls.Add(this.pnlTomTatVe, 1, 0);
            this.tblBoCucChinh.Dock = DockStyle.Fill;
            this.tblBoCucChinh.Location = new Point(0, 58);
            this.tblBoCucChinh.Name = "tblBoCucChinh";
            this.tblBoCucChinh.Padding = new Padding(20, 16, 20, 18);
            this.tblBoCucChinh.RowCount = 1;
            this.tblBoCucChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tblBoCucChinh.Size = new Size(1220, 682);

            // =====================================================
            // 2A. CỘT TRÁI (68%): THANH CHỌN SUẤT + SƠ ĐỒ GHẾ
            // =====================================================
            this.pnlCotTrai.BackColor = mauNenChinh;
            this.pnlCotTrai.Controls.Add(this.pnlKhungSoDo);
            this.pnlCotTrai.Controls.Add(this.pnlThanhChonSuat);
            this.pnlCotTrai.Dock = DockStyle.Fill;
            this.pnlCotTrai.Margin = new Padding(0, 0, 14, 0);
            this.pnlCotTrai.Name = "pnlCotTrai";

            // Thanh chọn Phim / Ngày / Suất chiếu phía trên
            this.pnlThanhChonSuat.BackColor = Color.White;
            this.pnlThanhChonSuat.Controls.Add(this.tblBoLocSuat);
            this.pnlThanhChonSuat.Dock = DockStyle.Top;
            this.pnlThanhChonSuat.Location = new Point(0, 0);
            this.pnlThanhChonSuat.Name = "pnlThanhChonSuat";
            this.pnlThanhChonSuat.Padding = new Padding(14, 12, 14, 12);
            this.pnlThanhChonSuat.Size = new Size(788, 80);
            this.pnlThanhChonSuat.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.tblBoLocSuat.BackColor = Color.White;
            this.tblBoLocSuat.ColumnCount = 3;
            this.tblBoLocSuat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            this.tblBoLocSuat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            this.tblBoLocSuat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            this.tblBoLocSuat.Controls.Add(this.pnlOChonPhim, 0, 0);
            this.tblBoLocSuat.Controls.Add(this.pnlOChonNgay, 1, 0);
            this.tblBoLocSuat.Controls.Add(this.pnlOChonSuat, 2, 0);
            this.tblBoLocSuat.Dock = DockStyle.Fill;
            this.tblBoLocSuat.Name = "tblBoLocSuat";
            this.tblBoLocSuat.RowCount = 1;
            this.tblBoLocSuat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Ô 1: Phim
            this.pnlOChonPhim.Controls.Add(this.cbbPhim);
            this.pnlOChonPhim.Controls.Add(this.lblPhim);
            this.pnlOChonPhim.Dock = DockStyle.Fill;
            this.pnlOChonPhim.Margin = new Padding(0, 0, 10, 0);

            this.lblPhim.AutoSize = true;
            this.lblPhim.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblPhim.ForeColor = mauChuPhu;
            this.lblPhim.Location = new Point(0, 2);
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Text = "Bộ phim";

            this.cbbPhim.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cbbPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbPhim.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            this.cbbPhim.Location = new Point(0, 24);
            this.cbbPhim.Name = "cbbPhim";
            this.cbbPhim.Size = new Size(300, 25);
            this.cbbPhim.TabIndex = 0;
            this.cbbPhim.SelectedIndexChanged += new System.EventHandler(this.cbbPhim_SelectedIndexChanged);

            // Ô 2: Ngày chiếu
            this.pnlOChonNgay.Controls.Add(this.cbbNgayChieu);
            this.pnlOChonNgay.Controls.Add(this.lblNgayChieu);
            this.pnlOChonNgay.Dock = DockStyle.Fill;
            this.pnlOChonNgay.Margin = new Padding(4, 0, 10, 0);

            this.lblNgayChieu.AutoSize = true;
            this.lblNgayChieu.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblNgayChieu.ForeColor = mauChuPhu;
            this.lblNgayChieu.Location = new Point(0, 2);
            this.lblNgayChieu.Name = "lblNgayChieu";
            this.lblNgayChieu.Text = "Ngày chiếu";

            this.cbbNgayChieu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cbbNgayChieu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbNgayChieu.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            this.cbbNgayChieu.Location = new Point(0, 24);
            this.cbbNgayChieu.Name = "cbbNgayChieu";
            this.cbbNgayChieu.Size = new Size(154, 25);
            this.cbbNgayChieu.TabIndex = 1;
            this.cbbNgayChieu.SelectedIndexChanged += new System.EventHandler(this.cbbNgayChieu_SelectedIndexChanged);

            // Ô 3: Suất chiếu
            this.pnlOChonSuat.Controls.Add(this.cbbSuatChieu);
            this.pnlOChonSuat.Controls.Add(this.lblSuatChieu);
            this.pnlOChonSuat.Dock = DockStyle.Fill;
            this.pnlOChonSuat.Margin = new Padding(4, 0, 0, 0);

            this.lblSuatChieu.AutoSize = true;
            this.lblSuatChieu.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblSuatChieu.ForeColor = mauChuPhu;
            this.lblSuatChieu.Location = new Point(0, 2);
            this.lblSuatChieu.Name = "lblSuatChieu";
            this.lblSuatChieu.Text = "Suất chiếu (Giờ - Phòng)";

            this.cbbSuatChieu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cbbSuatChieu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbbSuatChieu.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            this.cbbSuatChieu.Location = new Point(0, 24);
            this.cbbSuatChieu.Name = "cbbSuatChieu";
            this.cbbSuatChieu.Size = new Size(256, 25);
            this.cbbSuatChieu.TabIndex = 2;
            this.cbbSuatChieu.SelectedIndexChanged += new System.EventHandler(this.cbbSuatChieu_SelectedIndexChanged);

            // Khung sơ đồ ghế phía dưới
            this.pnlKhungSoDo.BackColor = mauNenChinh;
            this.pnlKhungSoDo.Controls.Add(this.pnlVungChuaGhe);
            this.pnlKhungSoDo.Controls.Add(this.pnlManHinhVaChuThich);
            this.pnlKhungSoDo.Dock = DockStyle.Fill;
            this.pnlKhungSoDo.Location = new Point(0, 80);
            this.pnlKhungSoDo.Name = "pnlKhungSoDo";
            this.pnlKhungSoDo.Padding = new Padding(0, 14, 0, 0);

            // Khu vực Màn hình chiếu cong GDI+ & Chú thích 3 trạng thái
            this.pnlManHinhVaChuThich.BackColor = Color.White;
            this.pnlManHinhVaChuThich.Controls.Add(this.pnlChuThich);
            this.pnlManHinhVaChuThich.Controls.Add(this.pnlManHinhCong);
            this.pnlManHinhVaChuThich.Dock = DockStyle.Top;
            this.pnlManHinhVaChuThich.Name = "pnlManHinhVaChuThich";
            this.pnlManHinhVaChuThich.Padding = new Padding(1, 1, 1, 0);
            this.pnlManHinhVaChuThich.Size = new Size(788, 98);
            this.pnlManHinhVaChuThich.Paint += new PaintEventHandler(this.KhungManHinh_Paint);

            this.pnlManHinhCong.BackColor = Color.White;
            this.pnlManHinhCong.Dock = DockStyle.Top;
            this.pnlManHinhCong.Name = "pnlManHinhCong";
            this.pnlManHinhCong.Size = new Size(786, 56);
            this.pnlManHinhCong.Paint += new PaintEventHandler(this.pnlManHinhCong_Paint);
            this.pnlManHinhCong.Resize += (s, e) => this.pnlManHinhCong.Invalidate();

            this.pnlChuThich.BackColor = Color.FromArgb(250, 249, 246);
            this.pnlChuThich.Controls.Add(this.lblThongTinPhong);
            this.pnlChuThich.Controls.Add(this.lblChuThichDaBan);
            this.pnlChuThich.Controls.Add(this.pnlMauDaBan);
            this.pnlChuThich.Controls.Add(this.lblChuThichDangChon);
            this.pnlChuThich.Controls.Add(this.pnlMauDangChon);
            this.pnlChuThich.Controls.Add(this.lblChuThichTrong);
            this.pnlChuThich.Controls.Add(this.pnlMauTrong);
            this.pnlChuThich.Dock = DockStyle.Fill;
            this.pnlChuThich.Name = "pnlChuThich";
            this.pnlChuThich.Paint += new PaintEventHandler(this.pnlChuThich_Paint);

            // Chú thích 1: Trống (trắng viền xám)
            this.pnlMauTrong.BackColor = Color.White;
            this.pnlMauTrong.Location = new Point(22, 11);
            this.pnlMauTrong.Size = new Size(20, 18);
            this.pnlMauTrong.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(214, 211, 205), 1F))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlMauTrong.Width - 1, pnlMauTrong.Height - 1);
            };

            this.lblChuThichTrong.AutoSize = true;
            this.lblChuThichTrong.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblChuThichTrong.ForeColor = mauChuChinh;
            this.lblChuThichTrong.Location = new Point(48, 12);
            this.lblChuThichTrong.Text = "Ghế trống";

            // Chú thích 2: Đang chọn (#B91C1C)
            this.pnlMauDangChon.BackColor = mauNhanDo;
            this.pnlMauDangChon.Location = new Point(132, 11);
            this.pnlMauDangChon.Size = new Size(20, 18);

            this.lblChuThichDangChon.AutoSize = true;
            this.lblChuThichDangChon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblChuThichDangChon.ForeColor = mauNhanDo;
            this.lblChuThichDangChon.Location = new Point(158, 12);
            this.lblChuThichDangChon.Text = "Đang chọn";

            // Chú thích 3: Đã bán (#E7E5E4)
            this.pnlMauDaBan.BackColor = Color.FromArgb(231, 229, 228);
            this.pnlMauDaBan.Location = new Point(252, 11);
            this.pnlMauDaBan.Size = new Size(20, 18);
            this.pnlMauDaBan.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(214, 211, 205), 1F))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlMauDaBan.Width - 1, pnlMauDaBan.Height - 1);
            };

            this.lblChuThichDaBan.AutoSize = true;
            this.lblChuThichDaBan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblChuThichDaBan.ForeColor = mauChuPhu;
            this.lblChuThichDaBan.Location = new Point(278, 12);
            this.lblChuThichDaBan.Text = "Đã bán";

            this.lblThongTinPhong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblThongTinPhong.AutoSize = false;
            this.lblThongTinPhong.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            this.lblThongTinPhong.ForeColor = mauChuPhu;
            this.lblThongTinPhong.Location = new Point(365, 9);
            this.lblThongTinPhong.Name = "lblThongTinPhong";
            this.lblThongTinPhong.Size = new Size(405, 22);
            this.lblThongTinPhong.Text = "Phòng: --";
            this.lblThongTinPhong.TextAlign = ContentAlignment.MiddleRight;

            // Vùng chứa sơ đồ ghế động
            this.pnlVungChuaGhe.AutoScroll = true;
            this.pnlVungChuaGhe.BackColor = Color.White;
            this.pnlVungChuaGhe.Dock = DockStyle.Fill;
            this.pnlVungChuaGhe.Name = "pnlVungChuaGhe";
            this.pnlVungChuaGhe.Padding = new Padding(16);
            this.pnlVungChuaGhe.Paint += new PaintEventHandler(this.KhungGhe_Paint);
            this.pnlVungChuaGhe.Resize += new System.EventHandler(this.pnlVungChuaGhe_Resize);

            // =====================================================
            // 2B. CỘT PHẢI (32%): TÓM TẮT VÉ & POSTER 2:3
            // =====================================================
            this.pnlTomTatVe.BackColor = Color.White;
            this.pnlTomTatVe.Controls.Add(this.pnlChiTietThanhToan);
            this.pnlTomTatVe.Controls.Add(this.pnlChanThanhToan);
            this.pnlTomTatVe.Controls.Add(this.pnlThongTinPhimSuat);
            this.pnlTomTatVe.Controls.Add(this.lblTieuDeTomTat);
            this.pnlTomTatVe.Dock = DockStyle.Fill;
            this.pnlTomTatVe.Margin = new Padding(0);
            this.pnlTomTatVe.Name = "pnlTomTatVe";
            this.pnlTomTatVe.Padding = new Padding(20, 18, 20, 18);
            this.pnlTomTatVe.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTieuDeTomTat.Dock = DockStyle.Top;
            this.lblTieuDeTomTat.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblTieuDeTomTat.ForeColor = mauNhanDo;
            this.lblTieuDeTomTat.Height = 22;
            this.lblTieuDeTomTat.Name = "lblTieuDeTomTat";
            this.lblTieuDeTomTat.Text = "TÓM TẮT VÉ ĐANG ĐẶT";

            // Khối Poster 2:3 + Tên phim, Phòng chiếu, Giờ chiếu
            this.pnlThongTinPhimSuat.BackColor = Color.White;
            this.pnlThongTinPhimSuat.Controls.Add(this.lblGioChieuTomTat);
            this.pnlThongTinPhimSuat.Controls.Add(this.lblPhongChieuTomTat);
            this.pnlThongTinPhimSuat.Controls.Add(this.lblTheLoaiTomTat);
            this.pnlThongTinPhimSuat.Controls.Add(this.lblTenPhimTomTat);
            this.pnlThongTinPhimSuat.Controls.Add(this.picPosterPhim);
            this.pnlThongTinPhimSuat.Dock = DockStyle.Top;
            this.pnlThongTinPhimSuat.Height = 176;
            this.pnlThongTinPhimSuat.Name = "pnlThongTinPhimSuat";
            this.pnlThongTinPhimSuat.Paint += new PaintEventHandler(this.DuongKeDuoi_Paint);

            // Poster tỷ lệ chuẩn 2:3 (104 x 156)
            this.picPosterPhim.BackColor = Color.FromArgb(239, 236, 230);
            this.picPosterPhim.Location = new Point(0, 6);
            this.picPosterPhim.Name = "picPosterPhim";
            this.picPosterPhim.Size = new Size(104, 156);
            this.picPosterPhim.SizeMode = PictureBoxSizeMode.Zoom;

            this.lblTenPhimTomTat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblTenPhimTomTat.AutoEllipsis = true;
            this.lblTenPhimTomTat.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            this.lblTenPhimTomTat.ForeColor = mauChuChinh;
            this.lblTenPhimTomTat.Location = new Point(118, 6);
            this.lblTenPhimTomTat.Name = "lblTenPhimTomTat";
            this.lblTenPhimTomTat.Size = new Size(216, 46);
            this.lblTenPhimTomTat.Text = "Chưa chọn phim";

            this.lblTheLoaiTomTat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblTheLoaiTomTat.AutoEllipsis = true;
            this.lblTheLoaiTomTat.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            this.lblTheLoaiTomTat.ForeColor = mauChuPhu;
            this.lblTheLoaiTomTat.Location = new Point(118, 56);
            this.lblTheLoaiTomTat.Name = "lblTheLoaiTomTat";
            this.lblTheLoaiTomTat.Size = new Size(216, 34);
            this.lblTheLoaiTomTat.Text = "--";

            this.lblPhongChieuTomTat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPhongChieuTomTat.AutoEllipsis = true;
            this.lblPhongChieuTomTat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPhongChieuTomTat.ForeColor = mauChuChinh;
            this.lblPhongChieuTomTat.Location = new Point(118, 98);
            this.lblPhongChieuTomTat.Name = "lblPhongChieuTomTat";
            this.lblPhongChieuTomTat.Size = new Size(216, 22);
            this.lblPhongChieuTomTat.Text = "Phòng: --";

            this.lblGioChieuTomTat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblGioChieuTomTat.AutoEllipsis = true;
            this.lblGioChieuTomTat.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblGioChieuTomTat.ForeColor = mauChuPhu;
            this.lblGioChieuTomTat.Location = new Point(118, 124);
            this.lblGioChieuTomTat.Name = "lblGioChieuTomTat";
            this.lblGioChieuTomTat.Size = new Size(216, 36);
            this.lblGioChieuTomTat.Text = "Giờ chiếu: --";

            // Khối chi tiết đơn giá & ghế đang chọn
            this.pnlChiTietThanhToan.BackColor = Color.White;
            this.pnlChiTietThanhToan.Controls.Add(this.pnlVienGheDangChon);
            this.pnlChiTietThanhToan.Controls.Add(this.lblGheTitle);
            this.pnlChiTietThanhToan.Controls.Add(this.lblGiaVe);
            this.pnlChiTietThanhToan.Controls.Add(this.lblGiaVeTitle);
            this.pnlChiTietThanhToan.Dock = DockStyle.Fill;
            this.pnlChiTietThanhToan.Name = "pnlChiTietThanhToan";
            this.pnlChiTietThanhToan.Padding = new Padding(0, 14, 0, 14);

            this.lblGiaVeTitle.AutoSize = true;
            this.lblGiaVeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblGiaVeTitle.ForeColor = mauChuPhu;
            this.lblGiaVeTitle.Location = new Point(0, 16);
            this.lblGiaVeTitle.Name = "lblGiaVeTitle";
            this.lblGiaVeTitle.Text = "Đơn giá mỗi ghế:";

            this.lblGiaVe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblGiaVe.AutoSize = false;
            this.lblGiaVe.Font = new Font("Consolas", 11F, FontStyle.Bold);
            this.lblGiaVe.ForeColor = mauChuChinh;
            this.lblGiaVe.Location = new Point(140, 14);
            this.lblGiaVe.Name = "lblGiaVe";
            this.lblGiaVe.Size = new Size(194, 22);
            this.lblGiaVe.Text = "0đ";
            this.lblGiaVe.TextAlign = ContentAlignment.MiddleRight;

            this.lblGheTitle.AutoSize = true;
            this.lblGheTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGheTitle.ForeColor = mauChuChinh;
            this.lblGheTitle.Location = new Point(0, 48);
            this.lblGheTitle.Name = "lblGheTitle";
            this.lblGheTitle.Text = "Danh sách ghế đang chọn";

            this.pnlVienGheDangChon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlVienGheDangChon.BackColor = mauNenChinh;
            this.pnlVienGheDangChon.Controls.Add(this.txtGheDangChon);
            this.pnlVienGheDangChon.Location = new Point(0, 74);
            this.pnlVienGheDangChon.Name = "pnlVienGheDangChon";
            this.pnlVienGheDangChon.Padding = new Padding(10);
            this.pnlVienGheDangChon.Size = new Size(334, 152);
            this.pnlVienGheDangChon.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.txtGheDangChon.BackColor = mauNenChinh;
            this.txtGheDangChon.BorderStyle = BorderStyle.None;
            this.txtGheDangChon.Dock = DockStyle.Fill;
            this.txtGheDangChon.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.txtGheDangChon.ForeColor = mauChuPhu;
            this.txtGheDangChon.Multiline = true;
            this.txtGheDangChon.Name = "txtGheDangChon";
            this.txtGheDangChon.ReadOnly = true;
            this.txtGheDangChon.ScrollBars = ScrollBars.Vertical;
            this.txtGheDangChon.TabStop = false;
            this.txtGheDangChon.Text = "Chưa chọn ghế nào";

            // Khối tổng tiền & Nút hành động dưới đáy cột phải
            this.pnlChanThanhToan.BackColor = Color.White;
            this.pnlChanThanhToan.Controls.Add(this.btnBoChon);
            this.pnlChanThanhToan.Controls.Add(this.btnXacNhanBanVe);
            this.pnlChanThanhToan.Controls.Add(this.lblTongTien);
            this.pnlChanThanhToan.Controls.Add(this.lblTongTienTitle);
            this.pnlChanThanhToan.Dock = DockStyle.Bottom;
            this.pnlChanThanhToan.Height = 162;
            this.pnlChanThanhToan.Name = "pnlChanThanhToan";
            this.pnlChanThanhToan.Paint += new PaintEventHandler(this.DuongKeTren_Paint);

            this.lblTongTienTitle.AutoSize = true;
            this.lblTongTienTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTongTienTitle.ForeColor = mauChuPhu;
            this.lblTongTienTitle.Location = new Point(0, 18);
            this.lblTongTienTitle.Name = "lblTongTienTitle";
            this.lblTongTienTitle.Text = "TỔNG TIỀN";

            this.lblTongTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTongTien.AutoSize = false;
            this.lblTongTien.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            this.lblTongTien.ForeColor = mauNhanDo;
            this.lblTongTien.Location = new Point(110, 10);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new Size(224, 34);
            this.lblTongTien.Text = "0đ";
            this.lblTongTien.TextAlign = ContentAlignment.MiddleRight;

            this.btnXacNhanBanVe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnXacNhanBanVe.Enabled = false;
            this.btnXacNhanBanVe.Location = new Point(0, 56);
            this.btnXacNhanBanVe.Name = "btnXacNhanBanVe";
            this.btnXacNhanBanVe.Size = new Size(334, 44);
            this.btnXacNhanBanVe.TabIndex = 1;
            this.btnXacNhanBanVe.UseMnemonic = false;
            this.btnXacNhanBanVe.Text = "Xác nhận bán & In vé";
            this.btnXacNhanBanVe.Click += new System.EventHandler(this.btnXacNhanBanVe_Click);

            this.btnBoChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnBoChon.Location = new Point(0, 110);
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new Size(334, 38);
            this.btnBoChon.TabIndex = 2;
            this.btnBoChon.Text = "Bỏ chọn tất cả ghế";
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);

            // frmBanVe
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1220, 740);
            this.Controls.Add(this.tblBoCucChinh);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new Size(1060, 660);
            this.Name = "frmBanVe";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Bán vé xem phim - Sơ đồ ghế trực quan";
            this.Load += new System.EventHandler(this.frmBanVe_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlOChonPhim.ResumeLayout(false);
            this.pnlOChonPhim.PerformLayout();
            this.pnlOChonNgay.ResumeLayout(false);
            this.pnlOChonNgay.PerformLayout();
            this.pnlOChonSuat.ResumeLayout(false);
            this.pnlOChonSuat.PerformLayout();
            this.tblBoLocSuat.ResumeLayout(false);
            this.pnlThanhChonSuat.ResumeLayout(false);
            this.pnlChuThich.ResumeLayout(false);
            this.pnlChuThich.PerformLayout();
            this.pnlManHinhVaChuThich.ResumeLayout(false);
            this.pnlKhungSoDo.ResumeLayout(false);
            this.pnlCotTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPosterPhim)).EndInit();
            this.pnlThongTinPhimSuat.ResumeLayout(false);
            this.pnlVienGheDangChon.ResumeLayout(false);
            this.pnlVienGheDangChon.PerformLayout();
            this.pnlChiTietThanhToan.ResumeLayout(false);
            this.pnlChiTietThanhToan.PerformLayout();
            this.pnlChanThanhToan.ResumeLayout(false);
            this.pnlChanThanhToan.PerformLayout();
            this.pnlTomTatVe.ResumeLayout(false);
            this.tblBoCucChinh.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
