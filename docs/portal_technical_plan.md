# Kế Hoạch Kỹ Thuật & Checklist Xây Dựng Core Portal (Mô Hình DNN + Chuẩn ATTT)

Tài liệu này được thiết kế dưới dạng **Checklist theo dõi tiến độ (`[ ]`)** xuyên suốt **5 trụ cột kỹ thuật**:
1. **Tầng Cơ sở dữ liệu (SQL Server)**
2. **Tầng Core Engine (`TSFramework`, `CenIT.CMS.Core`, `CenIT.CMS.Module.BackEnd`)**
3. **Tầng Giao diện (`CenIT.CMS.WebApp` - Skin, Layout, Container & Visual Page Builder)**
4. **Quy hoạch & Hợp nhất hệ thống Module / Control**
5. **Đảm bảo An Toàn Thông Tin (ATTT), Chống Tấn Công & Khắc Phục Các Lỗi Bảo Mật Khuyến Nghị Của DNN**

---

## 1. Checklist Tầng Cơ Sở Dữ Liệu (`SQL Server - coreportal.cenit.vn`)

### 1.1. Dọn dẹp các bảng & thủ tục đặc thù / dư thừa
- [ ] **[SQL-01]** Xóa 10 bảng đặc thù dự án cũ: `DSVH_CapDiTich`, `DSVH_CauHinhDangKy`, `DSVH_DangKyThamQuan`, `DSVH_DiaBan`, `DSVH_DiSanVanHoa`, `DSVH_LoaiDiSanVH`, `DSVH_LoaiTaiChinh`, `DSVH_TinTaiChinh`, `INNO_DangKyDuAn`, `LCT_NgayKhoaDangKy`.
- [ ] **[SQL-02]** Xóa 4 bảng backup tạm: `News_News_BACKUP`, `TU_Menu_Header_Backup_20260910`, `TU_Menu_Header_BK`, `VB_VanBans_Backup_20260909`.
- [ ] **[SQL-03]** Xóa 36 Stored Procedures thuộc phân hệ cũ (`DSVH_*`, `Cate_LoaiHinhDiTich_*`, `Cate_CapDiTich_*`, `Cate_DiaBan_*`, `Cate_TinTaiChinh_*`, `INNO_*`).
- [ ] **[SQL-04]** Xóa 111 Stored Procedures / Views / Functions rác bị gãy tham chiếu từ DB cũ (`vUnit`, `GetUsersByPropertyName`, `p_Sys_JobRunTime_Save`...).

### 1.2. Tạo mới các bảng kiến trúc Portal & Bảo mật (Chuẩn DNN)
- [ ] **[SQL-05]** Tạo bảng **`Sys_Portals`** (Quản lý Đa cổng thông tin):
  - `PortalId INT IDENTITY(0,1) PRIMARY KEY` (`0` là cổng mặc định), `PortalCode VARCHAR(50)`, `PortalName NVARCHAR(250)`, `DefaultLanguage VARCHAR(10)`, `DefaultSkin VARCHAR(100)`, `DefaultContainer VARCHAR(100)`, `HomeDirectory VARCHAR(250)` (`/Portals/0/`), `LogoFile`, `FaviconFile`, `FooterText`, `IsActive BIT`.
- [ ] **[SQL-06]** Tạo bảng **`Sys_PortalAliases`** (Whitelist Domain/Subdomain chống Host Header Injection):
  - `PortalAliasId INT IDENTITY PRIMARY KEY`, `PortalId INT`, `HttpAlias VARCHAR(250)` (VD: `coreportal.cenit.vn`), `IsPrimary BIT`, `ForceHttps BIT`.
- [ ] **[SQL-07]** Tạo bảng **`Sys_PagePermissions`** (Phân quyền cấp Trang - DNN `TabPermission`):
  - `PagePermissionId INT IDENTITY PRIMARY KEY`, `PageId UNIQUEIDENTIFIER`, `RoleId INT NULL`, `UserId INT NULL`, `PermissionType VARCHAR(20)` (`'VIEW'`, `'EDIT'`), `AllowAccess BIT`.
- [ ] **[SQL-08]** Tạo bảng **`Sys_ControlPermissions`** (Phân quyền cấp Module trên Trang - DNN `ModulePermission`):
  - `ControlPermissionId INT IDENTITY PRIMARY KEY`, `ControlId UNIQUEIDENTIFIER`, `RoleId INT NULL`, `UserId INT NULL`, `PermissionType VARCHAR(20)` (`'VIEW'`, `'CONFIG'`, `'EDIT_CONTENT'`).
- [ ] **[SQL-09]** Tạo bảng **`Sys_PageTemplates`** (Mẫu bố cục trang dựng sẵn để nhân bản nhanh):
  - `TemplateId INT IDENTITY PRIMARY KEY`, `TemplateName NVARCHAR(200)`, `PreviewImage VARCHAR(250)`, `LayoutJson NVARCHAR(MAX)`.
- [ ] **[SQL-10]** Tạo bảng **`Sys_SecurityAuditLogs`** & **`Sys_LoginAttempts`** (Phục vụ ATTT):
  - Lưu vết đăng nhập sai theo `IPAddress` + `UserName` (chống Brute-force không phụ thuộc Session), và lưu Audit Log các hành động nhạy cảm (thay đổi quyền, sửa cấu hình trang/control, upload file, đổi mật khẩu).

### 1.3. Mở rộng (`ALTER TABLE`) các bảng hiện có
- [ ] **[SQL-11]** Mở rộng bảng **`Sys_Pages`** (Nâng cấp thành cây trang động như `Tabs` của DNN):
  - Thêm `PortalId INT NOT NULL DEFAULT 0`, `ParentId UNIQUEIDENTIFIER NULL`, `UrlPath NVARCHAR(500) NULL`, `SkinSrc VARCHAR(250) NULL`, `ShowInMenu BIT NOT NULL DEFAULT 1`, `MenuOrder INT NOT NULL DEFAULT 0`, `IconClass VARCHAR(100) NULL`, `PageType TINYINT NOT NULL DEFAULT 0` (`0`: Content, `1`: Redirect, `2`: Group), `RedirectUrl NVARCHAR(500) NULL`, `MetaTitle NVARCHAR(250)`, `MetaDescription NVARCHAR(500)`, `MetaKeywords NVARCHAR(500)`.
