# Khung Hình

Bài thực hành cá nhân Phát triển ứng dụng Thương mại điện tử.

Nguyễn Quang Đức · MSSV 31241026319 · Mã học phần 26C1INF50902702

## Chức năng

- Danh mục có sẵn 5 phim minh họa thuộc 3 thể loại. Người xem lọc thể loại, tìm tên và mở chi tiết phim.
- Tài khoản quản trị thêm, xem, sửa và xóa phim hoặc thể loại. Khi thêm hoặc sửa phim, có thể tải ảnh JPG, PNG hoặc WebP tối đa 5 MB. Ảnh được lưu trong thư mục App_Data/posters và đường dẫn ảnh được lưu trong SQL Server. Phim mới có ảnh mặc định.
- Giỏ hàng theo phiên hỗ trợ thêm phim, cập nhật số lượng, xóa và tính tổng. Checkout kiểm tra thông tin giao hàng, lưu đơn và các dòng hàng trong SQL Server, rồi hiện mã xác nhận. Hình thức thanh toán minh họa là trả tiền khi nhận hàng.
- Email xác nhận được gửi khi cấu hình SMTP. Đơn được ghi trước bước gửi email.

## Chạy trên máy

Cần .NET 10 SDK và SQL Server. Cấu hình Development mặc định dùng SQL Server Express trên máy Windows, instance `.\SQLEXPRESS`, xác thực Windows và database `KhungHinh_31241026319`.

```powershell
cd ASP-CORE/SourceCode
dotnet restore
dotnet run
```

Mở **http://127.0.0.1:5286**. Lần chạy Development đầu tiên tạo hoặc cập nhật cơ sở dữ liệu và thêm dữ liệu mẫu bằng EF Core Migrations. Tài khoản Windows cần quyền tạo database hoặc quyền cập nhật database đã được cấp. Đổi chuỗi kết nối, nếu cần, qua biến môi trường `ConnectionStrings__DefaultConnection` hoặc .NET user secrets.

### Bật quyền quản trị

1. Mở **Đăng nhập** rồi chọn đăng ký tài khoản. Ở chế độ Development, bấm liên kết xác nhận thử nghiệm xuất hiện cuối quá trình đăng ký.
2. Mở Terminal tại thư mục `SourceCode` và chạy `dotnet run -- --grant-admin email-cua-ban@example.com` bằng email vừa đăng ký.
3. Đăng xuất rồi đăng nhập lại. Liên kết **Quản lý** sẽ xuất hiện. Từ đó mở danh sách phim hoặc thể loại.

### Cấu hình email xác nhận

Đặt `Email:Address` và `Email:AppPassword` trong .NET user secrets ở máy phát triển. Trên hosting, dùng `Email__Address` và `Email__AppPassword` trong cấu hình riêng. Mặc định SMTP dùng `smtp.gmail.com`, cổng 587, bật TLS. Khi chưa có cấu hình email, Checkout vẫn lưu đơn và hiển thị xác nhận.

## Cấu trúc

- `SourceCode/Controllers`, `Models`, `Views`: luồng MVC cho danh mục, quản lý, giỏ hàng và checkout.
- `SourceCode/Data/Migrations`: migration Identity và các bảng `Genres`, `Movies`, `Orders`, `OrderItems`, `ShippingDetails`. Mỗi dòng đơn hàng lưu tên và đơn giá tại thời điểm đặt.
- `SourceCode/wwwroot/posters`: tài nguyên ảnh minh họa tạo cho bài, kèm ảnh mặc định.
- `SourceCode/App_Data/posters`: ảnh tải lên trong lúc chạy. Giữ thư mục dữ liệu này khi cập nhật bản triển khai.

## Chuẩn bị triển khai

Trong `SourceCode`, cấu hình kết nối tới SQL Server của hosting, sau đó chạy `dotnet tool restore` và `dotnet ef database update` để áp dụng migration. Tạo bản Release bằng `dotnet publish -c Release -o ./publish`. Đặt chuỗi kết nối và, nếu dùng, thông tin SMTP trong cấu hình riêng của hosting. Cho ứng dụng quyền ghi vào `App_Data/posters`. Hình ảnh upload đã tạo ở máy local cần được chuyển riêng nếu dùng chung cơ sở dữ liệu.
