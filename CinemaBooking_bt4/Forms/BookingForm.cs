using CinemaBooking.Models;
using CinemaBooking.Services;
using System.Drawing;
namespace CinemaBooking.Forms;
public class BookingForm : Form
{
    readonly Movie movie;
    readonly BookingService service = new();
    readonly TextBox name = new() { Width = 210 };
    readonly TextBox phone = new() { Width = 210 };
    readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short, MinDate = DateTime.Today, Width = 120 };
    readonly ComboBox time = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    readonly FlowLayoutPanel seats = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };
    readonly Label summary = new() { Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleCenter };
    readonly HashSet<string> selected = new();
    readonly Button confirm = new() { Text = "XÁC NHẬN ĐẶT VÉ", Dock = DockStyle.Bottom, Height = 46 };
    public BookingForm(Movie movie)
    {
        this.movie = movie;
        Text = "Đặt vé: " + movie.Title;
        Size = new Size(680, 570);
        StartPosition = FormStartPosition.CenterParent;
        time.Items.AddRange(new object[] { "10:00", "14:00", "19:00", "21:00" });
        time.SelectedIndex = 2;
        var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 105, Padding = new Padding(10) };
        header.Controls.AddRange(new Control[] {
            new Label { Text = "Khách hàng", AutoSize = true }, name,
            new Label { Text = "SĐT", AutoSize = true }, phone,
            new Label { Text = "Ngày", AutoSize = true }, date,
            new Label { Text = "Giờ", AutoSize = true }, time,
            new Label { Text = "Suất chiếu và giá vé chỉ là dữ liệu mô phỏng.", AutoSize = true, ForeColor = Color.DarkRed }
        });
        Controls.Add(seats); Controls.Add(summary); Controls.Add(confirm); Controls.Add(header);
        date.ValueChanged += async (_, _) => await RefreshSeatsAsync();
        time.SelectedIndexChanged += async (_, _) => await RefreshSeatsAsync();
        confirm.Click += async (_, _) => await ConfirmAsync();
        Shown += async (_, _) => await RefreshSeatsAsync();
    }
    DateTime ShowTime => date.Value.Date.Add(TimeSpan.Parse(time.SelectedItem?.ToString() ?? "19:00"));
    async Task RefreshSeatsAsync()
    {
        seats.Controls.Clear(); selected.Clear(); UpdateSummary();
        try
        {
            var reserved = await service.ReservedAsync(movie.DetailUrl, ShowTime);
            for (int row = 0; row < 5; row++)
            {
                var line = new FlowLayoutPanel { Width = 620, Height = 62, WrapContents = false };
                for (int col = 1; col <= 8; col++)
                {
                    string id = $"{(char)('A' + row)}{col}";
                    bool taken = reserved.Contains(id);
                    var btn = new Button { Text = id, Width = 67, Height = 42, Enabled = !taken, BackColor = taken ? Color.LightCoral : Color.Gainsboro };
                    btn.Click += (_, _) =>
                    {
                        if (!selected.Add(id)) selected.Remove(id);
                        btn.BackColor = selected.Contains(id) ? Color.LightGreen : Color.Gainsboro;
                        UpdateSummary();
                    };
                    line.Controls.Add(btn);
                }
                seats.Controls.Add(line);
            }
        }
        catch (Exception ex) { MessageBox.Show("Không đọc được danh sách ghế: " + ex.Message); }
    }
    void UpdateSummary() => summary.Text = $"Ghế: {(selected.Count == 0 ? "Chưa chọn" : string.Join(", ", selected.Order()))} | Tổng: {selected.Count * BookingService.TicketPrice:N0} VNĐ";
    async Task ConfirmAsync()
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(phone.Text) || selected.Count == 0)
        { MessageBox.Show("Nhập tên, số điện thoại và chọn ít nhất một ghế."); return; }
        if (ShowTime <= DateTime.Now) { MessageBox.Show("Suất chiếu phải ở tương lai."); return; }
        var booking = new Booking
        {
            MovieUrl = movie.DetailUrl, MovieTitle = movie.Title,
            CustomerName = name.Text.Trim(), Phone = phone.Text.Trim(), ShowTime = ShowTime,
            Seats = selected.Order().ToList(), Total = selected.Count * BookingService.TicketPrice
        };
        try
        {
            await service.SaveAsync(booking);
            MessageBox.Show($"ĐẶT VÉ THÀNH CÔNG (MÔ PHỎNG)\nMã: {booking.Id}\nKhách: {booking.CustomerName}\nPhim: {booking.MovieTitle}\nSuất: {booking.ShowTime:dd/MM/yyyy HH:mm}\nGhế: {string.Join(", ", booking.Seats)}\nTổng: {booking.Total:N0} VNĐ\n\nĐã lưu vào bookings.json.", "Hóa đơn");
            await RefreshSeatsAsync();
        }
        catch (Exception ex) { MessageBox.Show("Không lưu được vé: " + ex.Message); await RefreshSeatsAsync(); }
    }
}