- [ ] **[SQL-12]** Mở rộng bảng **`Sys_PagePanels`** (Named Panes + Grid động):
  - Thêm `PaneName VARCHAR(100) NULL` (`TopPane`, `LeftPane`, `ContentPane`, `RightPane`, `BottomPane`), `CssClass VARCHAR(200) NULL`.
- [ ] **[SQL-13]** Mở rộng bảng **`Sys_PagePanelControls`** (Tương đương `TabModules` của DNN):
  - Thêm `ControlTitle NVARCHAR(250) NULL`, `ContainerSrc VARCHAR(250) NULL`, `ViewTemplate VARCHAR(100) NULL`, `DisplayOnAllPages BIT NOT NULL DEFAULT 0`, `CustomCssClass VARCHAR(200) NULL`, `CacheDuration INT NOT NULL DEFAULT 60`.
- [ ] **[SQL-14]** Bổ sung cột `PortalId INT NOT NULL DEFAULT 0` + Index cho các bảng nghiệp vụ: `News_News`, `TU_Banner`, `TU_Menu_Header`, `TU_MenuGroup_Link`, `TU_Module_HTML`, `VB_VanBans`, `Media_Album`, `Media_Video`, `Surveys`, `QA_Questions`, `LCT_Lich`, `Sys_Configs`.

### 1.4. Cập nhật Table Types & Stored Procedures
- [ ] **[SQL-15]** Cập nhật User-Defined Table Type `Controls` và thủ tục `p_Sys_Page_SavePanels` để lưu thêm `ControlTitle`, `ContainerSrc`, `ViewTemplate`, `DisplayOnAllPages`, `CustomCssClass`.
- [ ] **[SQL-16]** Viết thủ tục `p_Sys_Page_GetByUrlPath (@PortalId, @UrlPath)` và `p_Sys_Control_GetViaPage (@PageId, @PortalId)` (hỗ trợ `UNION` các Control có `DisplayOnAllPages = 1`).
- [ ] **[SQL-17]** Nâng cấp `p_Sys_ControlConfig_Save` để lưu trực tiếp cấu hình của 1 Control xuống DB ngay khi bấm Lưu trong popup.
- [ ] **[SQL-18]** Rà soát toàn bộ Stored Procedure có dùng Dynamic SQL (`EXEC(@sql)` / `sp_executesql`) để whitelist tham số `@Order`, `@OrderDir` và dùng `QUOTENAME()`, triệt tiêu 100% nguy cơ SQL Injection bậc 2.

---

## 2. Checklist Tầng Core (`TSFramework`, `CenIT.CMS.Core`, `CenIT.CMS.Module.BackEnd`)

### 2.1. Tại `CenIT.CMS.Core`
- [ ] **[CORE-01]** Mở rộng [`ControlSetting`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Core/Models/ControlSettingModel.cs) và [`ConfigControlModel`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Core/Models/ConfigControlModel.cs): thêm `Category`, `Icon`, `AvailableTemplates`, `ContainerSrc`, `ControlTitle`, `DisplayOnAllPages`, `CustomCssClass`.
- [ ] **[CORE-02]** Xây dựng `PortalContext` (`PortalContext.Current` lưu trong `HttpContext.Items`):
  - Tự động nhận diện `PortalId` từ `Sys_PortalAliases` (whitelist domain).
  - Cung cấp thông tin `ActivePage`, `ActiveSkin`, `HomeDirectory` (`/Portals/{PortalId}/`), và đối tượng phân quyền `PortalSecurity` (`CanViewPage`, `CanEditPage`, `CanEditControl(controlId)`).
