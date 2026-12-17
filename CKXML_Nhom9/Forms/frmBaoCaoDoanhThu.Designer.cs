using System.Drawing;
using System.Windows.Forms;

namespace CKXML_Nhom9.Forms
{
    partial class frmBaoCaoDoanhThu
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Button btnDong = null!;

        private Panel pnlNoiDung = null!;

        private Panel grpChonKy = null!;
        private Label lblTuNgay = null!;
        private DateTimePicker dtpTuNgay = null!;
        private Label lblDenNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Button btnXemBaoCao = null!;

        private TableLayoutPanel pnlTomTat = null!;
        private Panel pnlCardSoVe = null!;
        private Label lblTitleSoVe = null!;
        private Label lblTongSoVe = null!;
        private Panel pnlCardDoanhThu = null!;
        private Label lblTitleDoanhThu = null!;
        private Label lblTongDoanhThu = null!;

        private Panel pnlKhungBang = null!;
        private DataGridView dgvChiTietVe = null!;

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
            this.pnlHeader = new Panel();
            this.lblTieuDe = new Label();
            this.btnDong = new Button();

            this.pnlNoiDung = new Panel();
            this.grpChonKy = new Panel();
            this.lblTuNgay = new Label();
            this.dtpTuNgay = new DateTimePicker();
            this.lblDenNgay = new Label();
            this.dtpDenNgay = new DateTimePicker();
            this.btnXemBaoCao = new Button();

            this.pnlTomTat = new TableLayoutPanel();
            this.pnlCardSoVe = new Panel();
            this.lblTitleSoVe = new Label();
            this.lblTongSoVe = new Label();
            this.pnlCardDoanhThu = new Panel();
            this.lblTitleDoanhThu = new Label();
            this.lblTongDoanhThu = new Label();

