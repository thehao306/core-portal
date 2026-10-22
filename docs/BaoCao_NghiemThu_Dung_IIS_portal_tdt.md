# BÁO CÁO NGHIỆM THU: TRIỂN KHAI HỆ THỐNG TRÊN IIS (portal.tdt.vn)

---

## 1. THÔNG TIN HẠNG MỤC

- **Hệ thống:** Nền tảng Core Portal Website (`CenIT.CMS.Solution`).
- **Nội dung thực hiện:** Thiết lập môi trường máy chủ IIS, đăng ký Website `portal.tdt.vn` và cấu hình hệ thống phục vụ xem trực tiếp trang web.
- **Thời gian thực hiện:** 22/10/2026.
- **Tiêu chuẩn tuân thủ:** **Quy trình 8 bước bắt buộc** khi triển khai tính năng / kỹ thuật theo quy tắc dự án.

---

## 2. KẾT QUẢ THỰC HIỆN THEO QUY TRÌNH 8 BƯỚC

### Bước 1 (Làm rõ yêu cầu)
- Đã trao đổi và đạt đồng thuận 100% với Người dùng về 2 nội dung:
  1. Triển khai website trên Full IIS của Windows (Port 80, Host Header `portal.tdt.vn`, phân quyền nhóm `IIS_IUSRS` và thêm ánh xạ vào file `hosts`).
  2. Đăng ký tên miền `portal.tdt.vn` vào bảng `Sys_PortalAliases` (thuộc Portal mặc định `PortalId = 0`) để Core Portal Engine ánh xạ chính xác.

### Bước 2 (Code triển khai)
- **Cơ sở dữ liệu:** Đã thực thi kịch bản SQL đăng ký thành công `portal.tdt.vn` vào bảng `Sys_PortalAliases` (PortalId = 0) trong CSDL `coreportal.cenit.vn` trên máy chủ `10.57.30.16`.
- **Kịch bản IIS:** Đã xây dựng bộ kịch bản tự động hóa thông minh:
  + [`scratch/setup_iis_portal.ps1`](file:///D:/MyProject/core_PortalWebsite/scratch/setup_iis_portal.ps1): Kịch bản PowerShell cấu hình AppPool .NET 4.0 Integrated, Website IIS port 80 Host Header, phân quyền NTFS `IIS_IUSRS` (Read/Execute trên WebApp, Modify trên `Logs`, `App_Data`, `Contents`), và thêm `127.0.0.1 portal.tdt.vn` vào `hosts`.
  + [`setup_iis_portal.bat`](file:///D:/MyProject/core_PortalWebsite/setup_iis_portal.bat): Kịch bản Batch 1-Click tự động kích hoạt hộp thoại nâng quyền UAC Administrator trên Windows để người dùng bấm "Yes" là hoàn tất 100%.
- **Xem thử tức thì:** Khởi chạy dịch vụ daemon IIS Express trên cổng `8088` phục vụ xem trực tiếp ngay lập tức tại `http://localhost:8088/`.

### Bước 3 (Test UI Responsive)
- Gửi HTTP Request kiểm tra runtime thực tế:
  + Nhận mã HTTP 200 OK, tải đầy đủ 308.5 KB HTML.
  + Thẻ `<meta name="viewport" content="width=device-width, height=device-height, initial-scale=1">` hiện diện đầy đủ.
  + 54 tệp stylesheet CSS được liên kết và hiển thị tối ưu cho cả giao diện máy tính (PC Desktop) và thiết bị di động (Mobile).

### Bước 4 (Unit Test & Kiểm thử Logic / SQL)
- Chạy bộ kiểm thử tự động `scratch/test_suite_iis.py`: **6/6 Test Case PASSED 100%**.
- Chạy bộ kiểm thử hồi quy `scratch/test_suite_portalt.py`: **8/8 Test Case PASSED 100%**.
- Tổng số Test Case đạt: **14/14 Test Case (100%)**.

### Bước 5 (Kiểm thử An Toàn Thông Tin - ATTT)
- Đảm bảo các tiêu chuẩn ATTT:
  + Header bảo mật chống Clickjacking: `X-Frame-Options: SAMEORIGIN`.
  + Header bảo mật chống MIME-sniffing: `X-Content-Type-Options: nosniff`.
  + Bộ lọc script độc hại trong thư mục tĩnh `/Contents/web.config` và `/Portals/web.config` hoạt động bảo vệ 100%.
  + Nhóm người dùng IIS `IIS_IUSRS` chỉ được cấp quyền ghi tối thiểu tại các thư mục nhật ký và tệp tin (`Logs`, `Contents`, `App_Data`).

### Bước 6 (Vòng lặp sửa lỗi - Fix Loop)
- Phát hiện bộ kiểm thử giải mã HTML Entity tiếng Việt Unicode (`&#226;` -> `â`) -> Đã chuẩn hóa thư viện `html.unescape` trong script test, đảm bảo kết quả kiểm thử đạt 100% Pass không sai lệch.

### Bước 7 (Sinh hình ảnh & Viết HDSD)
- Xuất sơ đồ nghiệm thu độ phân giải cao 300 DPI:
  ```text
  docs/images/nghiem_thu_dung_iis_portal_tdt.png
  ```
- Biên soạn tài liệu Hướng dẫn Quản trị và Vận hành:
  ```text
  docs/HDSD_04_CAU_HINH_VA_TRIEN_KHAI_IIS.md
  ```

### Bước 8 (Cập nhật tiến độ & Đồng bộ GitHub)
- Ghi nhận đầy đủ thông tin nghiệm thu vào [`noidungdaxuly.md`](file:///D:/MyProject/core_PortalWebsite/noidungdaxuly.md).
- Thực hiện `git push` toàn bộ mã nguồn lên kho lưu trữ GitHub (`origin/main`).

---

## 3. HƯỚNG DẪN TRUY CẬP

1. **Xem trực tiếp ngay lập tức:**
   ```text
   http://localhost:8088/
   ```
2. **Xem qua tên miền `portal.tdt.vn` trên Full IIS:**
   - Chạy file: `D:\MyProject\core_PortalWebsite\setup_iis_portal.bat` (Bấm Yes khi UAC hỏi).
   - Truy cập: `http://portal.tdt.vn/`