- [ ] **[CORE-03]** Xây dựng lớp cơ sở **`BaseControlController<TConfigModel> : AppController`**:
  - Chuẩn hóa hàm `GetConfig(Guid? controlId)` đọc từ `SysControlConfigCache` (bỏ hẳn cơ chế đọc/ghi tạm trong `Session` đang gây lỗi mất cấu hình ở [`BannerController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Controls.BannerControl/Areas/Controls/Controllers/BannerController.cs#L31-L46)).
  - Chuẩn hóa hàm `SaveConfig(TConfigModel model)` ghi thẳng xuống `Sys_ControlConfigs` và xóa cache ngay lập tức.
  - Tự động chọn View theo `ViewTemplate` đã cấu hình (`~/Areas/Controls/Views/{Controller}/Templates/{ViewTemplate}.cshtml`).

### 2.2. Tại `CenIT.CMS.Module.BackEnd`
- [ ] **[CORE-04]** Nâng cấp [`AppController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/AppController.cs):
  - Khởi tạo `PortalContext` trong `BeginExecute` / `OnActionExecuting`.
  - Thay thế cơ chế kiểm tra quyền sửa trang bằng `AppSettings["UserCanEditPage"]` sang kiểm tra qua bảng `Sys_PagePermissions` và `Sys_ControlPermissions`.
  - Chuyển cấu hình `TopSlide.xml`, `MainSkin.xml`, `BannerCss.xml` vào DB theo từng `PortalId` (hoặc thư mục `/Portals/{PortalId}/ConfigSkin/`) để loại bỏ việc ghi file XML trực tiếp trong thư mục code.
- [ ] **[CORE-05]** Cải tổ [`PageController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs):
  - Chuyển giao diện Quản lý Trang thành **TreeView phân cấp (Cha - Con)** giống DNN Pages.
  - Thêm cấu hình chọn `SkinSrc` (Layout), `UrlPath`, SEO Meta, `PagePermissions`, và chức năng **Clone Page / Save as Template**.
  - Gỡ bỏ đoạn đọc `Session[$"Control-{id}-Config-FormData"]` trong [`SaveContentPage`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs#L212-L225).

### 2.3. Kiến Trúc Phân Quyền Đa Tầng Chuẩn DNN (5-Layer RBAC + ACL Matrix)

> [!IMPORTANT]
> Hiện tại bộ Core mới chỉ có **1 tầng phân quyền duy nhất** ở BackEnd (`Role` → `Function (Controller)` → `4 Action cứng: View/Add/Edit/Delete` qua [`SQLServerProcedureAuthority.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/Plugable.SQLProcedureAuthority/SQLServerProcedureAuthority.cs#L11-L19)), trong khi quyền sửa trang ngoài Frontend lại fix cứng theo danh sách username trong [`AppPrincipal.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Principals/AppPrincipal.cs#L34-L41). Để đạt chuẩn Portal như DNN, hệ thống phân quyền cần được nâng cấp thành **5 tầng đồng bộ**:

```mermaid
flowchart TD
    L1["Tầng 1: Cấp Hệ Thống & Portal<br/>(SuperUser / Host vs. Portal Admin)"]
    L2["Tầng 2: Cấp Trang - Sys_PagePermissions<br/>(VIEW / EDIT_LAYOUT / MANAGE_PAGE + Kế thừa Cây trang)"]
    L3["Tầng 3: Cấp Module/Control trên Trang - Sys_ControlPermissions<br/>(VIEW / CONFIG / EDIT_CONTENT + Kế thừa từ Trang)"]
    L4["Tầng 4: Cấp Chức năng BackEnd - Sys_Permissions<br/>(View / Add / Edit / Delete / Approve / Publish / Export)"]
    L5["Tầng 5: Cấp Dữ liệu & Quy trình - Sys_CategoryPermissions<br/>(Phóng viên -> Biên tập viên -> Duyệt/Xuất bản theo Chuyên mục)"]

    L1 --> L2 --> L3
    L1 --> L4 --> L5
```

- [ ] **[PERM-01] Vá ngay 2 lỗi nghiêm trọng trong [`AppPrincipal.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Principals/AppPrincipal.cs#L34-L46):**
  - **Lỗi 1 (Leo thang đặc quyền ở `IsInRole`):** Dòng 45 đang viết `Roles.Any(role.Contains)` — nếu user chỉ có role `"AdminPhuong"` hoặc `"User"`, khi kiểm tra `IsInRole("SuperUser")` thì `"SuperUser".Contains("User")` trả về `true`! Phải sửa thành `Roles != null && Roles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase))`.
  - **Lỗi 2 (Hardcode `IsEditor`):** Bỏ việc đọc `ConfigurationManager.AppSettings["UserCanEditPage"]`; thay bằng kiểm tra quyền từ `PortalContext.Current.Security.CanEditCurrentPage`.
- [ ] **[PERM-02] Tầng 1 — Phân tách `SuperUser (Host)` và `Portal Admin` (`Sys_Roles.PortalId`):**
  - Thêm cột `PortalId INT NULL` và `IsSystemRole BIT` vào bảng `Sys_Roles` (Role hệ thống có `PortalId = NULL` như `SuperUsers`; các Role của từng cổng đơn vị gắn theo `PortalId`).
  - Hỗ trợ các **Pseudo-Roles (Vai trò ảo chuẩn DNN)** không cần gán thủ công: `All Users` (Mọi khách truy cập, `RoleId = -1`), `Authenticated Users` (Người dùng đã đăng nhập, `RoleId = -2`), `Unauthenticated Users` (Chỉ hiện khi chưa đăng nhập, `RoleId = -3`).
- [ ] **[PERM-03] Tầng 2 — Phân quyền Cấp Trang (`Sys_PagePermissions` - DNN Tab Permissions):**
  - Mỗi Trang (`PageId`) có ma trận phân quyền theo `RoleId` hoặc `UserId` cụ thể với **3 trạng thái (`PermissionState`)**:
    - `1 (Allow)`: Cho phép.
    - `0 (Deny)`: Từ chối tường minh (Quy tắc **Deny Wins**: nếu 1 User thuộc nhiều Role mà có 1 Role bị `Deny` thì lập tức từ chối truy cập).
    - `NULL (Inherit)`: Tự động kế thừa quyền từ Trang cha (`ParentId`).
  - Hỗ trợ 3 loại quyền trên Trang:
    - `VIEW`: Được phép truy cập xem trang (nếu không có quyền → ẩn khỏi Menu tự động + trả về 403/Login khi truy cập URL).
    - `EDIT_LAYOUT`: Được phép kéo thả Panel, thêm/xóa/di chuyển Control trên trang.
    - `MANAGE_PAGE`: Được phép sửa cài đặt trang, SEO, đổi Layout/Skin và phân quyền cho trang đó.
- [ ] **[PERM-04] Tầng 3 — Phân quyền Cấp Module/Control trên Trang (`Sys_ControlPermissions` - DNN Module Permissions):**
  - Trong cửa sổ Cấu hình của mọi Control trên trang, bổ sung tab **"Phân quyền Module"**:
    - Có checkbox **"Kế thừa quyền Xem từ Trang (`InheritViewFromPage = 1`)"** (mặc định bật). Khi tắt checkbox này, Admin có thể thiết lập một Control trên Trang chủ chỉ hiển thị cho Cán bộ nội bộ đăng nhập (`Authenticated Users`), khách ngoài không nhìn thấy!
    - Cho phép uỷ quyền riêng cho một cá nhân/phòng ban được quyền **`CONFIG` / `EDIT_CONTENT`** trên 1 Control cụ thể (VD: Văn thư được quyền cập nhật Control *Lịch công tác* trên trang chủ mà không có quyền xê dịch bố cục trang chủ).
- [ ] **[PERM-05] Tầng 4 — Nâng cấp Phân quyền Chức năng BackEnd & Cache RAM (`SysPermissionCache`):**
  - Mở rộng `EnumActionType` từ 4 quyền cơ bản (`View`, `Add`, `Edit`, `Delete`) lên đầy đủ các quyền nghiệp vụ Cổng TTĐT: `Approve` (Phê duyệt), `Publish` (Xuất bản/Hạ bài), `Permission` (Cấp quyền), `Export` (Xuất file).
  - Thay vì mỗi request đều gọi trực tiếp Stored Procedure `Sys_Permission_IsAllow` xuống SQL Server như trong [`SQLServerProcedureAuthority.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/Plugable.SQLProcedureAuthority/SQLServerProcedureAuthority.cs#L15), chuyển sang tra cứu trên `MemoryCache` theo `UserName`/`RoleId` (thời gian phản hồi < 0.1ms) và tự động làm mới khi Admin lưu phân quyền trong [`RoleController.Permission`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/RoleController.cs#L193).
- [ ] **[PERM-06] Tầng 5 — Phân quyền Dữ liệu theo Chuyên mục & Quy trình Biên tập (`Sys_CategoryPermissions`):**
  - Tạo bảng `Sys_CategoryPermissions` (`CatId`, `RoleId`, `UserId`, `CanWrite`, `CanEditAll`, `CanApprove`, `CanPublish`) để phân quyền chi tiết đến từng chuyên mục Tin bài / Văn bản:
    - **Phóng viên (`CanWrite`)**: Chỉ được gửi bài vào đúng chuyên mục được phân công và chỉ sửa/xóa được bài nháp do chính mình tạo.
    - **Biên tập viên (`CanEditAll`)**: Được xem và biên tập lại bài viết của các phóng viên trong chuyên mục mình phụ trách.
    - **Lãnh đạo / Thư ký tòa soạn (`CanApprove` / `CanPublish`)**: Được duyệt và xuất bản bài viết lên cổng thông tin.

### 2.4. Cơ Chế Kiểm Soát Chặt Chẽ Xuyên Suốt Các Tầng (Defense-in-Depth & Strict Content Governance)

> [!WARNING]
> Để ngăn chặn triệt để tình trạng **thao tác nội dung lỏng lẻo** hoặc **lập trình viên về sau viết thêm chức năng mà quên kiểm tra quyền**, bộ Core sẽ áp dụng nguyên tắc **Chốt chặn Đa lớp (4-Gate Enforcement)**: Không một tầng nào được phép tin tưởng mù quáng tầng phía trước.

```mermaid
flowchart LR
    G1["Chốt 1: Tầng UI/View<br/>Ẩn/khóa nút & Chuyên mục không có quyền"]
    G2["Chốt 2: Tầng Controller<br/>Fail-Closed Filter + Chống Over-posting"]
    G3["Chốt 3: Tầng Business (Biz)<br/>Workflow State Machine + Chống sửa bài đã đăng"]
    G4["Chốt 4: Tầng SQL Server<br/>Hàm fn_CheckPermission ngay trong Stored Proc + Lưu Revision"]

    G1 --> G2 --> G3 --> G4
```

- [ ] **[GOV-01] Chốt chặn ở Tầng SQL Server (Database-Level Permission Gate - Chốt chặn cuối cùng):**
  - Thiết kế các hàm kiểm tra quyền ngay trong SQL (`fn_Sys_HasCategoryPermission(@UserName, @CatId, @Action)`, `fn_Sys_HasPagePermission(@UserName, @PageId, @Action)`).
  - Mọi Stored Procedure ghi dữ liệu (`News_Save`, `News_Approve`, `VB_Save`, `p_Sys_Page_SavePanels`, `p_Sys_ControlConfig_Save`...) bắt buộc nhận `@ActorUserName` và tự kiểm tra quyền ở đầu thủ tục:
    - Nếu người gọi không có quyền trên Chuyên mục/Trang đó, **SQL Server lập tức `RETURN -403` (Từ chối thực thi)** và tự động ghi vào bảng cảnh báo `Sys_SecurityAuditLogs`.
    - Nhờ vậy, **dù lập trình viên sau này có viết thiếu kiểm tra quyền ở C# Controller thì dữ liệu trong DB vẫn tuyệt đối an toàn**.
- [ ] **[GOV-02] Máy Trạng Thái Xuất Bản Cứng (Strict Editorial Workflow State Machine):**
  - Mọi nội dung (Tin bài, Văn bản, Module HTML, Banner) phải đi qua luồng trạng thái chặt chẽ ở tầng `Biz`:
    - `0 - Draft (Bản nháp)` ➔ `1 - PendingReview (Chờ biên tập)` ➔ `2 - PendingApproval (Chờ duyệt)` ➔ `3 - Published (Đã xuất bản)` ➔ `4 - Unpublished (Đã gỡ/Hạ bài)` / `5 - Rejected (Trả lại kèm lý do)`.
  - **Quy tắc bất biến chống "Sửa trộm bài đã đăng":**
    - Khi một bài viết/nội dung đã ở trạng thái **`3 - Published`**, **KHÔNG AI (kể cả Phóng viên hay Biên tập viên) được phép sửa đè trực tiếp lên bài đang hiển thị ngoài cổng!**
    - Nếu cần cập nhật bài đã đăng:
      1. Hoặc người có quyền `Publish` phải bấm **"Hạ bài (Unpublish)"** (có lưu lý do hạ bài) rồi mới sửa.
      2. Hoặc khi Biên tập viên bấm sửa bài đang đăng, hệ thống tự động tạo ra một **Bản dự thảo chỉnh sửa (`PendingRevision`)**; bài ngoài trang chủ vẫn giữ nguyên bản cũ đã duyệt cho đến khi Lãnh đạo bấm **Duyệt bản sửa đổi mới**.
- [ ] **[GOV-03] Chống Lỗi Mass Assignment / Over-Posting ở Tầng Controller & Model:**
  - Tách biệt rõ `CreateOrEditInputModel` (chỉ chứa tiêu đề, nội dung, chuyên mục) với `ApprovePublishInputModel` (chứa trạng thái duyệt, ngày xuất bản, ghim tin nổi bật).
  - Ngăn chặn tuyệt đối việc người dùng sửa HTML form trên trình duyệt (F12) để chèn thêm biến `IsApproved=true` hoặc đổi `CatId` sang chuyên mục không được phân công.
- [ ] **[GOV-04] Lưu Lịch Sử Phiên Bản & Khôi Phục Tức Thì (`Sys_ContentRevisions` - Content Versioning & Rollback):**
  - Tạo bảng `Sys_ContentRevisions` (`RevisionId`, `EntityType` [`'NEWS'`, `'VANBAN'`, `'HTML_MODULE'`, `'PAGE_LAYOUT'`], `EntityId`, `VersionNumber`, `SnapshotJson NVARCHAR(MAX)`, `ChangedBy`, `ChangedDate`, `ChangedIP`, `ChangeReason`).
  - Mỗi lần một Tin bài, Module HTML hay Bố cục Trang được lưu/duyệt, hệ thống tự động chụp lại 1 bản Snapshot JSON.
  - Admin/Tổng biên tập có màn hình **"So sánh thay đổi (Diff Viewer)"** (bôi đỏ/xanh chính xác chữ nào bị xóa, chữ nào mới thêm) và nút **"Khôi phục về phiên bản này (1-Click Rollback)"** nếu phát hiện có sai sót hoặc phá hoại.
- [ ] **[GOV-05] Kiểm Tra Tính Toàn Vẹn Khi Xóa (Soft-Delete & Trash Bin 2 Cấp):**
  - Mọi thao tác xóa (Tin bài, Văn bản, Trang, Chuyên mục, Banner) của Biên tập viên chỉ là **Xóa mềm (`IsDeleted = 1`, đưa vào Thùng rác)** kèm ghi nhận người xóa và lý do xóa.
  - Chỉ `Portal Admin` / `SuperUser` mới có quyền **Khôi phục từ Thùng rác** hoặc **Xóa vĩnh viễn (`Hard Delete`)**, đảm bảo không biên tập viên nào có thể xóa mất dấu vết dữ liệu.

---

## 3. Checklist Tầng Giao Diện (`CenIT.CMS.WebApp`)

### 3.1. Dynamic Page Router (Thay thế Route cứng)
- [ ] **[UI-01]** Xây dựng `PortalPageController` & `PortalPageRoute` thay thế ~500 dòng route cứng trong [`RouteConfig.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs).
- [ ] **[UI-02]** Hỗ trợ cơ chế **Longest Prefix Match** cho URL động (VD: `/vi-vn/tin-bai/chinh-tri/ten-bai-viet-123` tự động nạp trang `/tin-bai` và truyền tham số `cate`, `slug`, `id` xuống các Control trên trang).
- [ ] **[UI-03]** Xóa bỏ việc gán cứng `DefaultPanels` (GUID cố định) trong các Controller Frontend (`CategoryController`, `ArticleController`, `VanBanController`, `LichCongTacController`...).

### 3.2. Kiến trúc Skin, Layout & Container (Chuẩn DNN)
- [ ] **[UI-04]** Loại bỏ bố cục ép cứng 2 cột (`col-md-9`/`col-md-3`) trong [`_PageLayout.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_PageLayout.cshtml#L47-L117).
- [ ] **[UI-05]** Xây dựng 5 Layout chuẩn trong `/Views/Skins/_Default/Layouts/`:
  - `HomeLayout.cshtml` (Thêm/xóa Panel động linh hoạt)
  - `TwoColRight.cshtml` (`TopPane` 12, `ContentPane` 9, `RightPane` 3, `BottomPane` 12)
  - `TwoColLeft.cshtml` (`TopPane` 12, `LeftPane` 3, `ContentPane` 9, `BottomPane` 12)
  - `ThreeCol.cshtml` (`LeftPane` 3, `ContentPane` 6, `RightPane` 3)
  - `FullWidth.cshtml` (`ContentPane` 12)
- [ ] **[UI-06]** Xây dựng 3 mẫu Container bao ngoài Control trong `/Views/Containers/` và tích hợp vào [`_Control.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Control/_Control.cshtml):
  - `DefaultBox.cshtml` (Khung có tiêu đề `ControlTitle` + viền)
  - `Blank.cshtml` (Không tiêu đề, không viền - dùng cho Banner, Slide, Menu)
  - `GovAccentBox.cshtml` (Khung tiêu đề màu xanh/đỏ chuẩn Cổng TTĐT Nhà nước)

### 3.3. Nâng cấp Visual Page Builder
- [ ] **[UI-07]** Thay danh sách Control trải dài ở đầu [`_Main.cshtml`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/_Main.cshtml#L49-L79) bằng **Thanh Admin Bar cố định trên đỉnh** + **Ngăn kéo (Offcanvas Drawer) thêm Module** có tìm kiếm và chia nhóm.
- [ ] **[UI-08]** Bổ sung nút chuyển 3 chế độ trực quan: **View Mode** (Xem như khách) / **Edit Mode** (Sửa cấu hình & nội dung nhanh) / **Layout Mode** (Kéo thả sắp xếp Panel/Control).

---

## 4. Checklist Quy Hoạch & Hợp Nhất Module / Control

### 4.1. Gỡ bỏ các Module / Control thừa hoặc đặc thù dự án cũ
- [ ] **[MOD-01]** Xóa 4 thư mục Control chết (không nằm trong `.sln`): `HienThiTinTucDangLuoiControl`, `LichCongTacViewFileControl`, `TinChungControl`, `TinTuc`.
- [ ] **[MOD-02]** Tách bỏ 2 Control dự án cũ (`DiSanVanHoaControl`, `SearchDiSanVanHoaControl`) và các Controller/View/Biz/Cache `DSVH_*`, `DangKyThamQuan`, `TinTaiChinh`, `DangKyDuAn` ra khỏi bộ Core.

### 4.2. Hợp nhất & Chuẩn hóa các Core Control (Kế thừa `BaseControlController` + Hỗ trợ `ViewTemplate`)
- [ ] **[MOD-03]** **`ArticleListControl` (Hợp nhất 16 Control danh sách tin bài):**
  - Gộp `NewByOneCatControl`, `NewByOneCatV2`, `NewByOneCatListControl`, `NewByCatControl`, `NewByCatSlideControl`, `NewByMoreCatControl`, `NewsByCatCodeControl`, `NewsHorizontalOneCatControl`, `NewsMarqueeByOneCatControl`, `CatAutoSlideControl`, `TinNoiBat`, `TinTongHop`, `TinTongHopV2`, `TinXemNhieuControl`, `TinTuyenTruyenQuangBa`.
  - Tạo 7 `ViewTemplate`: `FeaturedLeftListRight`, `FeaturedTopListBottom`, `GridCards`, `HorizontalSlide`, `MultiCatTabs`, `MarqueeTicker`, `SimpleList`.
- [ ] **[MOD-04]** **`NotificationControl` (Hợp nhất 3 Control thông báo):**
  - Gộp `ThongBaoControl`, `ThongBaoSlideControl`, `CatThongBaoAutoSlideControl`.
- [ ] **[MOD-05]** **`ArticleViewControl` (Control hiển thị Chuyên mục / Chi tiết tin / Tìm kiếm tin):**
  - Chuyển logic từ `CategoryController`, `ArticleController`, `SearchArticleController` thành Control chuẩn.
- [ ] **[MOD-06]** **`BannerModuleControl` (Hợp nhất 6 Control Banner/Slide):**
  - Gộp `BannerControl`, `BannerSlideControl`, `BannerAutoSlideControl`, `BannerCarouselControl`, `BannerTableControl`, `SildeControl` với 4 `ViewTemplate` (*Single*, *AutoSlide*, *Carousel*, *TableGrid*).
- [ ] **[MOD-07]** **`MediaGalleryControl` (Thư viện Ảnh & Video):**
  - Hợp nhất `VideoByAlbumControl` + trang hiển thị Album ảnh / Video.
- [ ] **[MOD-08]** **`DocumentModuleControl` (Hợp nhất 5 Control Văn bản pháp quy):**
  - Gộp `VanBanNewControl`, `VanBanTabControl`, `VanBanTraCuuControl`, `SearchVanBanControl`, `VanBanTheoNoiBanHanh`.
- [ ] **[MOD-09]** **`WorkScheduleControl` (Lịch công tác lãnh đạo):**
  - Chuyển `LichCongTacController` thành Control có 2 mẫu: *Bảng lịch tuần đầy đủ* và *Widget lịch trong ngày trên trang chủ*.
- [ ] **[MOD-10]** **Nâng cấp nhóm Control Tiện ích & Tương tác:**
  - `HTMLControl` (hỗ trợ soạn thảo trực tiếp trong modal cấu hình + bộ lọc chống XSS).
  - `NavigationControl` (gộp `MenuLienKet` + `VerticalMenuControl`).
  - `VisitorStatsControl` (gộp `LuotTruyCapControl` + `VisitorControl`).
  - `SurveyControl`, `GopYNhanh` / `Contact` / `FAQ`.

---

## 5. Checklist Đảm Bảo An Toàn Thông Tin (ATTT) & Khắc Phục Lỗi Bảo Mật Theo Khuyến Nghị DNN

> [!CAUTION]
> Qua rà soát trực tiếp mã nguồn `CenIT.CMS.Solution`, dù trước đó đã có một số bản vá (`[ATTT SEC-...]`), hệ thống hiện tại **vẫn còn tồn tại nhiều lỗ hổng mức độ Cao/Nghiêm trọng (Critical/High)** có thể bị hacker khai thác để chiếm quyền điều khiển (RCE), xóa file hệ thống, leo thang đặc quyền hoặc làm sập dịch vụ (DoS). Bên dưới là danh sách đối chiếu với **Khuyến nghị bảo mật của DNN (DotNetNuke Security Advisories)** và **Tiêu chuẩn ATTT Cổng TTĐT (OWASP / Bộ TT&TT)**.

### 5.1. Chống Truy Cập Trái Phép & Leo Thang Đặc Quyền (Broken Access Control - Nhóm lỗi số 1 của DNN)
- [ ] **[SEC-01] Khắc phục lỗi `[AllowAnonymous]` ở cấp Class trên toàn bộ 33 Control:**
  - **Hiện trạng nguy hiểm:** Các Controller trong `CenIT.CMS.Controls.*` (ví dụ [`BannerController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Controls.BannerControl/Areas/Controls/Controllers/BannerController.cs#L14)) đang đặt `[AllowAnonymous]` ở cấp Class! Trong ASP.NET MVC, `[AllowAnonymous]` ưu tiên cao nhất và vô hiệu hóa kiểm tra đăng nhập cho cả hàm `Config` (GET/POST).
  - **Giải pháp:** Gỡ `[AllowAnonymous]` khỏi cấp Class; chỉ đặt `[AllowAnonymous]` ở hàm `Index` (render hiển thị) và bắt buộc kiểm tra `[ControlEditAuthorize]` (xác thực quyền sửa trên đúng `ControlId` và `PageId` đó) đối với mọi hàm `Config`.
- [ ] **[SEC-02] Chặn lỗi IDOR / Bypass quyền Trang khi gọi trực tiếp Child Action / AJAX của Control:**
  - **Khuyến nghị từ DNN:** Hacker thường gọi thẳng `/Controls/{Controller}/Index?controlId={guid}` để đọc dữ liệu của các Module nằm trên trang nội bộ.
  - **Giải pháp:** Trong `BaseControlController`, kiểm tra `ControlId` đó thuộc `PageId` nào và xác thực `PortalSecurity.CanViewPage(pageId)` trước khi trả dữ liệu.
- [ ] **[SEC-03] Xóa bỏ danh sách tài khoản sửa trang fix cứng trong `AppSettings.config`:**
  - **Hiện trạng:** [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L86) đang fix cứng `<add key="UserCanEditPage" value="trunglc.kha,tantd.kha,..." />`.
  - **Giải pháp:** Chuyển hoàn toàn sang kiểm tra Role/Permission trong DB (`Sys_PagePermissions`).

### 5.2. Chống Tải Lên File Độc Hại / WebShell RCE & Path Traversal (Lỗ hổng bị khai thác nhiều nhất trên DNN)
- [ ] **[SEC-04] Vá lỗi Path Traversal & XPath Injection cho phép xóa file bất kỳ trong [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs):**
  - **Hiện trạng nguy hiểm:**
    - Tại [`BannerCss_DeleteByFilename`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs#L695-L708) và [`UpdateHeadSlideShowConfig`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs#L563-L595): ghép chuỗi trực tiếp vào truy vấn XPath `doc.SelectNodes($"/CssBanners/CssFile[@filename='{key}']")` (dính **XPath Injection**) và gọi `File.Delete(Path.Combine(absoluteFolderPath, key))` mà không dùng `Path.GetFileName(key)` (dính **Arbitrary File Deletion** qua `..\..\Web.config`).
  - **Giải pháp:** Bắt buộc chuẩn hóa `Path.GetFileName(key)`, kiểm tra đường dẫn vật lý sau khi `GetFullPath` phải bắt đầu bằng thư mục gốc cho phép, và không ghép chuỗi trực tiếp vào XPath.
- [ ] **[SEC-05] Loại bỏ `.cshtml` và `.js` khỏi danh sách cho phép upload giao diện:**
  - **Hiện trạng nguy hiểm:** Trong [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L73) đang cấu hình `<add key="ExtensionSkin" value=".css, .js, .cshtml" />`. Cho phép upload `.cshtml` qua giao diện web đồng nghĩa với việc cho phép thực thi mã C# tùy ý trên máy chủ (**Remote Code Execution - RCE**).
  - **Giải pháp:** Theo đúng khuyến nghị bảo mật của DNN 9+, các tệp thực thi (`.cshtml`, `.aspx`, `.ascx`, `.ashx`, `.dll`, `.config`) chỉ được phép triển khai qua quy trình Deploy code, **tuyệt đối cấm upload qua giao diện quản trị web**.
- [ ] **[SEC-06] Xây dựng `SafeFileValidator` tập trung cho toàn bộ tính năng Upload (Tin bài, Văn bản, Banner, Liên hệ):**
  - **Hiện trạng:** Đang kiểm tra đuôi file bằng `_extensionAnh.Contains(fileExtension)` (ví dụ tại [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs#L115-L116)) — dễ bị lách bằng đuôi con (`.jp`, `.pg`) hoặc Double Extension (`shell.asp;.jpg`), và chưa kiểm tra nội dung thật của file.
  - **Giải pháp chuẩn DNN:**
    1. So khớp chính xác phần mở rộng bằng `HashSet<string>(StringComparer.OrdinalIgnoreCase)` và từ chối tên file có nhiều dấu chấm nghi ngờ hoặc ký tự đặc biệt.
    2. Kiểm tra **Magic Bytes (File Signature)** ở đầu stream (đảm bảo file `.jpg`/`.png`/`.pdf`/`.docx`/`.zip` thực sự có header byte đúng chuẩn, không phải mã độc đổi tên).
    3. Đổi tên file lưu trữ trên đĩa sang `Guid.NewGuid() + ext` hoặc slug chuẩn hóa.
    4. Đặt file `web.config` riêng bên trong thư mục `/Contents/` và `/Portals/` với `<handlers accessPolicy="Read" />` và `<requestFiltering>` chặn thực thi mọi script phía server nếu kẻ tấn công cố tình tải file lạ vào thư mục upload.

### 5.3. Phòng Chống CSRF, XSS, XXE & Insecure Deserialization (Các CVE kinh điển của DNN: CVE-2017-9822, CVE-2018-15811)
- [ ] **[SEC-07] Bổ sung `[ValidateAntiForgeryToken]` cho toàn bộ các Action `POST` đang bị thiếu:**
  - **Hiện trạng nguy hiểm:** Nhiều hàm `POST` quan trọng trong Quản trị đang **không có `[ValidateAntiForgeryToken]`**, bao gồm:
    - [`PageController.Add`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs#L76), [`PageController.Delete`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs#L170), [`PageController.SaveContentPage`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs#L183) (Hacker có thể lừa Admin bấm link để xóa trang hoặc thay đổi toàn bộ Control trên trang chủ!).
    - Toàn bộ 6 hàm `POST` trong [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs) (`ConfirmDelSlide`, `AddSlide`, `ConfigTemplate`, `AddBannerCss`, `DeleteBannerCss`, `UpdateBannerCss`).
  - **Giải pháp:** Bổ sung `[ValidateAntiForgeryToken]` (hoặc Filter kiểm tra Anti-CSRF Header cho AJAX toàn cục trên `AppController`) cho 100% các request `POST`/`PUT`/`DELETE`.
- [ ] **[SEC-08] Chống lỗi XXE (XML External Entity) & Insecure Deserialization:**
  - **Khuyến nghị từ DNN (CVE-2018-15811):** Mọi nơi dùng `XmlDocument` hoặc `XmlReader` phải tắt DTD và đặt `XmlResolver = null`.
  - **Giải pháp:**
    - Sửa toàn bộ `new XmlDocument { XmlResolver = null }` và `XmlReader.Create(..., new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null })` trong `AppController.cs` và `ConfigSkinController.cs`.
    - Cấu hình `JsonSerializerSettings` mặc định với `TypeNameHandling = TypeNameHandling.None` để chặn đứng lỗi RCE qua JSON Deserialization.
- [ ] **[SEC-09] Chống Stored XSS trong Tin bài, Bình luận, Góp ý, `HTMLControl` và `StyleDungChung`/`ScriptHeader`:**
  - Tích hợp bộ lọc **HTML Sanitizer** (whitelist thẻ an toàn, tự động loại bỏ `<script>`, `<iframe>` lạ, `onload=`, `onerror=`, `javascript:`) khi lưu nội dung bài viết, bình luận, góp ý và `HTMLControl`.
  - Giới hạn quyền sửa `StyleDungChung` và `ScriptHeader` chỉ dành riêng cho `SuperAdmin` (có xác thực OTP/mật khẩu cấp 2) hoặc chuyển hẳn vào cấu hình tĩnh của Skin.

### 5.4. Gia Cố Xác Thực, Mật Mã, Cookie & Chống Tấn Công Brute-Force / DoS (`Web.config` & `AccountController`)
- [ ] **[SEC-10] Khắc phục lỗi Brute-Force Login lách qua Session trong [`AccountController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs#L96-L110):**
  - **Hiện trạng nguy hiểm:** Biến đếm số lần đăng nhập sai `iRequestCount` đang lưu trong `Session["SessionNumber"]` (và dòng `if (iRequestCount >= 3) model.NeedCaptcha = true;` đang bị comment). Kẻ tấn công dùng tool tự động không gửi kèm Cookie `ASP.NET_SessionId` sẽ tạo mới Session ở mỗi request và vét cạn mật khẩu không giới hạn! Ngoài ra cơ chế khóa IP trong [`Global.asax.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Global.asax.cs#L51-L60) cũng đang bị comment đóng lại.
  - **Giải pháp:**
    - Đếm số lần đăng nhập sai trong `MemoryCache` + DB (`Sys_LoginAttempts`) theo cặp `(IPAddress, UserName)`.
    - Sai quá 5 lần trong 15 phút → tạm khóa tài khoản / IP 15 phút và ghi cảnh báo vào `Sys_SecurityAuditLogs`.
    - Kích hoạt lại middleware kiểm tra `SysIpRequestCache` (IP Blacklist & Rate Limiting chống DDoS tầng ứng dụng) trong `Application_BeginRequest`.
- [ ] **[SEC-11] Gia cố cấu hình `Web.config` chống DoS, Cookie Hijacking, CORS & Lộ thông tin nhạy cảm:**
  - **Hiện trạng nguy hiểm trong [`Web.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config):**
    1. Dòng 25 & 70: `maxAllowedContentLength="2147483647"` (2 GB) và `maxRequestLength="997152"` (~1 GB) mở cho toàn bộ website → Hacker chỉ cần gửi vài chục request 1GB đồng thời vào `/Account/Login` là treo cứng RAM/Disk máy chủ (**DoS**).
    2. Dòng 45: `<machineKey ... validation="SHA1" decryption="AES" />` → Thuật toán `SHA1` đã lỗi thời, DNN khuyến nghị nâng lên `HMACSHA256` hoặc `HMACSHA512`.
    3. Dòng 57: `<add name="Access-Control-Allow-Origin" value="*"/>` đang mở toàn cục cho mọi trang.
    4. Thiếu `<httpCookies httpOnlyCookies="true" requireSSL="true" sameSite="Lax" />`.
    5. Mật khẩu SQL, mật khẩu SMTP (`uhhsdjiivhzfdoah`) và `RsaPrivateKey` đang nằm dạng rõ (plaintext) trong [`Web.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config#L12) và [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L48).
  - **Giải pháp:**
    - Giảm `maxRequestLength` mặc định toàn trang xuống **25 MB** (`25600` KB); chỉ mở giới hạn lớn hơn bằng thẻ `<location path="BackEnd/...">` cho riêng API upload video/tài liệu của Admin.
    - Nâng cấp `machineKey` lên `validation="HMACSHA256"`.
    - Bỏ header `Access-Control-Allow-Origin: *` toàn cục; bổ sung `Referrer-Policy: strict-origin-when-cross-origin`, `Permissions-Policy`, và `X-Permitted-Cross-Domain-Policies: none`.
    - Cấu hình `httpOnlyCookies="true"` và tách các khóa bí mật (`ConnectionStrings`, `RsaPrivateKey`, `Email_UPass`) ra file cấu hình bảo mật hoặc mã hóa section.

---

## 6. Lộ Trình Thực Thi Tổng Thể (Master Roadmap)

```mermaid
flowchart LR
    P0["Giai đoạn 0: Vá lỗi ATTT & Dọn dẹp<br/>(SEC-01..11, SQL-01..04, MOD-01..02)"]
    P1["Giai đoạn 1: Nâng cấp SQL & Core Engine<br/>(SQL-05..18, CORE-01..05)"]
    P2["Giai đoạn 2: Dynamic Router, Skin & Builder<br/>(UI-01..08)"]
    P3["Giai đoạn 3: Hợp nhất & Chuẩn hóa Control<br/>(MOD-03..10)"]

    P0 --> P1 --> P2 --> P3
```

| Giai đoạn | Hạng mục công việc | Mã Checklist | Mức ưu tiên |
| :--- | :--- | :--- | :---: |
| **Giai đoạn 0** | **Vá khẩn cấp các lỗ hổng ATTT & Dọn dẹp rác dự án cũ**<br/>- Vá `[AllowAnonymous]` trên các Control, Path Traversal, CSRF, Brute-force, `Web.config` DoS/CORS/Headers.<br/>- Xóa bảng/proc `DSVH_*`, `INNO_*`, bảng Backup trong SQL và gỡ 6 project Control rác/đặc thù khỏi Solution. | `SEC-01` → `SEC-11`<br/>`SQL-01` → `SQL-04`<br/>`MOD-01` → `MOD-02` | 🔴 **P0 (Làm ngay)** |
| **Giai đoạn 1** | **Xây dựng nền tảng SQL Portal & Core Engine**<br/>- Tạo bảng `Sys_Portals`, `Sys_PagePermissions`, `Sys_ControlPermissions`, mở rộng `Sys_Pages`, `Sys_PagePanels`, `Sys_PagePanelControls`.<br/>- Viết `PortalContext`, `BaseControlController` (lưu config trực tiếp vào DB, bỏ Session), nâng cấp `AppController` & `PageController`. | `SQL-05` → `SQL-18`<br/>`CORE-01` → `CORE-05` | 🟠 **P1** |
| **Giai đoạn 2** | **Xây dựng Dynamic Page Router, Skin/Container & Visual Builder**<br/>- Thay thế `RouteConfig.cs` cứng bằng `PortalPageRoute` thông minh.<br/>- Tạo 5 Layout chuẩn + 3 Container mẫu + nâng cấp thanh công cụ kéo thả (View/Edit/Layout Mode). | `UI-01` → `UI-08` | 🟡 **P2** |
| **Giai đoạn 3** | **Quy hoạch & Hợp nhất các Module/Control theo `ViewTemplate`**<br/>- Hợp nhất 16 Control tin tức → `ArticleListControl`, 6 Control banner → `BannerModuleControl`, 5 Control văn bản → `DocumentModuleControl`... | `MOD-03` → `MOD-10` | 🟢 **P3** |
