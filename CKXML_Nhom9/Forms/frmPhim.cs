using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmPhim : Form
    {
        private const string TEN_FILE_XML = "Phim.xml";
        private const string TEN_FILE_XSD = "Phim.xsd";
        private const string TEN_THE = "Phim";

        public frmPhim()
        {
            InitializeComponent();
        }

        private void frmPhim_Load(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng Quản lý phim (chỉ dành cho Quản lý)!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleGrid(dgvPhim);

            ThemeHelper.ApDungStyleNutChinh(btnThem);
            ThemeHelper.ApDungStyleNutPhu(btnSua);
            ThemeHelper.ApDungStyleNutNguyHiem(btnXoa);
            ThemeHelper.ApDungStyleNutPhu(btnLamMoi);
            ThemeHelper.ApDungStyleNutPhu(btnDong);

            ThemeHelper.ApDungStyleNutPhu(btnTimKiem);
            ThemeHelper.ApDungStyleNutPhu(btnHienTatCa);
            ThemeHelper.ApDungStyleNutPhu(btnChonAnh);

            cbbTieuChiTim.SelectedIndex = 0;
            TaiDanhSachPhim();
            LamMoiO();
        }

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

        // Tải danh sách phim từ XML
        private void TaiDanhSachPhim()
        {
            try
            {
                DataTable dt = XmlHelper.DocDuLieu(TEN_FILE_XML);
                GanDataTableLenLuoi(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phim:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gán DataTable vào lưới
        private void GanDataTableLenLuoi(DataTable dt)
        {
            dgvPhim.DataSource = dt;

            if (dgvPhim.Columns.Contains("maPhim"))
            {
                dgvPhim.Columns["maPhim"]!.HeaderText = "Mã phim";
                dgvPhim.Columns["maPhim"]!.MinimumWidth = 92;
                dgvPhim.Columns["maPhim"]!.FillWeight = 92;
                dgvPhim.Columns["maPhim"]!.DefaultCellStyle.Font = ThemeHelper.FontMaSo;
            }
            if (dgvPhim.Columns.Contains("tenPhim"))
            {
                dgvPhim.Columns["tenPhim"]!.HeaderText = "Tên bộ phim";
                dgvPhim.Columns["tenPhim"]!.MinimumWidth = 175;
                dgvPhim.Columns["tenPhim"]!.FillWeight = 175;
            }
            if (dgvPhim.Columns.Contains("theLoai"))
            {
                dgvPhim.Columns["theLoai"]!.HeaderText = "Thể loại";
                dgvPhim.Columns["theLoai"]!.MinimumWidth = 130;
                dgvPhim.Columns["theLoai"]!.FillWeight = 130;
            }
            if (dgvPhim.Columns.Contains("thoiLuong"))
            {
                dgvPhim.Columns["thoiLuong"]!.HeaderText = "Thời lượng (phút)";
                dgvPhim.Columns["thoiLuong"]!.MinimumWidth = 140;
                dgvPhim.Columns["thoiLuong"]!.FillWeight = 140;
                dgvPhim.Columns["thoiLuong"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPhim.Columns["thoiLuong"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhim.Columns.Contains("daoDien"))
            {
                dgvPhim.Columns["daoDien"]!.HeaderText = "Đạo diễn";
                dgvPhim.Columns["daoDien"]!.MinimumWidth = 125;
                dgvPhim.Columns["daoDien"]!.FillWeight = 125;
            }
            if (dgvPhim.Columns.Contains("apPhich"))
            {
                dgvPhim.Columns["apPhich"]!.HeaderText = "Áp phích";
                dgvPhim.Columns["apPhich"]!.MinimumWidth = 140;
                dgvPhim.Columns["apPhich"]!.FillWeight = 140;
            }

            ThemeHelper.DamBaoRongTieuDeCot(dgvPhim);
        }

        // Xóa trắng các ô và sinh mã mới
        private void LamMoiO()
        {
            try
            {
                txtMaPhim.Text = XmlHelper.TaoMaTuDong("P", TEN_FILE_XML, "maPhim");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sinh mã phim tự động:\n" + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPhim.Text = "P001";
            }

            txtTenPhim.Clear();
            txtTheLoai.Clear();
            txtThoiLuong.Clear();
            txtDaoDien.Clear();
            txtApPhich.Clear();
            HienThiAnhApPhich(string.Empty);
            dgvPhim.ClearSelection();
            txtTenPhim.Focus();
        }

        // Hiển thị ảnh áp phích qua ThemeHelper.TaiAnhAnToan (MemoryStream, tự fallback no_poster.png)
        private void HienThiAnhApPhich(string duongDanAnh)
        {
            if (picApPhich.Image != null)
            {
                Image oldImg = picApPhich.Image;
                picApPhich.Image = null;
                oldImg.Dispose();
            }

            picApPhich.Image = ThemeHelper.TaiAnhAnToan(duongDanAnh);
        }

        private void txtApPhich_Leave(object? sender, EventArgs e)
        {
            HienThiAnhApPhich(txtApPhich.Text);
        }

        // Chọn ảnh, tự động copy vào Images/Posters/ và lưu đường dẫn tương đối vào <apPhich>
        private void btnChonAnh_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh áp phích phim";
                ofd.Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp|Tất cả các tệp (*.*)|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        string thuMucPosters = Path.Combine(Application.StartupPath, "Images", "Posters");
                        Directory.CreateDirectory(thuMucPosters);

                        string maPhim = txtMaPhim.Text.Trim();
                        string duoiFile = Path.GetExtension(ofd.FileName);
                        if (string.IsNullOrWhiteSpace(duoiFile))
                            duoiFile = ".jpg";

                        string tenFileDich = !string.IsNullOrWhiteSpace(maPhim)
                            ? $"{maPhim}{duoiFile.ToLowerInvariant()}"
                            : Path.GetFileName(ofd.FileName);

                        string duongDanDich = Path.Combine(thuMucPosters, tenFileDich);

                        if (!string.Equals(Path.GetFullPath(ofd.FileName), Path.GetFullPath(duongDanDich), StringComparison.OrdinalIgnoreCase))
                        {
                            File.Copy(ofd.FileName, duongDanDich, true);
                        }

                        // Đồng bộ thêm về thư mục Images/Posters của mã nguồn nếu đang chạy từ bin/Debug/...
                        try
                        {
                            string thuMucNguon = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "..", "Images", "Posters"));
                            if (Directory.Exists(thuMucNguon))
                            {
                                string dichNguon = Path.Combine(thuMucNguon, tenFileDich);
                                if (!string.Equals(Path.GetFullPath(ofd.FileName), dichNguon, StringComparison.OrdinalIgnoreCase))
                                {
                                    File.Copy(ofd.FileName, dichNguon, true);
                                }
                            }
                        }
                        catch
                        {
                            // Bỏ qua nếu đang chạy bản đóng gói độc lập ngoài thư mục mã nguồn
                        }

                        txtApPhich.Text = "Images/Posters/" + tenFileDich;
                        HienThiAnhApPhich(txtApPhich.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể sao chép file ảnh:\n" + ex.Message, "Lỗi chọn ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // Click vào dòng để đổ dữ liệu lên ô nhập
        private void dgvPhim_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPhim.Rows.Count)
                return;

            DataGridViewRow row = dgvPhim.Rows[e.RowIndex];
            txtMaPhim.Text = row.Cells["maPhim"]?.Value?.ToString() ?? string.Empty;
            txtTenPhim.Text = row.Cells["tenPhim"]?.Value?.ToString() ?? string.Empty;
            txtTheLoai.Text = row.Cells["theLoai"]?.Value?.ToString() ?? string.Empty;
            txtThoiLuong.Text = row.Cells["thoiLuong"]?.Value?.ToString() ?? string.Empty;
            txtDaoDien.Text = row.Cells["daoDien"]?.Value?.ToString() ?? string.Empty;
            txtApPhich.Text = row.Cells["apPhich"]?.Value?.ToString() ?? string.Empty;

            HienThiAnhApPhich(txtApPhich.Text);
        }

        // Kiểm tra dữ liệu hợp lệ
        private bool KiemTraHopLe(out int thoiLuong)
        {
            thoiLuong = 0;

            if (string.IsNullOrWhiteSpace(txtTenPhim.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bộ phim!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhim.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTheLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập thể loại phim!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTheLoai.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtThoiLuong.Text) || !int.TryParse(txtThoiLuong.Text.Trim(), out thoiLuong) || thoiLuong <= 0)
            {
                MessageBox.Show("Thời lượng phim phải là số nguyên lớn hơn 0 (đơn vị: phút)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtThoiLuong.SelectAll();
                txtThoiLuong.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDaoDien.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đạo diễn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDaoDien.Focus();
                return false;
            }

            return true;
        }

        // Thêm phim mới
        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhim = txtMaPhim.Text.Trim();
                if (string.IsNullOrEmpty(maPhim))
                {
                    maPhim = XmlHelper.TaoMaTuDong("P", TEN_FILE_XML, "maPhim");
                    txtMaPhim.Text = maPhim;
                }

                if (XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhim", maPhim))
                {
                    string maMoi = XmlHelper.TaoMaTuDong("P", TEN_FILE_XML, "maPhim");
                    DialogResult dr = MessageBox.Show(
                        $"Mã phim '{maPhim}' đã tồn tại trong danh sách!\nBạn có muốn tự động chuyển sang mã mới '{maMoi}' để thêm bộ phim này không?",
                        "Trùng mã phim",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        maPhim = maMoi;
                        txtMaPhim.Text = maPhim;
                    }
                    else
                    {
                        return;
                    }
                }

                if (!KiemTraHopLe(out int thoiLuong))
                    return;

                Dictionary<string, string> duLieu = new Dictionary<string, string>
                {
                    { "maPhim", maPhim },
                    { "tenPhim", txtTenPhim.Text.Trim() },
                    { "theLoai", txtTheLoai.Text.Trim() },
                    { "thoiLuong", thoiLuong.ToString() },
                    { "daoDien", txtDaoDien.Text.Trim() },
                    { "apPhich", txtApPhich.Text.Trim() }
                };

                XmlHelper.Them(TEN_FILE_XML, TEN_THE, duLieu);

                List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                if (loiXsd.Count > 0)
                {
                    MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show($"Đã thêm thành công bộ phim '{txtTenPhim.Text.Trim()}' (Mã: {maPhim})!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhim();
                LamMoiO();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phim mới:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cập nhật phim đang chọn
        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhim = txtMaPhim.Text.Trim();
                if (string.IsNullOrEmpty(maPhim) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhim", maPhim))
                {
                    MessageBox.Show("Vui lòng chọn một bộ phim có sẵn trên bảng danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!KiemTraHopLe(out int thoiLuong))
                    return;

                Dictionary<string, string> duLieuMoi = new Dictionary<string, string>
                {
                    { "tenPhim", txtTenPhim.Text.Trim() },
                    { "theLoai", txtTheLoai.Text.Trim() },
                    { "thoiLuong", thoiLuong.ToString() },
                    { "daoDien", txtDaoDien.Text.Trim() },
                    { "apPhich", txtApPhich.Text.Trim() }
                };

                bool ketQua = XmlHelper.Sua(TEN_FILE_XML, TEN_THE, "maPhim", maPhim, duLieuMoi);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã cập nhật thông tin bộ phim '{maPhim}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhim();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật bộ phim:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa phim (không cho xóa nếu có suất chiếu)
        private void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhim = txtMaPhim.Text.Trim();
                if (string.IsNullOrEmpty(maPhim) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhim", maPhim))
                {
                    MessageBox.Show("Vui lòng chọn một bộ phim trên bảng danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string xpathSuatChieu = $"//SuatChieu[maPhim={XmlHelper.XuLyKyTuDacBiet(maPhim)}]";
                if (XmlHelper.KiemTraTonTai("SuatChieu.xml", xpathSuatChieu))
                {
                    MessageBox.Show(
                        $"Không thể xóa bộ phim '{txtTenPhim.Text.Trim()}' (Mã: {maPhim}) vì đang có suất chiếu tham chiếu tới phim này trong SuatChieu.xml!",
                        "Từ chối xóa do ràng buộc dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa bộ phim '{txtTenPhim.Text.Trim()}' (Mã: {maPhim}) không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes)
                    return;

                bool ketQua = XmlHelper.Xoa(TEN_FILE_XML, TEN_THE, "maPhim", maPhim);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã xóa bộ phim '{maPhim}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhim();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa bộ phim:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiO();
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        // Tìm kiếm phim theo tiêu chí
        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(tuKhoa))
                {
                    TaiDanhSachPhim();
                    return;
                }

                string tieuChi = cbbTieuChiTim.SelectedItem?.ToString() ?? "Tất cả";
                string xpath;

                switch (tieuChi)
                {
                    case "Mã phim":
                        xpath = $"//Phim[{XmlHelper.TaoBieuThucTimKiem("maPhim", tuKhoa)}]";
                        break;
                    case "Tên phim":
                        xpath = $"//Phim[{XmlHelper.TaoBieuThucTimKiem("tenPhim", tuKhoa)}]";
                        break;
                    case "Thể loại":
                        xpath = $"//Phim[{XmlHelper.TaoBieuThucTimKiem("theLoai", tuKhoa)}]";
                        break;
                    case "Đạo diễn":
                        xpath = $"//Phim[{XmlHelper.TaoBieuThucTimKiem("daoDien", tuKhoa)}]";
                        break;
                    default:
                        xpath = $"//Phim[{XmlHelper.TaoBieuThucTimKiem("maPhim", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("tenPhim", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("theLoai", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("daoDien", tuKhoa)}]";
                        break;
                }

                DataTable dtKetQua = XmlHelper.TimKiem(TEN_FILE_XML, xpath);
                GanDataTableLenLuoi(dtKetQua);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm phim bằng XPath:\n" + ex.Message, "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem_Click(sender, e);
            }
        }

        private void btnHienTatCa_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cbbTieuChiTim.SelectedIndex = 0;
            TaiDanhSachPhim();
        }
    }
}
