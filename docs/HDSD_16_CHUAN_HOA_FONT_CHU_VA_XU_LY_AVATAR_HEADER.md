# HƯỚNG DẪN QUẢN TRỊ & KỸ THUẬT: CHUẨN HÓA FONT CHỮ TOÀN SITE & XỬ LÝ AVATAR HEADER BACKEND

> **Dự án:** Core Portal Website (DNN Architecture) - CenIT Portal Solution  
> **Mã tài liệu:** `docs/HDSD_16_CHUAN_HOA_FONT_CHU_VA_XU_LY_AVATAR_HEADER.md`  
> **Áp dụng cho:** Toàn bộ FrontEnd (Cổng chính), Khung Quản trị BackEnd và CSDL `coreportal.cenit.vn`  
> **Thời gian cập nhật:** Ngày 23/10/2026  
> **Tiêu chuẩn kỹ thuật:** Bộ font chữ tiếng Việt chuẩn quốc gia, Google Fonts Roboto, Web Content Accessibility (WCAG 2.1 AA) và ATTT mức cao.  

---

## 1. MỤC ĐÍCH VÀ PHẠM VI ÁP DỤNG

Tài liệu này hướng dẫn chi tiết về kiến trúc font chữ tập trung và cơ chế lưu trữ, hiển thị ảnh đại diện (avatar) của người dùng trên thanh tiêu đề (Header) của phân hệ Quản trị (BackEnd), nhằm:
1. Triệt tiêu hoàn toàn hiện tượng vỡ font chữ, lệch chân chữ tiếng Việt hoặc rơi về font Times New Roman trên toàn bộ các trang giao diện (FrontEnd & BackEnd).
2. Đồng bộ hóa phông chữ **Roboto Sans-serif** hiện đại, sắc nét, hỗ trợ đầy đủ 100% dải ký tự có dấu tiếng Việt trên mọi trình duyệt và hệ điều hành (Windows, macOS, iOS, Android).
3. Đảm bảo ảnh đại diện (avatar) của tài khoản người dùng tại góc trên bên phải Header luôn tải mượt mà, đúng kích thước, không bao giờ bị lỗi icon vỡ ảnh (HTTP 404).

---

## 2. KIẾN TRÚC FONT CHỮ TẬP TRUNG (ROBOTO SANS-SERIF)

### 2.1. Cơ chế nạp phông đa tầng (Online Google CDN & Offline Fallback)
Hệ thống sử dụng cơ chế nạp phông 3 tầng đảm bảo tính sẵn sàng tối đa:
- **Tầng 1 (Trực tuyến):** Nạp font Google Fonts Roboto với tham số `display=swap&subset=vietnamese`.
  ```html
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:ital,wght@0,300;0,400;0,500;0,700;1,400&display=swap&subset=vietnamese">
  ```
- **Tầng 2 (Cục bộ nội bộ):** File `~/Contents/Base/minify-font.css` nhúng các tệp font `.woff2` và `.woff` lưu cục bộ tại `~/Contents/Base/fonts/roboto/`. Khi máy chủ hoạt động trong mạng nội bộ cô lập (intranet / không ra internet), font Roboto cục bộ vẫn hiển thị sắc nét 100%.
- **Tầng 3 (Hệ điều hành Fallback):** Chuỗi font-family tiêu chuẩn:
  `'Roboto', -apple-system, BlinkMacSystemFont, "Segoe UI", Arial, sans-serif !important;`

### 2.2. Vị trí cấu hình tập trung
- **FrontEnd:** Khai báo biến `--tnt-font` tại đầu file [`Views/Skins/_Default/portal-frontend-unified.css`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/portal-frontend-unified.css):
  ```css
  :root {
      --tnt-font: 'Roboto', -apple-system, BlinkMacSystemFont, "Segoe UI", Arial, sans-serif;
      --tnt-heading-font: 'Roboto', 'Segoe UI', Arial, sans-serif;
  }
  body {
      font-family: var(--tnt-font) !important;
  }
  ```
- **BackEnd:** Khai báo quy tắc toàn cục tại đầu file [`Contents/Base/css/portal-backend-unified.css`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Contents/Base/css/portal-backend-unified.css):
  ```css
  html, body, .navbar, .sidebar, .page-content, .main-content, .btn, .form-control, table, th, td, 
  h1, h2, h3, h4, h5, h6, select, input, textarea, .nav-item, .dropdown-menu, .dropdown-item, .modal, .card {
      font-family: 'Roboto', -apple-system, BlinkMacSystemFont, "Segoe UI", Arial, sans-serif !important;
      -webkit-font-smoothing: antialiased;
      -moz-osx-font-smoothing: grayscale;
  }
  ```

