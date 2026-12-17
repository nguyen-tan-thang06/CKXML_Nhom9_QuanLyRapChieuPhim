# Hệ thống Quản lý Rạp chiếu phim và Bán vé (CKXML_Nhom9)

**Đồ án môn học Công nghệ XML** — Trường Đại học Sư phạm Kỹ thuật, Đại học Đà Nẵng  
- **Giảng viên hướng dẫn:** Th.S Ngô Lê Quân  
- **Lớp học phần:** `126CNX02` — **Nhóm:** `09`  
- **Sinh viên thực hiện:**
  1. Nguyễn Tấn Thắng — `2415141122119` (Nhóm trưởng)
  2. Văn Thanh Hoàng — `2415141122105`

## Công nghệ sử dụng
- **C# Windows Forms (.NET 10)** — Visual Studio 2022
- **Microsoft SQL Server (`QLRapChieuPhim`)** kết nối qua `Microsoft.Data.SqlClient` (5.2.2 LTS), đồng bộ hai chiều với **6 tệp XML** chuẩn **6 lược đồ XSD**
- **XML DOM (`XmlDocument`)**, **XPath** (chống XPath Injection & tìm kiếm tiếng Việt), **SHA-256**, **XSLT 1.0** (`XslCompiledTransform`, kỹ thuật Muenchian Grouping)

## Hướng dẫn cài đặt & chạy chương trình
1. **Khởi tạo cơ sở dữ liệu SQL Server:**
   - Mở **SQL Server Management Studio (SSMS)**, mở tệp `CKXML_Nhom9/Database/QLRapChieuPhim.sql` và bấm **Execute (F5)** để tạo CSDL `QLRapChieuPhim` (6 bảng + dữ liệu mẫu khớp 6 tệp XML).
   - Nếu tên SQL Server trên máy khác `.\NGUYENTANTHANG`, chỉnh dòng `Data Source=...` trong `CKXML_Nhom9/Data/dbconfig.txt` (hoặc để phần mềm tự động dò các instance phổ biến như `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`, `.`).
2. **Mở & chạy dự án:**
   - Mở `CKXML_Nhom9.slnx` bằng **Visual Studio 2022** → nhấn **F5** (hoặc **Ctrl + F5**).
   - *(Nếu máy chưa bật SQL Server, phần mềm vẫn tự chạy ổn định ở chế độ XML cục bộ.)*

## Tài khoản kiểm thử
| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :--- | :--- | :--- |
| Quản lý (Admin) | `admin` | `admin123` | Toàn quyền quản trị, báo cáo doanh thu & đồng bộ SQL ↔ XML |
| Nhân viên (Staff) | `nhanvien1` | `123456` | Bán vé & sơ đồ ghế động, xem lịch chiếu, đổi mật khẩu |
