using System;
using System.Windows.Forms;

namespace bai07
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Username và Password.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            lnkSignup.Enabled = false;

            try
            {
                ApiResult<UserInfo> result = await ApiService.LoginAsync(username, password);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                btnLogin.Enabled = true;
                lnkSignup.Enabled = true;
            }
        }

        private void lnkSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FormSignup frmSignup = new FormSignup())
            {
                if (frmSignup.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = frmSignup.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