            this.pnlKhungBang = new Panel();
            this.dgvChiTietVe = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.grpChonKy.SuspendLayout();
            this.pnlTomTat.SuspendLayout();
            this.pnlCardSoVe.SuspendLayout();
            this.pnlCardDoanhThu.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietVe)).BeginInit();
            this.SuspendLayout();

            Color mauNenChinh = Color.FromArgb(247, 245, 240);
            Color mauChuChinh = Color.FromArgb(28, 25, 23);
            Color mauChuPhu = Color.FromArgb(87, 83, 78);
            Color mauHoPhach = Color.FromArgb(217, 119, 6);

            // pnlHeader
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.btnDong);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1020, 58);
            this.pnlHeader.Paint += new PaintEventHandler(this.pnlHeader_Paint);

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = mauChuChinh;
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Báo cáo doanh thu bán vé";

            this.btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDong.Location = new Point(910, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(90, 34);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            // pnlNoiDung
            this.pnlNoiDung.BackColor = mauNenChinh;
            this.pnlNoiDung.Controls.Add(this.pnlKhungBang);
            this.pnlNoiDung.Controls.Add(this.pnlTomTat);
            this.pnlNoiDung.Controls.Add(this.grpChonKy);
            this.pnlNoiDung.Dock = DockStyle.Fill;
            this.pnlNoiDung.Location = new Point(0, 58);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new Padding(20, 16, 20, 20);
            this.pnlNoiDung.Size = new Size(1020, 582);

            // grpChonKy
            this.grpChonKy.BackColor = Color.White;
            this.grpChonKy.Dock = DockStyle.Top;
            this.grpChonKy.Location = new Point(20, 16);
            this.grpChonKy.Name = "grpChonKy";
            this.grpChonKy.Padding = new Padding(20, 14, 20, 14);
            this.grpChonKy.Size = new Size(980, 64);
            this.grpChonKy.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            this.lblTuNgay.ForeColor = mauChuPhu;
            this.lblTuNgay.Location = new Point(20, 22);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Text = "Từ ngày:";

            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new Font("Segoe UI", 10F);
            this.dtpTuNgay.Format = DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new Point(88, 19);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new Size(148, 25);
            this.dtpTuNgay.TabIndex = 0;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.KhoangNgay_ValueChanged);

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            this.lblDenNgay.ForeColor = mauChuPhu;
            this.lblDenNgay.Location = new Point(260, 22);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày:";

            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new Font("Segoe UI", 10F);
            this.dtpDenNgay.Format = DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new Point(338, 19);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new Size(148, 25);
            this.dtpDenNgay.TabIndex = 1;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.KhoangNgay_ValueChanged);

            this.btnXemBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXemBaoCao.Location = new Point(724, 14);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new Size(236, 36);
            this.btnXemBaoCao.TabIndex = 2;
            this.btnXemBaoCao.Text = "Xem báo cáo HTML (XSLT)";
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);

            this.grpChonKy.Controls.AddRange(new Control[]
            {
                this.lblTuNgay, this.dtpTuNgay,
                this.lblDenNgay, this.dtpDenNgay,
                this.btnXemBaoCao
            });

            // pnlTomTat (2 thẻ KPI tổng số vé & tổng doanh thu)
            this.pnlTomTat.BackColor = mauNenChinh;
            this.pnlTomTat.ColumnCount = 2;
            this.pnlTomTat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.pnlTomTat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.pnlTomTat.Controls.Add(this.pnlCardSoVe, 0, 0);
            this.pnlTomTat.Controls.Add(this.pnlCardDoanhThu, 1, 0);
            this.pnlTomTat.Dock = DockStyle.Top;
            this.pnlTomTat.Location = new Point(20, 80);
            this.pnlTomTat.Name = "pnlTomTat";
            this.pnlTomTat.Padding = new Padding(0, 14, 0, 14);
            this.pnlTomTat.RowCount = 1;
            this.pnlTomTat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.pnlTomTat.Size = new Size(980, 114);

            this.pnlCardSoVe.BackColor = Color.White;
            this.pnlCardSoVe.Controls.Add(this.lblTongSoVe);
            this.pnlCardSoVe.Controls.Add(this.lblTitleSoVe);
            this.pnlCardSoVe.Dock = DockStyle.Fill;
            this.pnlCardSoVe.Margin = new Padding(0, 0, 8, 0);
            this.pnlCardSoVe.Name = "pnlCardSoVe";
            this.pnlCardSoVe.Padding = new Padding(20, 14, 20, 12);
            this.pnlCardSoVe.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTitleSoVe.AutoSize = true;
            this.lblTitleSoVe.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTitleSoVe.ForeColor = mauChuPhu;
            this.lblTitleSoVe.Location = new Point(20, 14);
            this.lblTitleSoVe.Name = "lblTitleSoVe";
            this.lblTitleSoVe.Text = "TỔNG SỐ VÉ BÁN TRONG KỲ";

            this.lblTongSoVe.AutoSize = true;
            this.lblTongSoVe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTongSoVe.ForeColor = mauChuChinh;
            this.lblTongSoVe.Location = new Point(18, 36);
            this.lblTongSoVe.Name = "lblTongSoVe";
            this.lblTongSoVe.Text = "0 vé";

            this.pnlCardDoanhThu.BackColor = Color.White;
            this.pnlCardDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.pnlCardDoanhThu.Controls.Add(this.lblTitleDoanhThu);
            this.pnlCardDoanhThu.Dock = DockStyle.Fill;
            this.pnlCardDoanhThu.Margin = new Padding(8, 0, 0, 0);
            this.pnlCardDoanhThu.Name = "pnlCardDoanhThu";
            this.pnlCardDoanhThu.Padding = new Padding(20, 14, 20, 12);
            this.pnlCardDoanhThu.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.lblTitleDoanhThu.AutoSize = true;
            this.lblTitleDoanhThu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTitleDoanhThu.ForeColor = mauChuPhu;
            this.lblTitleDoanhThu.Location = new Point(20, 14);
            this.lblTitleDoanhThu.Name = "lblTitleDoanhThu";
            this.lblTitleDoanhThu.Text = "TỔNG DOANH THU TRONG KỲ";

            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = mauHoPhach;
            this.lblTongDoanhThu.Location = new Point(18, 36);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Text = "0đ";

            // pnlKhungBang + dgvChiTietVe
            this.pnlKhungBang.BackColor = Color.White;
            this.pnlKhungBang.Controls.Add(this.dgvChiTietVe);
            this.pnlKhungBang.Dock = DockStyle.Fill;
            this.pnlKhungBang.Location = new Point(20, 194);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new Padding(1);
            this.pnlKhungBang.Size = new Size(980, 368);
            this.pnlKhungBang.Paint += new PaintEventHandler(this.TheVien_Paint);

            this.dgvChiTietVe.AllowUserToAddRows = false;
            this.dgvChiTietVe.AllowUserToDeleteRows = false;
            this.dgvChiTietVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietVe.Dock = DockStyle.Fill;
            this.dgvChiTietVe.MultiSelect = false;
            this.dgvChiTietVe.Name = "dgvChiTietVe";
            this.dgvChiTietVe.ReadOnly = true;

            // frmBaoCaoDoanhThu
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = mauNenChinh;
            this.ClientSize = new Size(1020, 640);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmBaoCaoDoanhThu";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Báo cáo doanh thu bán vé";
            this.Load += new System.EventHandler(this.frmBaoCaoDoanhThu_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpChonKy.ResumeLayout(false);
            this.grpChonKy.PerformLayout();
            this.pnlCardSoVe.ResumeLayout(false);
            this.pnlCardSoVe.PerformLayout();
            this.pnlCardDoanhThu.ResumeLayout(false);
            this.pnlCardDoanhThu.PerformLayout();
            this.pnlTomTat.ResumeLayout(false);
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietVe)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
