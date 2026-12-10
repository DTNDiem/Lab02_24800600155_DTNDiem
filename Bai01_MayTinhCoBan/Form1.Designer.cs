
namespace Bai01_MayTinhCoBan
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            lblSo1 = new Label();
            lblSo2 = new Label();
            lblKetQua = new Label();
            label4 = new Label();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            lblLichSu = new ListBox();
            lblHienThi = new Label();
            SuspendLayout();

            txtSo1.Location = new Point(156, 41);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(376, 23);
            txtSo1.TabIndex = 0;

            txtSo2.Location = new Point(156, 87);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(376, 23);
            txtSo2.TabIndex = 1;

            lblSo1.AutoSize = true;
            lblSo1.Location = new Point(49, 41);
            lblSo1.Name = "lblSo1";
            lblSo1.Size = new Size(59, 15);
            lblSo1.Text = "Số Thứ 1 :";

            lblSo2.AutoSize = true;
            lblSo2.Location = new Point(49, 90);
            lblSo2.Name = "lblSo2";
            lblSo2.Size = new Size(59, 15);
            lblSo2.Text = "Số Thứ 2 :";

            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKetQua.ForeColor = Color.Fuchsia;
            lblKetQua.Location = new Point(49, 239);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Text = "Kết Quả :";

            label4.AutoSize = true;
            label4.Location = new Point(49, 280);
            label4.Name = "label4";
            label4.Text = "Lịch Sử Tính Toán :";

            btnCong.Font = new Font("Segoe UI", 14.25F);
            btnCong.Location = new Point(63, 146);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(92, 54);
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;

            btnTru.Font = new Font("Segoe UI", 14.25F);
            btnTru.Location = new Point(214, 146);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(92, 54);
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;

            btnNhan.Font = new Font("Segoe UI", 14.25F);
            btnNhan.Location = new Point(358, 146);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(92, 54);
            btnNhan.Text = "×";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;

            btnChia.Font = new Font("Segoe UI", 14.25F);
            btnChia.Location = new Point(503, 146);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(92, 54);
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;

            btnXoaLichSu.Location = new Point(503, 239);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(93, 23);
            btnXoaLichSu.Text = "Xóa Lịch Sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;

            lblLichSu.FormattingEnabled = true;
            lblLichSu.Location = new Point(49, 307);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(413, 94);

            lblHienThi.AutoSize = true;
            lblHienThi.Location = new Point(118, 239);
            lblHienThi.Name = "lblHienThi";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 450);

            Controls.Add(btnTru);
            Controls.Add(lblHienThi);
            Controls.Add(lblLichSu);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnCong);
            Controls.Add(label4);
            Controls.Add(lblKetQua);
            Controls.Add(lblSo2);
            Controls.Add(lblSo1);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);

            Name = "Form1";
            Text = "Máy Tính Cơ Bản";
            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnXoaLichSu_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox txtSo1;
        private TextBox txtSo2;
        private Label lblSo1;
        private Label lblSo2;
        private Label lblKetQua;
        private Label label4;
        private Label lblHienThi;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoaLichSu;
        private ListBox lblLichSu;
    }
}
