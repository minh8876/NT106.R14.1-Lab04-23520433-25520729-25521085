namespace bai01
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
            txtUrl = new TextBox();
            rtbHtml = new RichTextBox();
            btnGet = new Button();
            SuspendLayout();
            // 
            // txtUrl
            // 
            txtUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUrl.Location = new Point(137, 55);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(453, 27);
            txtUrl.TabIndex = 0;
            // 
            // rtbHtml
            // 
            rtbHtml.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbHtml.Location = new Point(137, 97);
            rtbHtml.Name = "rtbHtml";
            rtbHtml.ReadOnly = true;
            rtbHtml.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbHtml.Size = new Size(574, 282);
            rtbHtml.TabIndex = 1;
            rtbHtml.Text = "";
            // 
            // btnGet
            // 
            btnGet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGet.Location = new Point(617, 55);
            btnGet.Name = "btnGet";
            btnGet.Size = new Size(94, 29);
            btnGet.TabIndex = 2;
            btnGet.Text = "GET";
            btnGet.UseVisualStyleBackColor = true;
            btnGet.Click += btnGet_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGet);
            Controls.Add(rtbHtml);
            Controls.Add(txtUrl);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bai01";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUrl;
        private RichTextBox rtbHtml;
        private Button btnGet;
    }
}
