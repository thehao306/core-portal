# HƯỚNG DẪN SỬ DỤNG VÀ QUẢN TRỊ: ĐỒNG BỘ NHẬN DIỆN THƯƠNG HIỆU PORTAL T

> **Dự án:** Core Portal Website (DNN Architecture) - CenIT Portal Solution  
> **Tài liệu:** Hướng dẫn Cấu hình, Quản trị & Đồng bộ Nhận diện Thương hiệu Portal T  
> **Mã tài liệu:** `docs/HDSD_14_CAP_NHAT_NHAN_DIEN_PORTAL_T.md`  
> **Phiên bản:** 1.0 - Ngày ban hành: 23/10/2026  
> **Tác giả:** Đội ngũ Kỹ thuật & ATTT Core Portal  

---

## 1. TỔNG QUAN CHUYỂN ĐỔI NHẬN DIỆN THƯƠNG HIỆU "PORTAL T"

Nhằm chuẩn hóa thương hiệu nền tảng Core Portal dùng chung cho toàn bộ hệ thống cơ quan, tổ chức chính quyền số, toàn bộ các định danh, văn bản hiển thị và tiêu đề cấu hình mang tên địa phương mẫu ("Tây Nha Trang" / "Phường Tây Nha Trang") ở khu vực **BackEnd Admin**, **Trang Đăng nhập (Login)** và **Cơ sở dữ liệu (Sys_Messages, Sys_Configs)** đã được chuyển đổi đồng bộ 100% sang định danh thương hiệu chính thức: **Portal T**.

```mermaid
graph TD
    DB_Msg["Bảng Sys_Messages<br/>(App_Title, App_Owner_DisplayName, AppFooter_*)"] --> InMemCache["In-Memory Cache<br/>(SysMessageCache & SysConfigCache)"]
    DB_Cfg["Bảng Sys_Configs<br/>(18 bản ghi meta_Copyright, meta_Home_PageTitle...)"] --> InMemCache
    InMemCache --> AppProcessor["AppProcessor.Messagor<br/>(Helper đa ngôn ngữ vi-VN, en-US)"]
    AppProcessor --> LoginView["Trang Đăng Nhập<br/>(Login.cshtml -> PORTAL T)"]
    AppProcessor --> BackEndLayout["Khung Giao Diện BackEnd<br/>(_Header, _Menu, _Footer)"]
    BackEndLayout --> UI_Desktop["Màn hình Desktop 1920x1080<br/>(Header, Sidebar, Footer)"]
    BackEndLayout --> UI_Mobile["Màn hình Mobile 375x812<br/>(Responsive Offcanvas Navbar)"]
```

---

## 2. DANH MỤC THAY ĐỔI TRONG CƠ SỞ DỮ LIỆU

### 2.1. Cập nhật Bảng `Sys_Messages` (Hệ thống Thông điệp Đa Ngôn ngữ)
Hệ thống sử dụng bảng `Sys_Messages` để lưu trữ các chuỗi nhận diện đa ngôn ngữ (`vi-VN` và `en-US`), được nạp vào bộ nhớ đệm ứng dụng (`SysMessageCache`):

