namespace bai07
{
    partial class FormSignup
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
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtPhone = new TextBox();
            dtpBirthday = new DateTimePicker();
            cboLanguage = new ComboBox();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(239, 27);
            label1.Name = "label1";
            label1.Size = new Size(226, 37);
            label1.TabIndex = 0;
            label1.Text = "HÔM NAY ĂN GÌ?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 85);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(113, 119);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 151);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(113, 186);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 4;
            label5.Text = "First name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(113, 215);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 5;
            label6.Text = "Last name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(113, 249);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 6;
            label7.Text = "Phone";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(113, 284);
            label8.Name = "label8";
            label8.Size = new Size(64, 20);
            label8.TabIndex = 7;
            label8.Text = "Birthday";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(113, 321);
            label9.Name = "label9";
            label9.Size = new Size(74, 20);
            label9.TabIndex = 8;
            label9.Text = "Language";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(113, 353);
            label10.Name = "label10";
            label10.Size = new Size(32, 20);
            label10.TabIndex = 9;
            label10.Text = "Sex";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(215, 82);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(344, 27);
            txtUsername.TabIndex = 10;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(215, 116);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(344, 27);
            txtPassword.TabIndex = 11;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(215, 148);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(344, 27);
            txtEmail.TabIndex = 12;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(215, 181);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(344, 27);
            txtFirstname.TabIndex = 13;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(215, 214);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(344, 27);
            txtLastname.TabIndex = 14;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(215, 246);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(344, 27);
            txtPhone.TabIndex = 15;
            // 
            // dtpBirthday
            // 
            dtpBirthday.Location = new Point(215, 280);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(250, 27);
            dtpBirthday.TabIndex = 16;
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Location = new Point(215, 313);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(151, 28);
            cboLanguage.TabIndex = 17;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Checked = true;
            rbMale.Location = new Point(215, 351);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(63, 24);
            rbMale.TabIndex = 18;
            rbMale.TabStop = true;
            rbMale.Text = "Male";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(348, 351);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(78, 24);
            rbFemale.TabIndex = 19;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(295, 381);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 20;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // FormSignup
            // 
            AcceptButton = btnSubmit;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(rbFemale);
            Controls.Add(rbMale);
            Controls.Add(cboLanguage);
            Controls.Add(dtpBirthday);
            Controls.Add(txtPhone);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSignup";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hôm nay ăn gì? - Signup";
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
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtPhone;
        private DateTimePicker dtpBirthday;
        private ComboBox cboLanguage;
        private RadioButton rbMale;
        private RadioButton rbFemale;
        private Button btnSubmit;
    }
}