# Báo Cáo Đánh Giá Website Bằng Headless Browser Obscura (Rust + V8 CDP)

> **Dự án:** Nền tảng Core Portal Website (`CenIT.CMS.Solution` — Kiến trúc DNN & Chuẩn ATTT)  
> **Công cụ đánh giá:** [Obscura v0.2.5](https://github.com/h4ckf0r0day/obscura) (Headless Browser Engine viết bằng Rust tích hợp V8 & Chrome DevTools Protocol)  
> **Thời gian thực hiện:** 22/10/2026  
> **Tài khoản kiểm thử:** `trildm.kha` / `Cntt@1234` (Định danh: *Lê Đình Minh Trí 1*)  
> **Trạng thái Captcha:** Tạm tắt xác thực Captcha phục vụ kiểm thử tự động  
> **Địa chỉ chạy:** `http://localhost:8088` (IIS Express)

---

## 1. Mục Tiêu & Phương Pháp Đánh Giá

Thực hiện yêu cầu của Người dùng:
1. Rebuild toàn bộ solution `CenIT.CMS.WebApp` trên nền .NET Framework 4.8 (Release).
2. Tạm thời tắt Captcha tại action đăng nhập `AccountController.Login` và ẩn input captcha trên giao diện `_LoginBody.cshtml` để cho phép kiểm thử tự động.
3. Sử dụng công cụ **Obscura** (headless browser engine hiện đại viết bằng Rust hỗ trợ Chrome DevTools Protocol) để truy cập, tương tác và đánh giá toàn diện website.
4. Đăng nhập bằng tài khoản `trildm.kha` / `Cntt@1234`, kiểm tra phiên xác thực, giao diện quản trị BackEnd, các module chức năng trọng yếu và giao diện Trang chủ FrontEnd trên cả 2 độ phân giải: Desktop (1920x1080) và Mobile (375x812).

---

## 2. Thông Tin Môi Trường & Thiết Lập Kỹ Thuật

- **Web Server:** IIS Express (.NET CLR v4.0, Pipeline Integrated) lắng nghe tại `http://localhost:8088`.
- **Obscura Engine:** `obscura.exe` v0.2.5 (x86_64-windows) chạy dịch vụ CDP server: `ws://127.0.0.1:9222/devtools/browser` kèm cờ `--allow-private-network`.
- **Thư viện điều khiển:** Node.js v24.19.0 sử dụng Native WebSocket client tương tác trực tiếp với Chrome DevTools Protocol (CDP Domains: `Page`, `Runtime`, `Network`, `Emulation`, `DOM`).
- **Thư mục ảnh chụp màn hình:** `docs/images/` và thư mục scratch artifacts.

---

## 3. Kết Quả Kiểm Thử Chi Tiết

### 3.1. Trang Đăng Nhập (`/Login`) & Quy Trình Xác Thực

| Tiêu chí | Kết quả kiểm thử | Đánh giá |
| :--- | :--- | :---: |
| **HTTP Status** | HTTP 200 OK | ✅ Đạt |
| **Tiêu đề trang** | `Đăng nhập` | ✅ Đạt |
| **Cơ chế chống CSRF** | Form phát hành token `__RequestVerificationToken` hợp lệ | ✅ Đạt |
| **Tạm tắt Captcha** | Khối `#renderCaptcha` được ẩn mượt mà, không gây lỗi layout | ✅ Đạt |
| **Hiển thị Desktop (1920x1080)** | Form đăng nhập căn giữa, nền background `login-bg-1.svg` sắc nét | ✅ Đạt |
| **Hiển thị Mobile (375x812)** | Form co giãn tỷ lệ `col-12`, không tràn khung hình | ✅ Đạt |
| **Xác thực trildm.kha** | Gửi AJAX POST thành công, server trả về `{"status":true,"returnUrl":"/BackEnd"}` | ✅ Đạt |
| **Cấp phát Phiên** | Cấp phát cookie xác thực `.ASPXAUTH` (HttpOnly, SameSite=Lax) | ✅ Đạt |

**Hình ảnh minh họa:**
- Desktop: `docs/images/obscura_desktop_login.png`
- Mobile: `docs/images/obscura_mobile_login.png`

---

### 3.2. Bảng Điều Khiển Quản Trị (`/BackEnd`)

Sau khi đăng nhập thành công, trình duyệt Obscura được cấp cookie và chuyển hướng vào `/BackEnd`:

| Thành phần | Chi tiết ghi nhận từ Obscura | Đánh giá |
| :--- | :--- | :---: |
| **Tiêu đề trang** | `Bảng thống kê` | ✅ Đạt |
| **Người dùng đăng nhập** | Hiển thị lời chào: `Chào mừng, Lê Đình Minh Trí 1` | ✅ Đạt |
| **Menu điều hướng** | Nhận diện **39 liên kết quản trị** trong hệ thống | ✅ Đạt |
| **Widget Thống kê** | 3 widget hiển thị dữ liệu thực tế:<br>- *Thống kê nhuận bút (Tháng 10/2026)*<br>- *Thống kê tin bài theo chuyên mục*<br>- *Thống kê văn bản theo loại* | ✅ Đạt |
| **Kiểm thử Responsive Mobile** | `horizontalScrollDetected: false` (Không có thanh cuộn ngang gây vỡ khung), nút toggle menu co giãn chuẩn Bootstrap | ✅ Đạt |
| **Tài nguyên ảnh** | `brokenImages: []` (0 ảnh lỗi) | ✅ Đạt |

**Hình ảnh minh họa:**
- Desktop: `docs/images/obscura_desktop_backend_dashboard.png`
- Mobile: `docs/images/obscura_mobile_backend_dashboard.png`

---

### 3.3. Các Phân Hệ Quản Trị Chuyên Sâu

Đã điều hướng và đánh giá 3 module quản trị cốt lõi trong phân hệ BackEnd:

1. **Quản lý Bài viết (`/BackEnd/ManagerNews`):**
   - Tiêu đề: `Bài viết`
   - Bảng dữ liệu DataTables: Đang hiển thị **10 tin bài** gần nhất cùng thông tin tác giả, chuyên mục, ngày đăng.
   - Các nút chức năng: `Thêm`, `Tìm kiếm`, bộ lọc đa tiêu chí (Chuyên mục, Ngày tạo, Ngày đăng, Trạng thái, Loại tin tức).
   - Ảnh chụp: `docs/images/obscura_backend_managernews.png`

2. **Quản lý Văn bản (`/backend/VB_VanBan`):**
   - Tiêu đề: `Văn bản`
   - Bảng dữ liệu: Đang hiển thị danh sách văn bản chỉ đạo điều hành.
   - Bộ lọc: Loại văn bản, Nơi ban hành, Năm ban hành, Lĩnh vực, Ngôn ngữ, Chuyên mục.
   - Nút thao tác: `Thêm`, `Tìm`.
   - Ảnh chụp: `docs/images/obscura_backend_vb_vanban.png`

3. **Quản lý Chuyên mục (`/backend/TB_QuanLyChuyenMuc`):**
   - Tiêu đề: `Quản lý chuyên mục`
   - Bảng dữ liệu: Hiển thị đầy đủ **87 chuyên mục** (An ninh - Quốc phòng, An toàn vệ sinh thực phẩm, Bản tin cải cách hành chính, v.v.).
   - Nút thao tác: `Thêm chuyên mục`, `Tạo bài viết mới`.
   - Ảnh chụp: `docs/images/obscura_backend_chuyenmuc.png`

---

### 3.4. Trang Chủ Cổng Thông Tin FrontEnd (`http://localhost:8088/`)

| Chỉ số | Giá trị đo kiểm | Đánh giá |
| :--- | :--- | :---: |
| **Tiêu đề Portal** | `Trang Chủ - Portal Trung tâm` | ✅ Đạt |
| **Bố cục khung (Layout)** | Khung giao diện DNN Skin/Container hiển thị đầy đủ Header, Menu, Body, Footer | ✅ Đạt |
| **Footer bản quyền** | `UBND Phường Tây Nha Trang © 2026` | ✅ Đạt |
| **Kiểm tra vỡ khung Mobile** | `horizontalOverflow: false`, `bodyWidth: 375px`, `windowWidth: 375px` | ✅ Đạt 100% |

**Hình ảnh minh họa:**
- Desktop: `docs/images/obscura_desktop_frontend_home.png`
- Mobile: `docs/images/obscura_mobile_frontend_home.png`

---

## 4. Tổng Hợp & Đánh Giá Chung

1. **Hiệu năng & Tương thích với Engine Rust (Obscura):**
   - Obscura v0.2.5 tương tác mượt mà qua CDP, phân giải mã HTML5/CSS3 và thực thi JavaScript (V8 Engine) trên cổng 8088 chính xác.
   - Tốc độ phản hồi trung bình các trang từ 1.2s - 2.5s (trong điều kiện IIS Express cục bộ).

2. **Tính Toàn Vẹn Giao Diện:**
   - Cả giao diện FrontEnd Portal và giao diện Quản trị BackEnd đều đáp ứng chuẩn Responsive đa thiết bị (Desktop 1920x1080 và Mobile 375x812).
   - Không xuất hiện hiện tượng vỡ layout ngang (horizontal overflow) trên mobile.

3. **Khuyến Nghị Kỹ Thuật:**
   - **Captcha:** Khi chuyển website sang môi trường nghiệm thu bảo mật hoặc staging/production, cần bỏ ghi chú kiểm tra Captcha trong `AccountController.cs` và mở lại hiển thị `#renderCaptcha` trong `_LoginBody.cshtml` để đảm bảo chuẩn an toàn thông tin chống Brute-Force tự động.
   - **Tối ưu CSS:** Đảm bảo các file bundle CSS và font chữ nội bộ được cache trình duyệt đầy đủ để tăng tốc độ tải trang lần đầu.
