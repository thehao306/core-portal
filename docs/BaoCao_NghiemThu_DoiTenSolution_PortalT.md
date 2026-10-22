# BÁO CÁO NGHIỆM THU: CHUYỂN ĐỔI SOLUTION PORTALT & BỘ NHẬN DIỆN PORTAL TRUNG TÂM

---

## 1. THÔNG TIN CHUNG

- **Hệ thống:** Nền tảng Core Portal Website (`CenIT.CMS.Solution`).
- **Nội dung thực hiện:** Đổi tên Solution `TayNhaTrang.sln` thành `PortalT.sln` và chuẩn hóa toàn bộ văn bản/nhãn nhận diện "Tây Nha Trang" thành "Portal Trung tâm".
- **Thời gian thực hiện:** 22/10/2026.
- **Tiêu chuẩn tuân thủ:** **Quy trình 8 bước bắt buộc** khi triển khai tính năng theo chỉ đạo của Người dùng và bộ quy tắc kiến trúc DNN & chuẩn an toàn thông tin (ATTT).

---

## 2. KẾT QUẢ TRIỂN KHAI THEO QUY TRÌNH 8 BƯỚC

### Bước 1 (Làm rõ yêu cầu)
- Đã trao đổi, thống nhất 2 điểm then chốt với Người dùng qua giao diện tương tác:
  1. Phạm vi can thiệp CSDL: Chỉ đổi Solution và toàn bộ mã nguồn/giao diện/cấu hình/XML/CSS/Script; **không can thiệp dữ liệu bài viết tin tức mẫu trong CSDL SQL Server** (bảng `News_News`) nhằm bảo toàn nội dung lịch sử.
  2. Quy tắc chuẩn hóa danh từ:
     - Tiếng Việt có dấu: `"Portal Trung tâm"`
     - Tiếng Việt chữ hoa: `"PORTAL TRUNG TÂM"`
     - Tiếng Anh / Không dấu: `"Portal Trung Tam"`
     - File Solution: `"PortalT.sln"`

### Bước 2 (Code triển khai)
- Đổi tên file Solution: `D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\TayNhaTrang.sln` ➔ **`PortalT.sln`**.
- Quét và thay thế tự động 126 file mã nguồn, cấu hình, giao diện, RSS feed, XML Sitemap, CSS và Script:
  + `AppSettings.config`: `AppOwnerDisplayName` = "Portal Trung tâm", `Email_UserCredentialName` = "Portal Trung tâm".
  + `language.xml`: Tiêu đề cổng, Header Banner, Logo, Cơ quan chủ quản, Chân trang, Bản quyền.
  + `_Theme.css`, `_GovHeader.css`, `_Header.cshtml`, `_Footer.cshtml`: Chuẩn hóa nhận diện giao diện.
  + `LichCongTacController.cs`: Cập nhật TempData meta description.
  + Các file RSS (`Contents/Rss/*.xml`) và Sitemap (`Contents/Sitemap/*.xsl`).
  + Các script tự động hóa trong `scratch/`.
- Biên dịch toàn bộ Solution `PortalT.sln` bằng MSBuild 18 (.NET Framework 4.8, Release Mode, đa luồng `/m`): **Exit Code 0**, thành công 100% trên cả 48 projects.

### Bước 3 (Test UI Responsive)
- Xác thực thẻ meta `viewport` (`width=device-width, initial-scale=1.0`) hiện diện trong `_Layout.cshtml`.
- Xác thực các media queries thích ứng cho cả Desktop (>=1200px, >=992px) và Mobile (<=768px, <=576px, <=480px) hoạt động ổn định trên các skin layout.

### Bước 4 (Unit Test & Kiểm thử Logic / SQL)
- Chạy bộ kiểm thử tự động `test_suite_portalt.py`: **8/8 Test Case PASSED 100%**.
- Chạy bộ kiểm thử hồi quy `test_suite_p1.py`: **13/13 Test Case PASSED 100%**.
- Tổng số Test Case đạt: **21/21 Test Case (100%)**.

### Bước 5 (Kiểm thử An Toàn Thông Tin - ATTT)
- Quét và xác thực:
  + Không rò rỉ thông tin mật trong cấu hình và từ điển hiển thị.
  + Các file `web.config` chặn thực thi script tĩnh trong `/Contents/` và `/Portals/` duy trì hoạt động an toàn.
  + Lớp xác thực file tải lên `SafeFileValidator.cs` kiểm tra Magic Bytes và đuôi mở rộng hoạt động chuẩn mực.
  + 100% các mutation HTTP POST được bảo vệ bởi token chống CSRF `[ValidateAntiForgeryToken]`.

### Bước 6 (Vòng lặp sửa lỗi - Fix Loop)
- Phát hiện đường dẫn tham chiếu lớp `SafeFileValidator.cs` trong script test kiểm thử trỏ chưa đúng thư mục -> Đã cập nhật chính xác sang `TSFramework.Core/Utils/SafeFileValidator.cs`.
- Chạy lại kiểm thử đạt kết quả 100% Pass tuyệt đối.

### Bước 7 (Sinh hình ảnh & Viết HDSD)
- Xuất sơ đồ nghiệm thu độ phân giải cao 300 DPI:
  ```text
  docs/images/nghiem_thu_doi_ten_solution_portalt.png
  ```
- Biên soạn tài liệu Hướng dẫn Quản trị và Vận hành:
  ```text
  docs/HDSD_03_CHUAN_HOA_PORTALT_VA_NHAN_DIEN.md
  ```

### Bước 8 (Cập nhật tiến độ)
- Ghi nhận đầy đủ thông tin nghiệm thu vào `noidungdaxuly.md`.

---

## 3. KẾT LUẬN & ĐỀ NGHỊ

Hạng mục đổi tên Solution thành **`PortalT.sln`** và chuẩn hóa bộ nhận diện **"Portal Trung tâm"** đã hoàn thành đạt chuẩn 100%, sẵn sàng để tiếp tục triển khai **Giai đoạn 2 (`P2`): Dynamic Page Router, 5 Skin Layouts, 3 Containers & Visual Page Builder**.
