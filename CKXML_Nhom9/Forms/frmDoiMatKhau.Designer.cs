using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTheChinh = null!;
        private Label lblTieuDe = null!;
        private Label lblTaiKhoanHienTai = null!;
        private Label lblMatKhauCu = null!;
        private Panel pnlVienMatKhauCu = null!;
        private TextBox txtMatKhauCu = null!;
        private Label lblMatKhauMoi = null!;
        private Panel pnlVienMatKhauMoi = null!;
        private TextBox txtMatKhauMoi = null!;
        private Label lblXacNhanMatKhau = null!;
        private Panel pnlVienXacNhan = null!;
        private TextBox txtXacNhanMatKhau = null!;
        private CheckBox chkHienMatKhau = null!;
        private Button btnLuu = null!;
        private Button btnHuy = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTheChinh = new Panel();
            this.lblTieuDe = new Label();
            this.lblTaiKhoanHienTai = new Label();
            this.lblMatKhauCu = new Label();
            this.pnlVienMatKhauCu = new Panel();
            this.txtMatKhauCu = new TextBox();
            this.lblMatKhauMoi = new Label();
            this.pnlVienMatKhauMoi = new Panel();
            this.txtMatKhauMoi = new TextBox();
            this.lblXacNhanMatKhau = new Label();
            this.pnlVienXacNhan = new Panel();
            this.txtXacNhanMatKhau = new TextBox();
            this.chkHienMatKhau = new CheckBox();
            this.btnLuu = new Button();
            this.btnHuy = new Button();

            this.pnlTheChinh.SuspendLayout();
            this.pnlVienMatKhauCu.SuspendLayout();
            this.pnlVienMatKhauMoi.SuspendLayout();
            this.pnlVienXacNhan.SuspendLayout();
            this.SuspendLayout();

            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);

            // pnlTheChinh
            this.pnlTheChinh.BackColor = Color.White;
            this.pnlTheChinh.Controls.Add(this.btnHuy);
            this.pnlTheChinh.Controls.Add(this.btnLuu);
            this.pnlTheChinh.Controls.Add(this.chkHienMatKhau);
            this.pnlTheChinh.Controls.Add(this.pnlVienXacNhan);
            this.pnlTheChinh.Controls.Add(this.lblXacNhanMatKhau);
            this.pnlTheChinh.Controls.Add(this.pnlVienMatKhauMoi);
            this.pnlTheChinh.Controls.Add(this.lblMatKhauMoi);
            this.pnlTheChinh.Controls.Add(this.pnlVienMatKhauCu);
            this.pnlTheChinh.Controls.Add(this.lblMatKhauCu);
            this.pnlTheChinh.Controls.Add(this.lblTaiKhoanHienTai);
            this.pnlTheChinh.Controls.Add(this.lblTieuDe);
            this.pnlTheChinh.Dock = DockStyle.Fill;
            this.pnlTheChinh.Name = "pnlTheChinh";
            this.pnlTheChinh.Paint += new PaintEventHandler(this.TheVien_Paint);

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(26, 22);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Đổi mật khẩu tài khoản";

            // lblTaiKhoanHienTai
            this.lblTaiKhoanHienTai.AutoSize = true;
            this.lblTaiKhoanHienTai.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            this.lblTaiKhoanHienTai.ForeColor = mauChuPhu;
            this.lblTaiKhoanHienTai.Location = new Point(28, 54);
            this.lblTaiKhoanHienTai.Name = "lblTaiKhoanHienTai";
            this.lblTaiKhoanHienTai.Text = "Tài khoản: --";

            // Mật khẩu hiện tại
            this.lblMatKhauCu.AutoSize = true;
            this.lblMatKhauCu.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            this.lblMatKhauCu.ForeColor = mauChuChinh;
            this.lblMatKhauCu.Location = new Point(28, 88);
            this.lblMatKhauCu.Name = "lblMatKhauCu";
            this.lblMatKhauCu.Text = "Mật khẩu hiện tại";

            this.pnlVienMatKhauCu.BackColor = Color.White;
            this.pnlVienMatKhauCu.Controls.Add(this.txtMatKhauCu);
            this.pnlVienMatKhauCu.Location = new Point(28, 110);
            this.pnlVienMatKhauCu.Name = "pnlVienMatKhauCu";
            this.pnlVienMatKhauCu.Size = new Size(360, 38);
            this.pnlVienMatKhauCu.Paint += new PaintEventHandler(this.KhungNhap_Paint);

            this.txtMatKhauCu.BackColor = Color.White;
            this.txtMatKhauCu.BorderStyle = BorderStyle.None;
            this.txtMatKhauCu.Font = new Font("Segoe UI", 10.25F);
            this.txtMatKhauCu.ForeColor = mauChuChinh;
            this.txtMatKhauCu.Location = new Point(12, 9);
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new Size(336, 19);
            this.txtMatKhauCu.TabIndex = 0;
            this.txtMatKhauCu.UseSystemPasswordChar = true;

            // Mật khẩu mới
            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            this.lblMatKhauMoi.ForeColor = mauChuChinh;
            this.lblMatKhauMoi.Location = new Point(28, 162);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Text = "Mật khẩu mới";

            this.pnlVienMatKhauMoi.BackColor = Color.White;
            this.pnlVienMatKhauMoi.Controls.Add(this.txtMatKhauMoi);
            this.pnlVienMatKhauMoi.Location = new Point(28, 184);
            this.pnlVienMatKhauMoi.Name = "pnlVienMatKhauMoi";
            this.pnlVienMatKhauMoi.Size = new Size(360, 38);
            this.pnlVienMatKhauMoi.Paint += new PaintEventHandler(this.KhungNhap_Paint);

            this.txtMatKhauMoi.BackColor = Color.White;
            this.txtMatKhauMoi.BorderStyle = BorderStyle.None;
            this.txtMatKhauMoi.Font = new Font("Segoe UI", 10.25F);
            this.txtMatKhauMoi.ForeColor = mauChuChinh;
            this.txtMatKhauMoi.Location = new Point(12, 9);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new Size(336, 19);
            this.txtMatKhauMoi.TabIndex = 1;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;

            // Xác nhận mật khẩu mới
            this.lblXacNhanMatKhau.AutoSize = true;
            this.lblXacNhanMatKhau.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            this.lblXacNhanMatKhau.ForeColor = mauChuChinh;
            this.lblXacNhanMatKhau.Location = new Point(28, 236);
            this.lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            this.lblXacNhanMatKhau.Text = "Xác nhận mật khẩu mới";

            this.pnlVienXacNhan.BackColor = Color.White;
            this.pnlVienXacNhan.Controls.Add(this.txtXacNhanMatKhau);
            this.pnlVienXacNhan.Location = new Point(28, 258);
            this.pnlVienXacNhan.Name = "pnlVienXacNhan";
            this.pnlVienXacNhan.Size = new Size(360, 38);
            this.pnlVienXacNhan.Paint += new PaintEventHandler(this.KhungNhap_Paint);

            this.txtXacNhanMatKhau.BackColor = Color.White;
            this.txtXacNhanMatKhau.BorderStyle = BorderStyle.None;
            this.txtXacNhanMatKhau.Font = new Font("Segoe UI", 10.25F);
            this.txtXacNhanMatKhau.ForeColor = mauChuChinh;
            this.txtXacNhanMatKhau.Location = new Point(12, 9);
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new Size(336, 19);
            this.txtXacNhanMatKhau.TabIndex = 2;
            this.txtXacNhanMatKhau.UseSystemPasswordChar = true;

            // chkHienMatKhau
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Font = new Font("Segoe UI", 9.25F);
            this.chkHienMatKhau.ForeColor = mauChuPhu;
            this.chkHienMatKhau.Location = new Point(28, 308);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.TabIndex = 3;
            this.chkHienMatKhau.Text = "Hiển thị mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);

            // btnLuu
            this.btnLuu.Location = new Point(28, 344);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(224, 40);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu mật khẩu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            // btnHuy
            this.btnHuy.Location = new Point(264, 344);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(124, 40);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // frmDoiMatKhau
            this.AcceptButton = this.btnLuu;
            this.CancelButton = this.btnHuy;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(448, 444);
            this.Controls.Add(this.pnlTheChinh);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoiMatKhau";
            this.Padding = new Padding(16);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";
            this.Load += new System.EventHandler(this.frmDoiMatKhau_Load);

            this.pnlVienMatKhauCu.ResumeLayout(false);
            this.pnlVienMatKhauCu.PerformLayout();
            this.pnlVienMatKhauMoi.ResumeLayout(false);
            this.pnlVienMatKhauMoi.PerformLayout();
            this.pnlVienXacNhan.ResumeLayout(false);
            this.pnlVienXacNhan.PerformLayout();
            this.pnlTheChinh.ResumeLayout(false);
            this.pnlTheChinh.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
