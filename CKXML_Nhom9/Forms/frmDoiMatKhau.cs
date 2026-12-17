using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CKXML_Nhom9.Helpers;

namespace CKXML_Nhom9.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
            GanHieuUngVienOInput(txtMatKhauCu, pnlVienMatKhauCu);
            GanHieuUngVienOInput(txtMatKhauMoi, pnlVienMatKhauMoi);
            GanHieuUngVienOInput(txtXacNhanMatKhau, pnlVienXacNhan);
        }

        private void frmDoiMatKhau_Load(object? sender, EventArgs e)
        {
            ThemeHelper.ApDungStyleForm(this);
            ThemeHelper.ApDungStyleNutChinh(btnLuu);
            ThemeHelper.ApDungStyleNutPhu(btnHuy);

            lblTaiKhoanHienTai.Text = $"Tài khoản đang đăng nhập: {Session.TenDangNhap}";
        }

        private void GanHieuUngVienOInput(TextBox txt, Panel pnlVien)
        {
            pnlVien.Click += (s, e) => txt.Focus();
            txt.Enter += (s, e) => pnlVien.Invalidate();
            txt.Leave += (s, e) => pnlVien.Invalidate();
        }

        private void TheVien_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using (Pen pen = new Pen(ThemeHelper.MauVien, 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
            }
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

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            bool anMatKhau = !chkHienMatKhau.Checked;
            txtMatKhauCu.UseSystemPasswordChar = anMatKhau;
            txtMatKhauMoi.UseSystemPasswordChar = anMatKhau;
            txtXacNhanMatKhau.UseSystemPasswordChar = anMatKhau;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string matKhauCu = txtMatKhauCu.Text;
            string matKhauMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhanMatKhau.Text;

            if (string.IsNullOrEmpty(matKhauCu))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauCu.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            if (matKhauMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp với mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtXacNhanMatKhau.Focus();
                return;
            }

            try
            {
                string bamCu = XmlHelper.MaHoaMatKhau(matKhauCu);
                XmlDocument doc = XmlHelper.DocFileXML("TaiKhoan.xml");
                string xpath = $"//TaiKhoan[tenDangNhap={XmlHelper.XuLyKyTuDacBiet(Session.TenDangNhap)} and matKhau={XmlHelper.XuLyKyTuDacBiet(bamCu)}]";
                XmlNode? tkNode = doc.SelectSingleNode(xpath);

                if (tkNode == null)
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauCu.SelectAll();
                    txtMatKhauCu.Focus();
                    return;
                }

                string bamMoi = XmlHelper.MaHoaMatKhau(matKhauMoi);
                Dictionary<string, string> duLieuMoi = new Dictionary<string, string>
                {
                    { "matKhau", bamMoi }
                };

                XmlHelper.Sua("TaiKhoan.xml", "TaiKhoan", "tenDangNhap", Session.TenDangNhap, duLieuMoi);

                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật mật khẩu:\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
