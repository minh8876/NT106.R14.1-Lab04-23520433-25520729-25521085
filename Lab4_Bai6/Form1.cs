using System.Drawing;
using Lab4_Bai6.Services;

namespace Lab4_Bai6;
public sealed class Form1 : Form
{
    private readonly ApiService api = new();
    private readonly TextBox txtUrl = new() { Width = 460, Text = ApiService.LoginUrl };
    private readonly TextBox txtUsername = new() { Width = 260 };
    private readonly TextBox txtPassword = new() { Width = 260, UseSystemPasswordChar = true };
    private readonly Button btnLogin = new() { Text = "Đăng nhập", Width = 120 };
    private readonly Button btnGetUser = new() { Text = "Lấy thông tin User", Width = 160, Enabled = false };
    private readonly Button btnLogout = new() { Text = "Đăng xuất", Width = 120, Enabled = false };
    private readonly RichTextBox rtbResult = new() { Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 11), WordWrap = false };
    private readonly Label lblStatus = new() { Text = "Chưa đăng nhập", Dock = DockStyle.Bottom, Height = 30, Padding = new Padding(10, 5, 0, 0) };

    public Form1()
    {
        Text = "Lab 4 - Bài 6 | JWT và thông tin người dùng";
        Size = new Size(850, 650);
        MinimumSize = new Size(730, 520);
        StartPosition = FormStartPosition.CenterScreen;
        var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 182, ColumnCount = 2, RowCount = 4, Padding = new Padding(14) };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.Controls.Add(new Label { Text = "Login API URL", AutoSize = true }, 0, 0);
        top.Controls.Add(txtUrl, 1, 0);
        top.Controls.Add(new Label { Text = "Username", AutoSize = true }, 0, 1);
        top.Controls.Add(txtUsername, 1, 1);
        top.Controls.Add(new Label { Text = "Password", AutoSize = true }, 0, 2);
        top.Controls.Add(txtPassword, 1, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.AddRange(new Control[] { btnLogin, btnGetUser, btnLogout });
        top.Controls.Add(actions, 1, 3);
        var title = new Label { Text = "Kết quả GET /api/v1/user/me (JSON)", Dock = DockStyle.Top, Height = 36, Font = new Font("Segoe UI", 12, FontStyle.Bold), Padding = new Padding(12, 6, 0, 0) };
        Controls.Add(rtbResult);
        Controls.Add(lblStatus);
        Controls.Add(title);
        Controls.Add(top);
        btnLogin.Click += async (_, _) => await LoginAsync();
        btnGetUser.Click += async (_, _) => await GetUserAsync();
        btnLogout.Click += (_, _) => { api.Logout(); rtbResult.Clear(); lblStatus.Text = "Đã đăng xuất"; SyncButtons(); };
        FormClosed += (_, _) => api.Dispose();
    }

    private void SyncButtons()
    {
        btnGetUser.Enabled = api.IsLoggedIn;
        btnLogout.Enabled = api.IsLoggedIn;
    }

    private async Task LoginAsync()
    {
        var url = txtUrl.Text.Trim();
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Nhập HTTPS Login URL, Username và Password hợp lệ.");
            return;
        }
        btnLogin.Enabled = false;
        btnGetUser.Enabled = false;
        rtbResult.Clear();
        lblStatus.Text = "Đang đăng nhập...";
        try
        {
            await api.LoginAsync(url, txtUsername.Text.Trim(), txtPassword.Text);
            txtPassword.Clear();
            lblStatus.Text = "Đăng nhập thành công. JWT được giữ trong bộ nhớ.";
            rtbResult.Text = "Đăng nhập thành công!\nNhấn 'Lấy thông tin User' để gửi GET request kèm Bearer token.";
        }
        catch (Exception ex) { lblStatus.Text = "Đăng nhập thất bại"; rtbResult.Text = "Lỗi: " + ex.Message; }
        finally { btnLogin.Enabled = true; SyncButtons(); }
    }

    private async Task GetUserAsync()
    {
        btnGetUser.Enabled = false;
        lblStatus.Text = "Đang gửi GET /api/v1/user/me...";
        try
        {
            rtbResult.Text = await api.GetProfileAsync();
            lblStatus.Text = "Đã nhận thông tin người dùng từ Server.";
        }
        catch (Exception ex) { rtbResult.Text = "Lỗi: " + ex.Message; lblStatus.Text = "Không lấy được thông tin User"; }
        finally { SyncButtons(); }
    }
}