| Mã Khóa (MessageKey) | Mã Ngôn Ngữ | Giá Trị Cũ | Giá Trị Mới (Portal T) | Vị Trí Hiển Thị |
|:---|:---:|:---|:---|:---|
| `App_Title` | `vi-VN` | Cổng TTĐT Tây Nha Trang | **Portal T** | Header, Sidebar, Login, Browser Title |
| `App_Title` | `en-US` | Tay Nha Trang Portal | **Portal T** | Chuyển đổi giao diện tiếng Anh |
| `App_Owner_DisplayName` | `vi-VN` | Cổng TTĐT Tây Nha Trang | **Portal T** | Tên đơn vị sở hữu cổng |
| `App_Owner_DisplayName` | `en-US` | Tay Nha Trang Portal | **Portal T** | Tên đơn vị sở hữu cổng (EN) |
| `AppFooter_ChuQuan` | `vi-VN` | Cơ quan chủ quản: UBND Phường Tây Nha Trang | **Cơ quan chủ quản: Portal T** | Chân trang hệ thống (Footer) |
| `AppFooter_ChiuTrachNhiem` | `vi-VN` | Chịu trách nhiệm chính: Ban Biên Tập Cổng TTĐT Tây Nha Trang | **Chịu trách nhiệm chính: Ban Biên Tập Portal T** | Chân trang hệ thống (Footer) |
| `AppFooter_DiaChi` | `vi-VN` | Địa chỉ: Tây Nha Trang | **Địa chỉ: Trung tâm Điều hành Portal T** | Chân trang hệ thống (Footer) |
| `AppFooter_Nguon` | `vi-VN` | Bản quyền thuộc Cổng TTĐT Tây Nha Trang | **Bản quyền thuộc Portal T** | Chân trang hệ thống (Footer) |
| `Tooltip_Fanpage` | `vi-VN` | Fanpage Cổng TTĐT Tây Nha Trang | **Fanpage Portal T** | Tooltip liên kết mạng xã hội |
| `Tooltip_LienHe` | `vi-VN` | Liên hệ Cổng TTĐT Tây Nha Trang | **Liên hệ Portal T** | Tooltip nút liên hệ |
| `Tooltip_Zalo` | `vi-VN` | Zalo Cổng TTĐT Tây Nha Trang | **Zalo Portal T** | Tooltip nút Zalo OA |

### 2.2. Cập nhật Bảng `Sys_Configs` (Cấu Hình Siêu Dữ Liệu & SEO)
Toàn bộ 18 bản ghi cấu hình meta trong bảng `Sys_Configs` đã được chuẩn hóa:
- `meta_Copyright`: Chuyển thành `"Bản quyền thuộc Portal T © 2026"`.
- `meta_Home_PageTitle`: Chuyển thành `"Portal T - Cổng Thông Tin Điện Tử Đa Nền Tảng"`.
- `meta_Home_Description`: Chuyển thành `"Cổng Thông Tin Điện Tử Chính Quyền Số Portal T"`.
- `meta_Album_Description`: Chuyển thành `"Thư viện hình ảnh và video Portal T"`.
- `meta_Category_PageTitle`: Chuyển thành `"Chuyên mục tin tức - Portal T"`.
- `meta_RSS_PageTitle`: Chuyển thành `"Nguồn cấp dữ liệu RSS 2.0 - Portal T"`.
- `meta_SiteMap_PageTitle`: Chuyển thành `"Sơ đồ cổng thông tin - Portal T"`.
- `meta_VanBan_PageTitle`: Chuyển thành `"Hệ thống văn bản chỉ đạo điều hành - Portal T"`.

---

## 3. CẬP NHẬT MÃ NGUỒN C# VÀ VIEWS

