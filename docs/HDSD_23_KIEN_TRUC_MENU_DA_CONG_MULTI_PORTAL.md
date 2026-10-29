# HƯỚNG DẪN VẬN HÀNH & ĐẶC TẢ KỸ THUẬT: KIẾN TRÚC MENU ĐA CỔNG (MULTI-PORTAL MENU ENGINE)

> **Dự án:** Hệ thống Cổng Thông Tin Điện Tử Đa Cấp (Core Portal Website — `PortalT.sln`)  
> **Phiên bản tài liệu:** 1.0  
> **Ngày ban hành:** 29/10/2026  
> **Quy chuẩn tuân thủ:** Quy trình 8 bước bắt buộc tại [`AGENTS.md`](file:///d:/MyProject/core_PortalWebsite/AGENTS.md) và Tiêu chuẩn An toàn thông tin (ATTT)

---

## 1. Tổng Quan Kiến Trúc & Bối Cảnh

Hệ thống Core Portal vận hành theo mô hình kiến trúc Đa Cổng (Multi-Portal), cho phép một triển khai phần mềm duy nhất phục vụ đồng thời:
1. **Portal chính (PortalId = 0):** Cổng Thông Tin Điện Tử Trung Tâm (`portal.tdt.vn` / `coreportal.cenit.vn`).
2. **Các Portal con (Sub-portals):**
   - **Portal 1:** Cổng Thành Viên Sở Khoa Học và Công Nghệ (`skhcn.portal.tdt.vn` hoặc `portal.tdt.vn?portalId=1`).
   - **Portal 2:** Cổng Thành Viên UBND Phường Trung Tâm (`phuongtrungtam.portal.tdt.vn` hoặc `portal.tdt.vn?portalId=2`).

Trước đây, menu điều hướng ngang trên giao diện ([`_Menu.cshtml`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/_Menu.cshtml)) bị gán tĩnh `portalId = 0`, đồng thời bảng cơ sở dữ liệu `dbo.TU_Menu_Header` chưa có trường phân tách `PortalId`, khiến người dùng khi truy cập các cổng thành viên vẫn thấy toàn bộ menu của Portal chính. 

Hệ thống đã được nâng cấp toàn diện để phân giải động và cách ly dữ liệu menu tuyệt đối theo từng Portal.

---

## 2. Sơ Đồ Kiến Trúc Đa Cổng (Multi-Portal Menu Architecture - 300 DPI)

![Kiến Trúc Menu Đa Cổng](images/multi_portal_menu_architecture.png)

---

## 3. Chi Tiết Các Tầng Kỹ Thuật

### 3.1. Tầng Cơ Sở Dữ Liệu (Database & Stored Procedures)
1. **Bổ sung cột phân vùng đa cổng:**
   - Bảng `dbo.TU_Menu_Header` được bổ sung cột `PortalId INT NULL DEFAULT 0`.
   - Toàn bộ menu gốc của Cổng Trung Tâm được gán `PortalId = 0`.
   - Menu của các Portal thành viên (Portal 1, Portal 2) được khởi tạo độc lập với `PortalId = 1` và `PortalId = 2`.
2. **Cập nhật Stored Procedure `tu_MenuHeader_GetForMenu`:**
   ```sql
   ALTER PROCEDURE [dbo].[tu_MenuHeader_GetForMenu]
       @ParentId INT = NULL,
       @UseFor VARCHAR(50) = NULL,
       @LanguageKey VARCHAR(50) = 'vi-VN',
       @PortalId INT = 0
   AS
   BEGIN
       SET NOCOUNT ON;
       SET @PortalId = ISNULL(@PortalId, 0);

       SELECT mh.Menu_ID
             ,mh.Icon
             ,mh.NameMenu
             ,mh.ParentID
             ,mh.IsShowIcon
             ,mh.LinkURL
             ,mh.Position
             ,ISNULL(mh.PortalId, 0) AS PortalId
       FROM   TU_Menu_Header AS mh
       WHERE  (@UseFor IS NULL OR mh.UseFor = @UseFor)
              AND (@ParentId IS NULL OR @ParentId = 0 OR mh.ParentID = @ParentId)
              AND mh.LanguageKey = @LanguageKey
              AND (ISNULL(mh.PortalId, 0) = @PortalId)
       ORDER BY
              mh.Position
             ,mh.NameMenu
   END
   ```
3. **Cập nhật Stored Procedure `tu_MenuHeader_Save`:**
   Nhận thêm tham số `@PortalId INT = 0` phục vụ màn hình quản trị thêm/sửa menu ở Backend.

---

### 3.2. Tầng Logic Nghiệp Vụ & Bộ Nhớ Đệm RAM (C# Backend & Cache)
1. **[`PortalContext.cs`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Portal/PortalContext.cs):**
   - Tự động nhận diện `PortalId` thông qua Tên miền (Host Header), Sub-path hoặc tham số an toàn `?portalId=`.
   - Bộ lọc biểu thức chính quy `SafeHostRegex` ngăn chặn tấn công *Host Header Injection*.
2. **[`MenuHeaderBiz.cs`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Biz/ManagerMenuHeader/MenuHeaderBiz.cs) & [`MenuHeaderCache.cs`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Caches/ManagerMenuHeader/MenuHeaderCache.cs):**
   - Hàm `GetMenuViaType` bổ sung tham số `int portalId = 0`.
   - Khóa Cache phân tách: `HeadMenus-{parentId}-{userFor}-{languageKey}-{portalId}` đảm bảo hiệu năng cao và không bị xung đột bộ nhớ đệm giữa các portal.
3. **[`DynamicMenuService.cs`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Services/DynamicMenuService.cs):**
   - Khóa cache: `DynamicMenu_{portalId}_{culture}_{location}_{userId}_{sourceType}`.
   - Nạp menu từ `TU_Menu_Header` theo đúng `portalId`.
   - Cơ chế Fallback an toàn: Khi Portal con chưa có menu tùy biến, hệ thống tự động kế thừa các trang thuộc quyền sở hữu của Portal con đó trong `Sys_Pages`.

---

### 3.3. Tầng Giao Diện & Điều Hướng (Frontend Razor Views)
1. **[`_Menu.cshtml`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/_Menu.cshtml):**
   - Truy xuất động: `int currentPortalId = PortalContext.Current?.PortalId ?? 0;`.
   - Sinh menu HTML responsive cho Desktop và Drawer Offcanvas Mobile tương ứng với từng Portal.
2. **[`_Header.cshtml`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/_Header.cshtml):**
   - Tự động hiển thị Tiêu đề Cổng và Logo riêng theo cấu hình `Sys_Portals` của từng Portal.
   - Form tìm kiếm nhanh tự động mang theo `portalId` để duy trì ngữ cảnh người dùng.
3. **[`_Default.cshtml`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/_Default.cshtml) & Navigation Control:**
   - Đồng bộ `currentPortalId` vào `BreadcrumbService` và `NavigationController`.

---

### 3.4. Kiểm Soát An Toàn Thông Tin (ATTT)
- **Chặn XSS & Exception Handling:** Tại [`Global.asax.cs`](file:///d:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Global.asax.cs), sự kiện `Application_Error` được bổ sung chốt chặn `HttpRequestValidationException`. Nếu kẻ tấn công chèn payload XSS (`<script>`, v.v.) vào tham số truy vấn, hệ thống trả về HTTP 400 (Bad Request) với thông báo cảnh báo bảo mật thân thiện thay vì làm sập ứng dụng (HTTP 500 Yellow Screen).
- **Phòng chống SQL Injection & IDOR:** Tham số `portalId` được ép kiểu nghiêm ngặt và kiểm tra ràng buộc trước khi truy vấn dữ liệu.

---

## 4. Kết Quả Kiểm Thử Nghiệm Thu (Automated Test Suite)

Toàn bộ các tiêu chí kiểm thử được kiểm tra tự động qua test suite `scratch/test_multi_portal_menu.py`:

| STT | Kịch bản kiểm thử | Kỳ vọng | Kết quả | Trạng thái |
|:---:|:---|:---|:---:|:---:|
| 1 | `test_portal_0_default` | Hiển thị 29 menu chuẩn Cổng Trung Tâm (Trang chủ, Giới thiệu, Cơ cấu tổ chức, Tin tức...) | Đầy đủ 29 mục | **PASS** |
| 2 | `test_portal_1_skhcn` | Hiển thị 7 menu riêng của Sở KH&CN (Giới thiệu Sở, Hoạt động KH&CN, Quản lý Khoa học...) | Đầy đủ 7 mục | **PASS** |
| 3 | `test_portal_2_phuong` | Hiển thị 7 menu riêng của Phường (Giới thiệu Phường, Tin tức - Sự kiện, Cải cách hành chính...) | Đầy đủ 7 mục | **PASS** |
| 4 | `test_responsive_mobile` | Header mobile panel và thanh menu hiển thị chuẩn trên màn hình di động cho cả 3 Portal | Khớp 100% | **PASS** |
| 5 | `test_security_sqli` | Truy vấn `?portalId=1' OR 1=1--` hoặc giá trị âm/không tồn tại tự động fallback về Portal 0 an toàn | HTTP 200 Fallback | **PASS** |
| 6 | `test_security_xss` | Truy vấn `?portalId=<script>alert(1)</script>` bị chặn an toàn bởi tầng ATTT | HTTP 400 Handled | **PASS** |

---

## 5. Hướng Dẫn Quản Trị Khi Tạo Thêm Portal Mới

Khi ban quản trị thêm một Portal thành viên mới vào hệ thống:
1. **Bước 1:** Thêm bản ghi mới trong bảng `dbo.Sys_Portals` (ví dụ: `PortalId = 3`, `PortalName = 'Cổng Thành Viên Phòng GD&ĐT'`).
2. **Bước 2:** Thêm tên miền hoặc HTTP alias trong bảng `dbo.Sys_PortalAliases` (ví dụ: `gddt.portal.tdt.vn`).
3. **Bước 3:** Tạo các mục menu cho Portal mới trong bảng `dbo.TU_Menu_Header` với cột `PortalId = 3` (hoặc thông qua giao diện quản trị Menu ở Backend).
4. **Bước 4:** Xóa bộ nhớ đệm RAM bằng cách gọi `PortalContext.InvalidateCache()` và `DynamicMenuService.ClearCache(3)`. Menu của Portal mới sẽ lập tức hoạt động độc lập và hoàn toàn tách biệt.

