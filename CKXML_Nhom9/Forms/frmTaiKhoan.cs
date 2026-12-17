using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmTaiKhoan : Form
    {
        private const string TEN_FILE_XML = "TaiKhoan.xml";
        private const string TEN_FILE_XSD = "TaiKhoan.xsd";
        private const string TEN_THE = "TaiKhoan";

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object? sender, EventArgs e)
        {
            if (!Session.LaQuanLy)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng Quản lý tài khoản (chỉ dành cho Quản lý)!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleGrid(dgvTaiKhoan);

            ThemeHelper.ApDungStyleNutChinh(btnThem);
            ThemeHelper.ApDungStyleNutPhu(btnDoiQuyen);
            ThemeHelper.ApDungStyleNutPhu(btnDatLaiMatKhau);
            ThemeHelper.ApDungStyleNutNguyHiem(btnXoa);
            ThemeHelper.ApDungStyleNutPhu(btnLamMoi);
            ThemeHelper.ApDungStyleNutPhu(btnDong);

            ThemeHelper.ApDungStyleNutPhu(btnTimKiem);
            ThemeHelper.ApDungStyleNutPhu(btnHienTatCa);

            cbbTieuChiTim.SelectedIndex = 0;
            TaiDanhSachNhanVienLenCombo();
            TaiDanhSachTaiKhoan();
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

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        // Nạp danh sách nhân viên vào ComboBox
        private void TaiDanhSachNhanVienLenCombo()
        {
            DataTable dtNV = XmlHelper.DocDuLieu("NhanVien.xml");
            if (!dtNV.Columns.Contains("hienThi"))
            {
                dtNV.Columns.Add("hienThi", typeof(string));
            }

            foreach (DataRow row in dtNV.Rows)
            {
                row["hienThi"] = $"{row["maNV"]} - {row["hoTen"]}";
            }

            cbbNhanVien.DataSource = dtNV;
            cbbNhanVien.DisplayMember = "hienThi";
            cbbNhanVien.ValueMember = "maNV";
        }

        // Tải danh sách tài khoản
        private void TaiDanhSachTaiKhoan()
        {
            try
            {
                DataTable dt = XmlHelper.DocDuLieu(TEN_FILE_XML);
                BoSungCotHienThi(dt);
                GanDataTableLenLuoi(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách tài khoản:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BoSungCotHienThi(DataTable dt)
        {
            if (!dt.Columns.Contains("tenQuyen"))
                dt.Columns.Add("tenQuyen", typeof(string));
            if (!dt.Columns.Contains("hoTenNV"))
                dt.Columns.Add("hoTenNV", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string q = row["quyenHan"]?.ToString() ?? "2";
                row["tenQuyen"] = q == "1" ? "1 - Quản lý" : "2 - Nhân viên";

                string maNV = row["maNV"]?.ToString() ?? string.Empty;
                string hoTen = XmlHelper.LayGiaTri("NhanVien.xml", $"//NhanVien[maNV={XmlHelper.XuLyKyTuDacBiet(maNV)}]/hoTen");
                row["hoTenNV"] = hoTen;
            }
        }

        private void GanDataTableLenLuoi(DataTable dt)
        {
            dgvTaiKhoan.DataSource = dt;

            if (dgvTaiKhoan.Columns.Contains("tenDangNhap"))
            {
                dgvTaiKhoan.Columns["tenDangNhap"]!.HeaderText = "Tên đăng nhập";
                dgvTaiKhoan.Columns["tenDangNhap"]!.MinimumWidth = 130;
                dgvTaiKhoan.Columns["tenDangNhap"]!.FillWeight = 120;
                dgvTaiKhoan.Columns["tenDangNhap"]!.DefaultCellStyle.Font = ThemeHelper.FontMaSo;
            }
            if (dgvTaiKhoan.Columns.Contains("maNV"))
            {
                dgvTaiKhoan.Columns["maNV"]!.HeaderText = "Mã NV";
                dgvTaiKhoan.Columns["maNV"]!.MinimumWidth = 90;
                dgvTaiKhoan.Columns["maNV"]!.FillWeight = 90;
                dgvTaiKhoan.Columns["maNV"]!.DefaultCellStyle.Font = ThemeHelper.FontMaSo;
            }
            if (dgvTaiKhoan.Columns.Contains("hoTenNV"))
            {
                dgvTaiKhoan.Columns["hoTenNV"]!.HeaderText = "Họ tên nhân viên";
                dgvTaiKhoan.Columns["hoTenNV"]!.MinimumWidth = 165;
                dgvTaiKhoan.Columns["hoTenNV"]!.FillWeight = 155;
            }
            if (dgvTaiKhoan.Columns.Contains("quyenHan"))
            {
                dgvTaiKhoan.Columns["quyenHan"]!.Visible = false;
            }
            if (dgvTaiKhoan.Columns.Contains("tenQuyen"))
            {
                dgvTaiKhoan.Columns["tenQuyen"]!.HeaderText = "Quyền hạn";
                dgvTaiKhoan.Columns["tenQuyen"]!.MinimumWidth = 115;
                dgvTaiKhoan.Columns["tenQuyen"]!.FillWeight = 110;
            }
            if (dgvTaiKhoan.Columns.Contains("matKhau"))
            {
                dgvTaiKhoan.Columns["matKhau"]!.HeaderText = "Mật khẩu băm (SHA-256)";
                dgvTaiKhoan.Columns["matKhau"]!.MinimumWidth = 220;
                dgvTaiKhoan.Columns["matKhau"]!.FillWeight = 220;
                dgvTaiKhoan.Columns["matKhau"]!.DefaultCellStyle.ForeColor = ThemeHelper.MauChuPhu;
            }

            ThemeHelper.DamBaoRongTieuDeCot(dgvTaiKhoan);
        }

        private void LamMoiO()
        {
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            txtTenDangNhap.BackColor = Color.White;
            txtMatKhau.Clear();
            chkHienMatKhau.Checked = false;
            cbbQuyenHan.SelectedIndex = 1;
            if (cbbNhanVien.Items.Count > 0)
                cbbNhanVien.SelectedIndex = 0;

            dgvTaiKhoan.ClearSelection();
            txtTenDangNhap.Focus();
        }

        private void dgvTaiKhoan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvTaiKhoan.Rows.Count)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
            txtTenDangNhap.Text = row.Cells["tenDangNhap"]?.Value?.ToString() ?? string.Empty;
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.BackColor = ThemeHelper.MauNenChinh;

            string maNV = row.Cells["maNV"]?.Value?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(maNV))
                cbbNhanVien.SelectedValue = maNV;

            string quyen = row.Cells["quyenHan"]?.Value?.ToString() ?? "2";
            cbbQuyenHan.SelectedIndex = quyen == "1" ? 0 : 1;

            txtMatKhau.Clear();
        }

        private int DemSoTaiKhoanAdmin()
        {
            XmlDocument doc = XmlHelper.DocFileXML(TEN_FILE_XML);
            XmlNodeList? nodes = doc.SelectNodes("//TaiKhoan[quyenHan='1']");
            return nodes?.Count ?? 0;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDangNhap.Text.Trim();
                if (string.IsNullOrEmpty(tenDN))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                if (tenDN.Length > 20)
                {
                    MessageBox.Show("Tên đăng nhập không được vượt quá 20 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                if (XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN))
                {
                    MessageBox.Show($"Tên đăng nhập '{tenDN}' đã tồn tại! Vui lòng nhấn 'Làm mới' và nhập tên đăng nhập khác.", "Trùng tên đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu khởi tạo cho tài khoản mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                string maNV = cbbNhanVien.SelectedValue?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(maNV))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên sở hữu tài khoản!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string quyenHan = cbbQuyenHan.SelectedIndex == 0 ? "1" : "2";
                string matKhauBam = XmlHelper.MaHoaMatKhau(txtMatKhau.Text);

                Dictionary<string, string> duLieu = new Dictionary<string, string>
                {
                    { "tenDangNhap", tenDN },
                    { "matKhau", matKhauBam },
                    { "quyenHan", quyenHan },
                    { "maNV", maNV }
                };

                XmlHelper.Them(TEN_FILE_XML, TEN_THE, duLieu);

                List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                if (loiXsd.Count > 0)
                {
                    MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show($"Đã tạo tài khoản '{tenDN}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTaiKhoan();
                LamMoiO();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiQuyen_Click(object? sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDangNhap.Text.Trim();
                if (string.IsNullOrEmpty(tenDN) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN))
                {
                    MessageBox.Show("Vui lòng chọn một tài khoản trên bảng danh sách để đổi quyền / cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string quyenCu = XmlHelper.LayGiaTri(TEN_FILE_XML, $"//TaiKhoan[tenDangNhap={XmlHelper.XuLyKyTuDacBiet(tenDN)}]/quyenHan");
                string quyenMoi = cbbQuyenHan.SelectedIndex == 0 ? "1" : "2";
                string maNVMoi = cbbNhanVien.SelectedValue?.ToString() ?? string.Empty;

                if (quyenCu == "1" && quyenMoi == "2")
                {
                    int soAdmin = DemSoTaiKhoanAdmin();
                    if (soAdmin <= 1)
                    {
                        MessageBox.Show(
                            $"Không thể hạ quyền tài khoản '{tenDN}' xuống Nhân viên vì đây là tài khoản Quản lý (admin) duy nhất còn lại trong hệ thống!",
                            "Từ chối hạ quyền admin cuối cùng",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        cbbQuyenHan.SelectedIndex = 0;
                        return;
                    }
                }

                Dictionary<string, string> duLieuMoi = new Dictionary<string, string>
                {
                    { "quyenHan", quyenMoi },
                    { "maNV", maNVMoi }
                };

                bool ketQua = XmlHelper.Sua(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN, duLieuMoi);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    if (string.Equals(tenDN, Session.TenDangNhap, StringComparison.OrdinalIgnoreCase))
                    {
                        Session.MaNV = maNVMoi;
                        Session.QuyenHan = int.Parse(quyenMoi);
                    }

                    MessageBox.Show($"Đã cập nhật quyền hạn / nhân viên cho tài khoản '{tenDN}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachTaiKhoan();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài khoản:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiMatKhau_Click(object? sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDangNhap.Text.Trim();
                if (string.IsNullOrEmpty(tenDN) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN))
                {
                    MessageBox.Show("Vui lòng chọn một tài khoản trên bảng danh sách để đặt lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới cần đặt lại vào ô 'Mật khẩu'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    $"Bạn có chắc chắn muốn đặt lại mật khẩu mới cho tài khoản '{tenDN}' không?",
                    "Xác nhận đặt lại mật khẩu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes)
                    return;

                string matKhauBam = XmlHelper.MaHoaMatKhau(txtMatKhau.Text);
                Dictionary<string, string> duLieuMoi = new Dictionary<string, string>
                {
                    { "matKhau", matKhauBam }
                };

                bool ketQua = XmlHelper.Sua(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN, duLieuMoi);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã đặt lại mật khẩu cho tài khoản '{tenDN}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachTaiKhoan();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lại mật khẩu:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDangNhap.Text.Trim();
                if (string.IsNullOrEmpty(tenDN) || !XmlHelper.KiemTraTrung(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN))
                {
                    MessageBox.Show("Vui lòng chọn một tài khoản trên bảng danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.Equals(tenDN, Session.TenDangNhap, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"Bạn đang đăng nhập bằng tài khoản '{tenDN}'. Không thể tự xóa tài khoản của chính mình!",
                        "Từ chối xóa tài khoản đang đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string quyen = XmlHelper.LayGiaTri(TEN_FILE_XML, $"//TaiKhoan[tenDangNhap={XmlHelper.XuLyKyTuDacBiet(tenDN)}]/quyenHan");
                if (quyen == "1" && DemSoTaiKhoanAdmin() <= 1)
                {
                    MessageBox.Show(
                        $"Không thể xóa tài khoản '{tenDN}' vì đây là tài khoản Quản lý (admin) cuối cùng của hệ thống!",
                        "Từ chối xóa admin cuối cùng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa tài khoản '{tenDN}' không?",
                    "Xác nhận xóa tài khoản",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes)
                    return;

                bool ketQua = XmlHelper.Xoa(TEN_FILE_XML, TEN_THE, "tenDangNhap", tenDN);
                if (ketQua)
                {
                    List<string> loiXsd = XmlHelper.ValidateXSD(TEN_FILE_XML, TEN_FILE_XSD);
                    if (loiXsd.Count > 0)
                    {
                        MessageBox.Show("Cảnh báo XSD:\n" + string.Join("\n", loiXsd), "Lỗi XSD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    MessageBox.Show($"Đã xóa tài khoản '{tenDN}' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachTaiKhoan();
                    LamMoiO();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản:\n" + ex.Message, "Lỗi ghi file XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    TaiDanhSachTaiKhoan();
                    return;
                }

                string tieuChi = cbbTieuChiTim.SelectedItem?.ToString() ?? "Tất cả";
                string xpath;

                switch (tieuChi)
                {
                    case "Tên đăng nhập":
                        xpath = $"//TaiKhoan[{XmlHelper.TaoBieuThucTimKiem("tenDangNhap", tuKhoa)}]";
                        break;
                    case "Mã nhân viên":
                        xpath = $"//TaiKhoan[{XmlHelper.TaoBieuThucTimKiem("maNV", tuKhoa)}]";
                        break;
                    case "Quyền hạn (1 hoặc 2)":
                        xpath = $"//TaiKhoan[{XmlHelper.TaoBieuThucTimKiem("quyenHan", tuKhoa)}]";
                        break;
                    default:
                        xpath = $"//TaiKhoan[{XmlHelper.TaoBieuThucTimKiem("tenDangNhap", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("maNV", tuKhoa)} or " +
                                $"{XmlHelper.TaoBieuThucTimKiem("quyenHan", tuKhoa)}]";
                        break;
                }

                DataTable dtKetQua = XmlHelper.TimKiem(TEN_FILE_XML, xpath);
                BoSungCotHienThi(dtKetQua);
                GanDataTableLenLuoi(dtKetQua);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm tài khoản bằng XPath:\n" + ex.Message, "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            TaiDanhSachTaiKhoan();
        }
    }
}
