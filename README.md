# Snack Box • Cửa hàng đồ ăn vặt tuổi thơ

Trần Anh Kiệt — Lập trình ứng dụng .NET Core, Buổi 2 và 3

WinForms gọi ASP.NET Core Web API qua HTTPS. Backend dùng EF Core 8.0.11 Code-First trên .NET 9 để đọc và ghi SQL Server bằng LINQ bất đồng bộ.

## Chạy trong Visual Studio

1. Mở `Mini-SuperMarket-trananhkiet.sln` với .NET 9 SDK và khôi phục NuGet.
2. Kiểm tra `ConnectionStrings.DefaultConnection` trong `MiniSupermarket.API/appsettings.json`. Mặc định dùng SQL Server trên máy hiện tại (Server=.), Windows Authentication và MiniSupermarketDb. Với SQL Express, dùng `Server=.\\SQLEXPRESS` trong JSON. Tài khoản Windows cần quyền tạo cơ sở dữ liệu và bảng. Nếu đã có database cùng tên từ bài khác, chọn tên mới trước khi chạy.
3. Chạy MiniSupermarket.API bằng profile **https**. Chấp nhận chứng chỉ HTTPS phát triển nếu Visual Studio yêu cầu. Trong Development, API tự áp dụng các migration còn thiếu khi khởi động. Có thể chạy thủ công bằng `Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API` trong Package Manager Console. Ba migration đã có trong mã nguồn.
4. Mở [Swagger](https://localhost:7123/swagger), giữ API chạy. Nhấp phải MiniSupermarket.WinForms, chọn Debug → Start New Instance. Đăng nhập rồi chọn nhóm hàng hoặc khách hàng.
5. Nếu lỗi mã hóa SQL Server, kiểm tra kết nối tới cùng instance trong SSMS bằng tài khoản Windows đang chạy Visual Studio. Nếu WinForms báo không kết nối được, kiểm tra API đã khởi động thành công trên cổng 7123.

## Đăng nhập Buổi 2

Tài khoản mẫu chỉ dùng để thực hành trên máy cá nhân. Cả admin và cashier dùng mật khẩu 123456. Cả hai có thể quản lý nhóm hàng, xem, thêm, sửa và tìm khách hàng. Chỉ admin được xóa khách hàng và gọi GET /api/categories/admin-dashboard. Cả hai gọi được GET /api/categories/staff-pos.

Trong Swagger, gọi POST /api/auth/login với username và password. Sao chép giá trị token, nhấn Authorize và dán token không kèm chữ Bearer. Token hết hạn sau 2 giờ hoặc khi API khởi động lại. Khi đó mở lại WinForms để đăng nhập. Tên khách hàng dài 2–100 ký tự, số điện thoại gồm 10 chữ số bắt đầu bằng 0, địa chỉ tối đa 200 ký tự và điểm từ 0 đến 1.000.000.

## Dữ liệu và chức năng

- InitialCreateDatabase tạo Categories với 5 nhóm đồ ăn vặt và Products với mã vạch duy nhất. Một nhóm có nhiều sản phẩm. Không xóa nhóm đang có sản phẩm.
- AddCustomersTable tạo Customers với 3 khách hàng mẫu. Số điện thoại duy nhất, điểm mặc định 0 và hạng mặc định Chuẩn.
- Hai đường dẫn `/api/categories` và `/api/customers` hỗ trợ GET danh sách, POST thêm, GET/PUT/DELETE theo `/{id}` và GET `/search?keyword=...`. Tìm nhóm theo tên, khách theo tên hoặc số điện thoại. Khi sửa, mã trong nội dung phải khớp mã trên đường dẫn.
- SeedSnackBoxProducts thêm 20 sản phẩm mẫu, mỗi nhóm có 4 món. Mã vạch, giá và tồn kho chỉ dùng để thực hành. Chưa có màn hình quản lý sản phẩm.

## Kiểm tra lưu dữ liệu

1. Trong SSMS, kiểm tra lần khởi tạo đầu bằng các truy vấn dưới đây.
2. Thêm nhóm “Bánh thử” và một khách có số điện thoại mới trong WinForms. Tìm theo tên nhóm và một phần số điện thoại. Chọn từng dòng, sửa mô tả và điểm rồi tải lại.
3. Tắt cả hai ứng dụng, mở lại và đối chiếu với SSMS. Xóa hai dòng vừa thêm, kiểm tra lại danh sách. Dùng file MiniSupermarket.API.http để thử thêm các yêu cầu API.

```sql
USE MiniSupermarketDb;
SELECT * FROM dbo.__EFMigrationsHistory;
SELECT * FROM dbo.Categories ORDER BY CategoryId;
SELECT * FROM dbo.Products ORDER BY ProductId;
SELECT * FROM dbo.Customers ORDER BY CustomerId;
```

Tham khảo mã Buổi 2 của [Nguyễn Thành Nhân](https://github.com/nhan0706/Mini-SuperMarket-NguyenThanhNhan/tree/buoi_02).
