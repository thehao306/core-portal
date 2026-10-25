# CẨM NANG HƯỚNG DẪN LẬP TRÌNH & KIẾN TRÚC TOÀN DIỆN NỀN TẢNG CORE PORTAL (`HDSD_17`)

> **Tên tài liệu:** Hướng dẫn Code Toàn diện Nền tảng Core Portal Website (Mô hình DNN Đa Cổng & Chuẩn ATTT)  
> **Mã tài liệu:** `HDSD_17_HUONG_DAN_CODE_TOAN_DIEN_CORE_PORTAL.md`  
> **Solution áp dụng:** [`PortalT.sln`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/PortalT.sln) (`TSFramework` + `CenIT.CMS.Module.BackEnd` + `CenIT.CMS.WebApp`)  
> **Cơ sở dữ liệu:** SQL Server `10.57.30.16` — Database `coreportal.cenit.vn`  
> **Phiên bản:** 2.0 (Cập nhật ngày 25/10/2026)  

---

## MỤC LỤC TỔNG QUAN (8 NỘI DUNG TRỌNG TÂM)

1. **[Mục 1 — HDSD Cách thực hiện code 1 Control để kéo thả](#muc-1)**
2. **[Mục 2 — HDSD Cách khai báo các Page (Trang động chuẩn DNN)](#muc-2)**
3. **[Mục 3 — HDSD Cách khai báo các Portal và cách kéo thả Control trực quan](#muc-3)**
4. **[Mục 4 — HDSD Các định nghĩa Table Database & Quy chuẩn Stored Procedure](#muc-4)**
5. **[Mục 5 — HDSD Cách thực hiện gán Domain để trỏ tới đúng Portal](#muc-5)**
6. **[Mục 6 — Xây dựng các Control áp dụng cho 1 hoặc nhiều Portal](#muc-6)**
7. **[Mục 7 — Điều chỉnh Post Tin bài (và nội dung liên quan) áp dụng cho 1 hoặc nhiều Portal](#muc-7)**
8. **[Mục 8 — Áp dụng `cloudflare/security-audit-skill` vào Source Code Core Portal](#muc-8)**

---

<a id="muc-1"></a>
## 1. HDSD Cách Thực Hiện Code 1 Control Để Kéo Thả (Chuẩn DNN)

![Quy trình 6 bước xây dựng 1 Control kéo thả chuẩn DNN](images/dev_guide/01_control_drag_drop_lifecycle_300dpi.png)

Trong kiến trúc **Core Portal Website (`PortalT.sln`)**, mỗi **Control (Module)** là một đơn vị giao diện độc lập có thể kéo thả vào bất kỳ vùng **Pane** nào của một trang (`Sys_Pages`), lưu cấu hình dạng JSON trực tiếp vào bảng `Sys_ControlConfigs` (kèm lịch sử phiên bản `Sys_ControlConfigRevisions`), hỗ trợ chọn mẫu hiển thị động (`ViewTemplate`) và phạm vi dữ liệu đa cổng (`IMultiPortalControlConfig`).

### 1.1. Bước 1: Tạo Model cấu hình (`*ConfigModel.cs`)

Tạo lớp Model cấu hình trong thư mục `CenIT.CMS.WebApp/Areas/Controls/Models/` và cài đặt giao diện [`IMultiPortalControlConfig`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/IMultiPortalControlConfig.cs):

```csharp
using System;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class SampleNewsWidgetConfigModel : IMultiPortalControlConfig
    {
        // 1. Cấu hình hiển thị & nguồn dữ liệu
        public string Title { get; set; } = "Tin tức tiêu điểm";
        public int CategoryId { get; set; } = 0;
        public int TopCount { get; set; } = 6;
        public bool ShowSummary { get; set; } = true;
        public bool ShowPublishDate { get; set; } = true;

        // 2. Mẫu giao diện (ViewTemplate) - mặc định
        public string ViewTemplate { get; set; } = "_GridCards";

        // 3. Phạm vi Portal (0: Chỉ Portal hiện tại, 1: Chọn nhiều Portal, 2: Tất cả Portal)
        public int PortalScopeMode { get; set; } = 0;
        public string TargetPortalIds { get; set; } = "0";
    }
}
```

### 1.2. Bước 2: Viết Controller kế thừa `BaseControlController<TConfigModel>`

Tạo Controller trong `CenIT.CMS.WebApp/Areas/Controls/Controllers/` kế thừa lớp cơ sở [`BaseControlController<TConfigModel>`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/BaseControlController.cs).

> [!IMPORTANT]
> **Quy tắc An Toàn Thông Tin (ATTT) bắt buộc cho mọi Control Controller:**
> - **TUYỆT ĐỐI KHÔNG** gắn `[AllowAnonymous]` ở cấp Class (tránh lộ hàm `Config` và `SaveConfig` — chốt chặn `SEC-01`).
> - Chỉ gắn `[AllowAnonymous]` trên hàm `Index` (render dữ liệu ra ngoài trang).
> - Khai báo danh sách **`AllowedTemplates` (Whitelist)** để kiểm tra `ViewTemplate` trước khi gọi `PartialView` (chống lỗi **Local File Inclusion / Path Traversal** — chốt chặn `SEC-04`).
> - Bắt buộc gắn `[HttpPost]` + `[ValidateAntiForgeryToken]` và kiểm tra `User != null && User.IsEditor` trên hàm `SaveConfig` (chốt chặn `SEC-07`).

```csharp
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Areas.Controls.Models;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    public class SampleNewsWidgetController : BaseControlController<SampleNewsWidgetConfigModel>
    {
        // Whitelist các ViewTemplate hợp lệ (Chống Path Traversal / LFI)
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_GridCards",
            "_FeaturedLeftListRight",
            "_SimpleList"
        };

        /// <summary>
        /// Action hiển thị Control ngoài FrontEnd (ChildAction hoặc AJAX Lazy-load khi ở Edit Mode)
        /// </summary>
        [AllowAnonymous]
        public ActionResult Index(Guid? id)
        {
            var config = LoadConfig(id);
            string template = AllowedTemplates.Contains(config.ViewTemplate ?? "")
                ? config.ViewTemplate
                : "_GridCards";

            // Xác định danh sách PortalId hiệu lực theo cấu hình 1 hoặc nhiều Portal
            IReadOnlyList<int> portalIds = GetEffectivePortalIds(config.PortalScopeMode, config.TargetPortalIds);

            ViewBag.ControlId = id;
            ViewBag.Config = config;
            ViewBag.EffectivePortalIds = string.Join(",", portalIds);

            // Lấy dữ liệu từ Service/SQL theo danh sách PortalIds...
            var items = FetchDataFromDatabase(config, portalIds);

            return ControllerContext.IsChildAction
                ? (ActionResult)PartialView(template, items)
                : PartialView(template, items);
        }

        /// <summary>
        /// Mở Popup cấu hình Control (Chỉ dành cho người dùng có quyền Biên tập / Quản trị)
        /// </summary>
        [HttpGet]
        public ActionResult Config(Guid? id)
        {
            if (User == null || !User.Identity.IsAuthenticated || !User.IsEditor)
            {
                return new HttpStatusCodeResult(403, "Bạn không có quyền cấu hình Control này.");
            }

            var config = LoadConfig(id);
            ViewBag.ControlId = id;
            return PartialView("_Config", config);
        }

        /// <summary>
        /// Lưu cấu hình Control dạng JSON trực tiếp vào bảng Sys_ControlConfigs (kèm lưu Revision)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveConfig(Guid controlId, SampleNewsWidgetConfigModel model)
        {
            if (User == null || !User.Identity.IsAuthenticated || !User.IsEditor)
            {
                return Json(new { status = false, message = "Không đủ thẩm quyền." });
            }

            if (!AllowedTemplates.Contains(model.ViewTemplate ?? ""))
            {
                model.ViewTemplate = "_GridCards";
            }

            string error;
            bool ok = SaveControlConfig(controlId, model, User.UserName, out error);
            return Json(new { status = ok, message = ok ? "Lưu cấu hình thành công!" : error });
        }
    }
}
```

### 1.3. Bước 3: Tạo các Razor Views (`_Config.cshtml` và các `ViewTemplate`)

Tạo thư mục `CenIT.CMS.WebApp/Areas/Controls/Views/SampleNewsWidget/` (lưu file với bảng mã **UTF-8 with BOM** để hiển thị chuẩn tiếng Việt):

1. **`_Config.cshtml` (Giao diện Popup cấu hình khi bấm biểu tượng bánh răng ⚙️ trên Control):**
   ```html
   @model CenIT.CMS.WebApp.Areas.Controls.Models.SampleNewsWidgetConfigModel
   <form id="frmControlConfig" method="post" action="@Url.Action("SaveConfig", "SampleNewsWidget", new { area = "Controls" })">
       @Html.AntiForgeryToken()
       <input type="hidden" name="controlId" value="@ViewBag.ControlId" />

       <div class="form-group mb-3">
           <label class="font-weight-bold">Tiêu đề khối hiển thị</label>
           <input type="text" name="Title" class="form-control" value="@Model.Title" required />
       </div>

       <div class="row">
           <div class="col-md-6 form-group mb-3">
               <label class="font-weight-bold">Mẫu giao diện (ViewTemplate)</label>
               <select name="ViewTemplate" class="form-control">
                   <option value="_GridCards" @(Model.ViewTemplate == "_GridCards" ? "selected" : "")>Dạng lưới thẻ (Grid Cards)</option>
                   <option value="_FeaturedLeftListRight" @(Model.ViewTemplate == "_FeaturedLeftListRight" ? "selected" : "")>Tin nổi bật trái - Danh sách phải</option>
                   <option value="_SimpleList" @(Model.ViewTemplate == "_SimpleList" ? "selected" : "")>Danh sách tiêu đề rút gọn</option>
               </select>
           </div>
           <div class="col-md-6 form-group mb-3">
               <label class="font-weight-bold">Số lượng bản ghi hiển thị</label>
               <input type="number" name="TopCount" class="form-control" value="@Model.TopCount" min="1" max="50" />
           </div>
       </div>

       @* Nhúng bộ chọn phạm vi 1 hoặc nhiều Portal dùng chung *@
       @Html.Partial("~/Areas/Controls/Views/Shared/_PortalScopeConfig.cshtml", Model)
   </form>
   ```

2. **`_GridCards.cshtml` (Mẫu hiển thị Responsive trên PC & Mobile):**
   - Sử dụng hệ thống lưới Bootstrap (`row`, `col-12 col-md-6 col-lg-4`) để tự động co giãn chuẩn trên cả Desktop (1920x1080) và Mobile (375x812).

### 1.4. Bước 4: Khai báo XML Descriptor (`Configs/Controls/<ControlName>/ControlSetting.xml`)

Để Control xuất hiện trong **Offcanvas Module Drawer** cho phép Admin tìm kiếm và kéo thả vào trang, tạo file `CenIT.CMS.WebApp/Configs/Controls/SampleNewsWidget/ControlSetting.xml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<Control>
  <Code>SampleNewsWidget</Code>
  <Name>Khối Tin Tức Đa Giao Diện (SampleWidget)</Name>
  <Description>Hiển thị danh sách tin tức theo ViewTemplate, hỗ trợ lấy dữ liệu từ 1 hoặc nhiều Portal</Description>
  <LoadUrl>~/Controls/SampleNewsWidget/Index</LoadUrl>
  <ConfigUrl>~/Controls/SampleNewsWidget/Config</ConfigUrl>
  <AllowConfig>true</AllowConfig>
  <Category>Tin tức &amp; Sự kiện</Category>
  <Icon>fa fa-newspaper-o</Icon>
</Control>
```

### 1.5. Bước 5: Đăng ký vào `.csproj` và Phân quyền RBAC (`Sys_Functions`)

1. Khai báo các file `.cs` và `.cshtml` vào `CenIT.CMS.WebApp.csproj`.
2. Hệ thống định tuyến tự động nhận diện Control thông qua 2 route ưu tiên cao nhất (`unifiedCultureRoute` và `unifiedDefaultRoute`) trong [`RouteConfig.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs).
3. Nếu Control có màn hình quản trị dữ liệu ở BackEnd Sidebar, đăng ký thêm `FunctionCode` vào bảng `Sys_Functions`, `Sys_FunctionActions` và cấp quyền trong `Sys_Permissions`.

---

<a id="muc-2"></a>
## 2. HDSD Cách Khai Báo Các Page (Hệ Thống Cây Trang Động Chuẩn DNN)

![Kiến trúc định tuyến trang động, Skin Layout và Visual Builder](images/dev_guide/02_page_routing_and_skin_engine_300dpi.png)

Thay vì phải viết cứng từng Controller/Action trong `RouteConfig.cs` cho mỗi trang mới, nền tảng Core Portal sử dụng **Cây trang động (`Sys_Pages`)** kết hợp bộ định tuyến [`PortalPageRoute`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Routing/PortalPageRoute.cs).

### 2.1. Cấu trúc bảng `dbo.Sys_Pages` khi khai báo Page

Mỗi trang trên Portal là một bản ghi trong bảng `dbo.Sys_Pages` với các thuộc tính cốt lõi:

| Tên cột | Kiểu dữ liệu | Ý nghĩa & Quy tắc khai báo |
| :--- | :--- | :--- |
| `PageId` | `UNIQUEIDENTIFIER` | Khóa chính định danh duy nhất của trang (`NEWID()`). |
| `PortalId` | `INT` | Mã Portal sở hữu trang (`0` = Portal Trung tâm, `1` = Sở KH&CN, `2` = UBND Phường...). |
| `ParentId` | `UNIQUEIDENTIFIER NULL` | Mã trang cha để tạo cây phân cấp đa tầng (để `NULL` nếu là trang gốc cấp 1). |
| `PageKey` | `NVARCHAR(128)` | Mã định danh trang (ví dụ: `gioi-thieu`, `tin-tuc`, `van-ban-chi-dao`). |
| `PageName` | `NVARCHAR(255)` | Tên hiển thị của trang trên thanh tiêu đề, Menu và Breadcrumb. |
| `UrlPath` | `NVARCHAR(500)` | Đường dẫn URL chuẩn hóa bắt đầu bằng dấu `/` (ví dụ: `/gioi-thieu/co-cau-to-chuc`). |
| `SkinSrc` | `NVARCHAR(255)` | Mẫu bố cục (Skin Layout) áp dụng cho trang (chọn 1 trong 5 mẫu chuẩn). |
| `IsHomePage` | `BIT` | `1` nếu là Trang chủ của Portal đó, `0` nếu là trang con. |
| `IsVisible` | `BIT` | `1` = Đang kích hoạt cho phép truy cập; `0` = Tạm ẩn. |
| `ShowInMenu` | `BIT` | `1` = Tự động đồng bộ hiển thị lên thanh Menu chính (`DynamicMenuService`). |
| `PageOrder` | `INT` | Thứ tự sắp xếp trên cây trang và thanh điều hướng. |
| `MetaTitle`, `MetaKeywords`, `MetaDescription` | `NVARCHAR` | Cấu hình chuẩn SEO và tự động ánh xạ sang 12 thẻ siêu dữ liệu Dublin Core (`DC.*`). |

### 2.2. Chọn 1 trong 5 Mẫu Skin Layouts (`SkinSrc`) cho Page

Khi khai báo một Page, giá trị cột `SkinSrc` được kiểm tra theo Whitelist `AllowedSkinLayouts` trong [`PortalPageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/PortalPageController.cs) và kết xuất file tương ứng trong `Views/Skins/_Default/Layouts/`:

1. **`HomeLayout`**: Bố cục đa vùng chuyên dụng cho Trang chủ (`TopPane`, `HeroPane`, `MainLeftPane` + `RightSidebarPane`, `MiddleBannerPane`, `Section2Left` + `Section2Right`, `BottomFullPane`).
2. **`TwoColRight`**: Bố cục 2 cột tỷ lệ **9 : 3** (`TopPane`, `ContentPane` 9 cột bên trái, `RightPane` 3 cột bên phải, `BottomPane`) — chuẩn mực cho trang Tin tức, Chi tiết bài viết.
3. **`TwoColLeft`**: Bố cục 2 cột tỷ lệ **3 : 9** (`TopPane`, `LeftPane` 3 cột menu dọc bên trái, `ContentPane` 9 cột nội dung bên phải, `BottomPane`) — phù hợp cho trang Giới thiệu, Sơ đồ tổ chức, Thủ tục hành chính.
4. **`ThreeCol`**: Bố cục 3 cột tỷ lệ **3 : 6 : 3** (`LeftPane` 3 cột, `ContentPane` 6 cột giữa, `RightPane` 3 cột phải).
5. **`FullWidth`**: Bố cục toàn chiều rộng **12 cột** (`TopPane`, `ContentPane` 12 cột, `BottomPane`) — phù hợp cho Bản đồ quy hoạch GIS, Thư viện Ảnh/Video, Công báo Flipbook 3D.

### 2.3. Hai cách khai báo một Page mới

#### Cách 1: Khai báo trên Giao diện Quản trị (Visual Page Manager)
1. Đăng nhập tài khoản `admin` hoặc `PortalAdmin`.
2. Truy cập **Quản trị Hệ thống → Quản lý Trang (`Sys_Pages`)** hoặc sử dụng nút **"+ Thêm Trang Mới"** trên thanh **Top Admin Bar**.
3. Nhập **Tên trang**, **Đường dẫn URL (`UrlPath`)**, chọn **Trang cha (`ParentId`)**, chọn **Bố cục (`SkinSrc`)**, tích chọn **Hiển thị trên Menu (`ShowInMenu`)** và chọn **Mẫu trang (`Sys_PageTemplates`)** nếu muốn nhân bản sẵn các Control.
4. Thiết lập ma trận quyền tại tab **Phân quyền Trang (`Sys_PagePermissions`)**: gán quyền `VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` cho từng nhóm vai trò (`All Users`, `BanBienTap`, `PortalAdmin`).

#### Cách 2: Khai báo bằng Script SQL chuẩn (Dành cho Lập trình viên khi Seed Page)

```sql
DECLARE @NewPageId UNIQUEIDENTIFIER = NEWID();
DECLARE @MainPanelId UNIQUEIDENTIFIER = NEWID();
DECLARE @RightPanelId UNIQUEIDENTIFIER = NEWID();

-- 1. Khai báo Page mới vào bảng Sys_Pages
INSERT INTO dbo.Sys_Pages (
    PageId, PortalId, ParentId, PageKey, PageName, UrlPath, SkinSrc,
    IsHomePage, IsVisible, ShowInMenu, PageOrder,
    MetaTitle, MetaKeywords, MetaDescription, CreatedDate
)
VALUES (
    @NewPageId, 0, NULL, N'chuyen-doi-so', N'Chuyển đổi số', N'/chuyen-doi-so', N'TwoColRight',
    0, 1, 1, 25,
    N'Chuyên trang Chuyển đổi số - Portal T', N'chuyển đổi số, chính quyền số',
    N'Thông tin chỉ đạo và kết quả chuyển đổi số', GETDATE()
);

-- 2. Khởi tạo các vùng Pane tương ứng với Skin TwoColRight
INSERT INTO dbo.Sys_PagePanels (PanelId, PageId, PaneName, OrderNumber, CssClass, IsActive)
VALUES
    (@MainPanelId,  @NewPageId, N'ContentPane', 1, N'col-12 col-lg-9', 1),
    (@RightPanelId, @NewPageId, N'RightPane',   2, N'col-12 col-lg-3', 1);

-- 3. Cấp quyền Xem trang (VIEW) công khai cho mọi độc giả (RoleId = -1: All Users)
INSERT INTO dbo.Sys_PagePermissions (PageId, RoleId, PermissionCode, AllowAccess)
VALUES (@NewPageId, -1, N'VIEW', 1);
```

### 2.4. Cơ chế phân giải URL của `PortalPageRoute` (Longest Prefix Match)

Khi độc giả truy cập một URL bất kỳ (ví dụ `/vi-vn/chuyen-doi-so/hoi-nghi-2026`):
1. [`PortalPageRoute.GetRouteData()`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Routing/PortalPageRoute.cs) tách mã ngôn ngữ `vi-vn` và đối chiếu chuỗi `/chuyen-doi-so/hoi-nghi-2026` với cây `Sys_Pages` của `PortalId` hiện tại theo thuật toán **Longest Prefix Match (Khớp tiền tố dài nhất)**.
2. Hệ thống tìm thấy trang `/chuyen-doi-so` (`@NewPageId`), đồng thời tự động bóc tách phần đuôi `hoi-nghi-2026` gán vào `RouteData.Values["slug"]` / `RouteData.Values["detail"]` để truyền xuống các Control nằm bên trong trang đó.
3. [`PagePermissionService`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Services/PagePermissionService.cs) gọi hàm SQL `dbo.fn_Sys_HasPagePermission(@PageId, @UserId, 'VIEW')` (kiểm tra đệ quy từ trang cha xuống trang con theo quy tắc **Deny Wins**: nếu bất kỳ vai trò nào của User bị gán `AllowAccess = 0` thì từ chối ngay lập tức).

---

<a id="muc-3"></a>
## 3. HDSD Cách Khai Báo Các Portal Và Cách Kéo Thả Control Trực Quan

### 3.1. Quy trình 4 bước khai báo một Portal mới (Multi-Tenancy)

Hệ thống hỗ trợ vận hành **N Cổng thông tin (Cổng chính + các Cổng thành viên Sở/Ban/Ngành/Phường/Xã)** trên cùng 1 bộ mã nguồn `PortalT.sln` và 1 CSDL `coreportal.cenit.vn`.

#### Bước 1: Đăng ký Portal vào bảng `dbo.Sys_Portals`
```sql
INSERT INTO dbo.Sys_Portals (
    PortalId, PortalCode, PortalName, DefaultLanguage,
    DefaultSkin, DefaultContainer, HomeDirectory, IsActive, CreatedDate
)
VALUES (
    3, N'PORTAL_SGTVT', N'Cổng Thành Viên Sở Giao Thông Vận Tải', N'vi-VN',
    N'HomeLayout', N'DefaultBox', N'/Portals/3/', 1, GETDATE()
);
```

#### Bước 2: Khởi tạo thư mục lưu trữ vật lý cô lập `/Portals/{PortalId}/`
Mỗi Portal có một thư mục riêng tại `CenIT.CMS.WebApp/Portals/{PortalId}/` để lưu logo, banner và tệp đính kèm riêng biệt.
> [!CAUTION]
> **Bắt buộc bảo mật thư mục Portal (`SEC-06`):** Luôn đảm bảo có file `Portals/web.config` với cấu hình `<handlers accessPolicy="Read" />` để khóa hoàn toàn quyền thực thi script (`.aspx`, `.ashx`, `.cshtml`, `.exe`) bên trong mọi thư mục con `/Portals/{PortalId}/`.

#### Bước 3: Khai báo Domain / Sub-path Alias vào `dbo.Sys_PortalAliases`
```sql
INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, CultureCode, IsPrimary, IsActive, CreatedDate)
VALUES
    (3, N'sgtvt.portal.tdt.vn',         N'vi-VN', 1, 1, GETDATE()),
    (3, N'localhost:8088/portal-sgtvt', N'vi-VN', 0, 1, GETDATE());
```
*(Sau khi thêm vào DB, gọi `PortalContext.InvalidateCache()` hoặc khởi động lại AppPool để nạp ngay vào RAM).*

#### Bước 4: Khởi tạo Cây trang cho Portal mới
Khởi tạo trang chủ (`UrlPath = '/'`, `IsHomePage = 1`, `PortalId = 3`) và các trang chuyên mục cho Portal mới trong `Sys_Pages` (hoặc nhân bản từ `Sys_PageTemplates`).

---

### 3.2. Hướng dẫn Kéo Thả Control trên giao diện Visual Page Builder

Khi đăng nhập bằng tài khoản có quyền biên tập (`User.IsEditor == true`), thanh công cụ **Top Admin Bar** ([`_AdminTopBar.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_AdminTopBar.cshtml)) xuất hiện cố định ở đỉnh trang (cao `42px`) với **3 chế độ làm việc**:

1. **👁️ Chế độ Xem (`View Mode`):** Ẩn toàn bộ viền Pane và thanh công cụ Control để xem trang đúng như khách truy cập thực tế.
2. **✏️ Chế độ Biên tập (`Edit Mode`):** Hiển thị thanh tiêu đề quản trị trên từng Control hiện có, cho phép:
   - Bấm biểu tượng **Bánh răng (⚙️ Cấu hình)**: Mở popup `_Config.cshtml` để đổi `ViewTemplate`, chọn chuyên mục, số lượng tin, hoặc chọn phạm vi **1 / Nhiều Portal**, sau đó bấm **Lưu** để ghi trực tiếp vào `Sys_ControlConfigs`.
   - Đổi **Khung bao ngoài (`ContainerSrc`)** của từng Control ngay trên thanh công cụ:
     + `DefaultBox`: Khung thẻ tiêu chuẩn có thanh tiêu đề màu chủ đạo và viền bo góc.
     + `Blank`: Khung trần không tiêu đề, không viền (dùng cho Banner lớn, Slider, Marquee).
     + `GovAccentBox`: Khung viền đỏ/vàng trang trọng chuẩn Cổng TTĐT cơ quan nhà nước.
3. **🧩 Chế độ Bố cục & Kéo thả (`Layout Mode`):**
   - Hiển thị các vùng đặt module (**Named Panes**: `TopPane`, `ContentPane`, `LeftPane`, `RightPane`, `BottomPane`) với đường viền nét đứt (`dashed dropzone`).
   - Cho phép đổi nhanh **Skin Layout** của cả trang (`HomeLayout`, `TwoColRight`, `TwoColLeft`, `ThreeCol`, `FullWidth`) qua API `PortalPageController.ChangeSkinLayout`.
   - Bấm nút **"+ Thêm Module / Control"** để mở ngăn kéo trượt **Offcanvas Module Drawer**:
     + Gõ từ khóa vào ô tìm kiếm real-time để lọc nhanh trong 23+ Module hệ thống.
     + **Kéo (Drag) và Thả (Drop)** Control từ Drawer vào bất kỳ vùng `Pane` nào trên trang, hoặc kéo sắp xếp lại thứ tự các Control giữa các Pane (sử dụng jQuery UI Sortable kết nối bảng `Sys_PagePanelControls`).
     + Tích chọn cờ **`DisplayOnAllPages = 1`** nếu muốn ghim Control đó hiển thị tự động trên mọi trang có cùng tên Pane.

---

<a id="muc-4"></a>
## 4. HDSD Các Định Nghĩa Table Database & Quy Chuẩn Stored Procedure

![Kiến trúc 4 phân lớp Cơ sở dữ liệu SQL Server](images/dev_guide/03_database_schema_4_layers_300dpi.png)

Cơ sở dữ liệu SQL Server `coreportal.cenit.vn` (tương thích chuẩn SQL Server 2012+) được tổ chức chặt chẽ thành **4 Phân lớp (Layers)**:

### 4.1. Lớp 1: Nhóm bảng Core Multi-Portal & Page Engine (Kiến trúc DNN)

| Tên bảng | Khóa chính | Các cột trọng tâm | Mô tả chức năng |
| :--- | :--- | :--- | :--- |
| **`dbo.Sys_Portals`** | `PortalId` (`INT`) | `PortalCode`, `PortalName`, `DefaultLanguage`, `DefaultSkin`, `DefaultContainer`, `HomeDirectory`, `IsActive` | Danh mục các Cổng thông tin (Cổng chính `0` và các Cổng thành viên `1..N`). |
| **`dbo.Sys_PortalAliases`** | `AliasId` (`INT`) | `PortalId`, `HttpAlias`, `CultureCode`, `IsPrimary`, `IsActive` | Bảng ánh xạ Domain / Subdomain / Sub-path (`portal.tdt.vn`, `skhcn.portal.tdt.vn`) về đúng `PortalId`. |
| **`dbo.Sys_Pages`** | `PageId` (`UNIQUEIDENTIFIER`) | `PortalId`, `ParentId`, `PageKey`, `PageName`, `UrlPath`, `SkinSrc`, `IsHomePage`, `IsVisible`, `ShowInMenu`, `MetaTitle` | Cây trang động đa cấp của từng Portal. |
| **`dbo.Sys_PagePanels`** | `PanelId` (`UNIQUEIDENTIFIER`) | `PageId`, `PaneName`, `OrderNumber`, `CssClass`, `IsActive` | Các vùng chứa (`TopPane`, `ContentPane`, `RightPane`...) bên trong một Page. |
| **`dbo.Sys_PagePanelControls`** | `Id` (`UNIQUEIDENTIFIER`) | `PanelId`, `ControlId`, `ControlTitle`, `ContainerSrc`, `ViewTemplate`, `DisplayOnAllPages`, `OrderNumber` | Ánh xạ các instance của Control được kéo thả vào từng Pane trên trang. |
| **`dbo.Sys_ControlConfigs`** | `ConfigId` (`BIGINT`) | `ControlId`, `FormData`, `ConfigControl` (JSON), `UpdatedBy`, `UpdatedDate` | Lưu trữ cấu hình JSON của từng instance Control trên trang. |
| **`dbo.Sys_PageTemplates`** | `TemplateId` (`INT`) | `TemplateCode`, `TemplateName`, `SkinSrc`, `LayoutJson`, `IsActive` | Kho mẫu trang dựng sẵn để khởi tạo nhanh trang mới hoặc Portal mới. |

### 4.2. Lớp 2: Nhóm bảng Phân quyền 5 Tầng (RBAC) & 5 Chốt chặn Kiểm soát (Governance)

| Tên bảng | Khóa chính | Các cột trọng tâm | Mô tả chức năng |
| :--- | :--- | :--- | :--- |
| **`dbo.Sys_Users`** & **`dbo.Sys_Roles`** | `UserId` / `RoleId` | `UserName`, `Password` (PBKDF2), `FullName`, `Avatar`, `PortalId`, `IsSuperUser`, `RoleCode` | Quản lý tài khoản và 5 nhóm vai trò chuẩn (`Administrator`, `PortalAdmin`, `BanBienTap`, `PhongVien`, `ChuyenVien`). |
| **`dbo.Sys_PagePermissions`** | `PermissionId` (`INT`) | `PageId`, `RoleId`, `UserId`, `PermissionCode` (`VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE`), `AllowAccess` (`1`=Allow, `0`=Deny) | Phân quyền Tầng 2 (Cấp Trang) với hàm `dbo.fn_Sys_HasPagePermission` theo quy tắc *Deny Wins*. |
| **`dbo.Sys_ControlPermissions`** | `PermissionId` (`INT`) | `PagePanelControlId`, `RoleId`, `PermissionCode` (`VIEW`, `CONFIG`, `EDIT_CONTENT`), `AllowAccess` | Phân quyền Tầng 3 (Cấp Module/Control trên trang). |
| **`dbo.Sys_Functions`**, **`dbo.Sys_FunctionActions`**, **`dbo.Sys_Permissions`** | `FunctionId` / `FunctionActionId` | `FunctionCode`, `ActionCode` (`View`, `Add`, `Edit`, `Delete`, `Approve`, `Publish`, `Permission`, `Export`), `RoleId` | Phân quyền Tầng 4 (Chức năng BackEnd, được đệm RAM 5 phút trong `SQLServerProcedureAuthority`). |
| **`dbo.Sys_CategoryPermissions`** | `Id` (`INT`) | `CategoryId`, `RoleId`, `UserId`, `CanWrite`, `CanEdit`, `CanApprove`, `CanPublish` | Phân quyền Tầng 5 (Đến từng Chuyên mục tin bài qua hàm `dbo.fn_Sys_HasCategoryPermission`). |
| **`dbo.Sys_ContentRevisions`** | `RevisionId` (`BIGINT`) | `EntityType`, `EntityId`, `RevisionNumber`, `SnapshotJson`, `ActionType`, `CreatedBy`, `CreatedDate` | Chốt chặn `GOV-04`: Lưu Snapshot JSON trước/sau mỗi lần sửa để hỗ trợ so sánh Diff & Rollback 1-Click. |
| **`dbo.Sys_SecurityAuditLogs`** & **`dbo.Sys_LoginAttempts`** | `LogId` / `AttemptId` | `UserName`, `IPAddress`, `EventType`, `TargetObject`, `DetailMessage`, `FailedCount`, `LockedUntil` | Nhật ký kiểm toán ATTT bất biến và bộ đếm khóa Brute-Force độc lập Session (`SEC-10`). |

### 4.3. Lớp 3: Nhóm bảng Nghiệp vụ Cốt lõi & Ánh xạ Đa Cổng (1-N Portals)

| Tên bảng | Khóa chính | Các cột trọng tâm | Mô tả chức năng |
| :--- | :--- | :--- | :--- |
| **`dbo.News_Category`** | `ID` (`INT`) | `PortalID`, `ParentID`, `Name`, `CatURL`, `OrderNumber`, `Published` | Cây chuyên mục tin tức theo từng Portal. |
| **`dbo.News_News`** | `ID` (`BIGINT`) | `PortalId`, `CatID`, `Title`, `Description`, `Details`, `Image`, `Published`, `WorkflowState`, `IsDeleted`, `DeletedBy`, `DeleteReason` | Bảng tin bài chính, tích hợp máy trạng thái xuất bản (`GOV-02`) và thùng rác 2 cấp (`GOV-05`). |
| **`dbo.News_News_Portals`** | `Id` (`INT`) | `NewsId`, `PortalId`, `TargetCatId`, `ApprovalStatus`, `IsPrimaryPortal`, `IsFeatured`, `PublishedDate` | **Bảng ánh xạ 1-N** cho phép 1 bài viết trong `News_News` đăng đồng thời lên 1 hoặc nhiều Portal. |
| **`dbo.Sys_Content_Portals`** | `MappingId` (`INT`) | `ContentType` (`'News'`, `'Notification'`, `'Document'`, `'Banner'`, `'Event'`, `'Media'`, `'WorkSchedule'`), `ContentId`, `PortalId`, `TargetCatId`, `ApprovalStatus` | **Bảng ánh xạ đa cổng tổng quát** cho toàn bộ các loại nội dung cốt lõi trên hệ thống. |
| **`dbo.Sys_Messages`** & **`dbo.Sys_Configs`** | `MessageId` / `ConfigId` | `MessageKey`, `CultureCode` (`vi-VN`, `en-US`), `MessageText`, `ConfigKey`, `ConfigValue` | Từ điển đa ngôn ngữ và tham số cấu hình hệ thống (SEO, Dublin Core, EMC, Footer pháp lý TT22). |

### 4.4. Lớp 4: Nhóm bảng Tiện ích Công dân (F1), Chính quyền số NĐ42 (F2), AI (F3) & Mạng lưới Cổng (F4)
- **Tiện ích Công dân (`06_create_tables_giai_doan_5.sql`):** Sơ đồ tổ chức, Lịch tiếp công dân, Lấy ý kiến dự thảo văn bản (`VB_DraftDocument*`), Đối thoại trực tuyến (`OnlineDialog*`), Audio/Podcast, Dòng sự kiện (`News_Timeline*`), SMS Brandname, Dynamic Form Builder.
- **Chính quyền số Nghị định 42 (`08_create_tables_giai_doan_6.sql`):** Công khai ngân sách (`Gov_Budget*`), Bản đồ quy hoạch GIS (`Gov_Planning*`), CSDL Doanh nghiệp, Dự án đầu tư công, Đề tài KH&CN, Thủ tục hành chính (`Gov_AdminProcedure*`), Công báo điện tử Flipbook (`Gov_OfficialGazette*`).
- **Hệ sinh thái AI & Mạng lưới (`Giai đoạn 7 & 8`):** Cấu hình đa nhà cung cấp AI (`AI_ProviderConfigs`), Lịch sử xử lý AI (TTS, STT, AutoTag, AutoSummary, ContentModeration), Emagazine, Nhuận bút (`Royalty*`), Ký số SmartCA/USB Token.

### 4.5. Quy chuẩn thiết kế Bảng mới & Khai báo Stored Procedure

1. **5 quy tắc bắt buộc khi thiết kế bảng mới:**
   - Phải có cột `PortalId INT NOT NULL DEFAULT(0)` (hoặc ánh xạ qua `dbo.Sys_Content_Portals` nếu là nội dung chia sẻ 1-N Portal).
   - Phải có cụm cột Audit: `CreatedBy NVARCHAR(100)`, `CreatedDate DATETIME NOT NULL DEFAULT(GETDATE())`, `UpdatedBy NVARCHAR(100)`, `UpdatedDate DATETIME`.
   - Phải có cụm cột Soft-Delete: `IsDeleted BIT NOT NULL DEFAULT(0)`, `DeletedBy NVARCHAR(100) NULL`, `DeletedDate DATETIME NULL`, `DeleteReason NVARCHAR(500) NULL`.
   - Tuyệt đối không nối chuỗi SQL động chưa kiểm soát; mọi điều kiện lọc/sắp xếp động phải dùng tham số hóa hoặc `CASE WHEN`.
2. **Cách đăng ký Stored Procedure vào `Configs/Sql/Sys_StoredProcedures.xml`:**
   Nếu gọi qua tầng `TSFramework` (`IStoreProcedure`), khai báo tên logic ánh xạ tới tên Stored Procedure vật lý trong `CenIT.CMS.WebApp/Configs/Sql/Sys_StoredProcedures.xml`:
   ```xml
   <Procedure key="Sys_Portal_ResolveByAlias" name="p_Sys_Portal_ResolveByAlias" />
   <Procedure key="Sys_Content_SaveMultiPortal" name="p_Sys_Content_SaveMultiPortal" />
   ```

---

<a id="muc-5"></a>
## 5. HDSD Cách Thực Hiện Gán Domain Để Trỏ Tới Đúng Portal

![Kiến trúc gán Domain đa Portal, Control đa cổng và Xuất bản 1-N](images/dev_guide/04_multi_portal_domain_and_publishing_300dpi.png)

Để khi người dùng gõ các tên miền khác nhau (ví dụ `portal.tdt.vn`, `skhcn.portal.tdt.vn`, `phuongtrungtam.portal.tdt.vn`) hoặc đường dẫn ảo (`localhost:8088/portal-skhcn`), hệ thống tự động nhận diện đúng `PortalId`, nạp đúng giao diện, cây trang và dữ liệu của Portal đó, thực hiện theo **Quy trình 4 Bước** sau:

### 5.1. Bước 1: Cấu hình bản ghi DNS (A / CNAME Record)
Trên máy chủ DNS quản lý tên miền (ví dụ `*.portal.tdt.vn`), trỏ toàn bộ các domain/subdomain của các cổng thành viên về cùng địa chỉ IP Public/Private của máy chủ Web IIS:
- `portal.tdt.vn` $\rightarrow$ `A Record` $\rightarrow$ `10.57.30.16` (hoặc IP Web Server)
- `skhcn.portal.tdt.vn` $\rightarrow$ `CNAME` $\rightarrow$ `portal.tdt.vn`
- `phuongtrungtam.portal.tdt.vn` $\rightarrow$ `CNAME` $\rightarrow$ `portal.tdt.vn`

*(Đối với môi trường kiểm thử nội bộ trên Windows, thêm vào `C:\Windows\System32\drivers\etc\hosts`:)*
```text
127.0.0.1   portal.tdt.vn
127.0.0.1   skhcn.portal.tdt.vn
127.0.0.1   phuongtrungtam.portal.tdt.vn
```

### 5.2. Bước 2: Cấu hình IIS Site Bindings (Host Header & SSL SNI)
Chạy PowerShell với quyền Administrator trên máy chủ IIS để gán Host Header vào cùng 1 Website `PortalT` (không cần tách thành nhiều Website vật lý trên IIS):

```powershell
Import-Module WebAdministration
$siteName = "portal.tdt.vn"

# Thêm Host Header HTTP (Port 80) cho các Cổng thành viên vào cùng Website IIS
New-WebBinding -Name $siteName -IPAddress "*" -Port 80 -Protocol "http" -HostHeader "skhcn.portal.tdt.vn"
New-WebBinding -Name $siteName -IPAddress "*" -Port 80 -Protocol "http" -HostHeader "phuongtrungtam.portal.tdt.vn"
```

### 5.3. Bước 3: Khai báo Domain vào bảng `dbo.Sys_PortalAliases`
Mỗi tên miền hoặc đường dẫn ảo được đăng ký vào bảng `dbo.Sys_PortalAliases` gắn với `PortalId` đích:

```sql
-- Kiểm tra hoặc thêm mới Alias cho từng Portal
INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, CultureCode, IsPrimary, IsActive, CreatedDate)
VALUES
    (0, N'portal.tdt.vn',                 N'vi-VN', 1, 1, GETDATE()),
    (1, N'skhcn.portal.tdt.vn',           N'vi-VN', 1, 1, GETDATE()),
    (1, N'localhost:8088/portal-skhcn',   N'vi-VN', 0, 1, GETDATE()),
    (2, N'phuongtrungtam.portal.tdt.vn',  N'vi-VN', 1, 1, GETDATE()),
    (2, N'localhost:8088/portal-phuong',  N'vi-VN', 0, 1, GETDATE());
```

### 5.4. Bước 4: Cơ chế phân giải động trong [`PortalContext.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Portal/PortalContext.cs)

Trên mỗi HTTP Request, thuộc tính `PortalContext.Current` gọi hàm [`PortalContext.ResolveFromRequest(HttpRequestBase request)`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Portal/PortalContext.cs#L43-L115) theo đúng trình tự an toàn:
1. **Chống Host Header Injection:** Kiểm tra chuỗi `request.Url.Authority` bằng biểu thức chính quy `^[a-zA-Z0-9.\-:]+$` (`SafeHostRegex`). Nếu phát hiện ký tự lạ hoặc payload tấn công trong `Host` header, lập tức chặn và đưa về `GetDefaultPortal()` (`PortalId = 0`).
2. **Đệm RAM hiệu năng cao (`HttpRuntime.Cache`):** Toàn bộ bảng ánh xạ `Sys_PortalAliases` JOIN `Sys_Portals` được nạp thông qua Stored Procedure `dbo.p_Sys_Portal_ResolveByAlias` / `dbo.p_Sys_Portal_GetAllActive` và lưu vào `HttpRuntime.Cache["Sys_PortalAliases_Map"]` trong 10 phút (0 tốn truy vấn SQL trên từng request).
3. **Thứ tự ưu tiên khớp Alias (4 mức):**
   - **Mức 1 (`?portalId=`):** Hỗ trợ tham số số nguyên `?portalId=1` để xem trước (Preview) hoặc kiểm thử nhanh Portal thành viên.
   - **Mức 2 (`host + firstSegment`):** Khớp đường dẫn ảo như `localhost:8088/portal-skhcn` $\rightarrow$ `PortalId = 1`.
   - **Mức 3 (`rawHost` có port):** Khớp chính xác `skhcn.portal.tdt.vn:8088` hoặc `localhost:8088`.
   - **Mức 4 (`hostWithoutPort`):** Khớp tên miền chuẩn `skhcn.portal.tdt.vn` $\rightarrow$ `PortalId = 1`, `phuongtrungtam.portal.tdt.vn` $\rightarrow$ `PortalId = 2`.

---

<a id="muc-6"></a>
## 6. Xây Dựng Các Control Áp Dụng Cho 1 Hoặc Nhiều Portal

Hệ thống cho phép bất kỳ Control nào trên trang có thể cấu hình linh hoạt **3 chế độ phạm vi dữ liệu Portal (`PortalScopeMode`)**:
- **`PortalScopeMode = 0` (`CurrentPortal` — Mặc định):** Control tự động lấy dữ liệu của chính Portal mà người dùng đang truy cập (`PortalContext.Current.PortalId`).
- **`PortalScopeMode = 1` (`SelectedPortals` — Chọn danh sách nhiều Portal):** Quản trị viên tích chọn cụ thể các Portal muốn gộp dữ liệu (ví dụ: một khối tin trên Cổng Trung tâm lấy tin từ `Portal 0` và `Portal 1` Sở KH&CN, lưu `TargetPortalIds = "0,1"`).
- **`PortalScopeMode = 2` (`AllPortals` — Toàn mạng lưới Portal):** Control lấy dữ liệu tổng hợp từ tất cả các Portal đang hoạt động trong mạng lưới.

### 6.1. Cấu trúc mã nguồn đã triển khai cho Control Đa Portal

1. **Giao diện chuẩn [`IMultiPortalControlConfig.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/IMultiPortalControlConfig.cs):**
   - Đã tích hợp vào 6 Model cấu hình cốt lõi: [`ArticleListConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/ArticleListConfigModel.cs), [`NotificationConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/NotificationConfigModel.cs), [`BannerModuleConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/BannerModuleConfigModel.cs), [`DocumentModuleConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/DocumentModuleConfigModel.cs), [`MediaGalleryConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/MediaGalleryConfigModel.cs), [`WorkScheduleConfigModel`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Models/WorkScheduleConfigModel.cs).
2. **Hàm phân giải danh sách `PortalId` trong [`BaseControlController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/BaseControlController.cs#L102-L152):**
   - Phương thức `protected IReadOnlyList<int> GetEffectivePortalIds(int portalScopeMode, string targetPortalIds)` tự động trả về danh sách `PortalId` hợp lệ theo `PortalScopeMode`.
3. **Partial View cấu hình dùng chung [`_PortalScopeConfig.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Views/Shared/_PortalScopeConfig.cshtml):**
   - Đã nhúng vào `_Config.cshtml` của toàn bộ 6 Core Controls (`ArticleList`, `Notification`, `BannerModule`, `DocumentModule`, `MediaGallery`, `WorkSchedule`). Khi mở Popup cấu hình của bất kỳ Control nào, quản trị viên có thể chọn ngay phạm vi 1 hoặc nhiều Portal.
4. **Stored Procedure truy vấn đa cổng `dbo.p_FrontEnd_GetNews_MultiPortal`:**
   - Nhận `@PortalScopeMode`, `@CurrentPortalId`, `@TargetPortalIds`, `@CatId`, `@Top`, kết hợp bảng `dbo.News_News` và `dbo.News_News_Portals` / `dbo.Sys_Content_Portals` để trả về danh sách bài viết chính xác theo phạm vi 1 hoặc nhiều Portal.

---

<a id="muc-7"></a>
## 7. Điều Chỉnh Post Tin Bài (Và Nội Dung Liên Quan) Áp Dụng Cho 1 Hoặc Nhiều Portal

### 7.1. Kiến trúc Bảng Ánh xạ Đa Cổng (`News_News_Portals` & `Sys_Content_Portals`)

Khi biên tập viên đăng hoặc chỉnh sửa một **Tin bài (`News`)**, **Thông báo (`Notification`)**, **Văn bản (`Document`)**, **Banner (`Banner`)**, hoặc **Sự kiện (`Event`)**, nội dung đó không còn bị bó hẹp trong 1 cột `PortalId` đơn lẻ mà được liên kết `1-N` thông qua:
- Bảng **`dbo.News_News_Portals`**: Liên kết `NewsId` với nhiều `PortalId`, lưu kèm `TargetCatId`, `ApprovalStatus`, `IsPrimaryPortal`, `IsFeatured`, `PublishedDate`.
- Bảng **`dbo.Sys_Content_Portals`**: Liên kết bất kỳ `(ContentType, ContentId)` nào với danh sách `PortalId` đích.

### 7.2. Luồng hoạt động trên Giao diện Soạn thảo & Duyệt Tin bài BackEnd

1. **Widget Xuất bản Đa Cổng ([`_MultiPortalPublishWidget.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/BackEnd/_MultiPortalPublishWidget.cshtml)):**
   - Được tích hợp trực tiếp vào màn hình **Thêm/Sửa Tin bài** ([`Areas/BackEnd/Views/DetailNews/_TinBai.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/BackEnd/Views/DetailNews/_TinBai.cshtml)) và màn hình **Quản lý / Duyệt Tin bài** ([`Areas/BackEnd/Views/ManagerNews/_ThongTinCoBan.cshtml`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/BackEnd/Views/ManagerNews/_ThongTinCoBan.cshtml)).
   - Cung cấp 3 tùy chọn trực quan cho người đăng bài:
     + **Chỉ đăng trên Portal hiện tại (`ScopeMode = 0`)**
     + **Chọn danh sách các Portal xuất bản (`ScopeMode = 1`)**: Tích chọn từng Portal trong mạng lưới (`Portal 0 - Trung tâm`, `Portal 1 - Sở KH&CN`, `Portal 2 - UBND Phường`...).
     + **Xuất bản lên Toàn bộ mạng lưới Portal (`ScopeMode = 2`)**.
2. **Controller xử lý [`MultiPortalPublishController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/MultiPortalPublishController.cs):**
   - Endpoint `GET /MultiPortalPublish/GetPortalsForContent`: Trả về trạng thái xuất bản của bài viết trên từng Portal.
   - Endpoint `POST /MultiPortalPublish/SaveContentPortals`: Bảo vệ bằng `[ValidateAntiForgeryToken]`, kiểm tra xác thực & Whitelist `AllowedContentTypes`, gọi Stored Procedure `dbo.p_Sys_Content_SaveMultiPortal` để đồng bộ tức thì vào cả `Sys_Content_Portals` và `News_News_Portals`.
   - Khi biên tập viên bấm **Lưu tin bài**, hàm JavaScript `window.CenIT_SaveMultiPortalForNews(newsId)` tự động gửi danh sách Portal đã chọn lên server để lưu ánh xạ đa cổng.

---

<a id="muc-8"></a>
## 8. Đọc Và Áp Dụng `cloudflare/security-audit-skill` Vào Source Code Core Portal

![Quy trình 6 Pha Kiểm toán Bảo mật theo Cloudflare Security-Audit-Skill](images/dev_guide/05_cloudflare_security_audit_workflow_300dpi.png)

Bộ kỹ năng kiểm toán bảo mật mã nguồn mở của Cloudflare ([`https://github.com/cloudflare/security-audit-skill`](https://github.com/cloudflare/security-audit-skill)) đã được tích hợp trực tiếp vào dự án tại thư mục [`.agents/skills/security-audit/`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/.agents/skills/security-audit/SKILL.md).

### 8.1. Kiến trúc 6 Pha của `cloudflare/security-audit-skill`

Khác với cách quét mã nguồn tự do dễ sinh cảnh báo giả (False Positives), `cloudflare/security-audit-skill` bắt buộc mọi phát hiện bảo mật phải chỉ rõ **Biên giới tin cậy bị vượt qua (Trust Boundary)**, **Dấu vết nguồn (`trace`: `entrypoint` $\rightarrow$ `propagation` $\rightarrow$ `sink`)**, **Bằng chứng dòng lệnh cụ thể (`evidence`)** và trải qua **6 Pha kiểm định**:

1. **Pha 1 — Reconnaissance ([`RECONNAISSANCE.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/.agents/skills/security-audit/RECONNAISSANCE.md)):**
   - Lập bản đồ kiến trúc bảo mật [`docs/security-audit/architecture.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/architecture.md) xác định rõ các vùng biên giới tin cậy của `PortalT.sln`.
   - Khởi tạo sổ cái độ phủ [`docs/security-audit/coverage-ledger.json`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/coverage-ledger.json) theo ma trận `surface × boundary × subsystem × attack_class`.
2. **Pha 2 — Coverage-Led Hunting ([`HUNTING.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/.agents/skills/security-audit/HUNTING.md)):**
   - Đối chiếu từng đơn vị trong sổ cái với 11 chuyên đề tấn công (`WEB-PROTOCOL-AND-AUTH`, `DATA-ISOLATION-AND-LIFECYCLE`, `CLIENT-SIDE`, `AI-AND-LLM`, `RESOURCE-EXHAUSTION-AND-AVAILABILITY`...).
3. **Pha 3 — Candidate Validation (Adversarial Gate):**
   - Kiểm chứng đối kháng độc lập từng nghi vấn để phân loại thành `confirmed` (đã chứng minh trên mã nguồn), `needs_validation` (phụ thuộc cấu hình hạ tầng ngoài repo) hoặc `rejected` (đã có chốt chặn bảo vệ).
4. **Pha 4 — Structured Output & Schema Validation:**
   - Xuất [`docs/security-audit/findings.json`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/findings.json) tuân thủ [`report-schema.json`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/.agents/skills/security-audit/report-schema.json).
   - Chạy 2 trình kiểm định tự động bằng Node.js:
     ```powershell
     node ".agents/skills/security-audit/validate-coverage-ledger.cjs" "docs/security-audit/coverage-ledger.json"
     node ".agents/skills/security-audit/validate-findings.cjs" "docs/security-audit/findings.json"
     ```
5. **Pha 5 — Independent Record Verification & Code Remediation:**
   - Xác minh độc lập từng tệp và số dòng (`file`, `line`) trong `findings.json`, đồng thời áp dụng bản vá nhỏ gọn, triệt để nhất ngay tại điểm quyết định tin cậy cuối cùng (Last Trusted Decision Point).
6. **Pha 6 — Target-Neutral Reporting:**
   - Xuất bộ báo cáo kiểm toán [`docs/security-audit/REPORT.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/REPORT.md), [`docs/security-audit/FINDINGS-DETAIL.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/FINDINGS-DETAIL.md) và [`docs/security-audit/NEEDS-VALIDATION.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%99ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/docs/security-audit/NEEDS-VALIDATION.md).

### 8.2. Kết quả Kiểm toán Thực tế & Vá lỗi Source Code (`PortalT.sln`)

| STT | Fingerprint (`findings.json`) | Phân loại | Mức độ | Tóm tắt Lỗ hổng & Bản vá đã áp dụng vào Source Code |
| :---: | :--- | :---: | :---: | :--- |
| 1 | `NetworkHubModuleController.cs:PushNewsApi:auth-bypass-logical-or` | `confirmed` | **HIGH** | Sửa lỗi logic xác thực API dùng `\|\|` thành `&&` trên `PushNewsApi`, ẩn `ApiToken` khỏi View công khai, bổ sung `[ValidateAntiForgeryToken]` & `User.IsEditor` cho `SyncNews`. |
| 2 | `DigitalSignatureModuleController.cs:Sign:anonymous-signature-forgery` | `confirmed` | **HIGH** | Gỡ `[AllowAnonymous]` trên `[HttpPost] Sign`, bắt buộc `[ValidateAntiForgeryToken]` + `User.IsEditor`, ẩn stack trace ngoại lệ. |
| 3 | `RoyaltyAdminModuleController.cs:Index:anonymous-royalty-pii-disclosure` | `confirmed` | **HIGH** | Bắt buộc xác thực `User.IsEditor` trên `Index`, `Approve`, `ExportCsv` để bảo vệ PII/tài khoản ngân hàng; thêm `SanitizeCsvCell` chống CSV Formula Injection. |
| 4 | `AIAdminModuleController.cs:AnalyzeText:unprotected-admin-ai-and-crawler-actions` | `confirmed` | **MEDIUM** | Khóa quyền `User.IsEditor` + `[ValidateAntiForgeryToken]` cho `AIAdminModuleController` và `RssCrawlerModuleController`; bổ sung `IsSafeExternalUri` & chặn IP nội bộ (SSRF protection) trong `CrawlNow`. |
| 5 | `DynamicFormModuleController.cs:Submit:fail-open-captcha-bypass` | `confirmed` | **MEDIUM** | Chuyển kiểm tra CAPTCHA sang cơ chế *Fail-Closed* + xóa `Session["CaptchaCode"]` sau 1 lần dùng (One-time use) và đặt timeout `250ms` cho `Regex.IsMatch` chống ReDoS. |
| 6 | `AccountController.cs:GenerateOTP:weak-prng-and-activemail-csrf` | `confirmed` | **MEDIUM** | Thay `new Random()` trong vòng lặp bằng `RNGCryptoServiceProvider` chuẩn mật mã học cho `GenerateOTP` và bổ sung `[ValidateAntiForgeryToken]` trên `[HttpPost] ActiveMail`. |
| 7 | `PortalPageController.cs:ChangeSkinLayout:missing-page-acl-and-exception-leak` | `confirmed` | **MEDIUM** | Bổ sung kiểm tra `PagePermissionService.HasPermission(pageId, userId, "EDIT")` theo quy tắc *Deny Wins* cho `ChangeSkinLayout`/`ChangeContainer`, thêm CSRF token cho `HomeController.Add`/`Delete`. |
| 8 | `Web.config:ReverseProxyForwardedHeaders:deployment-trust-boundary` | `needs_validation` | *N/A* | Kiểm tra cấu hình stripping `X-Forwarded-For` tại Load Balancer / IIS ARR khi triển khai Production. |
| 9 | `Web.config:SessionStateInProc:multi-node-session-affinity` | `needs_validation` | *N/A* | Xác nhận cấu hình Sticky Session hoặc Out-of-Proc Session nếu chạy Web Farm nhiều node. |
| 10 | `PortalPageController.cs:Render:skin-layout-path-traversal` | `rejected` | *Bác bỏ* | Đã có chốt chặn Whitelist `AllowedSkinLayouts` & `AllowedContainers` chặn đứng Path Traversal. |
| 11 | `CitizenService.cs:GetItems:sql-injection-in-portal-filter` | `rejected` | *Bác bỏ* | Đã sử dụng 100% `SqlParameter` kiểu tường minh trong ADO.NET và Stored Procedure. |

### 8.3. Danh mục Checklist Bảo mật bắt buộc cho Lập trình viên khi viết Code mới

Khi phát triển bất kỳ tính năng mới nào trong `PortalT.sln`, lập trình viên bắt buộc tuân thủ **8 Quy tắc Vàng** rút ra từ `cloudflare/security-audit-skill`:

1. **Tách biệt Dữ liệu Đa Cổng (`DATA-ISOLATION-AND-LIFECYCLE`):** Mọi truy vấn đọc/ghi dữ liệu nhạy cảm phải kiểm tra `PortalId` hoặc đi qua bảng ánh xạ `Sys_Content_Portals` + hàm kiểm tra quyền `fn_Sys_HasCategoryPermission` / `fn_Sys_HasPagePermission`.
2. **Xác thực Host Header (`WEB-PROTOCOL-AND-AUTH`):** Khi sử dụng `Request.Url.Host` hoặc `Authority`, bắt buộc đi qua `PortalContext.Current` (đã lọc Regex `^[a-zA-Z0-9.\-:]+$` và đối chiếu Whitelist `Sys_PortalAliases`).
3. **Chống CSRF 100% trên State-Changing Endpoints:** Mọi Action `[HttpPost]` thay đổi dữ liệu phải có `[ValidateAntiForgeryToken]` và kiểm tra `User.Identity.IsAuthenticated`.
4. **Chống Path Traversal / LFI trên Dynamic Views & Upload:** Mọi tên View (`ViewTemplate`, `SkinSrc`, `ContainerSrc`) phải kiểm tra qua `HashSet<string>` Whitelist tĩnh; mọi tệp tải lên phải kiểm tra qua `SafeFileValidator` (Magic Bytes + Whitelist đuôi file).
5. **Chống Insecure Deserialization & XXE:** Luôn cố định `TypeNameHandling = TypeNameHandling.None` khi dùng `Newtonsoft.Json` và `XmlResolver = null` khi dùng `XmlDocument`.
6. **Chống SQL Injection tuyệt đối:** 100% lệnh gọi ADO.NET `SqlCommand` phải dùng `SqlParameter` với kiểu dữ liệu tường minh, tuyệt đối không nối chuỗi input của người dùng vào câu lệnh SQL.
7. **Bảo vệ AI/LLM Connectors (`AI-AND-LLM`):** Không trả nguyên văn lỗi nội bộ hoặc API Key của nhà cung cấp AI (Gemini/OpenAI/FPT/Vbee) về phía trình duyệt; giới hạn độ dài văn bản đầu vào chống cạn kiệt tài nguyên (`RESOURCE-EXHAUSTION`).
8. **Chạy trình kiểm định trước khi Release:** Luôn chạy `node .agents/skills/security-audit/validate-coverage-ledger.cjs` và `validate-findings.cjs` để đảm bảo hồ sơ kiểm toán đạt 100% Pass.
