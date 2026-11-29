namespace bai07
{
    partial class MonAnCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picHinhAnh = new PictureBox();
            lblTenMonAn = new Label();
            label2 = new Label();
            lblGia = new Label();
            label1 = new Label();
            lblDiaChi = new Label();
            label3 = new Label();
            lblDongGop = new Label();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // picHinhAnh
            // 
            picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            picHinhAnh.Location = new Point(370, 50);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(272, 339);
            picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhAnh.TabIndex = 0;
            picHinhAnh.TabStop = false;
            // 
            // lblTenMonAn
            // 
            lblTenMonAn.AutoSize = true;
            lblTenMonAn.Location = new Point(76, 65);
            lblTenMonAn.Name = "lblTenMonAn";
            lblTenMonAn.Size = new Size(86, 20);
            lblTenMonAn.TabIndex = 1;
            lblTenMonAn.Text = "Tên món ăn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 109);
            label2.Name = "label2";
            label2.Size = new Size(34, 20);
            label2.TabIndex = 2;
            label2.Text = "Giá:";
            // 
            // lblGia
            // 
            lblGia.AutoSize = true;
            lblGia.Location = new Point(134, 109);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(17, 20);
            lblGia.TabIndex = 3;
            lblGia.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 164);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 4;
            label1.Text = "Địa chỉ:";
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(195, 164);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(0, 20);
            lblDiaChi.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 213);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 6;
            label3.Text = "Đóng góp:";
            // 
            // lblDongGop
            // 
            lblDongGop.AutoSize = true;
            lblDongGop.Location = new Point(166, 213);
            lblDongGop.Name = "lblDongGop";
            lblDongGop.Size = new Size(0, 20);
            lblDongGop.TabIndex = 7;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(81, 302);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Visible = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // MonAnCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnXoa);
            Controls.Add(lblDongGop);
            Controls.Add(label3);
            Controls.Add(lblDiaChi);
            Controls.Add(label1);
            Controls.Add(lblGia);
            Controls.Add(label2);
            Controls.Add(lblTenMonAn);
            Controls.Add(picHinhAnh);
            Name = "MonAnCard";
            Size = new Size(687, 427);
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picHinhAnh;
        private Label lblTenMonAn;
        private Label label2;
        private Label lblGia;
        private Label label1;
        private Label lblDiaChi;
        private Label label3;
        private Label lblDongGop;
        private Button btnXoa;
    }
}
