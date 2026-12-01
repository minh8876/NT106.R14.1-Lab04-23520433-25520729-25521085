using CinemaBooking.Models;
using CinemaBooking.Services;
using System.Drawing;
namespace CinemaBooking.Forms;
public class MainForm : Form
{
    readonly FlowLayoutPanel grid = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };
    readonly ProgressBar progress = new() { Dock = DockStyle.Bottom, Height = 22 };
    readonly Label status = new() { Dock = DockStyle.Bottom, Height = 28, Text = "Sẵn sàng", Padding = new Padding(10, 4, 0, 0) };
    readonly Button load = new() { Text = "Tải phim từ Beta Cinemas", AutoSize = true };
    readonly MovieService service = new();
    public MainForm()
    {
        Text = "Lab 4 - Quản lý phòng vé";
        Size = new Size(1080, 750);
        StartPosition = FormStartPosition.CenterScreen;
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 62, Padding = new Padding(12) };
        bar.Controls.Add(new Label { Text = "DANH SÁCH PHIM", AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), Margin = new Padding(0, 4, 30, 0) });
        bar.Controls.Add(load);
        Controls.Add(grid); Controls.Add(status); Controls.Add(progress); Controls.Add(bar);
        load.Click += async (_, _) => await LoadMoviesAsync();
        Shown += async (_, _) =>
        {
            try { Display(await Storage.ReadAsync(Storage.MoviesPath, new List<Movie>())); }
            catch (Exception ex) { status.Text = "Không đọc được cache: " + ex.Message; }
        };
    }
    async Task LoadMoviesAsync()
    {
        load.Enabled = false; progress.Value = 0; status.Text = "Đang lấy dữ liệu...";
        try
        {
            var reporter = new Progress<int>(v => progress.Value = Math.Clamp(v, 0, 100));
            var movies = await service.FetchAsync(reporter);
            await Storage.SaveAsync(Storage.MoviesPath, movies);
            Display(movies);
            status.Text = $"Đã tải {movies.Count} phim. Đã lưu movies.json.";
        }
        catch (Exception ex)
        {
            status.Text = "Lỗi tải phim: " + ex.Message;
            MessageBox.Show("Không tải được phim từ website. Nếu đã từng tải thành công, dữ liệu cũ vẫn được giữ.\n\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { load.Enabled = true; }
    }
    void Display(List<Movie> movies)
    {
        grid.Controls.Clear();
        if (movies.Count == 0) { grid.Controls.Add(new Label { Text = "Chưa có dữ liệu. Nhấn 'Tải phim từ Beta Cinemas'.", AutoSize = true }); return; }
        foreach (var movie in movies)
        {
            var card = new Panel { Width = 225, Height = 350, Margin = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            var picture = new PictureBox { Left = 12, Top = 10, Width = 198, Height = 240, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro };
            if (Uri.TryCreate(movie.PosterUrl, UriKind.Absolute, out var poster) && (poster.Scheme == "https" || poster.Scheme == "http")) picture.LoadAsync(movie.PosterUrl);
            var title = new Label { Left = 10, Top = 258, Width = 202, Height = 43, Text = movie.Title, AutoEllipsis = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            var details = new Button { Text = "Chi tiết", Left = 10, Top = 308, Width = 95 };
            var booking = new Button { Text = "Đặt vé", Left = 112, Top = 308, Width = 98 };
            details.Click += (_, _) => new MovieDetailForm(movie).ShowDialog(this);
            picture.Cursor = Cursors.Hand;
            picture.Click += (_, _) => new MovieDetailForm(movie).ShowDialog(this);
            booking.Click += (_, _) => new BookingForm(movie).ShowDialog(this);
            card.Controls.AddRange(new Control[] { picture, title, details, booking });
            grid.Controls.Add(card);
        }
    }
}
