using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlBannerTrai = null!;
        private Panel pnlKhungPhai = null!;
        private Label lblKicker = null!;
        private Label lblTieuDe = null!;
        private Label lblPhuDe = null!;
        private Label lblTenDangNhap = null!;
        private Panel pnlVienTenDangNhap = null!;
        private TextBox txtTenDangNhap = null!;
        private Label lblMatKhau = null!;
        private Panel pnlVienMatKhau = null!;
        private TextBox txtMatKhau = null!;
        private CheckBox chkHienMatKhau = null!;
        private Button btnDangNhap = null!;
        private Button btnThoat = null!;
        private Label lblChanTrang = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                GiaiPhongAnhBanner();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBannerTrai = new Panel();
            this.pnlKhungPhai = new Panel();
            this.lblKicker = new Label();
            this.lblTieuDe = new Label();
            this.lblPhuDe = new Label();
            this.lblTenDangNhap = new Label();
            this.pnlVienTenDangNhap = new Panel();
            this.txtTenDangNhap = new TextBox();
            this.lblMatKhau = new Label();
            this.pnlVienMatKhau = new Panel();
            this.txtMatKhau = new TextBox();
            this.chkHienMatKhau = new CheckBox();
            this.btnDangNhap = new Button();
            this.btnThoat = new Button();
            this.lblChanTrang = new Label();

            this.pnlKhungPhai.SuspendLayout();
            this.pnlVienTenDangNhap.SuspendLayout();
            this.pnlVienMatKhau.SuspendLayout();
            this.SuspendLayout();

            // pnlBannerTrai (45% của 880px = 396px)
            this.pnlBannerTrai.BackColor = Color.FromArgb(28, 25, 23);
            this.pnlBannerTrai.Dock = DockStyle.Left;
            this.pnlBannerTrai.Location = new Point(0, 0);
            this.pnlBannerTrai.Name = "pnlBannerTrai";
            this.pnlBannerTrai.Size = new Size(396, 540);
            this.pnlBannerTrai.TabIndex = 0;
            this.pnlBannerTrai.Paint += new PaintEventHandler(this.pnlBannerTrai_Paint);
            this.pnlBannerTrai.Resize += new System.EventHandler(this.pnlBannerTrai_Resize);

            // pnlKhungPhai (55% bên phải = 484px, nền #FFFFFF)
            this.pnlKhungPhai.BackColor = Color.White;
            this.pnlKhungPhai.Controls.Add(this.lblChanTrang);
            this.pnlKhungPhai.Controls.Add(this.btnThoat);
            this.pnlKhungPhai.Controls.Add(this.btnDangNhap);
            this.pnlKhungPhai.Controls.Add(this.chkHienMatKhau);
            this.pnlKhungPhai.Controls.Add(this.pnlVienMatKhau);
            this.pnlKhungPhai.Controls.Add(this.lblMatKhau);
            this.pnlKhungPhai.Controls.Add(this.pnlVienTenDangNhap);
            this.pnlKhungPhai.Controls.Add(this.lblTenDangNhap);
            this.pnlKhungPhai.Controls.Add(this.lblPhuDe);
            this.pnlKhungPhai.Controls.Add(this.lblTieuDe);
            this.pnlKhungPhai.Controls.Add(this.lblKicker);
            this.pnlKhungPhai.Dock = DockStyle.Fill;
            this.pnlKhungPhai.Location = new Point(396, 0);
            this.pnlKhungPhai.Name = "pnlKhungPhai";
            this.pnlKhungPhai.Padding = new Padding(56, 48, 56, 36);
            this.pnlKhungPhai.Size = new Size(484, 540);
            this.pnlKhungPhai.TabIndex = 1;

            // lblKicker
            this.lblKicker.AutoSize = true;
            this.lblKicker.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            this.lblKicker.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblKicker.Location = new Point(56, 62);
            this.lblKicker.Name = "lblKicker";
            this.lblKicker.Size = new Size(148, 15);
            this.lblKicker.Text = "CỔNG NỘI BỘ RẠP PHIM";

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = Color.FromArgb(28, 25, 23);
            this.lblTieuDe.Location = new Point(54, 84);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new Size(255, 32);
            this.lblTieuDe.Text = "Đăng nhập hệ thống";

            // lblPhuDe
            this.lblPhuDe.AutoSize = false;
            this.lblPhuDe.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            this.lblPhuDe.ForeColor = Color.FromArgb(87, 83, 78);
            this.lblPhuDe.Location = new Point(56, 122);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new Size(372, 24);
            this.lblPhuDe.Text = "Xác thực tài khoản nhân sự để bắt đầu ca làm việc.";

            // lblTenDangNhap
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            this.lblTenDangNhap.ForeColor = Color.FromArgb(28, 25, 23);
            this.lblTenDangNhap.Location = new Point(56, 174);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new Size(102, 17);
            this.lblTenDangNhap.Text = "Tên đăng nhập";

            // pnlVienTenDangNhap
            this.pnlVienTenDangNhap.BackColor = Color.White;
            this.pnlVienTenDangNhap.Controls.Add(this.txtTenDangNhap);
            this.pnlVienTenDangNhap.Location = new Point(56, 198);
            this.pnlVienTenDangNhap.Name = "pnlVienTenDangNhap";
            this.pnlVienTenDangNhap.Padding = new Padding(12, 10, 12, 8);
            this.pnlVienTenDangNhap.Size = new Size(372, 40);
            this.pnlVienTenDangNhap.TabIndex = 0;
            this.pnlVienTenDangNhap.Paint += new PaintEventHandler(this.KhungNhap_Paint);

            // txtTenDangNhap
            this.txtTenDangNhap.BackColor = Color.White;
            this.txtTenDangNhap.BorderStyle = BorderStyle.None;
            this.txtTenDangNhap.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtTenDangNhap.ForeColor = Color.FromArgb(28, 25, 23);
            this.txtTenDangNhap.Location = new Point(12, 10);
            this.txtTenDangNhap.MaxLength = 20;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new Size(348, 19);
            this.txtTenDangNhap.TabIndex = 0;

            // lblMatKhau
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            this.lblMatKhau.ForeColor = Color.FromArgb(28, 25, 23);
            this.lblMatKhau.Location = new Point(56, 256);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new Size(68, 17);
            this.lblMatKhau.Text = "Mật khẩu";

            // pnlVienMatKhau
            this.pnlVienMatKhau.BackColor = Color.White;
            this.pnlVienMatKhau.Controls.Add(this.txtMatKhau);
            this.pnlVienMatKhau.Location = new Point(56, 280);
            this.pnlVienMatKhau.Name = "pnlVienMatKhau";
            this.pnlVienMatKhau.Padding = new Padding(12, 10, 12, 8);
            this.pnlVienMatKhau.Size = new Size(372, 40);
            this.pnlVienMatKhau.TabIndex = 1;
            this.pnlVienMatKhau.Paint += new PaintEventHandler(this.KhungNhap_Paint);

            // txtMatKhau
            this.txtMatKhau.BackColor = Color.White;
            this.txtMatKhau.BorderStyle = BorderStyle.None;
            this.txtMatKhau.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.txtMatKhau.ForeColor = Color.FromArgb(28, 25, 23);
            this.txtMatKhau.Location = new Point(12, 10);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new Size(348, 19);
            this.txtMatKhau.TabIndex = 1;
            this.txtMatKhau.UseSystemPasswordChar = true;

            // chkHienMatKhau
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Checked = false;
            this.chkHienMatKhau.Cursor = Cursors.Hand;
            this.chkHienMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.chkHienMatKhau.ForeColor = Color.FromArgb(87, 83, 78);
            this.chkHienMatKhau.Location = new Point(56, 334);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new Size(125, 21);
            this.chkHienMatKhau.TabIndex = 2;
            this.chkHienMatKhau.Text = "Hiển thị mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);

            // btnDangNhap
            this.btnDangNhap.BackColor = Color.FromArgb(185, 28, 28);
            this.btnDangNhap.Cursor = Cursors.Hand;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            this.btnDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 27, 27);
            this.btnDangNhap.FlatStyle = FlatStyle.Flat;
            this.btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDangNhap.ForeColor = Color.White;
            this.btnDangNhap.Location = new Point(56, 378);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new Size(244, 42);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);

            // btnThoat
            this.btnThoat.BackColor = Color.White;
            this.btnThoat.Cursor = Cursors.Hand;
            this.btnThoat.DialogResult = DialogResult.Cancel;
            this.btnThoat.FlatAppearance.BorderColor = Color.FromArgb(214, 211, 205);
            this.btnThoat.FlatAppearance.BorderSize = 1;
            this.btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 245, 240);
            this.btnThoat.FlatStyle = FlatStyle.Flat;
            this.btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnThoat.ForeColor = Color.FromArgb(28, 25, 23);
            this.btnThoat.Location = new Point(312, 378);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new Size(116, 42);
            this.btnThoat.TabIndex = 4;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);

            // lblChanTrang
            this.lblChanTrang.AutoSize = true;
            this.lblChanTrang.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            this.lblChanTrang.ForeColor = Color.FromArgb(168, 162, 158);
            this.lblChanTrang.Location = new Point(56, 486);
            this.lblChanTrang.Name = "lblChanTrang";
            this.lblChanTrang.Size = new Size(260, 15);
            this.lblChanTrang.Text = "CKXML Nhóm 9  |  Dữ liệu lưu trữ chuẩn XML/XSD";

            // frmDangNhap
            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(880, 540);
            this.Controls.Add(this.pnlKhungPhai);
            this.Controls.Add(this.pnlBannerTrai);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmDangNhap";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Hệ thống Rạp chiếu phim Cinema XML";
            this.Load += new System.EventHandler(this.frmDangNhap_Load);

            this.pnlVienTenDangNhap.ResumeLayout(false);
            this.pnlVienTenDangNhap.PerformLayout();
            this.pnlVienMatKhau.ResumeLayout(false);
            this.pnlVienMatKhau.PerformLayout();
            this.pnlKhungPhai.ResumeLayout(false);
            this.pnlKhungPhai.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
