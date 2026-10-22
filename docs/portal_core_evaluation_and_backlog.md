# Đánh Giá Kiến Trúc Core Portal & Backlog Phát Triển Theo Mô Hình DNN (DotNetNuke)

Tài liệu này phân tích thực trạng bộ source **CenIT.CMS.Solution** (`TSFramework` + `CenIT.CMS`) và xây dựng **Product Backlog** chi tiết để chuyển đổi từ một *Website CMS bán động* thành một **Nền tảng Portal Engine chuẩn DNN (DotNetNuke)**.

---

## Phần 1: Đánh Giá Bộ Core Hiện Tại

### 1. Tổng Quan Kiến Trúc Hiện Có

```mermaid
flowchart TD
    subgraph CoreFramework["Tầng Nền Tảng (TSFramework)"]
        TSCore["TSFramework.Core<br/>(Caching, Crypto, StoredProc, Mail)"]
        TSPlug["TSFramework.Plugable<br/>(IAuthority, IMembership, IStoreProcedure)"]
        TSApp["TSFramework.App<br/>(BaseController, OAuth/JWT, Filters, Principals)"]
    end

    subgraph CMSLayer["Tầng Nghiệp Vụ & Quản Trị (CenIT.CMS)"]
        CMSCore["CenIT.CMS.Core<br/>(IControl, ControlSetting, Helpers)"]
        BackEnd["CenIT.CMS.Module.BackEnd<br/>(AppController, Cache/Biz/Models, Admin Area)"]
    end

    subgraph Presentation["Tầng Hiển Thị & Widget (WebApp + 36 Controls)"]
        Controls["36 CenIT.CMS.Controls.*<br/>(Banner, TinTuc, VanBan, Survey...)"]
        WebApp["CenIT.CMS.WebApp<br/>(Routes, Skins, Page Layout, Views)"]
    end

    TSCore --> TSPlug --> TSApp
    TSApp --> CMSCore --> BackEnd
    BackEnd --> Controls --> WebApp
```

### 2. Điểm Mạnh (Những phần đã tiệm cận triết lý DNN)

