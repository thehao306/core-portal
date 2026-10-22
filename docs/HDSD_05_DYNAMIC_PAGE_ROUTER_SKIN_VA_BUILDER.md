# HƯỚNG DẪN QUẢN TRỊ DYNAMIC PAGE ROUTER, 5 SKIN LAYOUTS, 3 CONTAINERS & VISUAL BUILDER
**Nền tảng:** Core Portal Website (`CenIT.CMS.Solution` — Chuẩn DNN + ATTT)  
**Tài liệu kỹ thuật:** [docs/portal_technical_plan.md](file:///D:/MyProject/core_PortalWebsite/docs/portal_technical_plan.md)  
**Cập nhật lần cuối:** 22/10/2026 (Nghiệm thu Giai đoạn 2 - `P2`)

---

## 1. Tổng Quan Kiến Trúc Dynamic Router & Visual Builder (P2)

Giai đoạn 2 (`P2`) mang lại khả năng định tuyến động toàn diện, hệ thống bố cục Skin/Container phân tách độc lập theo chuẩn DotNetNuke (DNN), cùng công cụ biên tập trang trực quan (Visual Page Builder) ngay trên giao diện Cổng thông tin điện tử.

![Sơ Đồ Nghiệm Thu Giai Đoạn 2 - Dynamic Page Router, 5 Skin Layouts, 3 Containers & Visual Builder](images/nghiem_thu_giai_doan_2_p2.png)

---

## 2. Hệ Thống Định Tuyến Động (Dynamic Page Router)

### 2.1. Cơ chế Longest Prefix Match (UI-01 & UI-02)
Router động `PortalPageRoute` xử lý mọi yêu cầu HTTP gửi đến Cổng theo thuật toán tiền tố dài nhất (Longest Prefix Match):
1. **Bóc tách tiền tố ngôn ngữ:** Nhận diện các mã ngôn ngữ quốc tế (`/vi-vn/`, `/en-us/`), tự động chuyển ngữ phiên làm việc mà không làm thay đổi cấu trúc URL phía sau.
2. **Lọc đường dẫn hệ thống & File tĩnh:** Tự động bỏ qua các URL đặc quyền hoặc tài nguyên tĩnh (`/BackEnd`, `/Account`, `/Contents`, `/Scripts`, `.css`, `.js`, `.png`, v.v.) để tránh xung đột với module quản trị và CDN.
3. **Thuật toán dò khớp từ dài nhất xuống ngắn nhất:**
   - URL yêu cầu: `/tin-bai/kinh-te/chinh-sach-moi-2026`
   - Vòng 1: Kiểm tra `tin-bai/kinh-te/chinh-sach-moi-2026` trong `Sys_Pages` ➔ Không thấy.
   - Vòng 2: Kiểm tra `tin-bai/kinh-te` trong `Sys_Pages` ➔ Không thấy.
   - Vòng 3: Kiểm tra `tin-bai` trong `Sys_Pages` ➔ Khớp thành công trang `tin-bai`!
4. **Chuyển tiếp tham số mở rộng:** Các đoạn URL còn lại tự động phân tích và gán vào `RouteData`:
   - `cate = "kinh-te"`
   - `slug = "chinh-sach-moi-2026"`
   - `article = "chinh-sach-moi-2026"`

```mermaid
flowchart TD
    Req["HTTP Request: /vi-vn/tin-bai/kinh-te/bai-1"] --> Culture["Bóc tách tiền tố vi-vn"]
    Culture --> CheckSys{"Có thuộc SystemPrefixes?"}
    CheckSys -- Có --> PassThru["Bỏ qua để RouteConfig mặc định xử lý"]
    CheckSys -- Không --> LPM["Vòng lặp Longest Prefix Match (Sys_Pages)"]
    LPM --> Match{"Tìm thấy Trang?"}
    Match -- Có --> Extract["Tách slug / cate / detail -> RouteData"]
    Extract --> Exec["PortalPageController.Render(pageId)"]
    Match -- Không --> Fallback["Fallback RouteConfig mặc định"]
```

---

## 3. Hệ Thống 5 Skin Layouts Chuẩn DNN (UI-05)

Hệ thống cung cấp 5 mẫu Layout chuẩn công nghệ Bootstrap responsive, tự động co giãn tối ưu trên cả PC (Desktop) và Mobile:

| Tên Skin Layout | Tỷ lệ Cột | Cấu trúc Pane | Trường hợp sử dụng tiêu biểu |
| :--- | :--- | :--- | :--- |
| **HomeLayout** | Đa Panel linh hoạt | `TopPane`, `MiddlePane`, `BottomPane`, `Widgets` | Trang chủ Cổng thông tin, giao diện cổng thành viên |
| **TwoColRight** | 9 : 3 | `TopPane`, `ContentPane` (9), `RightPane` (3), `BottomPane` | Trang Tin tức, Bài viết, Văn bản quy phạm pháp luật |
| **TwoColLeft** | 3 : 9 | `TopPane`, `LeftPane` (3), `ContentPane` (9), `BottomPane` | Trang Chuyên mục tra cứu, Danh mục thủ tục hành chính |
| **ThreeCol** | 3 : 6 : 3 | `TopPane`, `LeftPane` (3), `ContentPane` (6), `RightPane` (3), `BottomPane` | Trang Tổng hợp tin nóng, Trang dữ liệu đa phương tiện |
| **FullWidth** | 12 (Toàn màn hình) | `TopPane`, `ContentPane` (12), `BottomPane` | Trang Album ảnh, Video, Bản đồ số, Liên hệ |

> [!NOTE]
> Mọi Layout trung gian đều tuân thủ quy tắc kiến trúc 2 tầng Razor của ASP.NET MVC với chỉ thị `@RenderBody()`, đảm bảo kế thừa toàn vẹn Header, Mega Menu và Footer từ skin cha `_Default.cshtml`.

---

## 4. Hệ Thống 3 Mẫu Containers Chuyên Nghiệp (UI-06)

Mỗi Module hiển thị trên Cổng được bọc trong một Container riêng biệt:

1. **DefaultBox (`container-default-box`):**
   - Khung Card viền nhẹ, bo góc chuẩn mực.
   - Header tiêu đề kèm biểu tượng icon trực quan, thanh toolbar tích hợp chức năng cấu hình cho quản trị viên.
   - Dùng cho các khối tin bài, danh sách văn bản, tiện ích biểu quyết.
2. **Blank (`container-blank`):**
   - Khung trần hoàn toàn: Không viền, không header, không khoảng đệm.
   - Khi ở chế độ Quản trị (`Edit Mode`/`Layout Mode`), tự động hiển thị đường viền màu xanh nhạt khi rê chuột (hover outline) kèm nút cấu hình nhanh.
   - Tối ưu tuyệt đối cho Banner quảng cáo, Slider ảnh toàn màn hình, HTML nhúng tùy biến.
3. **GovAccentBox (`container-gov-accent`):**
   - Thiết kế trang trọng đặc thù dành riêng cho Cơ quan Nhà nước: Dải ribbon viền đỏ 2px ở mép trên, chữ hoa in đậm phông `Roboto Slab`.
   - Dùng cho các khối Thông cáo báo chí, Lịch công tác lãnh đạo, Chỉ đạo điều hành, Tin khẩn cấp.

---

## 5. Hướng Dẫn Vận Hành Visual Page Builder (UI-07 & UI-08)

Khi tài khoản Quản trị viên (`User.IsEditor = true`) đăng nhập vào Cổng, thanh **Top Admin Bar** (chiều cao 42px cố định) sẽ xuất hiện phía trên cùng màn hình.

```mermaid
flowchart LR
    AdminBar["Top Admin Bar (42px)"] --> ModeView["1. View Mode\n(Ẩn công cụ, xem như khách)"]
    AdminBar --> ModeEdit["2. Edit Mode\n(Hiện bút chì sửa tại chỗ)"]
    AdminBar --> ModeLayout["3. Layout Mode\n(Hiện dashed pane & đổi layout)"]
    AdminBar --> Drawer["Offcanvas Module Drawer\n(Lọc & Kéo thả Module)"]
```

### 5.1. Ba Chế Độ Giao Diện (3 Viewing Modes)
- **View Mode:** Ẩn toàn bộ đường viền, nút chỉnh sửa. Quản trị viên trải nghiệm trang chính xác như một công dân hoặc khách vãng lai.
- **Edit Mode:** Hiển thị nút sửa nhanh (icon bút chì) trên từng khối Module. Cho phép cập nhật tin tức hoặc đổi thông số cấu hình module tại chỗ mà không cần mở trang quản trị BackEnd.
- **Layout Mode:**
  - Hiển thị các vùng chứa (Panes) dưới dạng khung nét đứt (`dashed border`) màu xanh dương kèm tên Pane (`ContentPane`, `RightPane`, v.v.).
  - Cho phép người dùng chuyển đổi tức thì giữa 5 Skin Layouts qua hộp thoại Dropdown và lưu trực tiếp xuống CSDL.

### 5.2. Ngăn Kéo Module (Offcanvas Module Drawer)
- Bấm nút **"+ Thêm Module"** trên Admin Bar để mở ngăn kéo bên phải.
- Tích hợp hộp tìm kiếm thời gian thực (`live filter`) theo từ khóa: Tin tức, Văn bản, Thư viện ảnh, Bản đồ, v.v.
- Hỗ trợ kéo module từ Drawer và thả vào bất kỳ Pane nào còn trống trên giao diện.

---

## 6. Tiêu Chuẩn An Toàn Thông Tin (ATTT Bước 5)

Hệ thống Dynamic Router và Visual Page Builder được thiết kế tuân thủ nghiêm ngặt chuẩn ATTT:
1. **Kiểm tra quyền hạn đệ quy (Deny Wins):** Tích hợp dịch vụ `PagePermissionService` gọi hàm SQL `dbo.fn_Sys_HasPagePermission(@PageId, @UserId, 'VIEW')`. Người dùng không có quyền sẽ lập tức bị chặn với mã `HTTP 403 Forbidden` hoặc chuyển hướng về trang đăng nhập.
2. **Chống tấn công Path Traversal / LFI:** Danh sách Skin Layouts (`AllowedSkinLayouts`) và Containers (`AllowedContainers`) được kiểm tra nghiêm ngặt bằng Whitelist trong C#. Mọi nỗ lực chèn chuỗi đường dẫn tương đối (như `../../etc/passwd` hoặc `..\..\web.config`) đều bị từ chối và fallback an toàn về giao diện chuẩn.
3. **Chống tấn công Cross-Site Request Forgery (CSRF):** Mọi API AJAX thay đổi bố cục (`ChangeSkinLayout`, `ChangeContainer`, v.v.) bắt buộc gắn thuộc tính `[ValidateAntiForgeryToken]` và `[AjaxOnly]`.
4. **Kiểm soát phân quyền sửa đổi (Privilege Check):** Kiểm tra chặt chẽ `User.IsEditor` trên tất cả các hành động ghi hoặc thay đổi cấu trúc trang.
