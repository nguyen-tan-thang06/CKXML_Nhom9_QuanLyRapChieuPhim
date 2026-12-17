using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace CKXML_Nhom9.Helpers
{
    /// <summary>
    /// Hệ thống giao diện Boutique Cinema Editorial thống nhất cho toàn bộ ứng dụng.
    /// </summary>
    public static class ThemeHelper
    {
        // =========================================================
        // 1. BẢNG MÀU KHÓA CỨNG (BOUTIQUE CINEMA EDITORIAL PALETTE)
        // =========================================================

        /// <summary>Nền cửa sổ chính (Canvas): #F7F5F0 (Trắng kem ấm)</summary>
        public static readonly Color MauNenChinh = Color.FromArgb(247, 245, 240);

        /// <summary>Bề mặt thẻ / Panel nội dung: #FFFFFF (Trắng tinh)</summary>
        public static readonly Color MauNenThe = Color.FromArgb(255, 255, 255);

        /// <summary>Nền Sidebar điều hướng: #1C1917 (Đen than trầm)</summary>
        public static readonly Color MauSidebar = Color.FromArgb(28, 25, 23);

        /// <summary>Chữ trên Sidebar: #E7E5E4</summary>
        public static readonly Color MauChuSidebar = Color.FromArgb(231, 229, 228);

        /// <summary>Mục đang chọn / hover trên Sidebar: #292524</summary>
        public static readonly Color MauSidebarChon = Color.FromArgb(41, 37, 36);

        /// <summary>Chữ chính toàn hệ thống: #1C1917</summary>
        public static readonly Color MauChuChinh = Color.FromArgb(28, 25, 23);

        /// <summary>Chữ phụ / nhãn nhỏ: #57534E</summary>
        public static readonly Color MauChuPhu = Color.FromArgb(87, 83, 78);

        /// <summary>Đường kẻ / Viền mảnh 1px: #E5E2DC</summary>
        public static readonly Color MauVien = Color.FromArgb(229, 226, 220);

        /// <summary>Viền nút phụ 1px: #D6D3CD</summary>
        public static readonly Color MauVienNutPhu = Color.FromArgb(214, 211, 205);

        /// <summary>Màu nhấn chính duy nhất (Đỏ rượu vang): #B91C1C</summary>
        public static readonly Color MauNhanChinh = Color.FromArgb(185, 28, 28);

        /// <summary>Màu nhấn chính khi hover/nhấn: #991B1B</summary>
        public static readonly Color MauNhanChinhHover = Color.FromArgb(153, 27, 27);

        /// <summary>Màu nhấn phụ tiết chế (Vàng hổ phách cho doanh thu / badge): #D97706</summary>
        public static readonly Color MauNhanPhu = Color.FromArgb(217, 119, 6);

        /// <summary>Trạng thái thành công / ghế trống sẵn sàng (Xanh rêu): #15803D</summary>
        public static readonly Color MauThanhCong = Color.FromArgb(21, 128, 61);

        /// <summary>Nền ghế đã bán / vô hiệu hóa: #E7E5E4</summary>
        public static readonly Color MauVoHieuHoaNen = Color.FromArgb(231, 229, 228);

        /// <summary>Chữ ghế đã bán / vô hiệu hóa: #A8A29E</summary>
        public static readonly Color MauVoHieuHoaChu = Color.FromArgb(168, 162, 158);

        /// <summary>Nền tiêu đề bảng DataGridView: #F2EFE9</summary>
        public static readonly Color MauGridHeaderNen = Color.FromArgb(242, 239, 233);

        /// <summary>Nền dòng đang chọn trên DataGridView: #FEF2F2</summary>
        public static readonly Color MauGridChonNen = Color.FromArgb(254, 242, 242);

        /// <summary>Chữ dòng đang chọn trên DataGridView: #991B1B</summary>
        public static readonly Color MauGridChonChu = Color.FromArgb(153, 27, 27);

        /// <summary>Nền ảnh dự phòng tối giản: #EFECE6</summary>
        public static readonly Color MauNenPlaceholder = Color.FromArgb(239, 236, 230);

        // =========================================================
        // 2. HỆ THỐNG FONT CHỮ (TYPOGRAPHY)
        // =========================================================

        public const string TenFontChinh = "Segoe UI";
        public const string TenFontMaSo = "Consolas";

        /// <summary>Tiêu đề màn hình lớn: 18pt Bold</summary>
        public static readonly Font FontTieuDeLon = new Font(TenFontChinh, 18F, FontStyle.Bold);

        /// <summary>Tiêu đề màn hình chuẩn: 16pt Bold</summary>
        public static readonly Font FontTieuDeManHinh = new Font(TenFontChinh, 16F, FontStyle.Bold);

        /// <summary>Tiêu đề khối / Card: 11.5pt Bold</summary>
        public static readonly Font FontTieuDeKhoi = new Font(TenFontChinh, 11.5F, FontStyle.Bold);

        /// <summary>Nhãn đậm / Nút bấm / Header bảng: 9.75pt Bold</summary>
        public static readonly Font FontNhanDam = new Font(TenFontChinh, 9.75F, FontStyle.Bold);

        /// <summary>Nội dung / Ô nhập liệu / Dữ liệu bảng: 9.75pt Regular</summary>
        public static readonly Font FontNoiDung = new Font(TenFontChinh, 9.75F, FontStyle.Regular);

        /// <summary>Nhãn phụ / Chú thích nhỏ: 8.75pt Regular</summary>
        public static readonly Font FontChuPhu = new Font(TenFontChinh, 8.75F, FontStyle.Regular);

        /// <summary>Mã vé / Mã phim / Số liệu tiền tệ: Consolas 10pt Bold</summary>
        public static readonly Font FontMaSo = new Font(TenFontMaSo, 10F, FontStyle.Bold);

        /// <summary>Số liệu KPI trang chủ: 18pt Bold</summary>
        public static readonly Font FontSoLieuKpi = new Font(TenFontChinh, 18F, FontStyle.Bold);

        // =========================================================
        // 3. CÁC HÀM ÁP DỤNG PHONG CÁCH CHUẨN
        // =========================================================

        /// <summary>
        /// Áp dụng nền trắng kem ấm #F7F5F0, chữ chính #1C1917 và font Segoe UI cho Form.
        /// </summary>
        public static void ApDungStyleForm(Form f)
        {
            if (f == null) return;

            f.BackColor = MauNenChinh;
            f.ForeColor = MauChuChinh;
            f.Font = FontNoiDung;
        }

        /// <summary>
        /// Chuẩn hóa DataGridView theo phong cách Boutique Cinema Editorial:
        /// Tắt lưới dọc, ẩn cột đầu dòng, chiều cao dòng 38px, header 44px không xuống dòng, dòng chọn #FEF2F2 chữ #991B1B.
        /// </summary>
        public static void ApDungStyleGrid(DataGridView dgv)
        {
            if (dgv == null) return;

            BatDoubleBuffered(dgv);

            dgv.BackgroundColor = MauNenThe;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = MauVien;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.RowTemplate.Height = 38;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 44;

            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauGridHeaderNen;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = MauChuChinh;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauGridHeaderNen;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = MauChuChinh;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontNhanDam;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.DefaultCellStyle.BackColor = MauNenThe;
            dgv.DefaultCellStyle.ForeColor = MauChuChinh;
            dgv.DefaultCellStyle.SelectionBackColor = MauGridChonNen;
            dgv.DefaultCellStyle.SelectionForeColor = MauGridChonChu;
            dgv.DefaultCellStyle.Font = FontNoiDung;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = MauNenThe;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = MauChuChinh;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = MauGridChonNen;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = MauGridChonChu;

            dgv.Resize -= Dgv_ResizeCapNhatThanhCuonNgang;
            dgv.Resize += Dgv_ResizeCapNhatThanhCuonNgang;
        }

        /// <summary>
        /// Đảm bảo mọi tiêu đề cột hiển thị trọn vẹn trên 1 dòng (không bị cắt chữ hoặc dấu ...).
        /// Tự động bật cuộn ngang nếu tổng MinimumWidth vượt chiều rộng bảng.
        /// </summary>
        public static void DamBaoRongTieuDeCot(DataGridView? dgv)
        {
            if (dgv == null || dgv.Columns.Count == 0) return;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 44;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            Font fontHeader = dgv.ColumnHeadersDefaultCellStyle.Font ?? FontNhanDam;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;

                col.HeaderCell.Style.WrapMode = DataGridViewTriState.False;

                string tieuDe = col.HeaderText ?? string.Empty;
                int rongChu = TextRenderer.MeasureText(
                    tieuDe,
                    fontHeader,
                    new Size(int.MaxValue, 44),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;

                int duPhongMuiTenSapXep = col.SortMode != DataGridViewColumnSortMode.NotSortable ? 24 : 8;
                int minCanThiet = rongChu + 18 + duPhongMuiTenSapXep;

                if (col.MinimumWidth < minCanThiet)
                {
                    col.MinimumWidth = minCanThiet;
                }
            }

            CapNhatCheDoCoGianCot(dgv);
        }

        private static void Dgv_ResizeCapNhatThanhCuonNgang(object? sender, EventArgs e)
        {
            if (sender is DataGridView dgv && dgv.Columns.Count > 0)
            {
                CapNhatCheDoCoGianCot(dgv);
            }
        }

        private static void CapNhatCheDoCoGianCot(DataGridView dgv)
        {
            int tongMin = 0;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Visible)
                {
                    tongMin += col.MinimumWidth;
                }
            }

            int truThanhCuonDoc = 0;
            foreach (Control ctrl in dgv.Controls)
            {
                if (ctrl is VScrollBar vsb && vsb.Visible)
                {
                    truThanhCuonDoc = SystemInformation.VerticalScrollBarWidth;
                    break;
                }
            }

            int rongKhaDung = dgv.ClientSize.Width - truThanhCuonDoc;

            if (rongKhaDung > 0 && tongMin > rongKhaDung)
            {
                bool vuaChuyenSangNone = dgv.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.None;
                if (vuaChuyenSangNone)
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                }
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col.Visible && (vuaChuyenSangNone || col.Width < col.MinimumWidth))
                    {
                        col.Width = col.MinimumWidth;
                    }
                }
            }
            else
            {
                if (dgv.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill)
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }

        /// <summary>
        /// Nút hành động chính (Lưu, Bán vé, Đăng nhập): nền đỏ rượu vang #B91C1C, hover #991B1B, chữ trắng.
        /// </summary>
        public static void ApDungStyleNutChinh(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = MauNhanChinhHover;
            btn.FlatAppearance.MouseDownBackColor = MauNhanChinhHover;
            btn.BackColor = MauNhanChinh;
            btn.ForeColor = MauNenThe;
            btn.Font = FontNhanDam;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        /// <summary>
        /// Nút phụ (Làm mới, Hủy, Xem, Chọn ảnh): nền trắng #FFFFFF, viền 1px #D6D3CD, chữ #1C1917.
        /// </summary>
        public static void ApDungStyleNutPhu(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = MauVienNutPhu;
            btn.FlatAppearance.MouseOverBackColor = MauNenChinh;
            btn.FlatAppearance.MouseDownBackColor = MauGridHeaderNen;
            btn.BackColor = MauNenThe;
            btn.ForeColor = MauChuChinh;
            btn.Font = FontNhanDam;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        /// <summary>
        /// Nút cảnh báo / xóa: nền đỏ nhạt #FEF2F2, viền 1px #B91C1C, chữ #991B1B.
        /// </summary>
        public static void ApDungStyleNutNguyHiem(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = MauNhanChinh;
            btn.FlatAppearance.MouseOverBackColor = MauNhanChinh;
            btn.FlatAppearance.MouseDownBackColor = MauNhanChinhHover;
            btn.BackColor = MauGridChonNen;
            btn.ForeColor = MauGridChonChu;
            btn.Font = FontNhanDam;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter -= NutNguyHiem_MouseEnter;
            btn.MouseLeave -= NutNguyHiem_MouseLeave;
            btn.MouseEnter += NutNguyHiem_MouseEnter;
            btn.MouseLeave += NutNguyHiem_MouseLeave;
        }

        private static void NutNguyHiem_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button b)
                b.ForeColor = MauNenThe;
        }

        private static void NutNguyHiem_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button b)
                b.ForeColor = MauGridChonChu;
        }

        /// <summary>
        /// Bật DoubleBuffered cho Control (Panel, FlowLayoutPanel, DataGridView) chống nhấp nháy.
        /// </summary>
        public static void BatDoubleBuffered(Control? ctrl)
        {
            if (ctrl == null) return;
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?
                .SetValue(ctrl, true, null);
        }

        // =========================================================
        // 4. XỬ LÝ HÌNH ẢNH AN TOÀN (KHÔNG KHÓA FILE TRÊN ĐĨA)
        // =========================================================

        private const string DuongDanPlaceholder = "Images/Placeholders/no_poster.png";

        /// <summary>
        /// Chuyển đường dẫn tương đối thành đường dẫn tuyệt đối dựa trên Application.StartupPath.
        /// </summary>
        public static string LayDuongDanAnh(string? duongDanTuongDoi)
        {
            if (string.IsNullOrWhiteSpace(duongDanTuongDoi))
                return string.Empty;

            string chuanHoa = duongDanTuongDoi.Trim().Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(chuanHoa))
                return chuanHoa;

            return Path.Combine(Application.StartupPath, chuanHoa);
        }

        /// <summary>
        /// Đọc ảnh qua MemoryStream để không khóa file trên đĩa; tự động fallback về Images/Placeholders/no_poster.png.
        /// </summary>
        public static Image TaiAnhAnToan(string duongDanTuongDoi)
        {
            Image? anh = DocAnhKhongKhoaFile(LayDuongDanAnh(duongDanTuongDoi));
            if (anh != null)
                return anh;

            Image? anhDuPhong = DocAnhKhongKhoaFile(LayDuongDanAnh(DuongDanPlaceholder));
            if (anhDuPhong != null)
                return anhDuPhong;

            return TaoAnhDuPhongTrongBoNho();
        }

        private static Image? DocAnhKhongKhoaFile(string duongDanDayDu)
        {
            if (string.IsNullOrWhiteSpace(duongDanDayDu) || !File.Exists(duongDanDayDu))
                return null;

            try
            {
                byte[] duLieu = File.ReadAllBytes(duongDanDayDu);
                using (MemoryStream ms = new MemoryStream(duLieu))
                using (Image anhTam = Image.FromStream(ms))
                {
                    return new Bitmap(anhTam);
                }
            }
            catch
            {
                return null;
            }
        }

        private static Bitmap TaoAnhDuPhongTrongBoNho()
        {
            Bitmap bmp = new Bitmap(300, 450);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(MauNenPlaceholder);
                using (Pen pen = new Pen(MauVien, 1F))
                {
                    g.DrawRectangle(pen, 16, 16, bmp.Width - 32, bmp.Height - 32);
                }
                using (SolidBrush brush = new SolidBrush(MauChuPhu))
                using (StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString("NO POSTER", FontNhanDam, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                }
            }
            return bmp;
        }

        /// <summary>
        /// Cắt và vẽ ảnh theo tỷ lệ center-cover phủ kín kích thước đích mà không làm méo ảnh.
        /// </summary>
        public static Bitmap VeAnhPhuKin(Image img, Size targetSize)
        {
            int width = Math.Max(1, targetSize.Width);
            int height = Math.Max(1, targetSize.Height);
            Bitmap ketQua = new Bitmap(width, height);

            if (img == null || img.Width <= 0 || img.Height <= 0)
            {
                using (Graphics gEmpty = Graphics.FromImage(ketQua))
                {
                    gEmpty.Clear(MauSidebar);
                }
                return ketQua;
            }

            float tiLeRong = (float)width / img.Width;
            float tiLeCao = (float)height / img.Height;
            float tiLe = Math.Max(tiLeRong, tiLeCao);

            float rongVe = img.Width * tiLe;
            float caoVe = img.Height * tiLe;
            float viTriX = (width - rongVe) / 2F;
            float viTriY = (height - caoVe) / 2F;

            using (Graphics g = Graphics.FromImage(ketQua))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.DrawImage(img, viTriX, viTriY, rongVe, caoVe);
            }

            return ketQua;
        }
    }
}