1. **Cơ chế Page → Panel (Pane) → Control (Module) trực quan:**
   - Hệ thống đã có các bảng [`Sys_Pages`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs), `Sys_PagePanels`, `Sys_PagePanelControls` và `Sys_ControlConfigs`.
   - Giao diện ngoài trang ([`_Main.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_Main.cshtml#L47-L87)) đã hỗ trợ **Edit Mode** cho người dùng có quyền `IsEditor`: cho phép thêm Panel, thay đổi độ rộng (Bootstrap 1–12 cột), kéo thả (jQuery UI Sortable) các Control từ danh sách vào Panel, mở popup cấu hình riêng cho từng instance của Control và lưu JSON vào `Sys_ControlConfigs`.
2. **Kiến trúc Control (Widget) tách biệt và có cấu hình riêng:**
   - Có sẵn 36 project `CenIT.CMS.Controls.*` đóng vai trò như các *DNN Module* thu nhỏ (mỗi Control có Controller riêng, View hiển thị `Index.cshtml`, View cấu hình `_Config.cshtml`, và khai báo metadata trong `/Configs/Controls/*.xml`).
   - Hỗ trợ kết xuất hỗn hợp: khách truy cập ẩn danh được render **Server-Side (`Html.RenderAction`)** kèm `[OutputCache]`, trong khi Editor dùng **AJAX Lazy-load (`data-src`)** để kéo thả mượt mà ([`_Control.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Control/_Control.cshtml#L45-L57)).
3. **Tầng Framework (`TSFramework`) có độ trừu tượng hóa tốt:**
   - Hỗ trợ cơ chế Plugable (`IAuthority`, `IMembership`, `IStoreProcedure`), ánh xạ tên logic sang Stored Procedure qua XML (`Sys_StoredProcedures.xml`), cùng hệ thống Cache (`HttpRuntime.Cache` kèm `CacheDependency`) và bảo mật upload file kiểm tra magic bytes ([`AppController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/AppController.cs#L609-L696)).

---

### 3. Điểm Nghẽn & Khoảng Cách So Với Chuẩn DNN (Gap Analysis)

| Tiêu chí | Thực trạng Core hiện tại | Chuẩn Portal như DNN (DotNetNuke) | Mức độ ảnh hưởng |
| :--- | :--- | :--- | :--- |
| **1. Định tuyến & Trang động (Dynamic Page Routing)** | `Sys_Pages` chỉ lưu `PageKey` phẳng. `HomeController.Index(id)` chỉ render được trang dạng `/Home/Index/{id}`, còn các trang nghiệp vụ (`ArticleController`, `VanBanController`, `CategoryController`) bị **hardcode route** trong [`RouteConfig.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs) và **hardcode GUID của DefaultPanels** ngay trong constructor (VD: [`ArticleController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/ArticleController.cs#L39-L43)). | Mọi trang (`Tab`) đều nằm trên một cây phân cấp động (URL bất kỳ `/gioi-thieu/co-cau-to-chuc`), gắn liền với Menu, tự động chọn Layout/Skin riêng và không cần viết thêm Controller hay sửa `RouteConfig.cs` khi tạo trang mới. | **Nghiêm trọng** (Chặn khả năng tạo trang tự do của Admin). |
| **2. Quản lý Khung giao diện (Skin / Theme & Container)** | Chỉ có 1 skin cố định `Views/Skins/_Default` và cấu hình XML đơn lẻ (`MainSkin.xml`, `TopSilde.xml`). Các trang con bị ép cứng chia 2 cột `col-md-9` / `col-md-3` trong [`_PageLayout.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_PageLayout.cshtml#L52-L71). | Mỗi Site hoặc mỗi Page có thể chọn **Skin/Layout** khác nhau (1 cột, 2 cột trái/phải, 3 cột, Landing Page). Mỗi Control trên trang có thể chọn **Container** (khung viền, tiêu đề, màu sắc) độc lập. | **Cao** |
| **3. Cơ chế lưu Cấu hình Control (Session Coupling)** | Khi bấm "Lưu" trong popup cấu hình Control, dữ liệu chỉ lưu tạm vào `Session["Control-{id}-Config-FormData"]` ([`BannerController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Controls.BannerControl/Areas/Controls/Controllers/BannerController.cs#L119-L120)), đợi đến khi bấm nút "Lưu" của cả Page mới ghi xuống DB ([`PageController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs#L212-L225)). Nếu hết phiên (Session timeout) hoặc quên bấm Lưu Page sẽ mất cấu hình. | Lưu cấu hình Module (`ModuleSettings` / `TabModuleSettings`) trực tiếp vào Database kèm cơ chế **Draft / Publish** hoặc **Version Rollback** cho từng Module và Page. | **Cao** |
| **4. Đóng gói & Cài đặt Module (Extensibility Packaging)** | Mỗi Control là 1 csproj nhưng file bị rải rác ở **4 nơi** trong `CenIT.CMS.WebApp`: `bin/*.dll`, `Areas/Controls/Views/<Tên>/`, `Contents/Controls/<Tên>/`, `Configs/Controls/<Tên>.xml`. Rất dễ quên file khi deploy và trùng lặp Control (VD: 7 control chỉ để hiển thị tin theo chuyên mục: `NewByCat`, `NewByOneCat`, `NewByOneCatV2`, `NewByOneCatList`...). | Cơ chế **Extension Package (`.zip` kèm `manifest.json`)**: cài đặt/gỡ cài đặt 1-click trên giao diện quản trị. Một Module duy nhất có thể chọn nhiều **View Template (Razor Template)** thay vì phải tách thành chục project DLL khác nhau. | **Cao** |
| **5. Đa cổng thông tin (Multi-Portal / Multi-Tenancy)** | Bảng `News_Category` có cột `PortalID` và thư mục có `Portals/0/`, nhưng toàn bộ `Sys_Pages`, `News_News`, `TU_Banner`, `TU_Menu_Header`, `Sys_Configs` **chưa phân tách theo `PortalId`**. Mỗi đơn vị đang phải dựng 1 source + 1 DB riêng. | Một bộ source + 1 Database chạy được cho **N cổng thông tin** (Sở/Ban/Ngành/Phường/Xã) thông qua `PortalId` và bảng `PortalAliases` (nhận diện qua domain/subdomain). | **Trung bình – Cao** |
| **6. Phân quyền (RBAC) ở cấp Trang & Module** | Hiện chỉ phân quyền ở cấp chức năng BackEnd (`Sys_Functions` / `Sys_Permissions`) và cờ `User.IsEditor` (dựa trên danh sách tài khoản cứng trong `AppSettings["UserCanEditPage"]`). | Phân quyền chi tiết đến từng **Page (Tab Permission)** và từng **Control/Module trên trang (Module Permission)**: ai được Xem trang, ai được Sửa bố cục trang, ai chỉ được cấu hình 1 module cụ thể. | **Trung bình – Cao** |
| **7. Nền tảng kỹ thuật & Dư thừa nghiệp vụ đặc thù** | Trong Core đang lẫn các nghiệp vụ đặc thù của dự án cũ: Di sản văn hóa (`DSVH_*`), Tin tài chính (`DSVH_TinTaiChinh`), Đăng ký tham quan, v.v. Nền tảng .NET Framework 4.5.2 + ORM `TiSun.dll` закрытый (black-box). | Bộ **Core Portal sạch** chỉ chứa các module cốt lõi (Page Engine, HTML, News/Article, VanBan, Media, Banner, Survey, FAQ, Contact, Menu), còn các nghiệp vụ đặc thù tách thành Module cài thêm. | **Trung bình** |

---

## Phần 2: Kiến Trúc Mục Tiêu (DNN-Style Portal Engine)

```mermaid
flowchart LR
    Req["HTTP Request<br/>(domain.gov.vn/vi-vn/tin-tuc)"] --> Alias["1. Portal Alias Resolver<br/>(Xác định PortalId, Culture)"]
    Alias --> Router["2. Dynamic Tab/Page Router<br/>(Tra cứu Sys_Pages theo Slug/Path)"]
    Router --> Perm["3. Page Permission Check<br/>(View / Edit / Admin)"]
    Perm --> Skin["4. Skin & Layout Engine<br/>(Nạp Skin + Khởi tạo các Pane)"]
    Skin -->PaneRender["5. Pane & Module Renderer<br/>(Nạp Controls + Container + View Template)"]
```

---

## Phần 3: Product Backlog Xây Dựng Bộ Core Portal (Kiểu DNN)

Backlog được chia làm **6 Epic** sắp xếp theo thứ tự ưu tiên từ **Core Engine → Giao diện/Module → Quản trị/Phân quyền → Đa cổng (Multi-Portal)**.

> [!IMPORTANT]
> **Chiến lược thực thi đề xuất:** Giữ nguyên sự ổn định của tầng `TSFramework` và cơ sở dữ liệu hiện tại, tập trung nâng cấp cơ chế **Page/Routing**, **Skin/Pane**, và **Hợp nhất Control theo Template** trước khi mở rộng sang **Multi-Portal**.

---

### EPIC 1: Dọn Dẹp Bộ Core & Tách Biệt Nghiệp Vụ Đặc Thù (Core Clean-up)
*Mục tiêu: Biến bộ source hiện tại thành một bộ "Base Portal" sạch, chuẩn hóa cấu trúc project và cấu hình.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E1-01** | **Tách bỏ hoặc đóng gói riêng các module đặc thù dự án cũ** | Gỡ các controller/view/bảng đặc thù (`DSVH_*` Di sản văn hóa, `DangKyThamQuan`, `TinTaiChinh`, `DangKyDuAn`) ra khỏi luồng mặc định của `CenIT.CMS.WebApp` và `CenIT.CMS.Module.BackEnd` (hoặc chuyển thành Plugin bật/tắt theo cấu hình). | P0 | 2 ngày |
| **E1-02** | **Sửa cấu hình Solution & dọn dẹp 4 project Control thừa** | Sửa `PortalT.sln` (đổi tên thành `CenIT.PortalCore.sln`), đồng bộ cấu hình `Debug` và `Release` cho toàn bộ project; loại bỏ 4 thư mục Control chết không nằm trong solution (`HienThiTinTucDangLuoiControl`, `LichCongTacViewFileControl`, `TinChungControl`, `TinTuc`). | P0 | 0.5 ngày |
| **E1-03** | **Làm sạch Database Core chuẩn (Seed Database)** | Xóa 111 Stored Procedure / Function / View rác tham chiếu bảng cũ không tồn tại; xóa các bảng `_BACKUP`; tạo bộ script khởi tạo DB chuẩn cho Portal mới. | P1 | 1 ngày |

---

### EPIC 2: Dynamic Page, Routing & Layout Engine (Trái tim của DNN)
*Mục tiêu: Admin có thể tạo trang mới trên giao diện với URL bất kỳ, chọn bố cục (Layout/Skin), và kéo thả Control mà không cần dev viết thêm Controller hay sửa `RouteConfig.cs`.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E2-01** | **Nâng cấp bảng `Sys_Pages` thành cây trang động (DNN Tabs)** | Bổ sung các cột vào `Sys_Pages`: `ParentId`, `UrlSlug` (đường dẫn thân thiện), `LayoutId` (Skin/Layout áp dụng cho trang), `MetaTitle`, `MetaDescription`, `MetaKeywords`, `ShowInMenu`, `PageOrder`, `RedirectUrl`. | P0 | 1.5 ngày |
| **E2-02** | **Xây dựng `PortalPageRouter` (Dynamic Catch-All Route)** | Thay thế hàng chục route tĩnh trong [`RouteConfig.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs) bằng cơ chế định tuyến động: mọi URL `/{culture}/{*pagePath}` sẽ tra cứu trong `Sys_Pages` (có Cache). Hỗ trợ truyền tham số động xuống các Control đặt bên trong trang (ví dụ trang `/tin-bai` nhận slug bài viết hoặc chuyên mục). | P0 | 2.5 ngày |
| **E2-03** | **Loại bỏ Hardcode `DefaultPanels` trong các Controller** | Xóa các đoạn fix cứng `Guid.Parse(...)` trong [`ArticleController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/ArticleController.cs#L39-L43), `CategoryController`, `VanBanController`... Chuyển toàn bộ các trang chi tiết/danh sách thành các Control đặt tự do trong Panel của trang động. | P0 | 2 ngày |
| **E2-04** | **Đồng bộ hóa `Sys_Pages` và Menu (`TU_Menu_Header`)** | Khi tạo trang trong Quản lý Trang (`Sys_Pages`), cho phép tích chọn "Hiển thị trên Menu chính" để tự động sinh/đồng bộ cây Menu mà không phải nhập tay URL ở 2 nơi khác nhau. | P1 | 1.5 ngày |

---

### EPIC 3: Hệ Thống Skin, Layout & Container (Giao Diện Đa Dạng Như DNN)
*Mục tiêu: Cho phép đổi giao diện (Theme/Skin) toàn trang hoặc từng trang, định nghĩa các vùng đặt module (Named Panes) và khung bao ngoài từng module (Container).*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E3-01** | **Thiết kế chuẩn gói Skin (Theme Package) & Layout Templates** | Chuẩn hóa thư mục `/Views/Skins/<SkinName>/` gồm các Layout chuẩn: `HomeLayout.cshtml`, `TwoColumnRight.cshtml` (9-3), `TwoColumnLeft.cshtml` (3-9), `ThreeColumn.cshtml` (3-6-3), `FullWidth.cshtml` (12). Cho phép chọn Skin/Layout cho từng Page. | P0 | 2 ngày |
| **E3-02** | **Cơ chế Named Panes & Shared Controls (All Pages)** | Hỗ trợ các vùng Pane định danh (`TopPane`, `ContentPane`, `LeftPane`, `RightPane`, `BottomPane`) bên cạnh việc thêm hàng/cột động. Hỗ trợ cờ **`DisplayOnAllPages`** (giống DNN *"Display Module on All Pages"*) để ghim 1 Control (như Banner, Liên kết website, Thống kê truy cập) hiển thị xuyên suốt các trang mà không phải kéo thả lại. | P0 | 2 ngày |
| **E3-03** | **Cơ chế Module Container (Khung viền & Tiêu đề Control)** | Bổ sung cấu hình **Container** cho mỗi Control trong `Sys_PagePanelControls`: chọn kiểu khung (Có tiêu đề xanh/đỏ, Không khung viền, Khung bo góc đổ bóng), tiêu đề tùy chỉnh (`CustomTitle`), class CSS tùy chỉnh (`CustomCssClass`), và khoảng cách (`Margin/Padding`). | P1 | 1.5 ngày |
| **E3-04** | **Nâng cấp trình Visual Page Builder (Edit/View/Layout Mode)** | Bổ sung thanh **Persona Bar / Top Admin Bar** (như DNN 9) ở đầu trang với 3 chế độ chuyển đổi nhanh: **View Mode** (Xem như khách), **Edit Mode** (Sửa nội dung & cấu hình Control), **Layout Mode** (Kéo thả thêm/xóa Panel và Control). Lưu trực tiếp cấu hình Control vào DB qua API thay vì phụ thuộc vào `Session`. | P0 | 2.5 ngày |

---

### EPIC 4: Chuẩn Hóa Hệ Sinh Thái Control / Module & View Template
*Mục tiêu: Giảm số lượng project DLL trùng lặp từ 36 xuống ~10 Core Modules đa năng, hỗ trợ chọn mẫu hiển thị (Razor View Template) ngay trong cấu hình Control và đóng gói cài đặt.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E4-01** | **Cơ chế Multi-Template cho mỗi Control (Template-driven Control)** | Cho phép 1 Control có nhiều file view hiển thị trong `Areas/Controls/Views/<ControlName>/Templates/*.cshtml` (VD: `Grid.cshtml`, `List.cshtml`, `Slide.cshtml`, `Marquee.cshtml`, `Tab.cshtml`). Trong popup `_Config.cshtml`, người dùng chỉ cần chọn **Mẫu hiển thị (View Template)** mong muốn. | P0 | 2 ngày |
| **E4-02** | **Hợp nhất nhóm Control Tin Tức (~15 project → 2 Core Control)** | Gộp các control lặp lại (`NewByCat`, `NewByOneCat`, `NewByOneCatV2`, `NewByOneCatList`, `NewByCatSlide`, `NewByMoreCat`, `NewsByCatCode`, `NewsHorizontalOneCat`, `NewsMarqueeByOneCat`, `TinNoiBat`, `TinTongHop`, `TinTongHopV2`, `TinXemNhieu`...) thành **2 Control chuẩn**:<br/>1. `ArticleListControl` (chọn 1 hoặc nhiều chuyên mục, chọn nguồn tin mới/nổi bật/xem nhiều, chọn Template hiển thị).<br/>2. `ArticleDetailControl` (hiển thị chi tiết bài viết, bài liên quan, bình luận, đọc bài TTS). | P1 | 3.5 ngày |
| **E4-03** | **Hợp nhất nhóm Control Banner & Media (~7 project → 2 Core Control)** | Gộp `BannerControl`, `BannerSlideControl`, `BannerAutoSlideControl`, `BannerCarouselControl`, `BannerTableControl`, `SildeControl` thành 1 `BannerModuleControl` duy nhất với các tùy chọn kiểu hiển thị (Ảnh đơn, Slide ngang, Carousel, Bảng). | P1 | 2 ngày |
| **E4-04** | **Nâng cấp `HTMLControl` hỗ trợ Inline Editing** | Cho phép Editor sửa trực tiếp nội dung HTML/Văn bản ngay trên trang (Inline CKEditor giống module `DNN_HTML`) kèm lưu lịch sử phiên bản (Version History). | P1 | 1.5 ngày |
| **E4-05** | **Trình quản lý Extension / Module Installer (`.zip` Package)** | Xây dựng chức năng trong BackEnd cho phép đóng gói và cài đặt Control mới qua file `.zip` (chứa DLL, Views, CSS/JS, Config XML và SQL script), tự động giải nén đúng thư mục mà không cần deploy thủ công. | P2 | 3 ngày |

---

### EPIC 5: Phân Quyền Đa Tầng (5-Layer Granular RBAC + ACL) & Quản Trị Nội Dung
*Mục tiêu: Thay thế hoàn toàn cơ chế phân quyền 1 chiều hiện tại (`Sys_Permissions` chỉ kiểm tra 4 quyền cứng ở BackEnd + `UserCanEditPage` fix cứng ở Frontend) bằng kiến trúc **Phân quyền 5 tầng chuẩn DNN**.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E5-01** | **Vá lỗi phân quyền trong `AppPrincipal` & Tách tầng `SuperUser (Host)` vs `Portal Admin`** | Sửa lỗi leo thang đặc quyền `Roles.Any(role.Contains)` trong `AppPrincipal.IsInRole` và bỏ `UserCanEditPage`. Bổ sung `PortalId` vào `Sys_Roles`, tách biệt `SuperUser` (quản trị toàn hệ thống) với `Portal Admin` (quản trị 1 cổng đơn vị) và hỗ trợ các **Pseudo-Roles** của DNN (`All Users`, `Authenticated Users`, `Unauthenticated Users`). | P0 | 1.5 ngày |
| **E5-02** | **Tầng 2: Phân quyền cấp Trang (`Sys_PagePermissions` - DNN Tab Permissions)** | Thiết kế ma trận Role/User × Quyền trên Trang (`VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE`) với 3 trạng thái **Allow / Deny (Deny Wins) / Inherit (Kế thừa từ Trang cha)**. Trang không có quyền `VIEW` sẽ tự động ẩn khỏi Menu và chặn truy cập trực tiếp qua URL. | P0 | 2 ngày |
| **E5-03** | **Tầng 3: Phân quyền cấp Module/Control (`Sys_ControlPermissions` - DNN Module Permissions)** | Cho phép tích chọn *"Kế thừa quyền Xem từ Trang"* hoặc phân quyền độc lập cho từng Control trên trang (`VIEW`, `CONFIG`, `EDIT_CONTENT`). Ví dụ: Văn thư chỉ được phép sửa Control *Lịch công tác* trên Trang chủ mà không được quyền kéo thả hay xóa các Control khác trên Trang chủ. | P1 | 1.5 ngày |
| **E5-04** | **Tầng 4: Nâng cấp Phân quyền Chức năng BackEnd & Cache RAM (`SysPermissionCache`)** | Mở rộng `EnumActionType` từ 4 quyền cơ bản (`View`, `Add`, `Edit`, `Delete`) thêm `Approve`, `Publish`, `Permission`, `Export`. Chuyển việc kiểm tra `Sys_Permission_IsAllow` từ gọi SQL trực tiếp trên mỗi request sang tra cứu trên `MemoryCache`. | P0 | 1.5 ngày |
| **E5-05** | **Tầng 5: Phân quyền Chuyên mục & Quy trình Biên tập (`Sys_CategoryPermissions`)** | Phân quyền theo từng Chuyên mục Tin bài / Văn bản theo 3 cấp: **Phóng viên (`CanWrite` - chỉ sửa bài tự tạo)** → **Biên tập viên (`CanEditAll` - biên tập bài trong chuyên mục)** → **Lãnh đạo/Tổng biên tập (`CanApprove`/`CanPublish` - duyệt & xuất bản)**. | P1 | 2 ngày |
| **E5-06** | **Page Template & Clone Page (Nhân bản trang & Xuất/Nhập bố cục)** | Cho phép lưu một trang đã dàn dựng sẵn các Panel/Control thành **Page Template** (hoặc Export/Import ra file JSON) để tạo nhanh trang mới hoặc sao chép bố cục giữa các site. | P1 | 1.5 ngày |

---

### EPIC 6: Kiến Trúc Đa Cổng Thông Tin (Multi-Portal / Multi-Site)
*Mục tiêu: Một bộ code và một Database duy nhất có thể vận hành hàng chục Cổng thông tin thành phần (Sở/Ban/Ngành/Phường/Xã) giống hệt cơ chế Multi-Portal của DNN.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E6-01** | **Thiết kế bảng `Sys_Portals` và `Sys_PortalAliases`** | Tạo bảng quản lý danh sách Portal (`PortalId`, `PortalName`, `DefaultLanguage`, `SkinName`, `HomeDir` `/Portals/{PortalId}/`) và bảng ánh xạ tên miền `Sys_PortalAliases` (`HttpAlias`: vd `phuong1.khanhhoa.gov.vn`, `phuong2.khanhhoa.gov.vn`). | P1 | 2 ngày |
| **E6-02** | **Xây dựng `PortalContext` & cô lập dữ liệu theo `PortalId`** | Bổ sung `PortalId` vào các bảng cốt lõi (`Sys_Pages`, `News_Category`, `News_News`, `TU_Banner`, `TU_Menu_Header`, `Sys_Configs`, `VB_VanBans`). Tự động nhận diện `PortalId` từ `Request.Url.Host` trong `AppController` và truyền vào Cache keys + Stored Procedures. | P1 | 3.5 ngày |
| **E6-03** | **Cô lập thư mục Media theo Portal (`/Portals/{PortalId}/`)** | Thay vì lưu chung vào `/Contents/imgs/news`, định tuyến toàn bộ file upload của từng Portal về `/Portals/{PortalId}/imgs/`, `/Portals/{PortalId}/files/` và giới hạn CKFinder/FileManager chỉ nhìn thấy thư mục của Portal hiện tại. | P1 | 2 ngày |
| **E6-04** | **Portal Provisioning Wizard (Tạo cổng thông tin mới trong 1 phút)** | Xây dựng chức năng cho SuperAdmin (Host): bấm tạo Portal mới → nhập tên miền → chọn gói giao diện (Portal Template) → hệ thống tự động sinh bộ trang mẫu, menu mẫu, chuyên mục mẫu và tài khoản Admin cho đơn vị mới. | P2 | 2.5 ngày |

---

---

## Phần 5: Product Backlog Chức Năng Bổ Sung Sau Khi Hoàn Thành Bộ Core (Từ 123 Use Cases)

> **Căn cứ nghiệp vụ:** Rà soát 123 Use Cases trong tài liệu `docs/USECASE CTTĐT.docx` (Xem chi tiết tại [docs/BaoCao_Rasoat_UseCase_Va_ChucNangBoSung.md](file:///d:/MyProject/core_PortalWebsite/docs/BaoCao_Rasoat_UseCase_Va_ChucNangBoSung.md)).  
> **Nguyên tắc triển khai:** Sau khi hoàn thành xong các hạng mục cốt lõi của bộ Core Engine (Epic 1..6), toàn bộ các tính năng nghiệp vụ dưới đây sẽ lần lượt được thực hiện theo đúng **Quy trình 8 bước bắt buộc** (Làm rõ -> Code -> Test Responsive -> Unit Test / SQL -> ATTT -> Fix Loop -> Sinh ảnh & HDSD 300 DPI -> Cập nhật tiến độ & Git push).

---

### EPIC 7: Hệ Thống Tiện Ích Tương Tác Công Dân & Form Builder Động
*Mục tiêu: Hoàn thiện các kênh tương tác hai chiều, tiếp nhận ý kiến nhân dân, sơ đồ tổ chức và phát thanh số.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật & Use Case liên quan | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E7-01** | **Quản trị & Module Hiển thị Danh bạ điện tử / Sơ đồ tổ chức** | Quản trị phòng ban, đơn vị trực thuộc (`UC 15`); danh bạ cán bộ, chức vụ, máy lẻ, email công vụ (`UC 39`); hiển thị sơ đồ tổ chức trực quan OrgChart và chia sẻ dữ liệu nhân sự giữa các cổng (`UC 104`). | P1 | 3 ngày |
| **E7-02** | **Quản trị & Module Hiển thị Lịch tiếp công dân** | Quản trị lịch tiếp dân định kỳ của Lãnh đạo (`UC 49`); phân phòng tiếp, cán bộ tiếp, ghi nhận kết quả; hiển thị lịch tiếp dân theo tháng/năm (`UC 108`). | P1 | 2 ngày |
| **E7-03** | **Phân hệ Lấy ý kiến Dự thảo Văn bản quy phạm** | Đăng tải dự thảo nghị quyết/quyết định có thời hạn (`UC 66`); form tiếp nhận góp ý trực tuyến cho toàn văn hoặc từng điều khoản; hiển thị danh sách góp ý đã duyệt (`UC 95`). | P1 | 3 ngày |
| **E7-04** | **Phân hệ Đối thoại trực tuyến với Lãnh đạo & Khách mời** | Quản trị chủ đề đối thoại (`UC 42`); danh sách khách mời (`UC 43`); tiếp nhận câu hỏi của công dân (`UC 44`); module hiển thị phiên đối thoại, form gửi câu hỏi (`UC 113, UC 114`) và biên tập xuất bản câu trả lời sau đối thoại. | P1 | 3.5 ngày |
| **E7-05** | **Quản trị & Trình phát Thư viện Audio / Podcast** | Quản trị album audio, bản tin phát thanh số địa phương (`UC 34`); module hiển thị thư viện audio kèm trình phát trực tuyến (`UC 99`). | P2 | 2 ngày |
| **E7-06** | **Quản trị Dòng sự kiện nổi bật (Timeline Events)** | Gom nhóm các bài viết theo chuyên đề sự kiện lớn (`UC 45`); module hiển thị dòng thời gian sự kiện trực quan (`UC 106`). | P2 | 1.5 ngày |
| **E7-07** | **Tích hợp Nhắn tin SMS Brandname chỉ đạo điều hành** | Tích hợp cổng SMS Brandname Viettel/VNPT (`UC 41`); quản lý danh bạ phòng ban, gửi SMS thông báo khẩn cấp, tra cứu lịch sử gửi SMS. | P2 | 2.5 ngày |
| **E7-08** | **Nâng cấp Dynamic Form Builder tạo biểu mẫu tùy biến** | Trình thiết kế biểu mẫu động kéo-thả trường dữ liệu (Text, Dropdown, Checkbox, File) (`UC 7`); module hiển thị biểu mẫu nạp động và lưu dữ liệu người dùng gửi (`UC 103`). | P1 | 3 ngày |
| **E7-09** | **Quản trị Khách hàng, Đối tác liên kết** | Danh sách logo liên kết cơ quan hợp tác, nhà tài trợ (`UC 40`); module hiển thị danh sách đối tác (`UC 105`). | P3 | 1 ngày |

---

### EPIC 8: Phân Hệ Chuyên Ngành Chính Quyền Điện Tử & Dịch Vụ Công
*Mục tiêu: Đáp ứng chuẩn cổng thông tin cơ quan nhà nước theo Nghị định 42/2022/NĐ-CP và công khai minh bạch số liệu.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật & Use Case liên quan | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E8-01** | **Quản trị & Module Hiển thị Công khai Ngân sách nhà nước** | Quản trị danh mục và hồ sơ dự toán, quyết toán ngân sách (`UC 50, UC 51`); biểu mẫu thu-chi chuẩn Bộ Tài chính, xuất file XML chuẩn và tệp đính kèm; module hiển thị tra cứu ngân sách (`UC 92`). | P1 | 3 ngày |
| **E8-02** | **Quản trị & Tra cứu Bản đồ quy hoạch số hóa (GIS/WebMap)** | Quản trị danh mục đồ án quy hoạch tổng thể/phân khu (`UC 52`); tích hợp bản đồ quy hoạch số hóa tương tác, tệp bản vẽ CAD/PDF; module hiển thị tra cứu quy hoạch (`UC 109`). | P1 | 3.5 ngày |
| **E8-03** | **CSDL Doanh nghiệp địa phương & Tra cứu** | Quản trị hồ sơ doanh nghiệp trên địa bàn (`UC 53`); import hàng loạt từ Excel; module hiển thị danh sách và tra cứu doanh nghiệp (`UC 110`). | P2 | 2 ngày |
| **E8-04** | **Quản lý Đề án, Dự án Đầu tư công & Tiến độ** | Quản trị danh mục đề án, dự án đầu tư công, chủ đầu tư, tổng mức vốn, tiến độ (`UC 54`); import Excel; module hiển thị theo dõi dự án (`UC 111`). | P2 | 2 ngày |
| **E8-05** | **Quản lý Đề tài Khoa học Công nghệ & Ứng dụng** | Quản trị đề tài nghiên cứu KH&CN, lĩnh vực, loại đề tài, chủ nhiệm đề tài, nghiệm thu và kết quả ứng dụng (`UC 55, UC 56, UC 57`). | P2 | 2 ngày |
| **E8-06** | **CSDL Hướng dẫn Thủ tục hành chính & Dịch vụ công** | Quản trị danh mục cơ quan, lĩnh vực TTHC (`UC 59, UC 60`); hướng dẫn quy trình, hồ sơ, lệ phí, mẫu đơn đính kèm (`UC 58`); module hiển thị tra cứu TTHC và liên kết Cổng DVC (`UC 101`). | P1 | 3 ngày |
| **E8-07** | **Quản trị Ấn phẩm Công báo & Trình đọc lật trang Flipbook** | Quản trị số Công báo theo năm, mục lục công báo (`UC 68`); danh sách văn bản công báo (`UC 67`); module hiển thị ấn phẩm công báo điện tử lật trang (Flipbook PDF Viewer) (`UC 96`). | P1 | 3 ngày |

---

### EPIC 9: Hệ Sinh Thái Trí Tuệ Nhân Tạo (AI) & Thông Minh Hóa Portal
*Mục tiêu: Đưa trí tuệ nhân tạo vào tự động hóa biên tập báo chí, hỗ trợ người khiếm thị đọc báo, bóc tách tài liệu và trợ lý ảo.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật & Use Case liên quan | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E9-01** | **Trung tâm Cấu hình Tham số AI đa nền tảng** | Màn hình quản trị cấu hình API Endpoint, Model Name (Gemini / OpenAI / FPT AI / Vbee), API Keys mã hóa an toàn, ngưỡng tin cậy (`UC 8, UC 116`). | P1 | 2 ngày |
| **E9-02** | **Chuyển văn bản thành giọng đọc tự động (Text-to-Speech)** | Tự động sinh file audio MP3 đọc bài viết tin tức và dự thảo văn bản với đa dạng giọng đọc Bắc/Trung/Nam (`UC 19.8, UC 66.6, UC 117`); tích hợp audio player trên giao diện chi tiết (`UC 76.7, UC 95.8`). | P1 | 3 ngày |
| **E9-03** | **Chuyển file ghi âm thành văn bản bài viết (Speech-to-Text)** | Upload file ghi âm cuộc họp/phỏng vấn (MP3/WAV/M4A), AI tự động nhận dạng giọng nói và điền văn bản vào khung soạn thảo tin bài (`UC 118`). | P1 | 2.5 ngày |
| **E9-04** | **Kiểm tra chính tả & ngữ pháp tiếng Việt tự động** | Nút quét chính tả trên trình soạn thảo bài viết, phát hiện từ sai ngữ cảnh và hiển thị gợi ý sửa lỗi 1-click (`UC 119`). | P2 | 2 ngày |
| **E9-05** | **Rà soát & Cảnh báo nội dung nhạy cảm, tiêu cực** | Quét nội dung vi phạm thuần phong mỹ tục, an ninh chính trị; cảnh báo biên tập viên và giải thích lý do vi phạm (`UC 120`). | P1 | 2 ngày |
| **E9-06** | **Tự động Gợi ý Từ khóa và Thẻ Tag (Auto Tagging)** | Phân tích ngữ nghĩa bài viết tự động sinh danh sách Tags và Keywords chuẩn SEO cho biên tập viên chọn (`UC 121`). | P2 | 1.5 ngày |
| **E9-07** | **Tự động Tóm tắt nội dung bài viết (Auto Summarization)** | Tự động sinh đoạn tóm tắt Sapo cô đọng (2-3 câu) từ toàn văn bài viết (`UC 122`). | P2 | 1.5 ngày |
| **E9-08** | **Bóc tách dữ liệu PDF văn bản & Công báo tự động (OCR)** | OCR nhận diện file scan PDF, tự động bóc tách Số/Ký hiệu, Ngày ban hành, Cơ quan, Trích yếu, Người ký và điền vào form văn bản (`UC 61.4, UC 68.4`). | P1 | 3.5 ngày |
| **E9-09** | **Trợ lý ảo AI (Chatbot thông minh) tiếp nhận văn bản & giọng nói** | Widget Chatbot ở góc phải cổng, tiếp nhận câu hỏi bằng chữ viết hoặc giọng nói, truy vấn tri thức toàn portal trả lời công dân (`UC 123`). | P2 | 4 ngày |

---

### EPIC 10: Mạng Lưới Cổng Thành Viên, Ký Số Token, Tạp Chí Số & Nhuận Bút
*Mục tiêu: Nâng cao năng lực báo chí điện tử hiện đại, liên thông mạng lưới sở ngành quận huyện và quản lý tài chính nhuận bút.*

| ID | Hạng mục (User Story / Task) | Chi tiết kỹ thuật & Use Case liên quan | Độ ưu tiên | Ước lượng |
| :--- | :--- | :--- | :---: | :---: |
| **E10-01** | **Quản trị Bài viết dạng Tạp chí điện tử (Emagazine / Long-form)** | Quản trị mẫu bài viết tạp chí (`UC 20`); trình soạn thảo bài viết đa phương tiện tràn viền Visual Storytelling / Parallax (`UC 21`). | P2 | 3.5 ngày |
| **E10-02** | **Tự động tổng hợp & Đồng bộ tin từ Cổng thành viên** | Thiết lập mạng lưới cổng con (`UC 94`); cơ chế tự động feed tin hoặc chọn lọc bài viết từ cổng thành viên về cổng chính (`UC 23, UC 100`). | P1 | 3 ngày |
| **E10-03** | **Dashboard Báo cáo thống kê toàn mạng lưới cổng thành viên** | Dashboard thống kê tần suất đăng bài, tình hình nhập liệu của các cổng thành viên (`UC 25`); báo cáo tin bài xuất Excel/PDF (`UC 24`). | P2 | 2 ngày |
| **E10-04** | **Quản lý Định ngạch & Quy trình Duyệt chi Nhuận bút nhiều cấp** | Bảng định khoán nhuận bút theo loại bài (`UC 28, UC 29`); thể loại ảnh chụp/minh họa (`UC 30`); luồng gửi duyệt nhuận bút nhiều cấp, duyệt chi và xuất phiếu chi tài chính (`UC 31`). | P1 | 3.5 ngày |
| **E10-05** | **Tích hợp Ký số Điện tử USB Token / SmartCA** | Ký số điện tử số hóa bài viết và văn bản quy phạm trước khi xuất bản bằng USB Token / Chữ ký số Ban Cơ yếu / SmartCA (`UC 19.7`). | P1 | 2.5 ngày |
| **E10-06** | **Tự động Crawl RSS Feed 2.0 theo lịch ngầm định kỳ** | Bộ lập lịch chạy ngầm tự động crawl tin từ các nguồn RSS định kỳ hàng ngày (`UC 9`); màn hình hàng đợi duyệt tin trước khi xuất bản. | P2 | 2 ngày |
| **E10-07** | **Sơ đồ Cổng Trực quan tương tác đa cấp** | Hiển thị cây chuyên mục toàn bộ cổng dạng sơ đồ đồ họa tương tác cho khách truy cập (`UC 112`). | P3 | 1.5 ngày |

---

## Phần 6: Lộ Trình Triển Khai Toàn Diện 2 Giai Đoạn Lớn (Master Roadmap)

```mermaid
flowchart TD
    subgraph PhaseCore["GIAI ĐOẠN I: HOÀN THIỆN TOÀN BỘ CORE ENGINE DNN"]
        P0["P0: Vá 11 Chốt Chặn ATTT & Dọn Dẹp Core<br/>(✅ ĐÃ HOÀN THÀNH 100%)"]
        P1["P1: Nâng Cấp Schema SQL, Phân Quyền 5 Tầng & 5 Chốt Chặn<br/>(✅ ĐÃ HOÀN THÀNH 100%)"]
        P2["P2: Dynamic Page Router, 5 Skin Layouts & Visual Page Builder<br/>(✅ ĐÃ HOÀN THÀNH 100%)"]
        P3["P3: Chuẩn Hóa Module & ViewTemplate Cốt Lõi<br/>(✅ ĐÃ HOÀN THÀNH 100%)"]
        P4["P4: Dynamic Menu & Breadcrumb Service<br/>(⏳ Đang thực hiện)"]
    end

    subgraph PhaseFeatures["GIAI ĐOẠN II: TRIỂN KHAI CÁC CHỨC NĂNG NGHIỆP VỤ BỔ SUNG (123 USE CASES)"]
        F1["Giai đoạn 5 (Epic 7): Tiện Ích Tương Tác Công Dân & Dynamic Form Builder"]
        F2["Giai đoạn 6 (Epic 8): Phân Hệ Chuyên Ngành Chính Quyền Số (Nghị định 42)"]
        F3["Giai đoạn 7 (Epic 9): Hệ Sinh Thái Trí Tuệ Nhân Tạo (AI) & Smart Portal"]
        F4["Giai đoạn 8 (Epic 10): Mạng Lưới Đa Cổng, Tạp Chí Số & Nhuận Bút"]
    end

    P0 --> P1 --> P2 --> P3 --> P4
    P4 ==> F1 --> F2 --> F3 --> F4
```
