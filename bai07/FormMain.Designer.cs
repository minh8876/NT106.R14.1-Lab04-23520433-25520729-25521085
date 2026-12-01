namespace bai07
{
    partial class FormMain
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
            btnAnGiGio = new Button();
            btnThemMonAn = new Button();
            tabMain = new TabControl();
            tabAll = new TabPage();
            flpAll = new FlowLayoutPanel();
            tabMyDishes = new TabPage();
            flpMyDishes = new FlowLayoutPanel();
            label2 = new Label();
            label3 = new Label();
            cboPage = new ComboBox();
            cboPageSize = new ComboBox();
            panel1 = new Panel();
            prgLoading = new ProgressBar();
            lnkAuthAction = new LinkLabel();
            lblAuthStatus = new Label();
            tabMain.SuspendLayout();
            tabAll.SuspendLayout();
            tabMyDishes.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(284, 18);
            label1.Name = "label1";
            label1.Size = new Size(226, 37);
            label1.TabIndex = 0;
            label1.Text = "HÔM NAY ĂN GÌ?";
            // 
            // btnAnGiGio
            // 
            btnAnGiGio.Location = new Point(85, 26);
            btnAnGiGio.Name = "btnAnGiGio";
            btnAnGiGio.Size = new Size(110, 29);
            btnAnGiGio.TabIndex = 1;
            btnAnGiGio.Text = "Ăn gì giờ?";
            btnAnGiGio.UseVisualStyleBackColor = true;
            btnAnGiGio.Click += btnAnGiGio_Click;
            // 
            // btnThemMonAn
            // 
            btnThemMonAn.Location = new Point(605, 26);
            btnThemMonAn.Name = "btnThemMonAn";
            btnThemMonAn.Size = new Size(125, 29);
            btnThemMonAn.TabIndex = 2;
            btnThemMonAn.Text = "Thêm món ăn";
            btnThemMonAn.UseVisualStyleBackColor = true;
            btnThemMonAn.Click += btnThemMonAn_Click;
            // 
            // tabMain
            // 
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Controls.Add(tabAll);
            tabMain.Controls.Add(tabMyDishes);
            tabMain.Location = new Point(85, 77);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(645, 293);
            tabMain.TabIndex = 3;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabAll
            // 
            tabAll.Controls.Add(flpAll);
            tabAll.Location = new Point(4, 29);
            tabAll.Name = "tabAll";
            tabAll.Padding = new Padding(3);
            tabAll.Size = new Size(637, 260);
            tabAll.TabIndex = 0;
            tabAll.Text = "All";
            tabAll.UseVisualStyleBackColor = true;
            // 
            // flpAll
            // 
            flpAll.AutoScroll = true;
            flpAll.Dock = DockStyle.Fill;
            flpAll.FlowDirection = FlowDirection.TopDown;
            flpAll.Location = new Point(3, 3);
            flpAll.Name = "flpAll";
            flpAll.Padding = new Padding(5);
            flpAll.Size = new Size(631, 254);
            flpAll.TabIndex = 0;
            flpAll.WrapContents = false;
            // 
            // tabMyDishes
            // 
            tabMyDishes.Controls.Add(flpMyDishes);
            tabMyDishes.Location = new Point(4, 29);
            tabMyDishes.Name = "tabMyDishes";
            tabMyDishes.Padding = new Padding(3);
            tabMyDishes.Size = new Size(637, 260);
            tabMyDishes.TabIndex = 1;
            tabMyDishes.Text = "Tôi đóng góp";
            tabMyDishes.UseVisualStyleBackColor = true;
            // 
            // flpMyDishes
            // 
            flpMyDishes.AutoScroll = true;
            flpMyDishes.Dock = DockStyle.Fill;
            flpMyDishes.Location = new Point(3, 3);
            flpMyDishes.Name = "flpMyDishes";
            flpMyDishes.Padding = new Padding(5);
            flpMyDishes.Size = new Size(631, 254);
            flpMyDishes.TabIndex = 0;
            flpMyDishes.WrapContents = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(498, 382);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 4;
            label2.Text = "Page";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(626, 382);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 5;
            label3.Text = "Page size";
            // 
            // cboPage
            // 
            cboPage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cboPage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPage.FormattingEnabled = true;
            cboPage.Location = new Point(545, 379);
            cboPage.Name = "cboPage";
            cboPage.Size = new Size(60, 28);
            cboPage.TabIndex = 6;
            cboPage.SelectedIndexChanged += cboPage_SelectedIndexChanged;
            // 
            // cboPageSize
            // 
            cboPageSize.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.FormattingEnabled = true;
            cboPageSize.Location = new Point(702, 379);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(70, 28);
            cboPageSize.TabIndex = 7;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(prgLoading);
            panel1.Controls.Add(lnkAuthAction);
            panel1.Controls.Add(lblAuthStatus);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 411);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 39);
            panel1.TabIndex = 8;
            // 
            // prgLoading
            // 
            prgLoading.Location = new Point(429, 5);
            prgLoading.Name = "prgLoading";
            prgLoading.Size = new Size(175, 29);
            prgLoading.TabIndex = 2;
            // 
            // lnkAuthAction
            // 
            lnkAuthAction.AutoSize = true;
            lnkAuthAction.Location = new Point(226, 9);
            lnkAuthAction.Name = "lnkAuthAction";
            lnkAuthAction.Size = new Size(46, 20);
            lnkAuthAction.TabIndex = 1;
            lnkAuthAction.TabStop = true;
            lnkAuthAction.Text = "Login";
            lnkAuthAction.LinkClicked += lnkAuthAction_LinkClicked;
            // 
            // lblAuthStatus
            // 
            lblAuthStatus.AutoSize = true;
            lblAuthStatus.Location = new Point(11, 9);
            lblAuthStatus.Name = "lblAuthStatus";
            lblAuthStatus.Size = new Size(118, 20);
            lblAuthStatus.TabIndex = 0;
            lblAuthStatus.Text = "Unauthenticated";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(cboPageSize);
            Controls.Add(cboPage);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tabMain);
            Controls.Add(btnThemMonAn);
            Controls.Add(btnAnGiGio);
            Controls.Add(label1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hôm nay ăn gì?";
            Load += FormMain_Load;
            tabMain.ResumeLayout(false);
            tabAll.ResumeLayout(false);
            tabMyDishes.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnAnGiGio;
        private Button btnThemMonAn;
        private TabControl tabMain;
        private TabPage tabAll;
        private TabPage tabMyDishes;
        private FlowLayoutPanel flpAll;
        private FlowLayoutPanel flpMyDishes;
        private Label label2;
        private Label label3;
        private ComboBox cboPage;
        private ComboBox cboPageSize;
        private Panel panel1;
        private ProgressBar prgLoading;
        private LinkLabel lnkAuthAction;
        private Label lblAuthStatus;
    }
}