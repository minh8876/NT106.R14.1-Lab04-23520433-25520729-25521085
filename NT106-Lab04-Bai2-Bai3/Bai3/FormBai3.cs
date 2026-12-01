using System.Net.Http;
using System.Text;
using System.Text.Json;
using HtmlAgilityDocument = HtmlAgilityPack.HtmlDocument;

namespace Bai3
{
    public partial class FormBai3 : Form
    {
        private static readonly HttpClient httpClient = CreateHttpClient();
        private bool isWebViewInitialized = false;

        public FormBai3()
        {
            InitializeComponent();
        }

        private static HttpClient CreateHttpClient()
        {
            HttpClient client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20)
            };
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            return client;
        }

        private async void FormBai3_Load(object sender, EventArgs e)
        {
            await EnsureWebViewAsync();
            NavigateToInputUrl();
        }

        private async Task EnsureWebViewAsync()
        {
            if (isWebViewInitialized)
            {
                return;
            }

            try
            {
                await webView.EnsureCoreWebView2Async();
                webView.CoreWebView2.SourceChanged += (s, args) =>
                {
                    if (webView.Source != null && webView.Source.ToString() != "about:blank")
                    {
                        txtUrl.Text = webView.Source.ToString();
                    }
                };
                webView.CoreWebView2.NavigationStarting += (s, args) =>
                {
                    lblStatus.Text = "Loading...";
                };
                webView.CoreWebView2.NavigationCompleted += (s, args) =>
                {
                    lblStatus.Text = args.IsSuccess ? "Done" : $"Navigation failed ({args.WebErrorStatus})";
                };
                isWebViewInitialized = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2 initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string NormalizeUrl(string rawUrl)
        {
            string url = rawUrl.Trim();
            if (string.IsNullOrEmpty(url))
            {
                return string.Empty;
            }

            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            return url;
        }

        private void NavigateToInputUrl()
        {
            if (!isWebViewInitialized || webView.CoreWebView2 == null)
            {
                return;
            }

            string url = NormalizeUrl(txtUrl.Text);
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            txtUrl.Text = url;
            webView.CoreWebView2.Navigate(url);
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await EnsureWebViewAsync();
            NavigateToInputUrl();
        }

        private void txtUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLoad_Click(sender, EventArgs.Empty);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (isWebViewInitialized && webView.CoreWebView2 != null)
            {
                webView.Reload();
            }
        }

        private string GetCurrentUrl()
        {
            if (isWebViewInitialized && webView.Source != null && webView.Source.Scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return webView.Source.ToString();
            }

            return NormalizeUrl(txtUrl.Text);
        }

        private async Task<string> FetchHtmlAsync(string url)
        {
            try
            {
                return await httpClient.GetStringAsync(url);
            }
            catch
            {
                if (isWebViewInitialized && webView.CoreWebView2 != null)
                {
                    string scriptResult = await webView.ExecuteScriptAsync("document.documentElement.outerHTML");
                    return JsonSerializer.Deserialize<string>(scriptResult) ?? string.Empty;
                }
                throw;
            }
        }

        private async void btnViewSource_Click(object sender, EventArgs e)
        {
            string url = GetCurrentUrl();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter or load a URL first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusyState(true, "Fetching HTML source...");
            try
            {
                string html = await FetchHtmlAsync(url);
                FormViewSource sourceForm = new FormViewSource(url, html);
                sourceForm.Show();
                lblStatus.Text = "Done";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error";
                MessageBox.Show($"Error fetching source: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private async void btnDownFiles_Click(object sender, EventArgs e)
        {
            string url = GetCurrentUrl();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter or load a URL first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string defaultFileName = "index.html";
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri parsedUri) && !string.IsNullOrEmpty(parsedUri.Host))
            {
                defaultFileName = $"{parsedUri.Host}.html";
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "HTML Files (*.html;*.htm)|*.html;*.htm|All Files (*.*)|*.*",
                DefaultExt = "html",
                FileName = defaultFileName
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            SetBusyState(true, "Downloading HTML file...");
            try
            {
                string html = await FetchHtmlAsync(url);
                await File.WriteAllTextAsync(sfd.FileName, html, Encoding.UTF8);
                lblStatus.Text = "HTML saved";
                MessageBox.Show($"HTML file saved to:\n{sfd.FileName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error";
                MessageBox.Show($"Error downloading HTML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private async void btnDownResources_Click(object sender, EventArgs e)
        {
            string url = GetCurrentUrl();
            if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out Uri baseUri))
            {
                MessageBox.Show("Please enter or load a valid URL first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FolderBrowserDialog fbd = new FolderBrowserDialog
            {
                Description = "Select folder to save website images"
            };

            if (fbd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string saveFolder = fbd.SelectedPath;
            SetBusyState(true, "Extracting and downloading images...");

            try
            {
                string html = await FetchHtmlAsync(url);
                HtmlAgilityDocument doc = new HtmlAgilityDocument();
                doc.LoadHtml(html);

                var imgNodes = doc.DocumentNode.SelectNodes("//img");
                if (imgNodes == null || imgNodes.Count == 0)
                {
                    lblStatus.Text = "No images found";
                    MessageBox.Show("No images found on this page.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                HashSet<string> processedUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int downloadedCount = 0;
                int index = 1;

                foreach (var img in imgNodes)
                {
                    string src = img.GetAttributeValue("src", string.Empty).Trim();
                    if (string.IsNullOrEmpty(src))
                    {
                        src = img.GetAttributeValue("data-src", string.Empty).Trim();
                    }

                    if (string.IsNullOrEmpty(src))
                    {
                        continue;
                    }

                    if (src.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
                    {
                        if (SaveBase64Image(src, saveFolder, index))
                        {
                            downloadedCount++;
                            index++;
                        }
                        continue;
                    }

                    if (!Uri.TryCreate(baseUri, src, out Uri imageUri))
                    {
                        continue;
                    }

                    if (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps)
                    {
                        continue;
                    }

                    string absoluteUrl = imageUri.AbsoluteUri;
                    if (!processedUrls.Add(absoluteUrl))
                    {
                        continue;
                    }

                    try
                    {
                        using HttpResponseMessage response = await httpClient.GetAsync(imageUri);
                        if (!response.IsSuccessStatusCode)
                        {
                            continue;
                        }

                        byte[] imageBytes = await response.Content.ReadAsByteArrayAsync();
                        if (imageBytes.Length == 0)
                        {
                            continue;
                        }

                        string contentType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
                        string fileName = BuildUniqueImagePath(saveFolder, imageUri, contentType, index);
                        await File.WriteAllBytesAsync(fileName, imageBytes);
                        downloadedCount++;
                        index++;
                        lblStatus.Text = $"Downloaded {downloadedCount} image(s)...";
                    }
                    catch
                    {
                    }
                }

                lblStatus.Text = $"Downloaded {downloadedCount} image(s)";
                MessageBox.Show($"Downloaded {downloadedCount} image(s) to:\n{saveFolder}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error";
                MessageBox.Show($"Error downloading resources: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private bool SaveBase64Image(string dataUri, string folder, int index)
        {
            try
            {
                int commaIndex = dataUri.IndexOf(',');
                if (commaIndex < 0)
                {
                    return false;
                }

                string meta = dataUri.Substring(0, commaIndex).ToLowerInvariant();
                string base64Data = dataUri.Substring(commaIndex + 1);
                byte[] bytes = Convert.FromBase64String(base64Data);

                string ext = ".png";
                if (meta.Contains("jpeg") || meta.Contains("jpg")) ext = ".jpg";
                else if (meta.Contains("gif")) ext = ".gif";
                else if (meta.Contains("webp")) ext = ".webp";
                else if (meta.Contains("svg")) ext = ".svg";

                string filePath = GetNonConflictingPath(folder, $"embedded_image_{index}", ext);
                File.WriteAllBytes(filePath, bytes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string BuildUniqueImagePath(string folder, Uri imageUri, string contentType, int index)
        {
            string rawName = Path.GetFileName(Uri.UnescapeDataString(imageUri.AbsolutePath));
            foreach (char invalidChar in Path.GetInvalidFileNameChars())
            {
                rawName = rawName.Replace(invalidChar, '_');
            }

            string baseName = Path.GetFileNameWithoutExtension(rawName);
            string ext = Path.GetExtension(rawName);

            if (string.IsNullOrWhiteSpace(baseName))
            {
                baseName = $"image_{index}";
            }

            if (string.IsNullOrWhiteSpace(ext) || ext.Length > 6)
            {
                ext = GetExtensionFromContentType(contentType);
            }

            return GetNonConflictingPath(folder, baseName, ext);
        }

        private string GetExtensionFromContentType(string contentType)
        {
            return contentType.ToLowerInvariant() switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/webp" => ".webp",
                "image/svg+xml" => ".svg",
                "image/bmp" => ".bmp",
                "image/x-icon" or "image/vnd.microsoft.icon" => ".ico",
                _ => ".jpg"
            };
        }

        private string GetNonConflictingPath(string folder, string baseName, string ext)
        {
            string candidate = Path.Combine(folder, baseName + ext);
            int counter = 1;
            while (File.Exists(candidate))
            {
                candidate = Path.Combine(folder, $"{baseName}_{counter}{ext}");
                counter++;
            }
            return candidate;
        }

        private void SetBusyState(bool busy, string statusText = null)
        {
            btnLoad.Enabled = !busy;
            btnReload.Enabled = !busy;
            btnViewSource.Enabled = !busy;
            btnDownFiles.Enabled = !busy;
            btnDownResources.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            if (!string.IsNullOrEmpty(statusText))
            {
                lblStatus.Text = statusText;
            }
        }
    }
}
