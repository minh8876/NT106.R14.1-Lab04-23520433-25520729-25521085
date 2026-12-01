using CinemaBooking.Models;
using Microsoft.Web.WebView2.WinForms;
namespace CinemaBooking.Forms;
public class MovieDetailForm : Form
{
    public MovieDetailForm(Movie movie)
    {
        Text = "Chi tiết: " + movie.Title;
        Size = new Size(1000, 750);
        StartPosition = FormStartPosition.CenterParent;
        var web = new WebView2 { Dock = DockStyle.Fill };
        var book = new Button { Text = "Đặt vé (mô phỏng)", Dock = DockStyle.Bottom, Height = 42 };
        book.Click += (_, _) => new BookingForm(movie).ShowDialog(this);
        Controls.Add(web); Controls.Add(book);
        Shown += async (_, _) =>
        {
            try { await web.EnsureCoreWebView2Async(); web.CoreWebView2.Navigate(movie.DetailUrl); }
            catch (Exception ex) { MessageBox.Show("Không mở được WebView2: " + ex.Message); }
        };
    }
}
