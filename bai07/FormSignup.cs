using System;
using System.Windows.Forms;

namespace bai07
{
    public partial class FormSignup : Form
    {
        public string RegisteredUsername { get; private set; }
        public FormSignup()
        {
            InitializeComponent(); 
            if (cboLanguage.Items.Count == 0)
            {
                cboLanguage.Items.Add("vi");
                cboLanguage.Items.Add("en");
            }
            cboLanguage.SelectedIndex = 0;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Username, Password và Email.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SignupRequest request = new SignupRequest
            {
                Username = username,
                Password = password,
                Email = email,
                FirstName = txtFirstname.Text.Trim(),
                LastName = txtLastname.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Birthday = dtpBirthday.Value.ToString("yyyy-MM-dd"),
                Language = cboLanguage.SelectedItem != null ? cboLanguage.SelectedItem.ToString() : "vi",
                Sex = rbMale.Checked ? 0 : 1
            };

            btnSubmit.Enabled = false;

            try
            {
                ApiResult<string> result = await ApiService.SignupAsync(request);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Đăng ký thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RegisteredUsername = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                btnSubmit.Enabled = true;
            }
        }
    }
}