### 3.1. Controller C# (`LichCongTacController.cs`)
- Tại phương thức `Index()` của [`LichCongTacController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/LichCongTacController.cs#L60), từ khóa tìm kiếm và siêu dữ liệu lịch công tác đã được đồng bộ:
  ```csharp
  // Cập nhật từ khóa nhận diện sang Portal T
  ViewBag.MetaKeywords = "work schedule, portal t";
  ViewBag.MetaDescription = "Lịch công tác chỉ đạo điều hành Portal T";
  ```

### 3.2. View Khung Giao Diện BackEnd (`_Header.cshtml`, `_Menu.cshtml`, `_Footer.cshtml`)
- Toàn bộ giao diện BackEnd được lập trình hướng đối tượng, truy xuất qua helper tập trung:
  ```html
  <!-- _Header.cshtml -->
  <span class="text-white text-120 font-bold">@AppProcessor.Messagor.GetMessage("App_Title")</span>
  
  <!-- _Menu.cshtml (Sidebar Brand) -->
  <span class="text-white font-bold tracking-wide">@AppProcessor.Messagor.GetMessage("App_Title")</span>
  
  <!-- _Footer.cshtml -->
  <span class="text-primary-m1 font-bolder">@AppProcessor.Messagor.GetMessage("App_Title")</span> &copy; 2026
  ```

### 3.3. Trang Đăng Nhập (`Login.cshtml`)
- Nạp động thương hiệu `PORTAL T` từ `AppProcessor.Messagor.GetMessage("App_Title")` giúp giao diện đăng nhập hiển thị nhất quán, chuyên nghiệp và có thể tùy biến linh hoạt khi chuyển đổi thương hiệu.

---

## 4. CƠ CHẾ IN-MEMORY CACHE & HƯỚNG DẪN LÀM TƯƠI CACHE

Hệ thống Core Portal áp dụng kỹ thuật đệm bộ nhớ đệm (In-Memory Caching) ở tầng dịch vụ:
- `SysMessageCache`: Lưu danh mục thông điệp ngôn ngữ trong RAM máy chủ web.
- `SysConfigCache`: Lưu danh mục cấu hình meta SEO trong RAM máy chủ web.

> [!IMPORTANT]
> Khi thực hiện cập nhật chuỗi thông điệp trực tiếp trong SQL Server, quản trị viên **BẮT BUỘC** phải làm tươi bộ nhớ đệm (Cache Flush) bằng 1 trong các cách sau:
> 1. **Cách 1 (Khuyến nghị cho Production):** Truy cập IIS Manager -> Application Pools -> Chọn AppPool của Core Portal -> Nhấn **Recycle**.
> 2. **Cách 2 (Môi trường Dev / IIS Express):** Dừng tiến trình IIS Express hiện tại và khởi động lại:
>    ```powershell
>    Get-Process iisexpress | Stop-Process -Force
>    & "C:\Program Files\IIS Express\iisexpress.exe" /path:"D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.WebApp" /port:8088 /clr:v4.0
>    ```

---

## 5. KẾT QUẢ KIỂM THỬ TỰ ĐỘNG BẰNG OBSCURA CDP (BƯỚC 3 & 4)

Kiểm thử tự động thực hiện thông qua công cụ chuyên dụng Obscura CDP (`ws://127.0.0.1:9222`) quét toàn diện cây DOM của các màn hình chính:

| Màn Hình Kiểm Thử | Độ Phân Giải / Chế Độ | Nhận Diện Portal T | Kiểm Tra Từ Khóa Cũ | Tràn Ngang (Overflow) | Kết Quả |
|:---|:---:|:---:|:---:|:---:|:---:|
| **Trang Đăng nhập (Login)** | Desktop (1920x1080) | Có (`PORTAL T`) | 0 kết quả | Không (`scrollWidth = 1920`) | **PASS** |
| **Trang Đăng nhập (Login)** | Mobile (375x812, DPR 2) | Có (`PORTAL T`) | 0 kết quả | Không (`scrollWidth = 375`) | **PASS** |
| **BackEnd Dashboard** | Desktop (1920x1080) | Có (`Portal T`) | 0 kết quả | Không (`scrollWidth = 1920`) | **PASS** |
| **BackEnd Quản lý Tin bài** | Desktop (1920x1080) | Có (`Portal T`) | 0 kết quả | Không (`scrollWidth = 1920`) | **PASS** |
| **BackEnd Dashboard** | Mobile (375x812, DPR 2) | Có (`Portal T`) | 0 kết quả | Không (`scrollWidth = 375`) | **PASS** |

---

## 6. DANH MỤC HÌNH ẢNH MINH CHỨNG NGHIỆM THU (300 DPI)

Toàn bộ ảnh chụp màn hình kiểm thử thực tế và sơ đồ kiến trúc 300 DPI được lưu trữ tại `docs/images/portal_t_update/`:

1. `01_login_portalt_desktop.png`: Giao diện Đăng nhập nhận diện Portal T trên Desktop 1920x1080.
2. `02_login_portalt_mobile.png`: Giao diện Đăng nhập nhận diện Portal T trên Mobile 375x812 (không tràn ngang).
3. `03_backend_dashboard_portalt_desktop.png`: Giao diện Quản trị BackEnd Dashboard với Header, Sidebar và Footer Portal T.
4. `04_backend_managenews_portalt_desktop.png`: Giao diện Quản lý Tin bài với Header và Footer Portal T.
5. `05_backend_dashboard_portalt_mobile.png`: Giao diện Quản trị BackEnd trên Mobile 375x812 (Offcanvas menu).
6. `06_portalt_branding_architecture_300dpi.png`: Sơ đồ kiến trúc đồng bộ nhận diện thương hiệu độ phân giải cao 300 DPI.
