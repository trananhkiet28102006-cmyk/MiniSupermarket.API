# Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini (Snack Box POS)

**Sinh viên:** Trần Anh Kiệt — Lập trình ứng dụng .NET Core (Buổi 2, 3 & 4)

Hệ thống Client-Server gồm **ASP.NET Core Web API (.NET 9 + EF Core 8 Code-First + MySQL/MariaDB XAMPP + JWT RBAC)** và **Windows Forms (.NET 9 Single-Form Shell Architecture)**.

---

## 1. Kiến trúc Giao diện Buổi 4 (`FormMainShell` & Dynamic Child Forms)

Ứng dụng WinForms sử dụng kiến trúc **Single-Form Shell** (`1280 x 720`):
- **`panelSidebar` (Left, 230px):** Thanh điều hướng chức năng, làm nổi bật nút đang chọn (`HighlightActiveButton`) và nút **Đăng xuất** xóa phiên `SessionManager`, quay lại `FormLogin`.
- **`panelTopHeader` (Top, 60px):** Hiển thị tiêu đề phân hệ đang mở (`lblTitle`) và thông tin nhân viên + vai trò (`lblUserInfo`).
- **`panelMainContent` (Fill):** Vùng nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), tự động đóng & giải phóng Form cũ khi chuyển màn hình.

### Danh sách các Form con nghiệp vụ
1. **`FormPOS`:** Quầy bán hàng POS — quét mã vạch (`Enter`), giỏ hàng `dgvCart`, tra cứu khách hàng thân thiết theo SĐT để tích điểm, tính tiền thừa tự động, thanh toán nhanh (`F9`) hoặc hủy giỏ hàng.
2. **`FormCategoryManagement`:** Quản lý danh mục nhóm hàng (CRUD + tìm kiếm).
3. **`FormProductManagement`:** Quản lý sản phẩm & tồn kho — lọc theo nhóm hàng, tìm theo mã vạch/tên, CRUD với `ComboBox` danh mục và `NumericUpDown` giá/tồn kho.
4. **`FormCustomerManagement`:** Quản lý khách hàng thân thiết (CRUD + tìm kiếm, địa chỉ chuẩn hành chính mới **Phường, TP. Hồ Chí Minh**).
5. **`FormQuickReport`:** Báo cáo doanh thu nhanh theo ngày hoặc toàn thời gian với 3 thẻ KPI (*Tổng số hóa đơn*, *Tổng doanh thu*, *Mặt hàng bán chạy nhất*), áp dụng **phân quyền hai lớp (Defense-in-Depth)** ở cả Sidebar và cấp Action.
6. **`FormUserManagement`:** Quản trị tài khoản nhân viên 3 vai trò, đặt lại mật khẩu và khóa/mở khóa tài khoản.

---

## 2. Bảng Phân quyền 3 Vai trò (RBAC)

| Vai trò (`Role`) | Màn hình mặc định | Các chức năng được phép mở | Chức năng bị chặn |
|---|---|---|---|
| **`Admin`** | `FormCategoryManagement` | Toàn bộ 6 phân hệ (`POS`, `Danh mục`, `Sản phẩm`, `Khách hàng`, `Báo cáo`, `Tài khoản`) | Không bị chặn |
| **`Cashier`** | `FormPOS` | Bán hàng bằng mã vạch, xem và thêm khách hàng, sửa thông tin liên hệ và tên khách | Xem danh sách, tìm theo tên, thêm/sửa/xóa sản phẩm, quản lý danh mục, xóa khách, chỉnh điểm và hạng, báo cáo, quản trị tài khoản |
| **`Warehouse`** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Khách hàng, Báo cáo doanh thu, Quản trị tài khoản |

### Bộ 15 tài khoản kiểm thử (Mật khẩu mặc định: `123456`)
- **`Admin` (4):** `admin01`, `admin02`, `admin_backup`, `supervisor`
- **`Cashier` (6):** `cashier01`, `cashier02`, `cashier03`, `cashier04`, `cashier05`, `cashier06`
- **`Warehouse` (5):** `ware01`, `ware02`, `ware03`, `ware04`, `ware05`

---

Khách do Cashier tạo bắt đầu ở hạng Chuẩn với 0 điểm. Chỉ Admin được điều chỉnh điểm và hạng thủ công. Thanh toán vẫn tự động tích điểm. Cashier chỉ quét hoặc nhập chính xác mã vạch. Chỉ Admin được mở danh sách bằng F2 tại quầy.

## 3. Cơ sở dữ liệu 6 bảng cốt lõi (`MiniSupermarketDb` - MySQL XAMPP)

1. `Users` (15 dòng) — địa chỉ chuẩn Phường, TP. Hồ Chí Minh
2. `Categories` (15 dòng)
3. `Products` (30 dòng — mã vạch `893456789001` → `893456789030`)
4. `Customers` (15 dòng — SĐT mẫu `0901122334`, địa chỉ chuẩn Phường, TP. Hồ Chí Minh)
5. `Orders` (15 dòng)
6. `OrderDetails` (20 dòng)

---

## 4. Hướng dẫn chạy

1. Bật **MySQL** (và **Apache** nếu xem `http://localhost/phpmyadmin`) trong **XAMPP Control Panel**.
2. Mở `Mini-SuperMarket-trananhkiet.sln` trong Visual Studio.
3. Chạy **`MiniSupermarket.API`** (profile `https` — cổng `https://localhost:7123`).
4. Nhấp phải **`MiniSupermarket.WinForms`** → **Debug → Start New Instance**, đăng nhập thử lần lượt bằng `admin01`, `cashier01`, `ware01` (mật khẩu `123456`).
