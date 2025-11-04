#  HỆ THỐNG QUẢN LÝ BÁN HÀNG QUÁN CÀ PHÊ - MÔ HÌNH SaaS

##  Giới thiệu

**CoffeeShop SaaS Management System** là hệ thống quản lý bán hàng dành cho các quán cà phê, được thiết kế theo mô hình **Software as a Service (SaaS)**.  
Hệ thống cho phép **nhiều chi nhánh/quán** cùng sử dụng chung nền tảng, nhưng **dữ liệu được tách biệt và bảo mật** cho từng đơn vị.

Ứng dụng hỗ trợ quản lý toàn diện các nghiệp vụ trong quán cà phê:
- Quản lý mặt hàng & giá bán
- Quản lý kho & nhà cung cấp
- Quản lý nhân viên & phân quyền
- Quản lý khách hàng & chương trình khuyến mãi
- Báo cáo doanh thu, tồn kho, và hiệu suất kinh doanh

---

## ⚙️ Công nghệ sử dụng

| Thành phần | Công nghệ |
|-------------|------------|
| **Ngôn ngữ** | C#, ASP.NET Core MVC |
| **CSDL** | SQL Server |
| **ORM** | Entity Framework Core |
| **Giao diện** | Razor View / Bootstrap / jQuery / AJAX |
| **Triển khai SaaS** | Multi-tenant architecture (per-tenant DB / schema) |
| **Xác thực & Phân quyền** | ASP.NET Identity |

---

## 🚀 Chức năng chính

### 🏪 1. Quản lý mặt hàng (Product)
- Thêm, sửa, xóa sản phẩm.
- Giảm giá sản phẩm (ví dụ: giảm 10% cho sản phẩm có giá ≥ 100.000đ).
- Lọc và tìm kiếm theo tên, loại hàng, giá, hoặc trạng thái giảm giá.
- Hiển thị danh sách sản phẩm ở **chế độ lưới (Grid View)**.

### 📦 2. Quản lý kho (Inventory)
- Nhập hàng từ nhà cung cấp.
- Điều chỉnh tồn kho và kiểm kê kho định kỳ.
- Theo dõi số lượng hiện tại (**CurrentStock**) của từng sản phẩm.
- Báo cáo nhập/xuất/tồn theo thời gian.

### 🧾 3. Quản lý nhà cung cấp (Supplier)
- Thêm mới, sửa, xóa nhà cung cấp.
- Xem chi tiết thông tin liên hệ, mã số thuế, địa chỉ.
- **Không cho phép sửa mã nhà cung cấp** (SupplierID).

### 👨‍💼 4. Quản lý nhân viên (Employee)
- Thêm, sửa, xóa nhân viên.
- Gán vai trò (Admin, Nhân viên kho, Thu ngân...).
- Hệ thống đăng nhập/đăng xuất bằng tài khoản.

### 👥 5. Quản lý khách hàng (Customer)
- Thêm và chỉnh sửa thông tin khách hàng.
- Tích điểm, áp dụng khuyến mãi, xem lịch sử giao dịch.

### 📊 6. Báo cáo (Report)
- Báo cáo doanh thu theo ngày, tuần, tháng.
- Báo cáo tồn kho, hàng bán chạy.
- Xuất file **Excel / PDF**.

---

## 🧩 Cấu trúc thư mục

QuanLiCafeSaaS/
├── Controllers/ # Các controller chính (ProductController, SupplierController, ...)
├── Models/ # Các model dữ liệu (Product, Supplier, Order, ...)
├── Views/ # Razor Views (.cshtml)
│ ├── Product/
│ ├── Supplier/
│ ├── Shared/
│ └── ...
├── wwwroot/ # CSS, JS, hình ảnh
├── Data/ # DbContext, cấu hình Entity Framework
├── Services/ # Business logic, repository, tenant service
├── appsettings.json # Cấu hình DB & Multi-tenant
└── Program.cs / Startup.cs

