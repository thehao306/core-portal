# HDSD 18: CHUẨN HÓA FONT TIẾNG VIỆT (UTF-8 NFC), MENU SIDEBAR VÀ BỐ CỤC THANH TÌM KIẾM BACKEND (GIAI ĐOẠN 13)

## 1. Tổng quan Vấn đề & Giải pháp Kỹ thuật

Trong quá trình rà soát trực tiếp giao diện quản trị (`/BackEnd/*`) bằng công cụ Headless Browser **Obscura / CDP**, hệ thống ghi nhận 3 nhóm lỗi hiển thị ảnh hưởng trực tiếp tới trải nghiệm của quản trị viên:
1. **Lỗi Font chữ tiếng Việt (Mojibake & Lệch dấu Unicode NFD):** Một số tệp nguồn `.cs`, `.cshtml`, `.js`, `.css` được lưu dưới bảng mã ANSI/UTF-8 không có BOM hoặc chứa chuỗi tiếng Việt hệ tổ hợp (Unicode NFD), đồng thời một số bản ghi trong `Sys_Functions`, `Sys_Messages`, `News_News` bị lỗi mã hóa ký tự.
2. **Menu Left (`#sidebar`) bị rớt dòng, rớt chữ và cắt cụt từ:** Chiều rộng mặc định của `#sidebar` (`15rem = 240px`) kết hợp với thuộc tính `white-space: normal` của `ace.min.css` và `margin-left: 1.25em` thừa trên `.nav-icon` khiến các tên menu dài (như *"Quản lý danh mục lĩnh vực văn bản"*, *"Quản trị công khai ngân sách"*) bị ngắt dòng lộn xộn hoặc rớt chữ lẻ.
3. **Vỡ bố cục thanh tìm kiếm & Combobox tràn 100% chiều ngang (điển hình tại `/BackEnd/QuestionCate`, `/BackEnd/Banner`, `/BackEnd/ManagerNews`):** Hàm `_initSelectElement()` trong `TSFramework.js` khởi tạo Select2 với `width: "100%"` trực tiếp trên thẻ `<select class="col-md-3 form-control">` nằm trong `.row`, khiến phần tử `.select2-container` kế thừa class `col-md-3` nhưng bị ép `width: 100% !important`, chiếm trọn 1 hàng ngang và đẩy nút **"Tìm kiếm"** rớt xuống dòng dưới.

![Kiến trúc Chuẩn hóa Font UTF-8 NFC, Menu Sidebar và Bố cục Filter BackEnd](images/backend_ui_fix/00_backend_font_menu_ui_architecture_300dpi.png)

---

## 2. Chi tiết Các Hạng mục Đã Triển khai

### 2.1. Chuẩn hóa Bảng mã UTF-8 with BOM & Unicode NFC Toàn Hệ thống
- **Quét và chuyển đổi 308 tệp mã nguồn** (`.cs`, `.cshtml`, `.js`, `.css`) sang chuẩn **UTF-8 with BOM** và chuẩn hóa **36 tệp nguồn** chứa ký tự tiếng Việt tổ hợp (NFD) về chuẩn dựng sẵn (**Unicode NFC**).
- **Làm sạch Cơ sở dữ liệu SQL Server (`CorePortal_DB`):**
  - Chuẩn hóa **83 bản ghi** trong `Sys_Messages` và `Sys_Functions` từ NFD sang NFC.
  - Sửa **27 bản ghi lỗi hiển thị tiếng Việt (mojibake)** trong `Sys_Functions`, `News_News`, `Sys_ContentRevisions` và `Sys_Users`.
- **Đồng bộ Font chữ hệ thống (`Contents/Base/css/portal-backend-unified.css`):**
  - Nạp font `'Roboto', 'Segoe UI', -apple-system, BlinkMacSystemFont, sans-serif` hỗ trợ đầy đủ dải glyph tiếng Việt trên mọi thẻ văn bản, bảng dữ liệu DataTables, Select2, Modal và Form.
  - Bảo vệ tuyệt đối các class biểu tượng `.fa`, `.fas`, `.far`, `.fab`, `.glyphicon` để không bị đè `font-family`.

### 2.2. Khắc phục Triệt để Lỗi Rớt dòng, Rớt chữ trên Menu Left (`#sidebar`)
- **Mở rộng chiều rộng Sidebar & Chống rớt dòng (`Contents/Base/css/portal-backend-unified.css`):**
  ```css
  #sidebar {
      --sidebar-width: 17rem !important;
      width: 17rem !important;
      max-width: 17rem !important;
      flex: 0 0 17rem !important;
  }
  #sidebar .nav > .nav-item > .nav-link > .nav-text,
  #sidebar .submenu .nav-link > .nav-text {
      white-space: nowrap !important;
      word-break: normal !important;
      overflow-wrap: normal !important;
      overflow: hidden !important;
      text-overflow: ellipsis !important;
      display: block !important;
      flex: 1 1 auto !important;
      min-width: 0 !important;
  }
  ```
