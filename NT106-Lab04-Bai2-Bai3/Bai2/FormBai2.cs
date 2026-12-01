using System.Net;
using System.Text;

namespace Bai2
{
    public partial class FormBai2 : Form
    {
        public FormBai2()
        {
            InitializeComponent();
        }

        private void FormBai2_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                txtFilePath.Text = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "uit.html");
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "HTML Files (*.html;*.htm)|*.html;*.htm|All Files (*.*)|*.*",
                DefaultExt = "html",
                FileName = string.IsNullOrWhiteSpace(txtFilePath.Text)
                    ? "index.html"
                    : Path.GetFileName(txtFilePath.Text)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = sfd.FileName;
            }
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            string filePath = txtFilePath.Text.Trim();

            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter a URL.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Please enter a file save path.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
                txtUrl.Text = url;
            }

            btnDownload.Enabled = false;
            btnBrowse.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string htmlContent = await Task.Run(() => DownloadAndReadHtml(url, filePath));
                rtbHtml.Text = htmlContent;
                MessageBox.Show($"Downloaded successfully to:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDownload.Enabled = true;
                btnBrowse.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private string DownloadAndReadHtml(string url, string filePath)
        {
            using WebClient myClient = new WebClient();
            myClient.Encoding = Encoding.UTF8;
            myClient.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            myClient.DownloadFile(url, filePath);

            using Stream response = myClient.OpenRead(url);
            using StreamReader reader = new StreamReader(response, Encoding.UTF8);
            return reader.ReadToEnd();
        }
    }
}
