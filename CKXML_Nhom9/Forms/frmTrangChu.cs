using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Windows.Forms;
using System.Xml;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmTrangChu : Form
    {
        /// <summary>
        /// Đánh dấu người dùng chủ động nhấn Đăng xuất để quay về frmDangNhap.
        /// </summary>
        public bool DaDangXuat { get; private set; } = false;

        private Image? _anhBannerGoc;
        private Bitmap? _anhBannerDaCrop;
        private readonly List<Image> _dsAnhPoster = new List<Image>();

        public frmTrangChu()
        {
            InitializeComponent();
            ThemeHelper.BatDoubleBuffered(pnlBannerDauTrang);
            ThemeHelper.BatDoubleBuffered(flpPhimDangChieu);
        }

        private void frmTrangChu_Load(object? sender, EventArgs e)
        {
            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleNutChinh(btnMoNhanhBanVe);

            _anhBannerGoc = ThemeHelper.TaiAnhAnToan("Images/Banners/home_cinema.jpg");
            CapNhatAnhBannerDauTrang();

            HienThiThongTinPhien();
            ApDungPhanQuyen();
            TaiDuLieuDashboard();
        }

        // =========================================================
        // 1. VẼ GIAO DIỆN SIDEBAR, BANNER & VIỀN THẺ
        // =========================================================

        private void pnlThuongHieu_Paint(object? sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(ThemeHelper.MauSidebarChon, 1F))
            {
                e.Graphics.DrawLine(pen, 18, pnlThuongHieu.Height - 1, pnlThuongHieu.Width - 18, pnlThuongHieu.Height - 1);
            }
        }

        private void pnlChanSidebar_Paint(object? sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(ThemeHelper.MauSidebarChon, 1F))
            {
                e.Graphics.DrawLine(pen, 18, 0, pnlChanSidebar.Width - 18, 0);
            }
        }

        private void NutSidebarDangChon_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (SolidBrush coDo = new SolidBrush(ThemeHelper.MauNhanChinh))
            {
                e.Graphics.FillRectangle(coDo, 0, 0, 4, ctrl.Height);
            }
        }

        private void TheVien_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
            }
        }

        private void pnlBannerDauTrang_Resize(object? sender, EventArgs e)
        {
            CapNhatAnhBannerDauTrang();
        }

        private void CapNhatAnhBannerDauTrang()
        {
            if (_anhBannerGoc == null || pnlBannerDauTrang.Width <= 0 || pnlBannerDauTrang.Height <= 0)
                return;

            _anhBannerDaCrop?.Dispose();
            _anhBannerDaCrop = ThemeHelper.VeAnhPhuKin(_anhBannerGoc, pnlBannerDauTrang.Size);
            pnlBannerDauTrang.Invalidate();
        }

        private void pnlBannerDauTrang_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = pnlBannerDauTrang.ClientRectangle;

            if (_anhBannerDaCrop != null)
            {
                g.DrawImage(_anhBannerDaCrop, 0, 0, rect.Width, rect.Height);
            }
            else
            {
                g.Clear(ThemeHelper.MauSidebar);
            }

            // Lớp phủ đen trầm 60% để chữ tiêu đề nổi bật rõ trên máy chiếu
            using (SolidBrush lopPhu = new SolidBrush(Color.FromArgb(155, 20, 18, 16)))
            {
                g.FillRectangle(lopPhu, rect);
            }

            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            string trangThaiSql = DatabaseHelper.DaKetNoi
                ? $"SQL Server ({DatabaseHelper.TenServerHienTai}) ↔ XML/XSD"
                : "Chế độ XML/XSD cục bộ (SQL chưa kết nối)";
            string chuoiNgay = $"Lịch vận hành ngày {DateTime.Now:dd/MM/yyyy}  ·  {trangThaiSql}";
            using (Font fontTieuDe = new Font("Segoe UI", 15.5F, FontStyle.Bold))
            using (Font fontPhu = new Font("Segoe UI", 9.25F, FontStyle.Regular))
            using (SolidBrush coTrang = new SolidBrush(Color.White))
            using (SolidBrush coPhu = new SolidBrush(ThemeHelper.MauChuSidebar))
            {
                g.DrawString("Tổng quan hoạt động rạp chiếu", fontTieuDe, coTrang, new PointF(22, 16));
                g.DrawString(chuoiNgay, fontPhu, coPhu, new PointF(24, 48));
            }
        }

        // =========================================================
        // 2. PHIÊN LÀM VIỆC & PHÂN QUYỀN SIDEBAR
        // =========================================================

        /// <summary>
        /// Đọc tên nhân viên từ NhanVien.xml theo Session.MaNV và hiển thị ở chân Sidebar.
        /// </summary>
        private void HienThiThongTinPhien()
        {
            string hoTen = XmlHelper.LayGiaTri(
                "NhanVien.xml",
                $"//NhanVien[maNV={XmlHelper.XuLyKyTuDacBiet(Session.MaNV)}]/hoTen");

            if (string.IsNullOrWhiteSpace(hoTen))
                hoTen = string.IsNullOrWhiteSpace(Session.TenDangNhap) ? "Người dùng" : Session.TenDangNhap;

            string tenQuyen = Session.LaQuanLy ? "Quản lý" : "Nhân viên";
            string maNvHienThi = string.IsNullOrWhiteSpace(Session.MaNV) ? Session.TenDangNhap : Session.MaNV;

            lblTenNhanVien.Text = hoTen;
            lblVaiTroNhanVien.Text = $"{tenQuyen}  ·  {maNvHienThi}";
        }

        /// <summary>
        /// Phân quyền hiển thị trên Sidebar:
        /// - Quyền 1 (Quản lý): Thấy toàn bộ danh mục và báo cáo.
        /// - Quyền 2 (Nhân viên): Chỉ thấy Tổng quan, Bán vé, Xem lịch chiếu, Đổi mật khẩu, Đăng xuất.
        /// </summary>
        private void ApDungPhanQuyen()
        {
            bool laQuanLy = Session.LaQuanLy;

            lblNhomQuanLy.Visible = laQuanLy;
            btnQuanLyPhim.Visible = laQuanLy;
            btnQuanLyPhongChieu.Visible = laQuanLy;
            btnQuanLySuatChieu.Visible = laQuanLy;
            btnQuanLyNhanVien.Visible = laQuanLy;
            btnQuanLyTaiKhoan.Visible = laQuanLy;
            btnBaoCaoDoanhThu.Visible = laQuanLy;
            lblNhomCoSoDuLieu.Visible = laQuanLy;
            btnTaiSqlSangXml.Visible = laQuanLy;
            btnCapNhatXmlSangSql.Visible = laQuanLy;

            flpDieuHuong.PerformLayout();
        }

        // =========================================================
        // 3. TẢI DỮ LIỆU KPI THẬT & DANH SÁCH THẺ PHIM 2:3
        // =========================================================

        private void TaiDuLieuDashboard()
        {
            NapSoLieuKpi();
            NapDanhSachPhimDangChieu();
        }

        private void NapSoLieuKpi()
        {
            string homNayXml = DateTime.Now.ToString("yyyy-MM-dd");
            string homNayVN = DateTime.Now.ToString("dd/MM/yyyy");

            decimal doanhThuHomNay = 0m;
            decimal tongDoanhThu = 0m;
            int soVeHomNay = 0;
            int tongSoVe = 0;

            try
            {
                XmlDocument docVe = XmlHelper.DocFileXML("Ve.xml");
                XmlNodeList? dsVe = docVe.SelectNodes("//Ve");
                if (dsVe != null)
                {
                    foreach (XmlNode ve in dsVe)
                    {
                        string giaStr = ve.SelectSingleNode("giaVe")?.InnerText.Trim() ?? "0";
                        string ngayBan = ve.SelectSingleNode("ngayBan")?.InnerText.Trim() ?? string.Empty;

                        decimal.TryParse(giaStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gia);
                        tongDoanhThu += gia;
                        tongSoVe++;

                        if (ngayBan.StartsWith(homNayXml, StringComparison.OrdinalIgnoreCase))
                        {
                            doanhThuHomNay += gia;
                            soVeHomNay++;
                        }
                    }
                }
            }
            catch
            {
                // Giữ giá trị 0 nếu file đang trống hoặc lỗi đọc
            }

            int suatHomNay = 0;
            int tongSuat = 0;

            try
            {
                XmlDocument docSuat = XmlHelper.DocFileXML("SuatChieu.xml");
                XmlNodeList? dsSuat = docSuat.SelectNodes("//SuatChieu");
                if (dsSuat != null)
                {
                    foreach (XmlNode sc in dsSuat)
                    {
                        string ngayChieu = sc.SelectSingleNode("ngayChieu")?.InnerText.Trim() ?? string.Empty;
                        tongSuat++;
                        if (string.Equals(ngayChieu, homNayXml, StringComparison.OrdinalIgnoreCase))
                        {
                            suatHomNay++;
                        }
                    }
                }
            }
            catch
            {
                // Giữ giá trị 0 nếu lỗi đọc
            }

            CultureInfo viVn = new CultureInfo("vi-VN");

            // KPI 1 & 2: Doanh thu & Số vé (fallback tổng hệ thống nếu hôm nay chưa phát sinh giao dịch)
            if (soVeHomNay > 0)
            {
                lblTieuDeKpiDoanhThu.Text = "DOANH THU HÔM NAY";
                lblGiaTriKpiDoanhThu.Text = string.Format(viVn, "{0:N0} đ", doanhThuHomNay);
                lblGhiChuKpiDoanhThu.Text = $"Phát sinh trong ngày {homNayVN}";

                lblTieuDeKpiSoVe.Text = "SỐ VÉ ĐÃ BÁN HÔM NAY";
                lblGiaTriKpiSoVe.Text = $"{soVeHomNay:N0} vé";
                lblGhiChuKpiSoVe.Text = $"Đã xuất vé ngày {homNayVN}";
            }
            else
            {
                lblTieuDeKpiDoanhThu.Text = "DOANH THU HÔM NAY";
                lblGiaTriKpiDoanhThu.Text = string.Format(viVn, "{0:N0} đ", tongDoanhThu);
                lblGhiChuKpiDoanhThu.Text = "Lũy kế toàn hệ thống (hôm nay chưa giao dịch)";

                lblTieuDeKpiSoVe.Text = "SỐ VÉ ĐÃ BÁN HÔM NAY";
                lblGiaTriKpiSoVe.Text = $"{tongSoVe:N0} vé";
                lblGhiChuKpiSoVe.Text = "Tổng vé toàn hệ thống (hôm nay chưa giao dịch)";
            }

            // KPI 3: Suất chiếu hôm nay (fallback tổng lịch chiếu nếu hôm nay chưa có suất)
            if (suatHomNay > 0)
            {
                lblTieuDeKpiSuatChieu.Text = "SUẤT CHIẾU HÔM NAY";
                lblGiaTriKpiSuatChieu.Text = $"{suatHomNay:N0} suất";
                lblGhiChuKpiSuatChieu.Text = $"Lịch chiếu ngày {homNayVN}";
            }
            else
            {
                lblTieuDeKpiSuatChieu.Text = "SUẤT CHIẾU HÔM NAY";
                lblGiaTriKpiSuatChieu.Text = $"{tongSuat:N0} suất";
                lblGhiChuKpiSuatChieu.Text = "Tổng suất chiếu trên hệ thống (hôm nay: 0)";
            }
        }

        private void NapDanhSachPhimDangChieu()
        {
            flpPhimDangChieu.SuspendLayout();
            try
            {
                foreach (Control c in flpPhimDangChieu.Controls)
                {
                    c.Dispose();
                }
                flpPhimDangChieu.Controls.Clear();
                GiaiPhongDanhSachPoster();

                XmlDocument docPhim = XmlHelper.DocFileXML("Phim.xml");
                XmlNodeList? dsPhim = docPhim.SelectNodes("//Phim");
                if (dsPhim == null || dsPhim.Count == 0)
                    return;

                foreach (XmlNode node in dsPhim)
                {
                    string maPhim = node.SelectSingleNode("maPhim")?.InnerText.Trim() ?? string.Empty;
                    string tenPhim = node.SelectSingleNode("tenPhim")?.InnerText.Trim() ?? "(Chưa đặt tên)";
                    string theLoai = node.SelectSingleNode("theLoai")?.InnerText.Trim() ?? string.Empty;
                    string thoiLuong = node.SelectSingleNode("thoiLuong")?.InnerText.Trim() ?? "0";
                    string apPhich = node.SelectSingleNode("apPhich")?.InnerText.Trim() ?? string.Empty;

                    Panel thePhim = TaoThePhim(maPhim, tenPhim, theLoai, thoiLuong, apPhich);
                    flpPhimDangChieu.Controls.Add(thePhim);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách phim:\n" + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                flpPhimDangChieu.ResumeLayout(true);
            }
        }

        private Panel TaoThePhim(string maPhim, string tenPhim, string theLoai, string thoiLuong, string apPhich)
        {
            bool dangHover = false;

            Panel card = new Panel
            {
                Size = new Size(180, 366),
                Margin = new Padding(0, 4, 16, 16),
                BackColor = ThemeHelper.MauNenThe,
                Cursor = Cursors.Hand
            };
            ThemeHelper.BatDoubleBuffered(card);

            card.Paint += (s, e) =>
            {
                Color mauVien = dangHover ? ThemeHelper.MauNhanChinh : ThemeHelper.MauVien;
                using (Pen pen = new Pen(mauVien, 1F))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            Image anhPoster = ThemeHelper.TaiAnhAnToan(apPhich);
            _dsAnhPoster.Add(anhPoster);

            // Khung poster tỷ lệ chuẩn 2:3 (164 x 246)
            PictureBox picPoster = new PictureBox
            {
                Location = new Point(8, 8),
                Size = new Size(164, 246),
                BackColor = ThemeHelper.MauNenPlaceholder,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = anhPoster,
                Cursor = Cursors.Hand
            };

            Label lblMeta = new Label
            {
                AutoSize = false,
                Location = new Point(10, 260),
                Size = new Size(160, 18),
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                ForeColor = ThemeHelper.MauNhanChinh,
                Text = $"{maPhim}  ·  {thoiLuong} phút",
                Cursor = Cursors.Hand
            };

            Label lblTen = new Label
            {
                AutoEllipsis = true,
                AutoSize = false,
                Location = new Point(10, 280),
                Size = new Size(160, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ThemeHelper.MauChuChinh,
                Text = tenPhim,
                Cursor = Cursors.Hand
            };

            Label lblLoai = new Label
            {
                AutoEllipsis = true,
                AutoSize = false,
                Location = new Point(10, 324),
                Size = new Size(160, 32),
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular),
                ForeColor = ThemeHelper.MauChuPhu,
                Text = theLoai,
                Cursor = Cursors.Hand
            };

            card.Controls.Add(picPoster);
            card.Controls.Add(lblMeta);
            card.Controls.Add(lblTen);
            card.Controls.Add(lblLoai);

            void CapNhatHover()
            {
                Point viTriChuot = card.PointToClient(Cursor.Position);
                bool trongThe = card.ClientRectangle.Contains(viTriChuot);
                if (dangHover != trongThe)
                {
                    dangHover = trongThe;
                    card.Invalidate();
                }
            }

            EventHandler suKienClick = (s, e) =>
            {
                using (frmBanVe frm = new frmBanVe(maPhim))
                {
                    frm.ShowDialog(this);
                }
                TaiDuLieuDashboard();
            };
            EventHandler suKienHover = (s, e) => CapNhatHover();

            foreach (Control ctrl in new Control[] { card, picPoster, lblMeta, lblTen, lblLoai })
            {
                ctrl.Click += suKienClick;
                ctrl.MouseEnter += suKienHover;
                ctrl.MouseLeave += suKienHover;
            }

            return card;
        }

        private void GiaiPhongDanhSachPoster()
        {
            foreach (Image img in _dsAnhPoster)
            {
                img.Dispose();
            }
            _dsAnhPoster.Clear();
        }

        private void GiaiPhongTaiNguyenHinhAnh()
        {
            GiaiPhongDanhSachPoster();

            _anhBannerDaCrop?.Dispose();
            _anhBannerDaCrop = null;

            _anhBannerGoc?.Dispose();
            _anhBannerGoc = null;
        }

        // =========================================================
        // 4. CÁC SỰ KIỆN ĐIỀU HƯỚNG NGHIỆP VỤ & QUẢN LÝ
        // =========================================================

        private void mnuDoiMatKhau_Click(object? sender, EventArgs e)
        {
            using (frmDoiMatKhau frm = new frmDoiMatKhau())
            {
                frm.ShowDialog(this);
            }
        }

        private void mnuDangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                Session.DangXuat();
                DaDangXuat = true;
                this.Close();
            }
        }

        private void mnuThoat_Click(object? sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Bạn có muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                DaDangXuat = false;
                this.Close();
            }
        }

        private void mnuBanVe_Click(object? sender, EventArgs e)
        {
            using (frmBanVe frm = new frmBanVe())
            {
                frm.ShowDialog(this);
            }
            TaiDuLieuDashboard();
        }

        private void mnuXemLichChieu_Click(object? sender, EventArgs e)
        {
            using (frmSuatChieu frm = new frmSuatChieu(cheDoChiXem: true))
            {
                frm.ShowDialog(this);
            }
            TaiDuLieuDashboard();
        }

        private void mnuQuanLyPhim_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý phim chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (frmPhim frm = new frmPhim())
            {
                frm.ShowDialog(this);
            }
            TaiDuLieuDashboard();
        }

        private void mnuQuanLyPhongChieu_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý phòng chiếu chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (frmPhongChieu frm = new frmPhongChieu())
            {
                frm.ShowDialog(this);
            }
        }

        private void mnuQuanLySuatChieu_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý suất chiếu chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (frmSuatChieu frm = new frmSuatChieu(cheDoChiXem: false))
            {
                frm.ShowDialog(this);
            }
            TaiDuLieuDashboard();
        }

        private void mnuQuanLyNhanVien_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý nhân viên chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (frmNhanVien frm = new frmNhanVien())
            {
                frm.ShowDialog(this);
                HienThiThongTinPhien();
            }
        }

        private void mnuQuanLyTaiKhoan_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Quản lý tài khoản chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (frmTaiKhoan frm = new frmTaiKhoan())
            {
                frm.ShowDialog(this);
                HienThiThongTinPhien();
                ApDungPhanQuyen();
            }
        }

        private void mnuBaoCaoDoanhThu_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng Báo cáo doanh thu chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (frmBaoCaoDoanhThu frm = new frmBaoCaoDoanhThu())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnTaiSqlSangXml_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng đồng bộ CSDL chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Tải toàn bộ dữ liệu từ SQL Server (QLRapChieuPhim) ghi đè ra 6 file XML chuẩn XSD?",
                "Xác nhận đồng bộ SQL → XML",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            bool thanhCong = DatabaseHelper.DongBoSqlSangXml(out string thongBao);
            pnlBannerDauTrang.Invalidate();
            if (thanhCong)
            {
                HienThiThongTinPhien();
                TaiDuLieuDashboard();
                MessageBox.Show(thongBao, "Đồng bộ SQL → XML thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi đồng bộ SQL → XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatXmlSangSql_Click(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Chức năng đồng bộ CSDL chỉ dành cho Quản lý!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Cập nhật toàn bộ dữ liệu từ 6 file XML hiện tại lên SQL Server (QLRapChieuPhim)?",
                "Xác nhận đồng bộ XML → SQL",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            bool thanhCong = DatabaseHelper.DongBoXmlSangSql(out string thongBao);
            pnlBannerDauTrang.Invalidate();
            MessageBox.Show(
                thongBao,
                thanhCong ? "Đồng bộ XML → SQL thành công" : "Lỗi đồng bộ XML → SQL",
                MessageBoxButtons.OK,
                thanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
    }
}
