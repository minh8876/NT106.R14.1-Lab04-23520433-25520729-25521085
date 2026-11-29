using System;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace bai05
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ URL, Username và Password.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            rtbResult.Clear();

            try
            {
                using (var content = new MultipartFormDataContent())
                {
                    content.Add(new StringContent(username), "username");
                    content.Add(new StringContent(password), "password");

                    HttpResponseMessage response = await httpClient.PostAsync(url, content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    JObject responseObject;
                    try
                    {
                        responseObject = JObject.Parse(responseString);
                    }
                    catch
                    {
                        rtbResult.Text = $"HTTP {(int)response.StatusCode}\n{responseString}";
                        return;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = responseObject["detail"]?.ToString() ?? responseString;
                        rtbResult.Text = detail;
                        return;
                    }

                    string tokenType = responseObject["token_type"]?.ToString() ?? string.Empty;
                    string accessToken = responseObject["access_token"]?.ToString() ?? string.Empty;

                    rtbResult.Text = $"{tokenType} {accessToken}\n\nĐăng nhập thành công";
                }
            }
            catch (Exception ex)
            {
                rtbResult.Text = $"Lỗi kết nối: {ex.Message}";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