---

## 3. CƠ CHẾ QUẢN TRỊ VÀ HIỂN THỊ AVATAR NGƯỜI DÙNG

### 3.1. Cấu hình thư mục trong AppSettings
Trong file `Configs/AppSettings.config`:
```xml
<add key="AppAvatarDefault_URL" value="/Contents/Base/imgs/avatar-default.png" />
<add key="AppAvatarFolder_Path" value="/Contents/imgs/avatars" />
```

### 3.2. Cấu trúc lưu trữ tệp vật lý trên Web Server
Mỗi người dùng có một thư mục riêng biệt đặt tên theo mã định danh `UserId`:
```
Contents/imgs/avatars/
├── 4/                          <-- Thư mục của tài khoản trildm.kha (UserId = 4)
│   ├── avatar.png              <-- Ảnh đại diện chính thức (1242x2208 hoặc 1000x1000)
│   └── qrcode.png
├── 72/                         <-- Thư mục của tài khoản admin (UserId = 72)
│   └── avatar.png              <-- Ảnh đại diện chính thức (1242x2208)
└── ...
```

### 3.3. Xử lý đường dẫn trong C# (AppMemberShipProvider.cs)
Hàm `IssueAuthCookie` tự động chuẩn hóa đường dẫn ảnh đại diện khi đăng nhập:
```csharp
var avatarFolderPath = ConfigurationManager.AppSettings["AppAvatarFolder_Path"];
if (string.IsNullOrWhiteSpace(avatarFolderPath))
{
    avatarFolderPath = "/Contents/imgs/avatars";
}
avatarFolderPath = avatarFolderPath.TrimEnd('/');

string userAvatar;
if (string.IsNullOrWhiteSpace(user.Avatar))
{
    userAvatar = _defaultAvatarStatic ?? "/Contents/Base/imgs/avatar-default.png";
}
else if (user.Avatar.StartsWith("/") || user.Avatar.StartsWith("http", StringComparison.OrdinalIgnoreCase))
{
    userAvatar = user.Avatar;
}
else
{
    userAvatar = $"{avatarFolderPath}/{user.UserId.ToString()}/{user.Avatar.TrimStart('/')}";
}
```

### 3.4. Hiển thị an toàn trên Razor View (_Header.cshtml)
Tại `Views/Shared/BackEnd/_Header.cshtml`, cả hai giao diện Desktop và Mobile đều được bảo vệ bằng cơ chế Fallback và sự kiện JavaScript `onerror`:
```html
<img id="id-navbar-user-image" 
     class="d-none d-lg-inline-block radius-round border-2 brc-white-tp1 mr-2 w-6 h-6" 
     style="width: 36px; height: 36px; object-fit: cover;" 
     src="@(string.IsNullOrWhiteSpace(User.Avatar) ? "/Contents/Base/imgs/avatar-default.png" : User.Avatar)" 
     alt="@User.FullName" 
     onerror="this.onerror=null;this.src='/Contents/Base/imgs/avatar-default.png';">
```

---

## 4. HƯỚNG DẪN THAO TÁC DÀNH CHO QUẢN TRỊ VIÊN

### 4.1. Đổi Avatar cho tài khoản người dùng
1. Đăng nhập BackEnd bằng tài khoản có quyền Quản trị (`admin` hoặc `trildm.kha`).
2. Bấm vào tên người dùng ở góc trên bên phải Header -> chọn **Thông tin cá nhân (Profile)**.
3. Chọn tệp ảnh mới (định dạng `.png`, `.jpg`, kích thước khuyến nghị `500x500px` trở lên, tỉ lệ 1:1 vuông).
4. Bấm **Lưu thay đổi**. Hệ thống sẽ tự động lưu tệp vào `/Contents/imgs/avatars/{UserId}/avatar.png` và cập nhật trường `Avatar` trong bảng `Sys_Users`.

### 4.2. Khắc phục khi người dùng chưa có Avatar
Nếu một tài khoản người dùng mới tạo chưa upload avatar:
- Hệ thống tự động nạp ảnh mặc định `Contents/Base/imgs/avatar-default.png`.
- Không phát sinh bất kỳ lỗi 404 nào trong Network tab của trình duyệt.
