using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmPhongChieu : Form
    {
        private const string TEN_FILE_XML = "PhongChieu.xml";
        private const string TEN_FILE_XSD = "PhongChieu.xsd";
        private const string TEN_THE = "PhongChieu";

        public frmPhongChieu()
        {
            InitializeComponent();
        }

        private void frmPhongChieu_Load(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng Quản lý phòng chiếu (chỉ dành cho Quản lý)!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleGrid(dgvPhongChieu);

            ThemeHelper.ApDungStyleNutChinh(btnThem);
            ThemeHelper.ApDungStyleNutPhu(btnSua);
            ThemeHelper.ApDungStyleNutNguyHiem(btnXoa);
            ThemeHelper.ApDungStyleNutPhu(btnLamMoi);
            ThemeHelper.ApDungStyleNutPhu(btnDong);
            ThemeHelper.ApDungStyleNutPhu(btnTimKiem);
            ThemeHelper.ApDungStyleNutPhu(btnHienTatCa);

            cbbTieuChiTim.SelectedIndex = 0;
            TaiDanhSachPhongChieu();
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

        // Tải danh sách phòng chiếu
        private void TaiDanhSachPhongChieu()
        {
            try
            {
                DataTable dt = XmlHelper.DocDuLieu(TEN_FILE_XML);
                GanDataTableLenLuoi(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phòng chiếu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gán DataTable vào lưới
        private void GanDataTableLenLuoi(DataTable dt)
        {
            dgvPhongChieu.DataSource = dt;

            if (dgvPhongChieu.Columns.Contains("maPhong"))
            {
                dgvPhongChieu.Columns["maPhong"]!.HeaderText = "Mã phòng";
                dgvPhongChieu.Columns["maPhong"]!.MinimumWidth = 95;
                dgvPhongChieu.Columns["maPhong"]!.FillWeight = 95;
                dgvPhongChieu.Columns["maPhong"]!.DefaultCellStyle.Font = ThemeHelper.FontMaSo;
            }
            if (dgvPhongChieu.Columns.Contains("tenPhong"))
            {
                dgvPhongChieu.Columns["tenPhong"]!.HeaderText = "Tên phòng chiếu";
                dgvPhongChieu.Columns["tenPhong"]!.MinimumWidth = 200;
                dgvPhongChieu.Columns["tenPhong"]!.FillWeight = 200;
            }
            if (dgvPhongChieu.Columns.Contains("soHang"))
            {
                dgvPhongChieu.Columns["soHang"]!.HeaderText = "Số hàng ghế (A-Z)";
                dgvPhongChieu.Columns["soHang"]!.MinimumWidth = 150;
                dgvPhongChieu.Columns["soHang"]!.FillWeight = 140;
                dgvPhongChieu.Columns["soHang"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPhongChieu.Columns["soHang"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhongChieu.Columns.Contains("soCot"))
            {
                dgvPhongChieu.Columns["soCot"]!.HeaderText = "Số cột ghế (1-30)";
                dgvPhongChieu.Columns["soCot"]!.MinimumWidth = 145;
                dgvPhongChieu.Columns["soCot"]!.FillWeight = 140;
                dgvPhongChieu.Columns["soCot"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPhongChieu.Columns["soCot"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhongChieu.Columns.Contains("tongSoGhe"))
            {
                dgvPhongChieu.Columns["tongSoGhe"]!.HeaderText = "Tổng số ghế";
                dgvPhongChieu.Columns["tongSoGhe"]!.MinimumWidth = 120;
                dgvPhongChieu.Columns["tongSoGhe"]!.FillWeight = 120;
                dgvPhongChieu.Columns["tongSoGhe"]!.DefaultCellStyle.Font = ThemeHelper.FontMaSo;
                dgvPhongChieu.Columns["tongSoGhe"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPhongChieu.Columns["tongSoGhe"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            ThemeHelper.DamBaoRongTieuDeCot(dgvPhongChieu);
        }

        // Xóa trắng và sinh mã phòng mới
        private void LamMoiO()
        {
            try
            {
                txtMaPhong.Text = XmlHelper.TaoMaTuDong("PC", TEN_FILE_XML, "maPhong", 2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sinh mã phòng tự động:\n" + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPhong.Text = "PC01";
            }

            txtTenPhong.Clear();
            txtSoHang.Clear();
            txtSoCot.Clear();
            txtTongSoGhe.Text = "0";
            dgvPhongChieu.ClearSelection();
            txtTenPhong.Focus();
        }

        // Tự động tính tổng ghế = hàng x cột
        private void txtSoHangSoCot_TextChanged(object? sender, EventArgs e)
        {
            if (int.TryParse(txtSoHang.Text.Trim(), out int soHang) &&
                int.TryParse(txtSoCot.Text.Trim(), out int soCot) &&
                soHang >= 1 && soHang <= 26 &&
                soCot >= 1 && soCot <= 30)
            {
                txtTongSoGhe.Text = (soHang * soCot).ToString();
            }
            else
            {
                txtTongSoGhe.Text = "0";
            }
        }

        private void dgvPhongChieu_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPhongChieu.Rows.Count)
                return;

            DataGridViewRow row = dgvPhongChieu.Rows[e.RowIndex];
            txtMaPhong.Text = row.Cells["maPhong"]?.Value?.ToString() ?? string.Empty;
            txtTenPhong.Text = row.Cells["tenPhong"]?.Value?.ToString() ?? string.Empty;
            txtSoHang.Text = row.Cells["soHang"]?.Value?.ToString() ?? string.Empty;
            txtSoCot.Text = row.Cells["soCot"]?.Value?.ToString() ?? string.Empty;
            txtTongSoGhe.Text = row.Cells["tongSoGhe"]?.Value?.ToString() ?? "0";
        }

        // Kiểm tra dữ liệu hợp lệ
        private bool KiemTraHopLe(out int soHang, out int soCot, out int tongSoGhe)
        {
            soHang = 0;
            soCot = 0;
            tongSoGhe = 0;

            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng chiếu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return false;
            }

            if (!int.TryParse(txtSoHang.Text.Trim(), out soHang) || soHang < 1 || soHang > 26)
            {
                MessageBox.Show("Số hàng ghế phải là số nguyên từ 1 đến 26 (tương ứng hàng A đến Z)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoHang.SelectAll();
                txtSoHang.Focus();
                return false;
            }

            if (!int.TryParse(txtSoCot.Text.Trim(), out soCot) || soCot < 1 || soCot > 30)
            {
                MessageBox.Show("Số cột ghế phải là số nguyên từ 1 đến 30!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoCot.SelectAll();
                txtSoCot.Focus();
                return false;
            }

            tongSoGhe = soHang * soCot;
            txtTongSoGhe.Text = tongSoGhe.ToString();
            return true;
        }

        // Kiểm tra phòng có suất chiếu đã bán vé chưa
        private bool PhongDaCoSuatChieuBanVe(string maPhong, out string maSuatDaBan)
        {
            maSuatDaBan = string.Empty;
            XmlDocument docSuat = XmlHelper.DocFileXML("SuatChieu.xml");
            XmlNodeList? dsSuat = docSuat.SelectNodes($"//SuatChieu[maPhong={XmlHelper.XuLyKyTuDacBiet(maPhong)}]");
            if (dsSuat == null || dsSuat.Count == 0)
                return false;

            foreach (XmlNode suat in dsSuat)
            {
                string maSuat = suat.SelectSingleNode("maSuat")?.InnerText.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(maSuat))
                {
                    if (XmlHelper.KiemTraTonTai("Ve.xml", $"//Ve[maSuat={XmlHelper.XuLyKyTuDacBiet(maSuat)}]"))
                    {
                        maSuatDaBan = maSuat;
                        return true;
                    }
                }
            }
            return false;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhong = txtMaPhong.Text.Trim();
                if (string.IsNullOrEmpty(maPhong))
                {
                    maPhong = XmlHelper.TaoMaTuDong("PC", TEN_FILE_XML, "maPhong", 2);
                    txtMaPhong.Text = maPhong;
                }

                if (XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhong", maPhong))
                {
                    string maMoi = XmlHelper.TaoMaTuDong("PC", TEN_FILE_XML, "maPhong", 2);
                    DialogResult dr = MessageBox.Show(
                        $"Mã phòng '{maPhong}' đã tồn tại!\nBạn có muốn tự động chuyển sang mã mới '{maMoi}' để thêm phòng mới không?",
                        "Trùng mã phòng",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        maPhong = maMoi;
                        txtMaPhong.Text = maPhong;
                    }
                    else
                    {
                        return;
                    }
                }

                if (!KiemTraHopLe(out int soHang, out int soCot, out int tongSoGhe))
                    return;

                Dictionary<string, string> duLieu = new Dictionary<string, string>
                {
                    { "maPhong", maPhong },
                    { "tenPhong", txtTenPhong.Text.Trim() },
                    { "soHang", soHang.ToString() },
                    { "soCot", soCot.ToString() },
                    { "tongSoGhe", tongSoGhe.ToString() }
                };

                XmlHelper.Them(TEN_FILE_XML, TEN_THE, duLieu);

                List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                if (loiXsd.Count > 0)
                {
                    MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show($"Đã thêm phòng chiếu '{txtTenPhong.Text.Trim()}' (Mã: {maPhong}, {tongSoGhe} ghế) thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhongChieu();
                LamMoiO();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng chiếu:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhong = txtMaPhong.Text.Trim();
                if (string.IsNullOrEmpty(maPhong) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhong", maPhong))
                {
                    MessageBox.Show("Vui lòng chọn một phòng chiếu có sẵn trên bảng danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!KiemTraHopLe(out int soHangMoi, out int soCotMoi, out int tongSoGheMoi))
                    return;

                string xpathPhong = $"//PhongChieu[maPhong={XmlHelper.XuLyKyTuDacBiet(maPhong)}]";
                int.TryParse(XmlHelper.LayGiaTri(TEN_FILE_XML, xpathPhong + "/soHang"), out int soHangCu);
                int.TryParse(XmlHelper.LayGiaTri(TEN_FILE_XML, xpathPhong + "/soCot"), out int soCotCu);

                if (soHangMoi != soHangCu || soCotMoi != soCotCu)
                {
                    if (PhongDaCoSuatChieuBanVe(maPhong, out string maSuatDaBan))
                    {
                        MessageBox.Show(
                            $"Không thể thay đổi Số hàng / Số cột của phòng '{maPhong}' (từ {soHangCu}x{soCotCu} sang {soHangMoi}x{soCotMoi})!\n" +
                            $"Lý do: Phòng này đang có suất chiếu '{maSuatDaBan}' đã phát sinh vé bán ra trong Ve.xml.",
                            "Từ chối sửa kích thước phòng",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        txtSoHang.Text = soHangCu.ToString();
                        txtSoCot.Text = soCotCu.ToString();
                        return;
                    }
                }

                Dictionary<string, string> duLieuMoi = new Dictionary<string, string>
                {
                    { "tenPhong", txtTenPhong.Text.Trim() },
                    { "soHang", soHangMoi.ToString() },
                    { "soCot", soCotMoi.ToString() },
                    { "tongSoGhe", tongSoGheMoi.ToString() }
                };

                bool ketQua = XmlHelper.Sua(TEN_FILE_XML, TEN_THE, "maPhong", maPhong, duLieuMoi);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã cập nhật phòng chiếu '{maPhong}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhongChieu();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật phòng chiếu:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                string maPhong = txtMaPhong.Text.Trim();
                if (string.IsNullOrEmpty(maPhong) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "maPhong", maPhong))
                {
                    MessageBox.Show("Vui lòng chọn một phòng chiếu trên bảng danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XmlHelper.KiemTraTonTai("SuatChieu.xml", $"//SuatChieu[maPhong={XmlHelper.XuLyKyTuDacBiet(maPhong)}]"))
                {
                    MessageBox.Show(
                        $"Không thể xóa phòng chiếu '{txtTenPhong.Text.Trim()}' (Mã: {maPhong}) vì đang có suất chiếu sử dụng phòng này trong SuatChieu.xml!",
                        "Từ chối xóa do ràng buộc dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa phòng chiếu '{txtTenPhong.Text.Trim()}' (Mã: {maPhong}) không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes)
                    return;

                bool ketQua = XmlHelper.Xoa(TEN_FILE_XML, TEN_THE, "maPhong", maPhong);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã xóa phòng chiếu '{maPhong}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhongChieu();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phòng chiếu:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(tuKhoa))
                {
                    TaiDanhSachPhongChieu();
                    return;
                }

                string tieuChi = cbbTieuChiTim.SelectedItem?.ToString() ?? "Tất cả";
                string xpath;

                switch (tieuChi)
                {
                    case "Mã phòng":
                        xpath = $"//PhongChieu[{XmlHelper.TaoBieuThucTimKiem("maPhong", tuKhoa)}]";
                        break;
                    case "Tên phòng chiếu":
                        xpath = $"//PhongChieu[{XmlHelper.TaoBieuThucTimKiem("tenPhong", tuKhoa)}]";
                        break;
                    default:
                        xpath = $"//PhongChieu[{XmlHelper.TaoBieuThucTimKiem("maPhong", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("tenPhong", tuKhoa)}]";
                        break;
                }

                DataTable dtKetQua = XmlHelper.TimKiem(TEN_FILE_XML, xpath);
                GanDataTableLenLuoi(dtKetQua);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm phòng chiếu bằng XPath:\n" + ex.Message, "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            TaiDanhSachPhongChieu();
        }
    }
}
