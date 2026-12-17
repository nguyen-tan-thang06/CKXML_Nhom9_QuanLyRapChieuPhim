using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmBanVe : Form
    {
        // Màu ghế theo chuẩn Boutique Cinema Editorial
        private static readonly Color MAU_GHE_TRONG = ThemeHelper.MauNenThe;               // #FFFFFF
        private static readonly Color MAU_CHU_TRONG = ThemeHelper.MauChuChinh;             // #1C1917
        private static readonly Color MAU_VIEN_TRONG = ThemeHelper.MauVienNutPhu;          // #D6D3CD
        private static readonly Color MAU_GHE_DANG_CHON = ThemeHelper.MauNhanChinh;        // #B91C1C
        private static readonly Color MAU_VIEN_DANG_CHON = ThemeHelper.MauNhanChinhHover;  // #991B1B
        private static readonly Color MAU_GHE_DA_BAN = ThemeHelper.MauVoHieuHoaNen;        // #E7E5E4
        private static readonly Color MAU_CHU_DA_BAN = ThemeHelper.MauVoHieuHoaChu;        // #A8A29E
        private static readonly Color MAU_CONG_MAN_HINH = Color.FromArgb(120, 113, 108);   // #78716C

        // Lưu danh sách ghế đang chọn (giữ thứ tự A01, A02...)
        private readonly SortedSet<string> _dsGheDangChon = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

        private readonly string? _maPhimMacDinh;
        private string _maSuatHienTai = string.Empty;
        private string _maPhongHienTai = string.Empty;
        private decimal _giaVeHienTai = 0;
        private int _soHangHienTai = 0;
        private int _soCotHienTai = 0;
        private bool _dangNapCombo = false;

        private TableLayoutPanel? _tblSoDoGhe = null;

        public frmBanVe(string? maPhimMacDinh = null)
        {
            _maPhimMacDinh = maPhimMacDinh;
            InitializeComponent();
            ThemeHelper.BatDoubleBuffered(pnlManHinhCong);
            ThemeHelper.BatDoubleBuffered(pnlVungChuaGhe);
        }

        private void frmBanVe_Load(object? sender, EventArgs e)
        {
            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleNutChinh(btnXacNhanBanVe);
            ThemeHelper.ApDungStyleNutPhu(btnBoChon);
            ThemeHelper.ApDungStyleNutPhu(btnDong);

            HienThiNhanVienBanVe();
            NapDanhSachPhimCoSuatChieu();
            CapNhatThongTinGheVaTien();
        }

        // =========================================================
        // 1. VẼ GDI+ MÀN HÌNH CHIẾU CONG (#78716C) & ĐƯỜNG VIỀN THẺ
        // =========================================================

        private void pnlHeader_Paint(object? sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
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

        private void KhungManHinh_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, 0, ctrl.Width - 1, 0);
                e.Graphics.DrawLine(pen, 0, 0, 0, ctrl.Height);
                e.Graphics.DrawLine(pen, ctrl.Width - 1, 0, ctrl.Width - 1, ctrl.Height);
            }
        }

        private void pnlChuThich_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, 0, ctrl.Width, 0);
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
            }
        }

        private void KhungGhe_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, ctrl.Height - 1);
                e.Graphics.DrawLine(pen, ctrl.Width - 1, 0, ctrl.Width - 1, ctrl.Height - 1);
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width - 1, ctrl.Height - 1);
            }
        }

        private void DuongKeDuoi_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
            }
        }

        private void DuongKeTren_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawLine(pen, 0, 0, ctrl.Width, 0);
            }
        }

        /// <summary>
        /// Vẽ thanh "MÀN HÌNH CHIẾU" mảnh tinh tế bằng GDI+ (đường cong nhẹ màu #78716C).
        /// </summary>
        private void pnlManHinhCong_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlManHinhCong.ClientSize.Width;
            int h = pnlManHinhCong.ClientSize.Height;
            if (w < 120 || h < 20) return;

            int chieuRongCung = Math.Min(560, (int)(w * 0.72F));
            float xTrai = (w - chieuRongCung) / 2F;
            float xPhai = xTrai + chieuRongCung;
            float xGiua = w / 2F;

            PointF p0 = new PointF(xTrai, 24F);
            PointF p1 = new PointF(xGiua - (chieuRongCung * 0.22F), 10F);
            PointF p2 = new PointF(xGiua + (chieuRongCung * 0.22F), 10F);
            PointF p3 = new PointF(xPhai, 24F);

            // Bóng sáng ấm nhẹ bên dưới đường cong màn hình
            using (Pen penBong = new Pen(Color.FromArgb(60, 120, 113, 108), 5F))
            {
                penBong.StartCap = LineCap.Round;
                penBong.EndCap = LineCap.Round;
                g.DrawBezier(penBong,
                    new PointF(p0.X, p0.Y + 2F),
                    new PointF(p1.X, p1.Y + 2F),
                    new PointF(p2.X, p2.Y + 2F),
                    new PointF(p3.X, p3.Y + 2F));
            }

            // Đường cong chính màu #78716C
            using (Pen penManHinh = new Pen(MAU_CONG_MAN_HINH, 2.4F))
            {
                penManHinh.StartCap = LineCap.Round;
                penManHinh.EndCap = LineCap.Round;
                g.DrawBezier(penManHinh, p0, p1, p2, p3);
            }

            using (Font fontManHinh = new Font("Segoe UI", 8.25F, FontStyle.Bold))
            using (SolidBrush coChu = new SolidBrush(MAU_CONG_MAN_HINH))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            {
                g.DrawString("MÀN HÌNH CHIẾU", fontManHinh, coChu, new RectangleF(0, 29F, w, 20F), sf);
            }
        }

        // =========================================================
        // 2. NẠP DỮ LIỆU PHIM, SUẤT CHIẾU & TÓM TẮT CỘT PHẢI
        // =========================================================

        /// <summary>
        /// Định dạng số tiền theo chuẩn tiếng Việt (ví dụ: 90.000đ).
        /// </summary>
        public static string DinhDangTien(decimal soTien)
        {
            CultureInfo viVN = new CultureInfo("vi-VN");
            return string.Format(viVN, "{0:N0}đ", soTien);
        }

        private void HienThiNhanVienBanVe()
        {
            if (string.IsNullOrWhiteSpace(Session.MaNV))
            {
                lblNhanVien.Text = "NV bán vé: (Chưa xác định)";
                return;
            }
            string maNV = Session.MaNV.Trim();
            string hoTen = XmlHelper.LayGiaTri("NhanVien.xml", $"//NhanVien[maNV={XmlHelper.XuLyKyTuDacBiet(maNV)}]/hoTen");
            lblNhanVien.Text = $"NV bán vé: {hoTen} ({maNV})";
        }

        /// <summary>
        /// Kiểm tra suất chiếu còn trong ngày hoặc chưa chiếu (ngayChieu >= hôm nay, nếu cùng ngày thì chưa hết giờ chiếu).
        /// </summary>
        private bool LaSuatChieuConHieuLuc(string ngayChieu, string gioBatDau, int thoiLuongPhim)
        {
            string homNay = DateTime.Today.ToString("yyyy-MM-dd");
            int cmp = string.Compare(ngayChieu, homNay, StringComparison.Ordinal);
            if (cmp > 0)
                return true;
            if (cmp < 0)
                return false;

            if (TimeSpan.TryParse(gioBatDau, out TimeSpan bd))
            {
                TimeSpan kt = bd.Add(TimeSpan.FromMinutes(thoiLuongPhim));
                if (kt >= DateTime.Now.TimeOfDay || bd >= TimeSpan.Zero)
                    return true;
            }
            return true;
        }

        /// <summary>
        /// Bước 1: Dùng XPath lọc danh sách Phim có suất chiếu.
        /// </summary>
        private void NapDanhSachPhimCoSuatChieu()
        {
            try
            {
                _dangNapCombo = true;

                XmlDocument docSuat = XmlHelper.DocFileXML("SuatChieu.xml");
                XmlNodeList? tatCaSuat = docSuat.SelectNodes("//SuatChieu");
                HashSet<string> tapMaPhimConHan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                HashSet<string> tapMaPhimTatCa = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (tatCaSuat != null)
                {
                    foreach (XmlNode sc in tatCaSuat)
                    {
                        string maPhim = sc.SelectSingleNode("maPhim")?.InnerText.Trim() ?? string.Empty;
                        string ngay = sc.SelectSingleNode("ngayChieu")?.InnerText.Trim() ?? string.Empty;
                        string gio = sc.SelectSingleNode("gioBatDau")?.InnerText.Trim() ?? "00:00:00";

                        if (!string.IsNullOrEmpty(maPhim))
                        {
                            tapMaPhimTatCa.Add(maPhim);
                            int tl = frmSuatChieu.LayThoiLuongPhim(maPhim, out _);
                            if (LaSuatChieuConHieuLuc(ngay, gio, tl))
                            {
                                tapMaPhimConHan.Add(maPhim);
                            }
                        }
                    }
                }

                HashSet<string> tapMaPhimSuDung = tapMaPhimTatCa;

                DataTable dtPhim = new DataTable();
                dtPhim.Columns.Add("maPhim", typeof(string));
                dtPhim.Columns.Add("hienThi", typeof(string));

                XmlDocument docPhim = XmlHelper.DocFileXML("Phim.xml");
                foreach (string maP in tapMaPhimSuDung)
                {
                    XmlNode? nodePhim = docPhim.SelectSingleNode($"//Phim[maPhim={XmlHelper.XuLyKyTuDacBiet(maP)}]");
                    if (nodePhim != null)
                    {
                        string tenP = nodePhim.SelectSingleNode("tenPhim")?.InnerText.Trim() ?? maP;
                        string tlP = nodePhim.SelectSingleNode("thoiLuong")?.InnerText.Trim() ?? "0";
                        dtPhim.Rows.Add(maP, $"{maP} - {tenP} ({tlP} phút)");
                    }
                }

                cbbPhim.DataSource = dtPhim;
                cbbPhim.DisplayMember = "hienThi";
                cbbPhim.ValueMember = "maPhim";

                _dangNapCombo = false;

                if (dtPhim.Rows.Count > 0)
                {
                    if (!string.IsNullOrWhiteSpace(_maPhimMacDinh) && tapMaPhimSuDung.Contains(_maPhimMacDinh))
                    {
                        cbbPhim.SelectedValue = _maPhimMacDinh;
                    }
                    else
                    {
                        cbbPhim.SelectedIndex = 0;
                    }
                    NapDanhSachNgayTheoPhim();
                }
                else
                {
                    CapNhatPosterVaTomTatPhim(string.Empty, string.Empty, string.Empty, string.Empty);
                }
            }
            catch (Exception ex)
            {
                _dangNapCombo = false;
                MessageBox.Show("Lỗi khi nạp danh sách phim:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbPhim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapCombo)
                return;
            NapDanhSachNgayTheoPhim();
        }

        /// <summary>
        /// Bước 2: Dùng XPath lọc các ngày chiếu của bộ phim đã chọn.
        /// </summary>
        private void NapDanhSachNgayTheoPhim()
        {
            string maPhim = cbbPhim.SelectedValue?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(maPhim))
                return;

            _dangNapCombo = true;

            XmlDocument docSuat = XmlHelper.DocFileXML("SuatChieu.xml");
            string xpath = $"//SuatChieu[maPhim={XmlHelper.XuLyKyTuDacBiet(maPhim)}]";
            XmlNodeList? dsSuat = docSuat.SelectNodes(xpath);

            SortedSet<string> tapNgayConHan = new SortedSet<string>(StringComparer.Ordinal);
            SortedSet<string> tapNgayTatCa = new SortedSet<string>(StringComparer.Ordinal);
            int tl = frmSuatChieu.LayThoiLuongPhim(maPhim, out _);

            if (dsSuat != null)
            {
                foreach (XmlNode sc in dsSuat)
                {
                    string ngay = sc.SelectSingleNode("ngayChieu")?.InnerText.Trim() ?? string.Empty;
                    string gio = sc.SelectSingleNode("gioBatDau")?.InnerText.Trim() ?? "00:00:00";
                    if (!string.IsNullOrEmpty(ngay))
                    {
                        tapNgayTatCa.Add(ngay);
                        if (LaSuatChieuConHieuLuc(ngay, gio, tl))
                        {
                            tapNgayConHan.Add(ngay);
                        }
                    }
                }
            }

            SortedSet<string> tapNgaySuDung = tapNgayTatCa;

            DataTable dtNgay = new DataTable();
            dtNgay.Columns.Add("ngayXml", typeof(string));
            dtNgay.Columns.Add("ngayHienThi", typeof(string));

            foreach (string ngayXml in tapNgaySuDung)
            {
                string hienThi = ngayXml;
                if (DateTime.TryParseExact(ngayXml, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    hienThi = $"{dt:dd/MM/yyyy}";
                }
                dtNgay.Rows.Add(ngayXml, hienThi);
            }

            cbbNgayChieu.DataSource = dtNgay;
            cbbNgayChieu.DisplayMember = "ngayHienThi";
            cbbNgayChieu.ValueMember = "ngayXml";

            _dangNapCombo = false;

            if (dtNgay.Rows.Count > 0)
            {
                cbbNgayChieu.SelectedIndex = 0;
                NapDanhSachSuatTheoPhimVaNgay();
            }
        }

        private void cbbNgayChieu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapCombo)
                return;
            NapDanhSachSuatTheoPhimVaNgay();
        }

        /// <summary>
        /// Bước 3: Dùng XPath lọc các suất chiếu theo Phim và Ngày.
        /// </summary>
        private void NapDanhSachSuatTheoPhimVaNgay()
        {
            string maPhim = cbbPhim.SelectedValue?.ToString() ?? string.Empty;
            string ngayChieu = cbbNgayChieu.SelectedValue?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(maPhim) || string.IsNullOrEmpty(ngayChieu))
                return;

            _dangNapCombo = true;

            XmlDocument docSuat = XmlHelper.DocFileXML("SuatChieu.xml");
            string xpath = $"//SuatChieu[maPhim={XmlHelper.XuLyKyTuDacBiet(maPhim)} and ngayChieu={XmlHelper.XuLyKyTuDacBiet(ngayChieu)}]";
            XmlNodeList? dsSuat = docSuat.SelectNodes(xpath);

            DataTable dtSuat = new DataTable();
            dtSuat.Columns.Add("maSuat", typeof(string));
            dtSuat.Columns.Add("hienThi", typeof(string));

            int thoiLuong = frmSuatChieu.LayThoiLuongPhim(maPhim, out _);

            if (dsSuat != null)
            {
                foreach (XmlNode sc in dsSuat)
                {
                    string maSuat = sc.SelectSingleNode("maSuat")?.InnerText.Trim() ?? string.Empty;
                    string maPhong = sc.SelectSingleNode("maPhong")?.InnerText.Trim() ?? string.Empty;
                    string gioBD = sc.SelectSingleNode("gioBatDau")?.InnerText.Trim() ?? "00:00:00";
                    string giaVeStr = sc.SelectSingleNode("giaVe")?.InnerText.Trim() ?? "0";
                    decimal.TryParse(giaVeStr, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal giaVe);

                    string gioHienThi = gioBD.Length >= 5 ? gioBD.Substring(0, 5) : gioBD;
                    if (TimeSpan.TryParse(gioBD, out TimeSpan bd))
                    {
                        TimeSpan kt = bd.Add(TimeSpan.FromMinutes(thoiLuong));
                        gioHienThi = $"{bd:hh\\:mm} - {kt:hh\\:mm}";
                    }

                    dtSuat.Rows.Add(maSuat, $"{gioHienThi} | Phòng {maPhong} | {DinhDangTien(giaVe)}");
                }
            }

            cbbSuatChieu.DataSource = dtSuat;
            cbbSuatChieu.DisplayMember = "hienThi";
            cbbSuatChieu.ValueMember = "maSuat";

            _dangNapCombo = false;

            if (dtSuat.Rows.Count > 0)
            {
                cbbSuatChieu.SelectedIndex = 0;
                TaiSuatChieuVaVeSoDoGhe();
            }
        }

        private void cbbSuatChieu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapCombo)
                return;
            TaiSuatChieuVaVeSoDoGhe();
        }

        /// <summary>
        /// Đọc thông tin suất chiếu, hiển thị Poster thật + tóm tắt ở cột phải và sinh sơ đồ ghế động.
        /// </summary>
        private void TaiSuatChieuVaVeSoDoGhe()
        {
            _dsGheDangChon.Clear();
            _maSuatHienTai = cbbSuatChieu.SelectedValue?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(_maSuatHienTai))
            {
                pnlVungChuaGhe.Controls.Clear();
                CapNhatPosterVaTomTatPhim(string.Empty, string.Empty, string.Empty, string.Empty);
                CapNhatThongTinGheVaTien();
                return;
            }

            string xpathSuat = $"//SuatChieu[maSuat={XmlHelper.XuLyKyTuDacBiet(_maSuatHienTai)}]";
            string maPhim = XmlHelper.LayGiaTri("SuatChieu.xml", xpathSuat + "/maPhim");
            _maPhongHienTai = XmlHelper.LayGiaTri("SuatChieu.xml", xpathSuat + "/maPhong");
            string ngayChieu = XmlHelper.LayGiaTri("SuatChieu.xml", xpathSuat + "/ngayChieu");
            string gioBatDau = XmlHelper.LayGiaTri("SuatChieu.xml", xpathSuat + "/gioBatDau");
            string giaVeStr = XmlHelper.LayGiaTri("SuatChieu.xml", xpathSuat + "/giaVe");
            decimal.TryParse(giaVeStr, NumberStyles.Number, CultureInfo.InvariantCulture, out _giaVeHienTai);

            lblGiaVe.Text = DinhDangTien(_giaVeHienTai);

            CapNhatPosterVaTomTatPhim(maPhim, _maPhongHienTai, ngayChieu, gioBatDau);
            VeSoDoGheDong();
            CapNhatThongTinGheVaTien();
        }

        private void CapNhatPosterVaTomTatPhim(string maPhim, string maPhong, string ngayChieu, string gioBatDau)
        {
            if (picPosterPhim.Image != null)
            {
                Image old = picPosterPhim.Image;
                picPosterPhim.Image = null;
                old.Dispose();
            }

            if (string.IsNullOrEmpty(maPhim))
            {
                picPosterPhim.Image = ThemeHelper.TaiAnhAnToan(string.Empty);
                lblTenPhimTomTat.Text = "Chưa chọn suất chiếu";
                lblTheLoaiTomTat.Text = "--";
                lblPhongChieuTomTat.Text = "Phòng: --";
                lblGioChieuTomTat.Text = "Giờ chiếu: --";
                return;
            }

            string xpathPhim = $"//Phim[maPhim={XmlHelper.XuLyKyTuDacBiet(maPhim)}]";
            string tenPhim = XmlHelper.LayGiaTri("Phim.xml", xpathPhim + "/tenPhim");
            string theLoai = XmlHelper.LayGiaTri("Phim.xml", xpathPhim + "/theLoai");
            string thoiLuongStr = XmlHelper.LayGiaTri("Phim.xml", xpathPhim + "/thoiLuong");
            string apPhich = XmlHelper.LayGiaTri("Phim.xml", xpathPhim + "/apPhich");
            int.TryParse(thoiLuongStr, out int thoiLuong);

            string tenPhong = XmlHelper.LayGiaTri("PhongChieu.xml", $"//PhongChieu[maPhong={XmlHelper.XuLyKyTuDacBiet(maPhong)}]/tenPhong");
            if (string.IsNullOrWhiteSpace(tenPhong))
                tenPhong = maPhong;

            string ngayVN = BaoCaoHelper.DinhDangNgayVN(ngayChieu);
            string gioHienThi = gioBatDau.Length >= 5 ? gioBatDau.Substring(0, 5) : gioBatDau;
            if (TimeSpan.TryParse(gioBatDau, out TimeSpan bd))
            {
                TimeSpan kt = bd.Add(TimeSpan.FromMinutes(thoiLuong));
                gioHienThi = $"{bd:hh\\:mm} - {kt:hh\\:mm}";
            }

            picPosterPhim.Image = ThemeHelper.TaiAnhAnToan(apPhich);
            lblTenPhimTomTat.Text = string.IsNullOrWhiteSpace(tenPhim) ? maPhim : tenPhim;
            lblTheLoaiTomTat.Text = $"{theLoai}  ·  {thoiLuong} phút";
            lblPhongChieuTomTat.Text = tenPhong;
            lblGioChieuTomTat.Text = $"Suất {gioHienThi}\nNgày {ngayVN}  ({ _maSuatHienTai })";
        }

        // =========================================================
        // 3. THUẬT TOÁN 2: SƠ ĐỒ GHẾ ĐỘNG KÈM NHÃN HÀNG A, B, C...
        // =========================================================

        private void VeSoDoGheDong()
        {
            pnlVungChuaGhe.SuspendLayout();
            pnlVungChuaGhe.Controls.Clear();
            _tblSoDoGhe = null;

            if (string.IsNullOrEmpty(_maPhongHienTai) || string.IsNullOrEmpty(_maSuatHienTai))
            {
                pnlVungChuaGhe.ResumeLayout();
                return;
            }

            string xpathPhong = $"//PhongChieu[maPhong={XmlHelper.XuLyKyTuDacBiet(_maPhongHienTai)}]";
            string tenPhong = XmlHelper.LayGiaTri("PhongChieu.xml", xpathPhong + "/tenPhong");
            int.TryParse(XmlHelper.LayGiaTri("PhongChieu.xml", xpathPhong + "/soHang"), out _soHangHienTai);
            int.TryParse(XmlHelper.LayGiaTri("PhongChieu.xml", xpathPhong + "/soCot"), out _soCotHienTai);

            if (_soHangHienTai <= 0 || _soCotHienTai <= 0)
            {
                pnlVungChuaGhe.ResumeLayout();
                return;
            }

            HashSet<string> tapGheDaBan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            XmlDocument docVe = XmlHelper.DocFileXML("Ve.xml");
            XmlNodeList? nodesVe = docVe.SelectNodes($"//Ve[maSuat={XmlHelper.XuLyKyTuDacBiet(_maSuatHienTai)}]/viTriGhe");
            if (nodesVe != null)
            {
                foreach (XmlNode n in nodesVe)
                {
                    string ghe = n.InnerText.Trim();
                    if (!string.IsNullOrEmpty(ghe))
                        tapGheDaBan.Add(ghe);
                }
            }

            int tongSoGhe = _soHangHienTai * _soCotHienTai;
            int soDaBan = tapGheDaBan.Count;
            int soConTrong = Math.Max(0, tongSoGhe - soDaBan);
            lblThongTinPhong.Text = $"{tenPhong} ({_soHangHienTai}x{_soCotHienTai})  ·  Trống {soConTrong}/{tongSoGhe} ghế";

            TinhKichThuocNutGhe(_soHangHienTai, _soCotHienTai, out int btnWidth, out int btnHeight, out float fontSize);

            // Cột 0 là nhãn hàng A, B, C...; Cột 1..soCot là các ghế; Cột cuối là nhãn hàng đối xứng
            TableLayoutPanel tbl = new TableLayoutPanel
            {
                RowCount = _soHangHienTai,
                ColumnCount = _soCotHienTai + 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                Padding = new Padding(4)
            };
            ThemeHelper.BatDoubleBuffered(tbl);

            for (int r = 0; r < _soHangHienTai; r++)
            {
                tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            for (int c = 0; c < _soCotHienTai + 2; c++)
            {
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            }

            for (int hang = 0; hang < _soHangHienTai; hang++)
            {
                char kyTuHang = (char)('A' + hang);

                tbl.Controls.Add(TaoNhanHangGhe(kyTuHang.ToString(), btnHeight), 0, hang);

                for (int cot = 1; cot <= _soCotHienTai; cot++)
                {
                    string tenGhe = $"{kyTuHang}{cot:D2}";
                    bool daBan = tapGheDaBan.Contains(tenGhe);
                    bool dangChon = _dsGheDangChon.Contains(tenGhe);

                    Button btnGhe = new Button
                    {
                        Name = "btnGhe_" + tenGhe,
                        Text = tenGhe,
                        Tag = tenGhe,
                        Size = new Size(btnWidth, btnHeight),
                        Margin = new Padding(3),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                        UseVisualStyleBackColor = false
                    };
                    btnGhe.FlatAppearance.BorderSize = 1;

                    if (daBan)
                    {
                        // Đã bán: #E7E5E4 chữ #A8A29E, khóa bấm
                        btnGhe.BackColor = MAU_GHE_DA_BAN;
                        btnGhe.ForeColor = MAU_CHU_DA_BAN;
                        btnGhe.FlatAppearance.BorderColor = ThemeHelper.MauVien;
                        btnGhe.Enabled = false;
                    }
                    else if (dangChon)
                    {
                        // Đang chọn: #B91C1C chữ trắng
                        btnGhe.BackColor = MAU_GHE_DANG_CHON;
                        btnGhe.ForeColor = Color.White;
                        btnGhe.FlatAppearance.BorderColor = MAU_VIEN_DANG_CHON;
                        btnGhe.FlatAppearance.MouseOverBackColor = MAU_VIEN_DANG_CHON;
                        btnGhe.Cursor = Cursors.Hand;
                        btnGhe.Click += BtnGhe_Click;
                    }
                    else
                    {
                        // Ghế trống: Trắng viền xám
                        btnGhe.BackColor = MAU_GHE_TRONG;
                        btnGhe.ForeColor = MAU_CHU_TRONG;
                        btnGhe.FlatAppearance.BorderColor = MAU_VIEN_TRONG;
                        btnGhe.FlatAppearance.MouseOverBackColor = ThemeHelper.MauNenChinh;
                        btnGhe.Cursor = Cursors.Hand;
                        btnGhe.Click += BtnGhe_Click;
                    }

                    tbl.Controls.Add(btnGhe, cot, hang);
                }

                tbl.Controls.Add(TaoNhanHangGhe(kyTuHang.ToString(), btnHeight), _soCotHienTai + 1, hang);
            }

            _tblSoDoGhe = tbl;
            pnlVungChuaGhe.Controls.Add(tbl);
            CanGiuaBangGhe();
            pnlVungChuaGhe.ResumeLayout();
        }

        private Label TaoNhanHangGhe(string kyTu, int chieuCao)
        {
            return new Label
            {
                AutoSize = false,
                Size = new Size(26, chieuCao),
                Margin = new Padding(4, 3, 4, 3),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = ThemeHelper.MauChuPhu,
                Text = kyTu,
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "ROW_LABEL"
            };
        }

        private void TinhKichThuocNutGhe(int soHang, int soCot, out int btnWidth, out int btnHeight, out float fontSize)
        {
            // Trừ khoảng trống của 2 cột nhãn hàng A, B, C hai bên (khoảng 76px)
            int vungRong = Math.Max(280, pnlVungChuaGhe.ClientSize.Width - 108);
            int vungCao = Math.Max(220, pnlVungChuaGhe.ClientSize.Height - 40);

            int w = (vungRong / soCot) - 6;
            int h = (vungCao / soHang) - 6;

            btnWidth = Math.Max(46, Math.Min(76, w));
            btnHeight = Math.Max(34, Math.Min(48, h));

            fontSize = btnWidth < 54 ? 8.25F : 9.25F;
        }

        private void CanGiuaBangGhe()
        {
            if (_tblSoDoGhe == null)
                return;

            int x = Math.Max(12, (pnlVungChuaGhe.ClientSize.Width - _tblSoDoGhe.PreferredSize.Width) / 2);
            int y = Math.Max(12, (pnlVungChuaGhe.ClientSize.Height - _tblSoDoGhe.PreferredSize.Height) / 2);
            _tblSoDoGhe.Location = new Point(x, y);
        }

        private void pnlVungChuaGhe_Resize(object? sender, EventArgs e)
        {
            if (_soHangHienTai > 0 && _soCotHienTai > 0 && _tblSoDoGhe != null)
            {
                TinhKichThuocNutGhe(_soHangHienTai, _soCotHienTai, out int w, out int h, out float fs);
                _tblSoDoGhe.SuspendLayout();
                foreach (Control ctrl in _tblSoDoGhe.Controls)
                {
                    if (ctrl is Button btn)
                    {
                        btn.Size = new Size(w, h);
                        btn.Font = new Font("Segoe UI", fs, FontStyle.Bold);
                    }
                    else if (ctrl is Label lbl && Equals(lbl.Tag, "ROW_LABEL"))
                    {
                        lbl.Size = new Size(26, h);
                    }
                }
                _tblSoDoGhe.ResumeLayout();
                CanGiuaBangGhe();
            }
        }

        private void BtnGhe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btnGhe || btnGhe.Tag is not string tenGhe)
                return;

            if (_dsGheDangChon.Contains(tenGhe))
            {
                _dsGheDangChon.Remove(tenGhe);
                btnGhe.BackColor = MAU_GHE_TRONG;
                btnGhe.ForeColor = MAU_CHU_TRONG;
                btnGhe.FlatAppearance.BorderColor = MAU_VIEN_TRONG;
                btnGhe.FlatAppearance.MouseOverBackColor = ThemeHelper.MauNenChinh;
            }
            else
            {
                _dsGheDangChon.Add(tenGhe);
                btnGhe.BackColor = MAU_GHE_DANG_CHON;
                btnGhe.ForeColor = Color.White;
                btnGhe.FlatAppearance.BorderColor = MAU_VIEN_DANG_CHON;
                btnGhe.FlatAppearance.MouseOverBackColor = MAU_VIEN_DANG_CHON;
            }

            CapNhatThongTinGheVaTien();
        }

        private void CapNhatThongTinGheVaTien()
        {
            int soGhe = _dsGheDangChon.Count;
            if (soGhe == 0)
            {
                txtGheDangChon.Text = "Chưa chọn ghế nào";
                txtGheDangChon.ForeColor = ThemeHelper.MauChuPhu;
                lblTongTien.Text = "0đ";
                btnXacNhanBanVe.Enabled = false;
                btnXacNhanBanVe.BackColor = ThemeHelper.MauVoHieuHoaNen;
                btnXacNhanBanVe.ForeColor = ThemeHelper.MauVoHieuHoaChu;
            }
            else
            {
                string chuoiGhe = string.Join(", ", _dsGheDangChon);
                txtGheDangChon.Text = $"{chuoiGhe} ({soGhe} ghế)";
                txtGheDangChon.ForeColor = ThemeHelper.MauNhanChinh;
                decimal tongTien = soGhe * _giaVeHienTai;
                lblTongTien.Text = DinhDangTien(tongTien);
                btnXacNhanBanVe.Enabled = true;
                btnXacNhanBanVe.BackColor = ThemeHelper.MauNhanChinh;
                btnXacNhanBanVe.ForeColor = Color.White;
            }
        }

        private void btnBoChon_Click(object? sender, EventArgs e)
        {
            if (_dsGheDangChon.Count == 0)
                return;

            _dsGheDangChon.Clear();
            VeSoDoGheDong();
            CapNhatThongTinGheVaTien();
        }

        // =========================================================
        // 4. LƯU VÉ ATOMIC VÀO Ve.xml (VALIDATE Ve.xsd) & XUẤT HTML
        // =========================================================

        private void btnXacNhanBanVe_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Session.MaNV))
            {
                MessageBox.Show(
                    "Không xác định được nhân viên, vui lòng đăng nhập lại",
                    "Lỗi phiên đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(_maSuatHienTai) || _dsGheDangChon.Count == 0)
                return;

            List<string> danhSachGheMua = _dsGheDangChon.ToList();
            decimal tongTien = danhSachGheMua.Count * _giaVeHienTai;

            DialogResult xacNhan = MessageBox.Show(
                $"Xác nhận bán {danhSachGheMua.Count} vé cho suất chiếu '{_maSuatHienTai}'?\n\n" +
                $"- Ghế đã chọn : {string.Join(", ", danhSachGheMua)}\n" +
                $"- Đơn giá     : {DinhDangTien(_giaVeHienTai)}\n" +
                $"- Tổng tiền   : {DinhDangTien(tongTien)}",
                "Xác nhận bán vé",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                XmlDocument docVe = XmlHelper.DocFileXML("Ve.xml");
                if (docVe.DocumentElement == null)
                    throw new InvalidOperationException("File Ve.xml không có phần tử gốc DanhSachVe.");

                // BƯỚC 1: KIỂM TRA LẠI GHẾ CÒN TRỐNG NGAY TRƯỚC KHI GHI (CHỐNG BÁN TRÙNG)
                List<string> gheBiBanTrung = new List<string>();
                foreach (string ghe in danhSachGheMua)
                {
                    string xpathCheck = $"//Ve[maSuat={XmlHelper.XuLyKyTuDacBiet(_maSuatHienTai)} and viTriGhe={XmlHelper.XuLyKyTuDacBiet(ghe)}]";
                    if (docVe.SelectSingleNode(xpathCheck) != null)
                    {
                        gheBiBanTrung.Add(ghe);
                    }
                }

                if (gheBiBanTrung.Count > 0)
                {
                    MessageBox.Show(
                        $"Giao dịch bị hủy do ghế [{string.Join(", ", gheBiBanTrung)}] vừa được bán bởi một giao dịch khác!\n" +
                        "Hệ thống sẽ cập nhật lại sơ đồ ghế hiện tại.",
                        "Cảnh báo chống bán trùng ghế",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    foreach (string gheTrung in gheBiBanTrung)
                    {
                        _dsGheDangChon.Remove(gheTrung);
                    }
                    VeSoDoGheDong();
                    CapNhatThongTinGheVaTien();
                    return;
                }

                // BƯỚC 2: TÌM MÃ VÉ LỚN NHẤT HIỆN TẠI TRONG docVe ĐỂ SINH MÃ LIÊN TIẾP
                int maxSoVe = 0;
                XmlNodeList? dsMaVe = docVe.SelectNodes("//Ve/maVe");
                if (dsMaVe != null)
                {
                    foreach (XmlNode n in dsMaVe)
                    {
                        string ma = n.InnerText.Trim();
                        if (ma.StartsWith("V", StringComparison.OrdinalIgnoreCase) &&
                            int.TryParse(ma.Substring(1), out int so) &&
                            so > maxSoVe)
                        {
                            maxSoVe = so;
                        }
                    }
                }

                string maNVBan = Session.MaNV.Trim();
                string thoiDiemBan = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                string giaVeXml = _giaVeHienTai.ToString(CultureInfo.InvariantCulture);

                List<string> dsMaVeMoi = new List<string>();
                List<Dictionary<string, string>> dsVeDongBo = new List<Dictionary<string, string>>();

                foreach (string ghe in danhSachGheMua)
                {
                    maxSoVe++;
                    string maVeMoi = "V" + maxSoVe.ToString("D4");
                    dsMaVeMoi.Add(maVeMoi);
                    dsVeDongBo.Add(new Dictionary<string, string>
                    {
                        { "maVe", maVeMoi },
                        { "maSuat", _maSuatHienTai },
                        { "maNV", maNVBan },
                        { "viTriGhe", ghe },
                        { "giaVe", giaVeXml },
                        { "ngayBan", thoiDiemBan }
                    });

                    XmlElement elVe = docVe.CreateElement("Ve");

                    XmlElement elMaVe = docVe.CreateElement("maVe");
                    elMaVe.InnerText = maVeMoi;
                    elVe.AppendChild(elMaVe);

                    XmlElement elMaSuat = docVe.CreateElement("maSuat");
                    elMaSuat.InnerText = _maSuatHienTai;
                    elVe.AppendChild(elMaSuat);

                    XmlElement elMaNV = docVe.CreateElement("maNV");
                    elMaNV.InnerText = maNVBan;
                    elVe.AppendChild(elMaNV);

                    XmlElement elViTriGhe = docVe.CreateElement("viTriGhe");
                    elViTriGhe.InnerText = ghe;
                    elVe.AppendChild(elViTriGhe);

                    XmlElement elGiaVe = docVe.CreateElement("giaVe");
                    elGiaVe.InnerText = giaVeXml;
                    elVe.AppendChild(elGiaVe);

                    XmlElement elNgayBan = docVe.CreateElement("ngayBan");
                    elNgayBan.InnerText = thoiDiemBan;
                    elVe.AppendChild(elNgayBan);

                    docVe.DocumentElement.AppendChild(elVe);
                }

                // BƯỚC 3: KIỂM TRA HỢP LỆ XSD TRÊN BỘ NHỚ TRƯỚC KHI GHI MỘT LẦN XUỐNG ĐĨA
                List<string> loiXsd = XmlHelper.KiemTraXSD(docVe, "Ve.xsd");
                if (loiXsd.Count > 0)
                {
                    throw new XmlSchemaValidationException(
                        "Dữ liệu vé không hợp lệ với Ve.xsd (không có vé nào bị ghi nửa chừng):\n- " +
                        string.Join("\n- ", loiXsd));
                }

                docVe.Save(XmlHelper.LayDuongDan("Ve.xml"));

                // Đồng bộ danh sách vé vừa bán lên SQL Server
                try
                {
                    DatabaseHelper.ThemNhieuVe(dsVeDongBo);
                }
                catch (Exception exSql)
                {
                    MessageBox.Show(
                        "Đã lưu vé vào Ve.xml nhưng chưa đồng bộ tức thời được lên SQL Server:\n" + exSql.Message,
                        "Cảnh báo đồng bộ SQL",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                List<string> loiSauLuu = XmlHelper.ValidateXSD("Ve.xml", "Ve.xsd");
                if (loiSauLuu.Count > 0)
                {
                    MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiSauLuu), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                string duongDanFileVe = string.Empty;
                string? loiXuatHtml = null;
                try
                {
                    duongDanFileVe = BaoCaoHelper.TaoFileVeXemPhimHtml(dsMaVeMoi);
                }
                catch (Exception exXslt)
                {
                    loiXuatHtml = exXslt.Message;
                }

                _dsGheDangChon.Clear();
                VeSoDoGheDong();
                CapNhatThongTinGheVaTien();

                string dongFileVe = !string.IsNullOrEmpty(duongDanFileVe)
                    ? $"File vé: {duongDanFileVe}"
                    : $"File vé: (Lỗi tạo HTML: {loiXuatHtml})";

                MessageBox.Show(
                    $"Đặt vé thành công!\n\n" +
                    $"- Mã vé      : {string.Join(", ", dsMaVeMoi)}\n" +
                    $"- Suất chiếu : {_maSuatHienTai}\n" +
                    $"- Vị trí ghế : {string.Join(", ", danhSachGheMua)}\n" +
                    $"- Tổng tiền  : {DinhDangTien(tongTien)}\n" +
                    $"- Nhân viên  : {maNVBan}\n" +
                    $"- Thời gian  : {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                    dongFileVe,
                    "Bán vé thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (!string.IsNullOrEmpty(duongDanFileVe))
                {
                    try
                    {
                        BaoCaoHelper.MoTrinhDuyet(duongDanFileVe);
                    }
                    catch (Exception exMo)
                    {
                        MessageBox.Show("Không thể tự động mở trình duyệt:\n" + exMo.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu vé (dữ liệu gốc vẫn an toàn, không bị ghi nửa chừng):\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
