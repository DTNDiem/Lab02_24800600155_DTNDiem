namespace Bai00_ThongTinCaNhan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtHoTen = new TextBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            dtpNgaySinh = new DateTimePicker();
            chkDocSach = new CheckBox();
            chkTheThao = new CheckBox();
            btnXacNhan = new Button();
            lblKetQua = new Label();
            chkAmNhac = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 36);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Họ Tên :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 86);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 1;
            label2.Text = "Giới Tính :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 127);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "Ngày Sinh :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 176);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 3;
            label4.Text = "Sở Thích :";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(174, 33);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(224, 23);
            txtHoTen.TabIndex = 5;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(174, 84);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 6;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(295, 84);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 7;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(174, 127);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(224, 23);
            dtpNgaySinh.TabIndex = 8;
            dtpNgaySinh.Value = new DateTime(1999, 1, 1, 0, 0, 0, 0);
            // 
            // chkDocSach
            // 
            chkDocSach.AutoSize = true;
            chkDocSach.Location = new Point(174, 176);
            chkDocSach.Name = "chkDocSach";
            chkDocSach.Size = new Size(78, 19);
            chkDocSach.TabIndex = 9;
            chkDocSach.Text = "Đọc Sách ";
            chkDocSach.UseVisualStyleBackColor = true;
            // 
            // chkTheThao
            // 
            chkTheThao.AutoSize = true;
            chkTheThao.Location = new Point(174, 201);
            chkTheThao.Name = "chkTheThao";
            chkTheThao.Size = new Size(76, 19);
            chkTheThao.TabIndex = 10;
            chkTheThao.Text = "Thể Thao";
            chkTheThao.UseVisualStyleBackColor = true;
            chkTheThao.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // btnXacNhan
            // 
            btnXacNhan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhan.ForeColor = Color.FromArgb(255, 128, 255);
            btnXacNhan.Location = new Point(174, 269);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(133, 61);
            btnXacNhan.TabIndex = 11;
            btnXacNhan.Text = "Xác Nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = Color.Fuchsia;
            lblKetQua.Location = new Point(43, 396);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(22, 15);
            lblKetQua.TabIndex = 12;
            lblKetQua.Text = "---";
            // 
            // chkAmNhac
            // 
            chkAmNhac.AutoSize = true;
            chkAmNhac.Location = new Point(174, 226);
            chkAmNhac.Name = "chkAmNhac";
            chkAmNhac.Size = new Size(79, 19);
            chkAmNhac.TabIndex = 13;
            chkAmNhac.Text = "Âm Nhạc ";
            chkAmNhac.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 454);
            Controls.Add(chkAmNhac);
            Controls.Add(lblKetQua);
            Controls.Add(btnXacNhan);
            Controls.Add(chkTheThao);
            Controls.Add(chkDocSach);
            Controls.Add(dtpNgaySinh);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(txtHoTen);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form Thông Tin Cá Nhân";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;

        public Label lblKetQua1 { get; private set; }

        private Label label5;
        private TextBox txtHoTen;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private DateTimePicker dtpNgaySinh;
        private CheckBox chkDocSach;
        private CheckBox chkTheThao;
        private Button btnXacNhan;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Button button1;
        private Label lblKetQua;
        private CheckBox chkAmNhac;
    }
}
