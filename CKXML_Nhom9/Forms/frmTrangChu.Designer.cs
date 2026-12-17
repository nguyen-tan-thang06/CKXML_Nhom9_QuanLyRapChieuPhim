using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmTrangChu
    {
        private System.ComponentModel.IContainer components = null;

        // Sidebar cố định 230px bên trái (#1C1917)
        private Panel pnlSidebar = null!;
        private Panel pnlThuongHieu = null!;
        private Label lblTenThuongHieu = null!;
        private Label lblPhuDeThuongHieu = null!;

        private FlowLayoutPanel flpDieuHuong = null!;
        private Button btnTongQuan = null!;
        private Button btnBanVe = null!;
        private Button btnXemLichChieu = null!;
        private Label lblNhomQuanLy = null!;
        private Button btnQuanLyPhim = null!;
        private Button btnQuanLyPhongChieu = null!;
        private Button btnQuanLySuatChieu = null!;
        private Button btnQuanLyNhanVien = null!;
        private Button btnQuanLyTaiKhoan = null!;
        private Button btnBaoCaoDoanhThu = null!;
        private Label lblNhomCoSoDuLieu = null!;
        private Button btnTaiSqlSangXml = null!;
        private Button btnCapNhatXmlSangSql = null!;

        private Panel pnlChanSidebar = null!;
        private Label lblTenNhanVien = null!;
        private Label lblVaiTroNhanVien = null!;
        private Button btnDoiMatKhau = null!;
        private Button btnDangXuat = null!;

        // Khu vực nội dung chính nền #F7F5F0
        private Panel pnlNoiDungChinh = null!;
        private Panel pnlBannerDauTrang = null!;
        private Button btnMoNhanhBanVe = null!;

        // 3 thẻ KPI
        private TableLayoutPanel tblKpi = null!;
        private Panel pnlKpiDoanhThu = null!;
        private Label lblTieuDeKpiDoanhThu = null!;
        private Label lblGiaTriKpiDoanhThu = null!;
        private Label lblGhiChuKpiDoanhThu = null!;

        private Panel pnlKpiSoVe = null!;
        private Label lblTieuDeKpiSoVe = null!;
        private Label lblGiaTriKpiSoVe = null!;
        private Label lblGhiChuKpiSoVe = null!;

        private Panel pnlKpiSuatChieu = null!;
        private Label lblTieuDeKpiSuatChieu = null!;
        private Label lblGiaTriKpiSuatChieu = null!;
        private Label lblGhiChuKpiSuatChieu = null!;

        // Khu vực Phim đang chiếu
        private Panel pnlKhuVucPhim = null!;
        private Panel pnlTieuDeKhuVucPhim = null!;
        private Label lblTieuDePhimDangChieu = null!;
        private Label lblHuongDanPhim = null!;
        private FlowLayoutPanel flpPhimDangChieu = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                GiaiPhongTaiNguyenHinhAnh();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new Panel();
            this.pnlThuongHieu = new Panel();
            this.lblTenThuongHieu = new Label();
            this.lblPhuDeThuongHieu = new Label();

            this.flpDieuHuong = new FlowLayoutPanel();
            this.btnTongQuan = new Button();
            this.btnBanVe = new Button();
            this.btnXemLichChieu = new Button();
            this.lblNhomQuanLy = new Label();
            this.btnQuanLyPhim = new Button();
            this.btnQuanLyPhongChieu = new Button();
            this.btnQuanLySuatChieu = new Button();
            this.btnQuanLyNhanVien = new Button();
            this.btnQuanLyTaiKhoan = new Button();
            this.btnBaoCaoDoanhThu = new Button();
            this.lblNhomCoSoDuLieu = new Label();
            this.btnTaiSqlSangXml = new Button();
            this.btnCapNhatXmlSangSql = new Button();

            this.pnlChanSidebar = new Panel();
            this.lblTenNhanVien = new Label();
            this.lblVaiTroNhanVien = new Label();
            this.btnDoiMatKhau = new Button();
            this.btnDangXuat = new Button();

            this.pnlNoiDungChinh = new Panel();
            this.pnlBannerDauTrang = new Panel();
            this.btnMoNhanhBanVe = new Button();

            this.tblKpi = new TableLayoutPanel();
            this.pnlKpiDoanhThu = new Panel();
            this.lblTieuDeKpiDoanhThu = new Label();
            this.lblGiaTriKpiDoanhThu = new Label();
            this.lblGhiChuKpiDoanhThu = new Label();

            this.pnlKpiSoVe = new Panel();
            this.lblTieuDeKpiSoVe = new Label();
            this.lblGiaTriKpiSoVe = new Label();
            this.lblGhiChuKpiSoVe = new Label();

            this.pnlKpiSuatChieu = new Panel();
            this.lblTieuDeKpiSuatChieu = new Label();
            this.lblGiaTriKpiSuatChieu = new Label();
            this.lblGhiChuKpiSuatChieu = new Label();

            this.pnlKhuVucPhim = new Panel();
            this.pnlTieuDeKhuVucPhim = new Panel();
            this.lblTieuDePhimDangChieu = new Label();
            this.lblHuongDanPhim = new Label();
            this.flpPhimDangChieu = new FlowLayoutPanel();

            this.pnlSidebar.SuspendLayout();
            this.pnlThuongHieu.SuspendLayout();
            this.flpDieuHuong.SuspendLayout();
            this.pnlChanSidebar.SuspendLayout();
            this.pnlNoiDungChinh.SuspendLayout();
            this.pnlBannerDauTrang.SuspendLayout();
            this.tblKpi.SuspendLayout();
            this.pnlKpiDoanhThu.SuspendLayout();
            this.pnlKpiSoVe.SuspendLayout();
            this.pnlKpiSuatChieu.SuspendLayout();
            this.pnlKhuVucPhim.SuspendLayout();
            this.pnlTieuDeKhuVucPhim.SuspendLayout();
            this.SuspendLayout();

            Color mauSidebar = Color.FromArgb(28, 25, 23);
            Color mauChuSidebar = Color.FromArgb(231, 229, 228);
            Color mauSidebarChon = Color.FromArgb(41, 37, 36);
            Color mauNhanDo = Color.FromArgb(185, 28, 28);
            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);
            Color mauHoPhach = Color.FromArgb(217, 119, 6);

            // =====================================================
            // 1. SIDEBAR TRÁI CỐ ĐỊNH 230PX (#1C1917)
            // =====================================================
            this.pnlSidebar.BackColor = mauSidebar;
            this.pnlSidebar.Controls.Add(this.flpDieuHuong);
            this.pnlSidebar.Controls.Add(this.pnlChanSidebar);
            this.pnlSidebar.Controls.Add(this.pnlThuongHieu);
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Location = new Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new Size(230, 740);
            this.pnlSidebar.TabIndex = 0;

            // pnlThuongHieu
            this.pnlThuongHieu.BackColor = mauSidebar;
            this.pnlThuongHieu.Controls.Add(this.lblPhuDeThuongHieu);
            this.pnlThuongHieu.Controls.Add(this.lblTenThuongHieu);
            this.pnlThuongHieu.Dock = DockStyle.Top;
            this.pnlThuongHieu.Location = new Point(0, 0);
            this.pnlThuongHieu.Name = "pnlThuongHieu";
            this.pnlThuongHieu.Size = new Size(230, 76);
            this.pnlThuongHieu.Paint += new PaintEventHandler(this.pnlThuongHieu_Paint);

            this.lblTenThuongHieu.AutoSize = true;
            this.lblTenThuongHieu.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            this.lblTenThuongHieu.ForeColor = Color.White;
            this.lblTenThuongHieu.Location = new Point(22, 16);
            this.lblTenThuongHieu.Name = "lblTenThuongHieu";
            this.lblTenThuongHieu.Size = new Size(126, 25);
            this.lblTenThuongHieu.Text = "CINEMA XML";

            this.lblPhuDeThuongHieu.AutoSize = true;
            this.lblPhuDeThuongHieu.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            this.lblPhuDeThuongHieu.ForeColor = Color.FromArgb(168, 162, 158);
            this.lblPhuDeThuongHieu.Location = new Point(24, 44);
            this.lblPhuDeThuongHieu.Name = "lblPhuDeThuongHieu";
            this.lblPhuDeThuongHieu.Size = new Size(146, 13);
            this.lblPhuDeThuongHieu.Text = "BOUTIQUE CINEMA SUITE";

            // flpDieuHuong
            this.flpDieuHuong.AutoScroll = true;
            this.flpDieuHuong.BackColor = mauSidebar;
            this.flpDieuHuong.Dock = DockStyle.Fill;
            this.flpDieuHuong.FlowDirection = FlowDirection.TopDown;
            this.flpDieuHuong.Location = new Point(0, 76);
            this.flpDieuHuong.Name = "flpDieuHuong";
            this.flpDieuHuong.Padding = new Padding(0, 12, 0, 10);
            this.flpDieuHuong.Size = new Size(230, 514);
            this.flpDieuHuong.WrapContents = false;

            CauHinhNutSidebar(this.btnTongQuan, "btnTongQuan", "Tổng quan rạp", 0, true);
            this.btnTongQuan.Paint += new PaintEventHandler(this.NutSidebarDangChon_Paint);

            CauHinhNutSidebar(this.btnBanVe, "btnBanVe", "Bán vé xem phim", 1, false);
            this.btnBanVe.Click += new System.EventHandler(this.mnuBanVe_Click);

            CauHinhNutSidebar(this.btnXemLichChieu, "btnXemLichChieu", "Xem lịch chiếu", 2, false);
            this.btnXemLichChieu.Click += new System.EventHandler(this.mnuXemLichChieu_Click);

            // Nhãn phân nhóm Quản lý
            this.lblNhomQuanLy.AutoSize = false;
            this.lblNhomQuanLy.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblNhomQuanLy.ForeColor = Color.FromArgb(168, 162, 158);
            this.lblNhomQuanLy.Margin = new Padding(0, 12, 0, 2);
            this.lblNhomQuanLy.Name = "lblNhomQuanLy";
            this.lblNhomQuanLy.Padding = new Padding(24, 6, 0, 0);
            this.lblNhomQuanLy.Size = new Size(230, 24);
            this.lblNhomQuanLy.UseMnemonic = false;
            this.lblNhomQuanLy.Text = "QUẢN TRỊ & DANH MỤC";

            CauHinhNutSidebar(this.btnQuanLyPhim, "btnQuanLyPhim", "Quản lý phim", 3, false);
            this.btnQuanLyPhim.Click += new System.EventHandler(this.mnuQuanLyPhim_Click);

            CauHinhNutSidebar(this.btnQuanLyPhongChieu, "btnQuanLyPhongChieu", "Quản lý phòng chiếu", 4, false);
            this.btnQuanLyPhongChieu.Click += new System.EventHandler(this.mnuQuanLyPhongChieu_Click);

            CauHinhNutSidebar(this.btnQuanLySuatChieu, "btnQuanLySuatChieu", "Quản lý suất chiếu", 5, false);
            this.btnQuanLySuatChieu.Click += new System.EventHandler(this.mnuQuanLySuatChieu_Click);

            CauHinhNutSidebar(this.btnQuanLyNhanVien, "btnQuanLyNhanVien", "Quản lý nhân viên", 6, false);
            this.btnQuanLyNhanVien.Click += new System.EventHandler(this.mnuQuanLyNhanVien_Click);

            CauHinhNutSidebar(this.btnQuanLyTaiKhoan, "btnQuanLyTaiKhoan", "Quản lý tài khoản", 7, false);
            this.btnQuanLyTaiKhoan.Click += new System.EventHandler(this.mnuQuanLyTaiKhoan_Click);

            CauHinhNutSidebar(this.btnBaoCaoDoanhThu, "btnBaoCaoDoanhThu", "Báo cáo doanh thu", 8, false);
            this.btnBaoCaoDoanhThu.Click += new System.EventHandler(this.mnuBaoCaoDoanhThu_Click);

            // Nhãn phân nhóm Cơ sở dữ liệu SQL
            this.lblNhomCoSoDuLieu.AutoSize = false;
            this.lblNhomCoSoDuLieu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblNhomCoSoDuLieu.ForeColor = Color.FromArgb(168, 162, 158);
            this.lblNhomCoSoDuLieu.Margin = new Padding(0, 10, 0, 2);
            this.lblNhomCoSoDuLieu.Name = "lblNhomCoSoDuLieu";
            this.lblNhomCoSoDuLieu.Padding = new Padding(24, 6, 0, 0);
            this.lblNhomCoSoDuLieu.Size = new Size(230, 24);
            this.lblNhomCoSoDuLieu.UseMnemonic = false;
            this.lblNhomCoSoDuLieu.Text = "CƠ SỞ DỮ LIỆU SQL";

            CauHinhNutSidebar(this.btnTaiSqlSangXml, "btnTaiSqlSangXml", "Tải SQL → XML", 9, false);
            this.btnTaiSqlSangXml.Click += new System.EventHandler(this.btnTaiSqlSangXml_Click);

            CauHinhNutSidebar(this.btnCapNhatXmlSangSql, "btnCapNhatXmlSangSql", "Cập nhật XML → SQL", 10, false);
            this.btnCapNhatXmlSangSql.Click += new System.EventHandler(this.btnCapNhatXmlSangSql_Click);

            this.flpDieuHuong.Controls.AddRange(new Control[]
            {
                this.btnTongQuan,
                this.btnBanVe,
                this.btnXemLichChieu,
                this.lblNhomQuanLy,
                this.btnQuanLyPhim,
                this.btnQuanLyPhongChieu,
                this.btnQuanLySuatChieu,
                this.btnQuanLyNhanVien,
                this.btnQuanLyTaiKhoan,
                this.btnBaoCaoDoanhThu,
                this.lblNhomCoSoDuLieu,
                this.btnTaiSqlSangXml,
                this.btnCapNhatXmlSangSql
            });

            // pnlChanSidebar (Thông tin nhân viên & Vai trò + Đổi mật khẩu / Đăng xuất)
            this.pnlChanSidebar.BackColor = mauSidebar;
            this.pnlChanSidebar.Controls.Add(this.btnDangXuat);
            this.pnlChanSidebar.Controls.Add(this.btnDoiMatKhau);
            this.pnlChanSidebar.Controls.Add(this.lblVaiTroNhanVien);
            this.pnlChanSidebar.Controls.Add(this.lblTenNhanVien);
            this.pnlChanSidebar.Dock = DockStyle.Bottom;
            this.pnlChanSidebar.Location = new Point(0, 590);
            this.pnlChanSidebar.Name = "pnlChanSidebar";
            this.pnlChanSidebar.Padding = new Padding(18, 14, 18, 16);
            this.pnlChanSidebar.Size = new Size(230, 150);
            this.pnlChanSidebar.Paint += new PaintEventHandler(this.pnlChanSidebar_Paint);

            this.lblTenNhanVien.AutoEllipsis = true;
            this.lblTenNhanVien.AutoSize = false;
            this.lblTenNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTenNhanVien.ForeColor = Color.White;
            this.lblTenNhanVien.Location = new Point(20, 14);
            this.lblTenNhanVien.Name = "lblTenNhanVien";
            this.lblTenNhanVien.Size = new Size(192, 20);
            this.lblTenNhanVien.Text = "Nhân viên";

            this.lblVaiTroNhanVien.AutoEllipsis = true;
            this.lblVaiTroNhanVien.AutoSize = false;
            this.lblVaiTroNhanVien.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            this.lblVaiTroNhanVien.ForeColor = Color.FromArgb(168, 162, 158);
            this.lblVaiTroNhanVien.Location = new Point(20, 35);
            this.lblVaiTroNhanVien.Name = "lblVaiTroNhanVien";
            this.lblVaiTroNhanVien.Size = new Size(192, 18);
            this.lblVaiTroNhanVien.Text = "Vai trò";

            this.btnDoiMatKhau.BackColor = mauSidebarChon;
            this.btnDoiMatKhau.Cursor = Cursors.Hand;
            this.btnDoiMatKhau.FlatAppearance.BorderColor = Color.FromArgb(68, 64, 60);
            this.btnDoiMatKhau.FlatAppearance.BorderSize = 1;
            this.btnDoiMatKhau.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 51, 49);
            this.btnDoiMatKhau.FlatStyle = FlatStyle.Flat;
            this.btnDoiMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnDoiMatKhau.ForeColor = mauChuSidebar;
            this.btnDoiMatKhau.Location = new Point(20, 62);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new Size(190, 32);
            this.btnDoiMatKhau.TabIndex = 9;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = false;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);

            this.btnDangXuat.BackColor = mauSidebar;
            this.btnDangXuat.Cursor = Cursors.Hand;
            this.btnDangXuat.FlatAppearance.BorderColor = mauNhanDo;
            this.btnDangXuat.FlatAppearance.BorderSize = 1;
            this.btnDangXuat.FlatAppearance.MouseOverBackColor = mauNhanDo;
            this.btnDangXuat.FlatStyle = FlatStyle.Flat;
            this.btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDangXuat.ForeColor = mauChuSidebar;
            this.btnDangXuat.Location = new Point(20, 100);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new Size(190, 32);
            this.btnDangXuat.TabIndex = 10;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);

            // =====================================================
            // 2. KHU VỰC CHÍNH NỀN #F7F5F0
            // =====================================================
            this.pnlNoiDungChinh.BackColor = mauNenChinh;
            this.pnlNoiDungChinh.Controls.Add(this.pnlKhuVucPhim);
            this.pnlNoiDungChinh.Controls.Add(this.tblKpi);
            this.pnlNoiDungChinh.Controls.Add(this.pnlBannerDauTrang);
            this.pnlNoiDungChinh.Dock = DockStyle.Fill;
            this.pnlNoiDungChinh.Location = new Point(230, 0);
            this.pnlNoiDungChinh.Name = "pnlNoiDungChinh";
            this.pnlNoiDungChinh.Padding = new Padding(28, 22, 28, 20);
            this.pnlNoiDungChinh.Size = new Size(1010, 740);
            this.pnlNoiDungChinh.TabIndex = 1;

            // pnlBannerDauTrang (ảnh home_cinema.jpg crop center-cover + nút mở quầy bán vé)
            this.pnlBannerDauTrang.BackColor = mauSidebar;
            this.pnlBannerDauTrang.Controls.Add(this.btnMoNhanhBanVe);
            this.pnlBannerDauTrang.Dock = DockStyle.Top;
            this.pnlBannerDauTrang.Location = new Point(28, 22);
            this.pnlBannerDauTrang.Name = "pnlBannerDauTrang";
            this.pnlBannerDauTrang.Size = new Size(954, 88);
            this.pnlBannerDauTrang.Paint += new PaintEventHandler(this.pnlBannerDauTrang_Paint);
            this.pnlBannerDauTrang.Resize += new System.EventHandler(this.pnlBannerDauTrang_Resize);

            this.btnMoNhanhBanVe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnMoNhanhBanVe.BackColor = mauNhanDo;
            this.btnMoNhanhBanVe.Cursor = Cursors.Hand;
            this.btnMoNhanhBanVe.FlatAppearance.BorderSize = 0;
            this.btnMoNhanhBanVe.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 27, 27);
            this.btnMoNhanhBanVe.FlatStyle = FlatStyle.Flat;
            this.btnMoNhanhBanVe.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            this.btnMoNhanhBanVe.ForeColor = Color.White;
            this.btnMoNhanhBanVe.Location = new Point(782, 25);
            this.btnMoNhanhBanVe.Name = "btnMoNhanhBanVe";
            this.btnMoNhanhBanVe.Size = new Size(150, 38);
            this.btnMoNhanhBanVe.TabIndex = 0;
            this.btnMoNhanhBanVe.Text = "Mở quầy bán vé";
            this.btnMoNhanhBanVe.UseVisualStyleBackColor = false;
            this.btnMoNhanhBanVe.Click += new System.EventHandler(this.mnuBanVe_Click);

            // tblKpi (3 thẻ KPI nền trắng #FFFFFF, viền #E5E2DC)
            this.tblKpi.BackColor = mauNenChinh;
            this.tblKpi.ColumnCount = 3;
            this.tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tblKpi.Controls.Add(this.pnlKpiDoanhThu, 0, 0);
            this.tblKpi.Controls.Add(this.pnlKpiSoVe, 1, 0);
            this.tblKpi.Controls.Add(this.pnlKpiSuatChieu, 2, 0);
            this.tblKpi.Dock = DockStyle.Top;
            this.tblKpi.Location = new Point(28, 110);
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.Padding = new Padding(0, 16, 0, 8);
            this.tblKpi.RowCount = 1;
            this.tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tblKpi.Size = new Size(954, 138);

            CauHinhTheKpi(
                this.pnlKpiDoanhThu,
                this.lblTieuDeKpiDoanhThu,
                this.lblGiaTriKpiDoanhThu,
                this.lblGhiChuKpiDoanhThu,
                "DOANH THU HÔM NAY",
                "0 đ",
                mauHoPhach,
                new Padding(0, 0, 10, 0));

            CauHinhTheKpi(
                this.pnlKpiSoVe,
                this.lblTieuDeKpiSoVe,
                this.lblGiaTriKpiSoVe,
                this.lblGhiChuKpiSoVe,
                "SỐ VÉ ĐÃ BÁN HÔM NAY",
                "0 vé",
                mauChuChinh,
                new Padding(5, 0, 5, 0));

            CauHinhTheKpi(
                this.pnlKpiSuatChieu,
                this.lblTieuDeKpiSuatChieu,
                this.lblGiaTriKpiSuatChieu,
                this.lblGhiChuKpiSuatChieu,
                "SUẤT CHIẾU HÔM NAY",
                "0 suất",
                mauChuChinh,
                new Padding(10, 0, 0, 0));

            // pnlKhuVucPhim ("Phim đang chiếu" danh sách thẻ ngang FlowLayoutPanel)
            this.pnlKhuVucPhim.BackColor = mauNenChinh;
            this.pnlKhuVucPhim.Controls.Add(this.flpPhimDangChieu);
            this.pnlKhuVucPhim.Controls.Add(this.pnlTieuDeKhuVucPhim);
            this.pnlKhuVucPhim.Dock = DockStyle.Fill;
            this.pnlKhuVucPhim.Location = new Point(28, 248);
            this.pnlKhuVucPhim.Name = "pnlKhuVucPhim";
            this.pnlKhuVucPhim.Padding = new Padding(0, 8, 0, 0);
            this.pnlKhuVucPhim.Size = new Size(954, 472);

            this.pnlTieuDeKhuVucPhim.BackColor = mauNenChinh;
            this.pnlTieuDeKhuVucPhim.Controls.Add(this.lblHuongDanPhim);
            this.pnlTieuDeKhuVucPhim.Controls.Add(this.lblTieuDePhimDangChieu);
            this.pnlTieuDeKhuVucPhim.Dock = DockStyle.Top;
            this.pnlTieuDeKhuVucPhim.Location = new Point(0, 8);
            this.pnlTieuDeKhuVucPhim.Name = "pnlTieuDeKhuVucPhim";
            this.pnlTieuDeKhuVucPhim.Size = new Size(954, 36);

            this.lblTieuDePhimDangChieu.AutoSize = true;
            this.lblTieuDePhimDangChieu.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblTieuDePhimDangChieu.ForeColor = mauChuChinh;
            this.lblTieuDePhimDangChieu.Location = new Point(0, 6);
            this.lblTieuDePhimDangChieu.Name = "lblTieuDePhimDangChieu";
            this.lblTieuDePhimDangChieu.Size = new Size(145, 23);
            this.lblTieuDePhimDangChieu.Text = "Phim đang chiếu";

            this.lblHuongDanPhim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblHuongDanPhim.AutoSize = false;
            this.lblHuongDanPhim.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblHuongDanPhim.ForeColor = mauChuPhu;
            this.lblHuongDanPhim.Location = new Point(554, 9);
            this.lblHuongDanPhim.Name = "lblHuongDanPhim";
            this.lblHuongDanPhim.Size = new Size(400, 20);
            this.lblHuongDanPhim.Text = "Nhấp vào thẻ phim bất kỳ để mở nhanh màn hình bán vé";
            this.lblHuongDanPhim.TextAlign = ContentAlignment.MiddleRight;

            this.flpPhimDangChieu.AutoScroll = true;
            this.flpPhimDangChieu.BackColor = mauNenChinh;
            this.flpPhimDangChieu.Dock = DockStyle.Fill;
            this.flpPhimDangChieu.FlowDirection = FlowDirection.LeftToRight;
            this.flpPhimDangChieu.Location = new Point(0, 44);
            this.flpPhimDangChieu.Name = "flpPhimDangChieu";
            this.flpPhimDangChieu.Padding = new Padding(0, 6, 0, 8);
            this.flpPhimDangChieu.Size = new Size(954, 428);
            this.flpPhimDangChieu.WrapContents = true;

            // frmTrangChu
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1240, 740);
            this.Controls.Add(this.pnlNoiDungChinh);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new Size(1060, 680);
            this.Name = "frmTrangChu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Trang chủ - Hệ thống quản lý rạp chiếu phim Cinema XML";
            this.Load += new System.EventHandler(this.frmTrangChu_Load);

            this.pnlThuongHieu.ResumeLayout(false);
            this.pnlThuongHieu.PerformLayout();
            this.flpDieuHuong.ResumeLayout(false);
            this.pnlChanSidebar.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlBannerDauTrang.ResumeLayout(false);
            this.pnlKpiDoanhThu.ResumeLayout(false);
            this.pnlKpiSoVe.ResumeLayout(false);
            this.pnlKpiSuatChieu.ResumeLayout(false);
            this.tblKpi.ResumeLayout(false);
            this.pnlTieuDeKhuVucPhim.ResumeLayout(false);
            this.pnlTieuDeKhuVucPhim.PerformLayout();
            this.pnlKhuVucPhim.ResumeLayout(false);
            this.pnlNoiDungChinh.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CauHinhNutSidebar(Button btn, string name, string text, int tabIndex, bool dangChon)
        {
            Color nenMacDinh = dangChon ? Color.FromArgb(41, 37, 36) : Color.FromArgb(28, 25, 23);
            btn.BackColor = nenMacDinh;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 37, 36);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 37, 36);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9.75F, dangChon ? FontStyle.Bold : FontStyle.Regular);
            btn.ForeColor = dangChon ? Color.White : Color.FromArgb(231, 229, 228);
            btn.Margin = new Padding(0, 1, 0, 1);
            btn.Name = name;
            btn.Padding = new Padding(22, 0, 12, 0);
            btn.Size = new Size(230, 38);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        private void CauHinhTheKpi(
            Panel pnlThe,
            Label lblTieuDe,
            Label lblGiaTri,
            Label lblGhiChu,
            string tieuDe,
            string giaTriMacDinh,
            Color mauGiaTri,
            Padding margin)
        {
            pnlThe.BackColor = Color.White;
            pnlThe.Controls.Add(lblGhiChu);
            pnlThe.Controls.Add(lblGiaTri);
            pnlThe.Controls.Add(lblTieuDe);
            pnlThe.Dock = DockStyle.Fill;
            pnlThe.Margin = margin;
            pnlThe.Padding = new Padding(20, 16, 20, 14);
            pnlThe.Paint += new PaintEventHandler(this.TheVien_Paint);

            lblTieuDe.AutoSize = false;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(87, 83, 78);
            lblTieuDe.Height = 18;
            lblTieuDe.Text = tieuDe;

            lblGiaTri.AutoEllipsis = true;
            lblGiaTri.AutoSize = false;
            lblGiaTri.Dock = DockStyle.Top;
            lblGiaTri.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGiaTri.ForeColor = mauGiaTri;
            lblGiaTri.Height = 42;
            lblGiaTri.Padding = new Padding(0, 4, 0, 0);
            lblGiaTri.Text = giaTriMacDinh;

            lblGhiChu.AutoEllipsis = true;
            lblGhiChu.AutoSize = false;
            lblGhiChu.Dock = DockStyle.Bottom;
            lblGhiChu.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblGhiChu.ForeColor = Color.FromArgb(87, 83, 78);
            lblGhiChu.Height = 18;
            lblGhiChu.Text = string.Empty;
        }
    }
}
