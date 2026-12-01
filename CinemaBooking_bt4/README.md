# CinemaBooking - Lab 4 Bài 4

Ứng dụng C# Windows Forms (.NET 8) tham khảo cho bài Quản lý phòng vé.

## Chạy bằng Visual Studio 2022

1. Cài workload **.NET desktop development** và .NET 8 SDK.
2. Mở `CinemaBooking.csproj` trong Visual Studio trên Windows.
3. Restore NuGet packages (HtmlAgilityPack, Microsoft.Web.WebView2).
4. Nhấn F5.
5. Nhấn **Tải phim từ Beta Cinemas**. Chọn poster để xem chi tiết hoặc nhấn **Đặt vé**.

## Lưu dữ liệu

`%LOCALAPPDATA%\CinemaBookingLab4\movies.json` và `bookings.json`.

## Giới hạn quan trọng

- Website nguồn: https://betacinemas.vn/phim.htm. HTML thay đổi hoặc dữ liệu tải bằng JavaScript có thể khiến trình trích xuất không tìm thấy phim. Khi đó cần điều chỉnh `MovieService.FetchAsync` theo HTML thực tế / nguồn dữ liệu hợp lệ.
- Không dùng dữ liệu phim bịa đặt làm kết quả tải thật. Không có dữ liệu thì báo lỗi rõ ràng.
- Giá vé 60.000 VND, giờ chiếu, sơ đồ ghế và thanh toán đều là **mô phỏng**, không liên kết hệ thống đặt vé Beta Cinemas.
- WebView2 cần WebView2 Runtime trên máy Windows.
- Chưa build hoặc chạy thử trên Windows trong môi trường tạo mã nguồn này (không có .NET SDK).