- **Loại bỏ khoảng trắng thừa làm hẹp vùng chữ (`Views/Shared/_MenuStyle.css`):** Xóa bỏ `margin-left: 1.25em` trên `.sidebar .nav > .nav-item > .nav-link > .nav-icon`.
- **Tự động sinh Tooltip `title="..."` (`AppController.CreateViewMenu`):** Cập nhật cả `CenIT.CMS.WebApp/Controllers/AppController.cs` và `CenIT.CMS.Module.BackEnd/Controllers/AppController.cs` để mọi thẻ `<a class="nav-link" title="...">` đều hiển thị đầy đủ tên chức năng khi di chuột.
- **Mở rộng sẵn Sidebar trên Desktop (`Views/Shared/BackEnd/_Menu.cshtml` & `Views/Shared/_Menu.cshtml`):** Đặt class mặc định `sidebar-fixed expandable` để quản trị viên nhìn thấy ngay toàn bộ tên menu khi đăng nhập.

### 2.3. Khắc phục Lỗi Vỡ Thanh Tìm kiếm & Combobox Select2 Tràn 100%
- **Nâng cấp lõi `TSFramework.js` (`_initSelectElement`):**
  1. Loại trừ các dropdown phân trang của DataTables (`select:not([name$="_length"]):not(.custom-select)`).
  2. Tự động kiểm tra nếu thẻ `<select>` mang trực tiếp class lưới cột `col-md-*` / `col-sm-*` / `col-lg-*` mà chưa có thẻ `<div class="col-*">` bao ngoài thì tự động bọc `<div class="col-...">` trước khi khởi tạo Select2.
- **Chuẩn hóa cấu trúc lưới Bootstrap trên các View Tìm kiếm BackEnd:**
  - `Areas/BackEnd/Views/QuestionCate/Index.cshtml` (Danh mục hỏi đáp)
  - `Areas/BackEnd/Views/Banner/Index.cshtml` (Quản lý Banner)
  - `Areas/BackEnd/Views/ManagerNews/_Search.cshtml` (Quản lý Tin bài)
  - `Areas/BackEnd/Views/VB_VanBan/_Search.cshtml` (Quản lý Văn bản)
  - `Areas/BackEnd/Views/DSVH_DiSanVanHoa/_Search.cshtml` (Quản lý Di sản văn hóa)

---

## 3. Kết quả Kiểm thử Tự động trên Desktop & Mobile (`ui_audit_report.json`)

| Phân hệ Kiểm thử | Đường dẫn URL | Lỗi Font (`mojibakeCount`) | Menu Rớt dòng (`wrappedMenuCount`) | Lệch dòng Nút Tìm kiếm (`deltaY`) | Tràn ngang Desktop / Mobile (`overflowX`) | Kết quả |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: |
| **Bảng điều khiển** | `/BackEnd` | `0` | `0 / 75` | N/A | `false` / `false` | ✅ **PASS** |
| **Danh mục hỏi đáp** | `/BackEnd/QuestionCate` | `0` | `0 / 75` | **`0px`** (Cùng hàng) | `false` / `false` | ✅ **PASS** |
| **Danh sách hỏi đáp** | `/BackEnd/Questions` | `0` | `0 / 75` | **`0px`** | `false` / `false` | ✅ **PASS** |
| **Quản lý Banner** | `/BackEnd/Banner` | `0` | `0 / 75` | **`0px`** (Cùng hàng) | `false` / `false` | ✅ **PASS** |
| **Quản lý Tin bài** | `/BackEnd/ManagerNews` | `0` | `0 / 75` | **`0px`** (Cùng hàng) | `false` / `false` | ✅ **PASS** |
| **Chuyên mục tin** | `/BackEnd/TB_QuanLyChuyenMuc` | `0` | `0 / 75` | **`0px`** | `false` / `false` | ✅ **PASS** |
| **Quản lý Văn bản** | `/BackEnd/VB_VanBan` | `0` | `0 / 75` | **`0px`** | `false` / `false` | ✅ **PASS** |
| **Quản trị Người dùng** | `/BackEnd/User` | `0` | `0 / 75` | **`0px`** | `false` / `false` | ✅ **PASS** |
| **Cấu hình Hệ thống** | `/BackEnd/SysConfig` | `0` | `0 / 75` | N/A | `false` / `false` | ✅ **PASS** |

### Hình ảnh Chụp màn hình Nghiệm thu Thực tế (`docs/images/backend_ui_fix/`)
- `01_desktop_backend_dashboard.png` — Giao diện Tổng quan BackEnd & Menu Left `272px` không rớt dòng.
- `02_desktop_questioncate_fixed.png` — Giao diện `/BackEnd/QuestionCate` sau khi sửa combobox và nút Tìm kiếm thẳng hàng (`deltaY = 0px`).
- `04_desktop_banner_fixed.png` — Giao diện `/BackEnd/Banner` với combobox Ngôn ngữ, Từ khóa và nút Tìm kiếm nằm trên cùng một hàng.
- `05_desktop_managernews_fixed.png` — Giao diện `/BackEnd/ManagerNews` với bộ lọc tìm kiếm tin bài chuẩn lưới Bootstrap.
- `07_desktop_vanban_fixed.png` — Giao diện `/BackEnd/VB_VanBan` hiển thị đầy đủ tiếng Việt chuẩn NFC.
- `10_mobile_questioncate_fixed.png` & `11_mobile_managernews_fixed.png` — Giao diện đáp ứng (Responsive) trên thiết bị di động (`375x812`).
