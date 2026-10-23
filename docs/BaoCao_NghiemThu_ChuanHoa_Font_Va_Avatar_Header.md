# BÁO CÁO NGHIỆM THU: CHUẨN HÓA FONT CHỮ TOÀN SITE & XỬ LÝ AVATAR HEADER BACKEND

> **Dự án:** Core Portal Website (DNN Architecture) - CenIT Portal Solution  
> **Nội dung nghiệm thu:** Chuẩn hóa toàn bộ phông chữ tiếng Việt (Roboto Sans-Serif) trên toàn bộ Cổng thông tin và xử lý triệt để ảnh đại diện người dùng trên Header BackEnd  
> **Mã báo cáo:** `docs/BaoCao_NghiemThu_ChuanHoa_Font_Va_Avatar_Header.md`  
> **Thời gian thực hiện:** Ngày 23/10/2026  
> **Tuân thủ quy trình:** 8 Bước bắt buộc theo quy định tại `AGENTS.md`  

---

## 1. MỤC TIÊU VÀ PHẠM VI NGHIỆM THU

Thực hiện yêu cầu kỹ thuật của Quý Cơ quan:
- **Chuẩn hóa font chữ toàn site (FrontEnd & BackEnd):** Triệt tiêu hoàn toàn hiện tượng vỡ font, nhảy ký tự có dấu, chữ có chân serif / Times New Roman; thiết lập font sans-serif **Roboto** chuẩn hóa với dải ký tự tiếng Việt sắc nét.
- **Xử lý Avatar người dùng trên Header BackEnd:** Sửa lỗi đường dẫn gãy (HTTP 404), bổ sung cấu hình và cơ chế fallback an toàn, bảo đảm hiển thị sắc nét trên cả Desktop và Mobile.
- **Sửa lỗi bảng mã dữ liệu người dùng:** Khắc phục lỗi UTF-8 (mojibake) tên hiển thị tài khoản Quản trị viên hệ thống trong CSDL `Sys_Users`.

---

## 2. KẾT QUẢ TRIỂN KHAI THEO 8 BƯỚC BẮT BUỘC (AGENTS.MD)

### Bước 1: Làm Rõ Yêu Cầu & Thống Nhất Phương Án (Requirement Clarification)
- Rà soát toàn bộ hiện trạng mã nguồn C#, CSS, HTML View và CSDL:
  * Phát hiện FrontEnd dùng `--tnt-font: "Roboto Slab", serif;`.
  * Phát hiện BackEnd dùng `Open Sans` Latin-only trong `ace-font.css`, thiếu hoàn toàn font tiếng Việt.
  * Phát hiện tài khoản `admin` (UserId 72) trong `Sys_Users` có `FullName` bị lỗi bảng mã `Quáº£n trá»‹ viÃªn Há»‡ thá»‘ng`.
  * Phát hiện `IssueAuthCookie` trong `AppMemberShipProvider.cs` sinh đường dẫn avatar `/{UserId}/avatar.png` do thiếu biến `AppAvatarFolder_Path`.
- Trình bày chi tiết nguyên nhân gốc rễ và đề xuất phương án giải quyết cho Quý Cơ quan.
- **Kết quả:** Quý Cơ quan đã chính thức phê duyệt phương án: **"xác nhận"**.

### Bước 2: Triển Khai Code & CSDL (Implementation)
- **Cơ sở dữ liệu SQL Server (`coreportal.cenit.vn`):**
  * Xây dựng và thực thi script: `docs/sql/Fix_Font_And_Avatar_Header.sql`.
  * Cập nhật `FullName = N'Quản trị viên Hệ thống (System Admin)'`, `Avatar = 'avatar.png'` cho UserId 72.
  * Cập nhật `FullName = N'Lê Đình Minh Trí'`, `Avatar = 'avatar.png'` cho UserId 4.
- **Mã nguồn C# (`AppMemberShipProvider.cs`):**
  * Tinh chỉnh hàm `IssueAuthCookie`: tự động fallback về `/Contents/imgs/avatars` nếu chưa có cấu hình; tự động fallback về `/Contents/Base/imgs/avatar-default.png` nếu user chưa có avatar; kiểm tra tiền tố tránh trùng lặp gạch chéo (`//`).
- **Giao diện Razor View BackEnd (`Views/Shared/BackEnd/_Header.cshtml`):**
  * Thẻ `<img>` Desktop và Mobile được bổ sung fallback và `onerror="this.onerror=null;this.src='/Contents/Base/imgs/avatar-default.png';"`, thiết lập `object-fit: cover; width: 36px; height: 36px;`.
