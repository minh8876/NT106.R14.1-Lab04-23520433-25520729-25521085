namespace bai07
{
    partial class FormThemMonAn
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnThem = new Button();
            txtTenMonAn = new TextBox();
            txtGia = new TextBox();
            txtDiaChi = new TextBox();
            txtHinhAnh = new TextBox();
            txtMoTa = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(267, 21);
            label1.Name = "label1";
            label1.Size = new Size(180, 37);
            label1.TabIndex = 0;
            label1.Text = "Thêm món ăn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 95);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên món ăn";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(130, 132);
            label3.Name = "label3";
            label3.Size = new Size(31, 20);
            label3.TabIndex = 2;
            label3.Text = "Giá";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(130, 174);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 3;
            label4.Text = "Địa chỉ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(130, 213);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 4;
            label5.Text = "Hình ảnh";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(130, 256);
            label6.Name = "label6";
            label6.Size = new Size(48, 20);
            label6.TabIndex = 5;
            label6.Text = "Mô tả";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(299, 385);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTenMonAn
            // 
            txtTenMonAn.Location = new Point(222, 92);
            txtTenMonAn.Name = "txtTenMonAn";
            txtTenMonAn.Size = new Size(304, 27);
            txtTenMonAn.TabIndex = 7;
            // 
            // txtGia
            // 
            txtGia.Location = new Point(222, 129);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(304, 27);
            txtGia.TabIndex = 8;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(222, 171);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(304, 27);
            txtDiaChi.TabIndex = 9;
            // 
            // txtHinhAnh
            // 
            txtHinhAnh.Location = new Point(222, 213);
            txtHinhAnh.Name = "txtHinhAnh";
            txtHinhAnh.Size = new Size(304, 27);
            txtHinhAnh.TabIndex = 10;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(222, 253);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(304, 111);
            txtMoTa.TabIndex = 11;
            // 
            // FormThemMonAn
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMoTa);
            Controls.Add(txtHinhAnh);
            Controls.Add(txtDiaChi);
            Controls.Add(txtGia);
            Controls.Add(txtTenMonAn);
            Controls.Add(btnThem);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemMonAn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ThemMonAn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnThem;
        private TextBox txtTenMonAn;
        private TextBox txtGia;
        private TextBox txtDiaChi;
        private TextBox txtHinhAnh;
        private TextBox txtMoTa;
    }
}