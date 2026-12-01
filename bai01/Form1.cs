using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        private string getHTML(string szURL)
        {
            WebRequest request = WebRequest.Create(szURL);
            HttpWebRequest httpRequest = request as HttpWebRequest;
            if (httpRequest != null)
            {
                httpRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                httpRequest.Timeout = 15000;
            }

            using (WebResponse response = request.GetResponse())
            using (Stream dataStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(dataStream, Encoding.UTF8))
            {
                string responseFromServer = reader.ReadToEnd();
                return responseFromServer;
            }
        }

        private async void btnGet_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();

            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ URL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrl.Focus();
                return;
            }

            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "http://" + url;
                txtUrl.Text = url;
            }

            btnGet.Enabled = false;
            rtbHtml.Text = "Đang tải nội dung HTML...";

            try
            {
                string htmlContent = await Task.Run(() => getHTML(url));
                rtbHtml.Text = htmlContent;
            }
            catch (Exception ex)
            {
                rtbHtml.Clear();
                MessageBox.Show($"Không thể tải nội dung trang web.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGet.Enabled = true;
            }
        }
    }
}
