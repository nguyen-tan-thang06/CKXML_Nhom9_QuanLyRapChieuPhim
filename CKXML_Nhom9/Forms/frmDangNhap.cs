using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmDangNhap : Form
    {
        private Image? _anhBannerGoc;
        private Bitmap? _anhBannerDaCrop;

        public frmDangNhap()
        {
            InitializeComponent();
            ThemeHelper.BatDoubleBuffered(pnlBannerTrai);
            GanHieuUngVienOInput(txtTenDangNhap, pnlVienTenDangNhap);
            GanHieuUngVienOInput(txtMatKhau, pnlVienMatKhau);
        }

        private void frmDangNhap_Load(object? sender, EventArgs e)
        {
            ThemeHelper.ApDungStyleNutChinh(btnDangNhap);
            ThemeHelper.ApDungStyleNutPhu(btnThoat);

            _anhBannerGoc = ThemeHelper.TaiAnhAnToan("Images/Banners/login_cinema.jpg");
            CapNhatAnhBannerPhuKin();
        }

        private void GanHieuUngVienOInput(TextBox txt, Panel pnlVien)
        {
            pnlVien.Click += (s, e) => txt.Focus();
            txt.Enter += (s, e) => pnlVien.Invalidate();
            txt.Leave += (s, e) => pnlVien.Invalidate();
        }

        private void KhungNhap_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;

            bool dangFocus = false;
            foreach (Control c in pnl.Controls)
            {
                if (c.Focused)
                {
                    dangFocus = true;
                    break;
                }
            }

            Color mauVien = dangFocus ? ThemeHelper.MauNhanChinh : ThemeHelper.MauVien;
            using (Pen pen = new Pen(mauVien, 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }

        private void pnlBannerTrai_Resize(object? sender, EventArgs e)
        {
            CapNhatAnhBannerPhuKin();
        }

        private void CapNhatAnhBannerPhuKin()
        {
            if (_anhBannerGoc == null || pnlBannerTrai.Width <= 0 || pnlBannerTrai.Height <= 0)
                return;

            _anhBannerDaCrop?.Dispose();
            _anhBannerDaCrop = ThemeHelper.VeAnhPhuKin(_anhBannerGoc, pnlBannerTrai.Size);
            pnlBannerTrai.Invalidate();
        }

        private void pnlBannerTrai_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = pnlBannerTrai.ClientRectangle;

            if (_anhBannerDaCrop != null)
            {
                g.DrawImage(_anhBannerDaCrop, 0, 0, rect.Width, rect.Height);
            }
            else
            {
                g.Clear(ThemeHelper.MauSidebar);
            }

            // Lớp phủ đen mờ 45% (alpha = 115 / 255)
            using (SolidBrush lopPhu = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
            {
                g.FillRectangle(lopPhu, rect);
            }

            // Thanh nhấn đỏ rượu vang + tên hệ thống & mô tả ngắn ở góc dưới trái
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int leTrai = 34;
            int viTriDay = rect.Height - 38;

            using (Font fontMoTa = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (Font fontTenHeThong = new Font("Segoe UI", 17F, FontStyle.Bold))
            using (Font fontPhu = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (SolidBrush coTrang = new SolidBrush(Color.White))
            using (SolidBrush coChuMoTa = new SolidBrush(ThemeHelper.MauChuSidebar))
            using (SolidBrush coNhanDo = new SolidBrush(ThemeHelper.MauNhanChinh))
            {
                RectangleF khungMoTa = new RectangleF(leTrai, viTriDay - 44, rect.Width - (leTrai * 2), 44);
                g.DrawString(
                    "Quản lý lịch chiếu, sơ đồ phòng rạp và nghiệp vụ bán vé chuẩn dữ liệu XML.",
                    fontMoTa,
                    coChuMoTa,
                    khungMoTa);

                g.DrawString(
                    "CINEMA XML",
                    fontTenHeThong,
                    coTrang,
                    new PointF(leTrai - 2, viTriDay - 82));

                g.FillRectangle(coNhanDo, leTrai, viTriDay - 104, 36, 4);
                g.DrawString(
                    "BOUTIQUE CINEMA MANAGEMENT",
                    fontPhu,
                    coChuMoTa,
                    new PointF(leTrai + 46, viTriDay - 110));
            }
        }

        private void GiaiPhongAnhBanner()
        {
            _anhBannerDaCrop?.Dispose();
            _anhBannerDaCrop = null;

            _anhBannerGoc?.Dispose();
            _anhBannerGoc = null;
        }

        /// <summary>
        /// Bật/tắt hiển thị ký tự mật khẩu.
        /// </summary>
        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        /// <summary>
        /// Xử lý đăng nhập: kiểm tra thông tin trong TaiKhoan.xml bằng XPath và mật khẩu băm SHA-256.
        /// </summary>
        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                string matKhauBam = XmlHelper.MaHoaMatKhau(matKhau);
                XmlDocument doc = XmlHelper.DocFileXML("TaiKhoan.xml");

                // Dựng XPath an toàn chống XPath Injection
                string xpath = $"//TaiKhoan[tenDangNhap={XmlHelper.XuLyKyTuDacBiet(tenDangNhap)} and matKhau={XmlHelper.XuLyKyTuDacBiet(matKhauBam)}]";
                XmlNode? tkNode = doc.SelectSingleNode(xpath);

                if (tkNode == null)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }

                string maNV = tkNode.SelectSingleNode("maNV")?.InnerText.Trim() ?? string.Empty;
                string quyenStr = tkNode.SelectSingleNode("quyenHan")?.InnerText.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(maNV) || !XmlHelper.KiemTraTrung("NhanVien.xml", "NhanVien", "maNV", maNV))
                {
                    MessageBox.Show(
                        $"Tài khoản '{tenDangNhap}' chưa gắn mã nhân viên hợp lệ trong NhanVien.xml!",
                        "Lỗi dữ liệu tài khoản",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(quyenStr, out int quyenHan) || (quyenHan != 1 && quyenHan != 2))
                {
                    MessageBox.Show(
                        $"Tài khoản '{tenDangNhap}' có quyền hạn không hợp lệ (chỉ chấp nhận 1 = Quản lý hoặc 2 = Nhân viên)!",
                        "Lỗi dữ liệu tài khoản",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // Lưu thông tin vào Session
                Session.TenDangNhap = tenDangNhap;
                Session.MaNV = maNV;
                Session.QuyenHan = quyenHan;

                // Mở trang chủ và ẩn form đăng nhập
                this.Hide();
                using (frmTrangChu trangChu = new frmTrangChu())
                {
                    trangChu.ShowDialog();
                    if (trangChu.DaDangXuat)
                    {
                        // Nếu người dùng chọn Đăng xuất thì xóa mật khẩu và quay lại màn hình đăng nhập
                        Session.DangXuat();
                        txtMatKhau.Clear();
                        chkHienMatKhau.Checked = false;
                        txtMatKhau.UseSystemPasswordChar = true;
                        this.Show();
                        txtTenDangNhap.Focus();
                    }
                    else
                    {
                        // Nếu người dùng đóng cửa sổ Trang chủ bằng nút X hoặc Thoát thì thoát hẳn chương trình
                        Session.DangXuat();
                        this.Close();
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc dữ liệu tài khoản:\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Đóng ứng dụng khi nhấn nút Thoát.
        /// </summary>
        private void btnThoat_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
