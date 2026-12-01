# Lab 4 - Bài 6: JWT Authentication và HTTP GET

Dự án C# Windows Forms (.NET 8) kế thừa logic Bài 5 (MultipartFormDataContent cho username/password), bổ sung GET /api/v1/user/me với JWT Authorization header.

## Chạy
1. Trên Windows, mở `Lab4_Bai6.csproj` bằng Visual Studio 2022 có .NET 8 SDK và workload .NET desktop development.
2. Nhấn F5.
3. Login URL mặc định: `https://nt106.uitiot.vn/auth/token`. Nhập tài khoản hợp lệ của bạn.
4. Nhấn **Đăng nhập**, rồi **Lấy thông tin User**.
5. JSON trả về được hiển thị trong ô kết quả.

## Bảo mật và lưu ý
- Token chỉ được giữ trong bộ nhớ, không ghi file hay hiển thị lên màn hình.
- Không hardcode mật khẩu, không lưu thông tin đăng nhập.
- API cần tài khoản thật và kết nối Internet. Chưa kiểm thử request thật vì không có thông tin đăng nhập.
- Project chưa được build trong môi trường tạo mã nguồn (không có .NET SDK/Windows).
- Giao diện được tạo bằng C#, không dùng Form1.Designer.cs.