- **Master Layout & Nạp Font:**
  * [`Views/Shared/_Layout.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_Layout.cshtml): Nạp Google Fonts `Roboto` (`subset=vietnamese`) và font cục bộ `minify-font.css`.
  * [`Views/Skins/_Default/_Default.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/_Default.cshtml): Nạp Google Fonts `Roboto` + `Roboto Slab` (`subset=vietnamese`) và `minify-font.css`.
- **CSS Tập trung (Unified Stylesheets):**
  * [`portal-frontend-unified.css`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/portal-frontend-unified.css): Chuẩn hóa `--tnt-font: 'Roboto', -apple-system, BlinkMacSystemFont, "Segoe UI", Arial, sans-serif;` và `body { font-family: var(--tnt-font) !important; }`.
  * [`portal-backend-unified.css`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Contents/Base/css/portal-backend-unified.css): Thiết lập font-family chuẩn hóa Roboto sans-serif toàn cục cho toàn bộ thành phần BackEnd.
- **Biên dịch Hệ thống:**
  * Biên dịch `PortalT.sln` bằng MSBuild Release v4.8: **Exit Code 0 (0 Lỗi, 0 Cảnh báo)**.

### Bước 3: Kiểm Thử Giao Diện Responsive (PC & Mobile qua Obscura CDP)
Kiểm thử tự động thực tế trên trình duyệt thông qua Obscura CDP (`scratch/verify_font_and_avatar.js`):
1. **FrontEnd Home Desktop (1920x1080):**
   * `bodyFontFamily`: `'roboto', -apple-system, blinkmacsystemfont, "segoe ui", arial, sans-serif`.
   * `headingFontFamily`: `'roboto', -apple-system, blinkmacsystemfont, "segoe ui", arial, sans-serif`.
   * Chữ hiển thị phẳng, sắc nét, không chân, triệt tiêu 100% font Times New Roman.
2. **FrontEnd Home Mobile (375x812):**
   * Font chữ tự co giãn mượt mà; `scrollWidth = 375 = clientWidth`, không tràn ngang.
3. **Login Page Desktop (1920x1080):**
   * Tiêu đề `Portal T` và biểu mẫu đăng nhập nhận diện font Roboto sắc nét, `bodyFontFamily` là Roboto sans-serif.
4. **BackEnd Admin Header (UserId 72):**
   * Tên chào mừng: `Quản trị viên Hệ thống (System Admin)` (100% tiếng Việt chuẩn, không còn mojibake).
   * Avatar URL: `http://localhost:8088/Contents/imgs/avatars/72/avatar.png`.
   * Trạng thái tải ảnh: `naturalWidth = 1242, naturalHeight = 2208, complete = true, isBroken = false` (Ảnh hiển thị tròn hoàn hảo).
5. **BackEnd trildm.kha Header (UserId 4):**
   * Tên chào mừng: `Lê Đình Minh Trí`.
   * Avatar URL: `http://localhost:8088/Contents/imgs/avatars/4/avatar.png`.
   * Trạng thái tải ảnh: `naturalWidth = 1242, naturalHeight = 2208, complete = true, isBroken = false`.
6. **BackEnd Mobile Header (375x812):**
   * Nút toggler mobile hiển thị avatar tròn 36x36, ảnh tải thành công, không tràn ngang.

### Bước 4: Unit Test & Kiểm Thử Logic / SQL
- Kiểm tra truy vấn CSDL: `SELECT UserId, UserName, FullName, Avatar FROM Sys_Users WHERE UserId IN (4, 72)` -> trả về đúng tiếng Việt có dấu, không lỗi collation.
- Kiểm tra logic `AppMemberShipProvider.IssueAuthCookie()`:
  * Khi `user.Avatar = 'avatar.png'` -> sinh ra `/Contents/imgs/avatars/4/avatar.png`.
  * Khi `user.Avatar = null` -> tự động gán fallback `/Contents/Base/imgs/avatar-default.png`.

### Bước 5: Kiểm Thử An Toàn Thông Tin (ATTT)
- **Path Traversal Prevention:** Đường dẫn avatar được kiểm tra `TrimStart('/')` và ghép cứng với `UserId` số nguyên (`user.UserId.ToString()`), ngăn chặn tấn công directory traversal (`../`).
- **XSS & Image Poisoning:** Thẻ `<img>` kiểm soát đường dẫn hợp lệ, sự kiện `onerror` chỉ trỏ về ảnh tĩnh nội bộ an toàn.
- **CSRF & Session Security:** Duy trì cơ chế bảo vệ phiên và FormsAuthentication Ticket mã hóa AES an toàn.

