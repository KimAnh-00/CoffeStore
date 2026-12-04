# CoffeStore – Coffee Shop Management System

## 1. Giới thiệu dự án

**CoffeStore** là ứng dụng desktop hỗ trợ quản lý các hoạt động của một quán cà phê. Hệ thống cung cấp các chức năng quản lý bán hàng, bàn, thực đơn, nhân viên, tài khoản và doanh thu.

Đây là dự án cá nhân được xây dựng nhằm vận dụng kiến thức lập trình C# Windows Forms và quản lý cơ sở dữ liệu SQL Server.

## 2. Chức năng chính

### Quản lý bán hàng
- Tạo và quản lý đơn hàng của khách.
- Chọn bàn và thêm món vào đơn hàng.
- Thực hiện thanh toán và quản lý hóa đơn.

### Quản lý bàn
- Hiển thị danh sách bàn.
- Quản lý thông tin và trạng thái của bàn.

### Quản lý thực đơn
- Quản lý danh sách đồ ăn và thức uống.
- Phân loại món theo danh mục.
- Cập nhật thông tin và giá bán của món.

### Quản lý nhân viên
- Quản lý thông tin nhân viên.
- Hỗ trợ quản lý tài khoản và đăng nhập.

### Quản lý doanh thu
- Theo dõi thông tin doanh thu.
- Hỗ trợ thống kê tình hình kinh doanh.

## 3. Công nghệ sử dụng

| Công nghệ | Mục đích sử dụng |
|---|---|
| C# | Ngôn ngữ lập trình chính |
| .NET 8 | Nền tảng phát triển ứng dụng |
| Windows Forms (WinForms) | Xây dựng giao diện ứng dụng desktop |
| SQL Server | Quản lý cơ sở dữ liệu |
| ADO.NET | Kết nối và thao tác với cơ sở dữ liệu |

## 4. Cấu trúc cơ sở dữ liệu

Dự án sử dụng SQL Server với cơ sở dữ liệu có tên **CoffeStore**.

Cơ sở dữ liệu gồm các bảng chính:

| Tên bảng | Chức năng |
|---|---|
| Account | Lưu thông tin tài khoản đăng nhập và loại tài khoản |
| Employee | Lưu thông tin nhân viên |
| Food | Lưu thông tin đồ ăn và thức uống |
| FoodType | Lưu danh mục món |
| Bill | Lưu thông tin hóa đơn |
| BillInfo | Lưu chi tiết các món trong hóa đơn |

File `db.sql` chứa câu lệnh tạo cơ sở dữ liệu, định nghĩa các bảng, thiết lập khóa ngoại, giá trị mặc định và dữ liệu mẫu.

## 5. Hướng dẫn cài đặt và chạy dự án

### Yêu cầu cài đặt

Trước khi chạy dự án, cần chuẩn bị:

- Visual Studio có hỗ trợ .NET desktop development.
- .NET 8 SDK.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

### Bước 1: Tải dự án về máy

Mở Terminal hoặc Command Prompt và thực hiện:

```bash
git clone https://github.com/KimAnh-00/CoffeStore.git
```

### Bước 2: Tạo cơ sở dữ liệu

1. Mở SQL Server Management Studio (SSMS).
2. Kết nối đến SQL Server trên máy tính.
3. Mở file `db.sql` trong thư mục dự án.
4. Nhấn Execute để chạy toàn bộ câu lệnh SQL.
5. Làm mới mục Databases và kiểm tra cơ sở dữ liệu `CoffeStore` đã được tạo thành công.

### Bước 3: Cấu hình kết nối cơ sở dữ liệu

1. Mở source code dự án bằng Visual Studio.
2. Tìm vị trí khai báo chuỗi kết nối cơ sở dữ liệu (Connection String).
3. Thay đổi tên SQL Server Instance cho phù hợp với môi trường trên máy tính.
4. Kiểm tra tên cơ sở dữ liệu được kết nối là `CoffeStore`.

### Bước 4: Chạy ứng dụng

1. Mở file Solution (`.sln`) bằng Visual Studio.
2. Khôi phục các thư viện NuGet nếu được yêu cầu.
3. Build Solution để kiểm tra lỗi.
4. Nhấn Run để khởi chạy ứng dụng.

## 6. Hình ảnh giao diện

Hình ảnh minh họa các chức năng của ứng dụng sẽ được cập nhật tại đây.

- Giao diện chính.
- Giao diện bán hàng và quản lý đơn hàng.
- Giao diện quản lý thực đơn.
- Giao diện quản lý nhân viên.
- Giao diện thống kê doanh thu.

## 7. Thông tin dự án

- **Tên dự án:** CoffeStore – Coffee Shop Management System
- **Loại dự án:** Dự án cá nhân
- **Vai trò:** Developer
- **Nền tảng:** .NET 8 Windows Forms
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Phiên bản:** 1.0.0

## 8. Tác giả

**Nguyễn Kim Anh**

- GitHub: https://github.com/KimAnh-00