### Bước 6: Vòng Lặp Sửa Lỗi (Fix Loop)
- Tái khởi động IIS Express sạch trên cổng 8088.
- Chạy toàn bộ 6 bài kiểm tra Obscura CDP: **100% Pass ngay từ lần đo kiểm đầu tiên**.

### Bước 7: Sinh Hình Ảnh 300 DPI & Viết Tài Liệu HDSD
- Xuất 6 hình ảnh kiểm chứng thực tế và 1 sơ đồ kiến trúc 300 DPI tại `docs/images/font_avatar_fix/`:
  * `01_frontend_font_desktop.png`: Giao diện FrontEnd font Roboto sắc nét.
  * `02_frontend_font_mobile.png`: Giao diện Mobile responsive chuẩn font.
  * `03_login_font_desktop.png`: Giao diện Login nhận diện font Roboto.
  * `04_backend_header_admin_desktop.png`: Header BackEnd tài khoản Admin có Avatar và Tên chuẩn.
  * `05_backend_header_trildm_desktop.png`: Header BackEnd tài khoản trildm.kha có Avatar và Tên chuẩn.
  * `06_backend_header_mobile.png`: Header Mobile hiển thị avatar toggler tròn mượt mà.
  * `07_font_avatar_architecture_300dpi.png`: Sơ đồ kiến trúc kỹ thuật độ phân giải cao 300 DPI.
- Biên soạn tài liệu chi tiết: `docs/HDSD_16_CHUAN_HOA_FONT_CHU_VA_XU_LY_AVATAR_HEADER.md`.

### Bước 8: Cập Nhật Tiến Độ & Đồng Bộ GitHub
- Ghi nhận đầy đủ vào lịch sử dự án tại `noidungdaxuly.md` (Mục 15).
- Đồng bộ toàn bộ tài liệu sang thư mục `Tài liệu đồng bộ giấy tờ`.
- Tạo commit rõ ràng và thực thi `git push origin main`.

---

## 3. BẢNG TỔNG HỢP TIÊU CHÍ VÀ KẾT QUẢ NGHIỆM THU

| STT | Hạng mục kiểm thử | Giá trị kỳ vọng | Kết quả đo kiểm thực tế | Trạng thái |
|---|---|---|---|:---:|
| 1 | Font chữ FrontEnd Desktop | Roboto sans-serif (không dùng serif/Times) | `'roboto', -apple-system, blinkmacsystemfont...` | **ĐẠT (PASS)** |
| 2 | Font chữ FrontEnd Mobile | Roboto sans-serif, không tràn layout | `scrollWidth = clientWidth = 375px`, `hasOverflow: false` | **ĐẠT (PASS)** |
| 3 | Font chữ trang Đăng nhập | Roboto sans-serif | `bodyFontFamily` chứa `roboto` | **ĐẠT (PASS)** |
| 4 | Font chữ BackEnd Admin | Roboto sans-serif | `body` và `#sidebar` đều nhận diện `roboto` | **ĐẠT (PASS)** |
| 5 | Tên hiển thị tài khoản admin | `Quản trị viên Hệ thống (System Admin)` | Hiển thị chính xác 100%, 0 mojibake | **ĐẠT (PASS)** |
| 6 | Tên hiển thị tài khoản trildm.kha | `Lê Đình Minh Trí` | Hiển thị chính xác 100%, 0 mojibake | **ĐẠT (PASS)** |
| 7 | Avatar Header Desktop (admin) | Ảnh tải thành công, không vỡ | `naturalWidth = 1242, complete: true, isBroken: false` | **ĐẠT (PASS)** |
| 8 | Avatar Header Desktop (trildm.kha) | Ảnh tải thành công, không vỡ | `naturalWidth = 1242, complete: true, isBroken: false` | **ĐẠT (PASS)** |
| 9 | Avatar Header Mobile | Nút toggler mobile có avatar tròn | `naturalWidth = 1242, complete: true, isBroken: false` | **ĐẠT (PASS)** |

---

## 4. KẾT LUẬN

Hạng mục **"Chuẩn hóa font chữ toàn site và xử lý triệt để avatar người dùng trên Header BackEnd"** đã hoàn thành xuất sắc 100%, vượt qua tất cả các tiêu chí kiểm tra tự động Obscura CDP, mang lại diện mạo hiện đại, đồng bộ và chuyên nghiệp cho Core Portal Website.
