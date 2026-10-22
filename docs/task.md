# Checklist Tiến Độ Xây Dựng Core Portal & Đảm Bảo ATTT

## 🔴 Giai đoạn 0: Vá lỗi ATTT khẩn cấp & Dọn dẹp Core (`P0`)
- [x] **[SEC-01]** Gỡ `[AllowAnonymous]` ở cấp Class trên các Control (`CenIT.CMS.Controls.*`), bắt buộc kiểm tra quyền sửa trên hàm `Config` (GET/POST).
- [x] **[SEC-02]** Chặn lỗi IDOR / Bypass quyền Trang khi gọi trực tiếp Child Action / AJAX của Control.
- [x] **[SEC-03 / PERM-01]** Vá lỗi leo thang đặc quyền `Roles.Any(role.Contains)` và bỏ fix cứng `UserCanEditPage` trong [`AppPrincipal.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Principals/AppPrincipal.cs#L34-L46) & [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L86).
- [x] **[SEC-04]** Vá lỗi Path Traversal & XPath Injection gây xóa file tùy ý trong [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs).
- [x] **[SEC-05]** Xóa `.cshtml`, `.js` khỏi `ExtensionSkin` trong [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L73) (chống RCE qua upload giao diện).
- [x] **[SEC-06]** Xây dựng `SafeFileValidator` (kiểm tra đuôi chính xác + Magic Bytes + khóa thực thi script bằng `web.config` trong `/Contents/` và `/Portals/`).
- [x] **[SEC-07]** Bổ sung `[ValidateAntiForgeryToken]` cho các hàm POST đang thiếu trong [`PageController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs) và [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs).
- [x] **[SEC-08]** Vá lỗi XXE (`XmlResolver = null`, `DtdProcessing.Prohibit`) và cố định `TypeNameHandling.None` cho JSON Deserialization.
- [x] **[SEC-09]** Tích hợp bộ lọc chống Stored XSS cho nội dung HTML, bình luận, góp ý và khóa bảo mật `StyleDungChung`/`ScriptHeader`.
- [x] **[SEC-10]** Chống Brute-Force Login qua Cache/DB theo `(IPAddress, UserName)` trong [`AccountController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs) và bật lại khóa IP trong [`Global.asax.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Global.asax.cs).
- [x] **[SEC-11]** Gia cố [`Web.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config): hạ `maxAllowedContentLength` mặc định chống DoS, nâng `machineKey` lên `HMACSHA256`, bỏ `Access-Control-Allow-Origin: *`, bật `httpOnlyCookies="true"`.
- [x] **[SQL-01..04]** Xóa 10 bảng `DSVH_*`/`INNO_*`, 4 bảng Backup, 36 thủ tục dự án cũ và 111 object rác bị gãy trong SQL Server.
- [x] **[MOD-01..02]** Xóa 4 thư mục Control chết (ngoài `.sln`) và tách bỏ các Control/Controller `DiSanVanHoa`, `TinTaiChinh`, `DangKyThamQuan`, `DangKyDuAn`.

## 🟠 Giai đoạn 1: Nâng cấp SQL Portal & Core Engine (`P1`)
- [x] **[SQL-05..10]** Tạo các bảng mới: `Sys_Portals`, `Sys_PortalAliases`, `Sys_PagePermissions`, `Sys_ControlPermissions`, `Sys_PageTemplates`, `Sys_SecurityAuditLogs`, `Sys_LoginAttempts`.
- [x] **[SQL-11..14]** `ALTER TABLE` mở rộng cột cho `Sys_Pages` (cây trang, URL động, Skin, SEO), `Sys_PagePanels` (`PaneName`), `Sys_PagePanelControls` (`ControlTitle`, `ContainerSrc`, `ViewTemplate`, `DisplayOnAllPages`) và thêm `PortalId` cho các bảng nghiệp vụ.
- [x] **[SQL-15..18]** Cập nhật Table Type `Controls`, các thủ tục `p_Sys_Page_*`, `p_Sys_ControlConfig_Save` và rà soát chống SQL Injection bậc 2 ở các proc tìm kiếm/sắp xếp.
- [x] **[CORE-01..03]** Mở rộng `ControlSettingModel`, xây dựng `PortalContext` và lớp cơ sở `BaseControlController<T>` (lưu cấu hình thẳng xuống DB, bỏ lưu tạm trong `Session`).
- [x] **[CORE-04..05]** Nâng cấp `AppController` và `PageController` (Quản lý trang dạng cây TreeView, phân quyền trang/module, nhân bản trang từ Template).
- [x] **[PERM-02..06]** Xây dựng kiến trúc **Phân quyền 5 tầng chuẩn DNN**:
  - Tầng 1: Tách `SuperUser (Host)` vs `Portal Admin` + hỗ trợ Pseudo-Roles (`All Users`, `Authenticated Users`, `Unauthenticated Users`).
  - Tầng 2: Ma trận quyền cấp Trang (`Sys_PagePermissions`: `VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` với quy tắc `Deny Wins` + kế thừa từ Trang cha).
  - Tầng 3: Ma trận quyền cấp Module/Control (`Sys_ControlPermissions`: `VIEW`, `CONFIG`, `EDIT_CONTENT` + kế thừa từ Trang).
  - Tầng 4: Mở rộng `EnumActionType` (`Approve`, `Publish`, `Permission`, `Export`) và Cache RAM cho `SQLServerProcedureAuthority` (bỏ gọi SQL trên mỗi request).
  - Tầng 5: Phân quyền đến từng Chuyên mục & Quy trình biên tập (`Sys_CategoryPermissions`: Phóng viên → Biên tập viên → Duyệt/Xuất bản).
- [x] **[GOV-01..05]** Thiết lập **5 Chốt Chặn Kiểm Soát Nội Dung Chặt Chẽ (Defense-in-Depth Governance)**:
  - **`[GOV-01]` Chốt chặn ở tầng SQL Server:** Hàm `fn_Sys_HasCategoryPermission` & `fn_Sys_HasPagePermission` kiểm tra quyền ngay trong Stored Procedure (nếu code C# quên kiểm tra, SQL vẫn chặn đứng và trả lỗi `-403`).
  - **`[GOV-02]` Máy trạng thái xuất bản cứng (Workflow State Machine):** Khoá cứng bài đã `Published` (không cho phép sửa đè trực tiếp lên bài đang đăng; muốn sửa phải qua Bản sửa đổi chờ duyệt lại hoặc Hạ bài trước).
  - **`[GOV-03]` Chống Mass Assignment / Over-Posting:** Tách bạch InputModel giữa người soạn bài và người duyệt bài.
  - **`[GOV-04]` Lịch sử phiên bản & Khôi phục 1-Click (`Sys_ContentRevisions`):** Tự động lưu Snapshot trước/sau mỗi lần sửa Tin bài, Văn bản, HTML, Bố cục trang kèm màn hình so sánh Diff và nút Rollback.
  - **`[GOV-05]` Thùng rác 2 cấp (Soft-Delete & Trash Bin):** Biên tập viên chỉ được xóa mềm vào Thùng rác (kèm lý do); chỉ Admin mới được khôi phục hoặc xóa vĩnh viễn.

## 🟡 Giai đoạn 2: Dynamic Page Router, Skin/Container & Visual Page Builder (`P2`)
- [x] **[UI-01..03]** Xây dựng `PortalPageRoute` & `PortalPageController` thay thế ~500 dòng route cứng trong [`RouteConfig.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs) và bỏ `DefaultPanels` fix cứng.
- [x] **[UI-04..06]** Bỏ `_PageLayout.cshtml` cứng; tạo 5 Layout chuẩn (`HomeLayout`, `TwoColRight`, `TwoColLeft`, `ThreeCol`, `FullWidth`) và 3 Container (`DefaultBox`, `Blank`, `GovAccentBox`).
- [x] **[UI-07..08]** Nâng cấp thanh công cụ kéo thả trực quan thành Top Admin Bar + Offcanvas Drawer với 3 chế độ: *View Mode*, *Edit Mode*, *Layout Mode*.

## 🟢 Giai đoạn 3: Hợp nhất & Chuẩn hóa hệ thống Module / Control (`P3`) - (✅ ĐÃ HOÀN THÀNH 100%)
- [x] **[MOD-03]** Hợp nhất 13 Control tin tức thành **`ArticleListControl`** (7 `ViewTemplate`: `FeaturedLeftListRight`, `FeaturedTopListBottom`, `GridCards`, `HorizontalSlide`, `MultiCatTabs`, `MarqueeTicker`, `SimpleList`).
- [x] **[MOD-04]** Hợp nhất 3 Control thông báo thành **`NotificationControl`** (3 `ViewTemplate`: `StandardList`, `AutoSlide`, `MarqueeTicker`).
- [x] **[MOD-05]** Xây dựng **`ArticleViewControl`** (Tự động nhận diện 3 chế độ: `Detail`, `Category`, `Search`).
- [x] **[MOD-06]** Hợp nhất 5 Control Banner/Slide thành **`BannerModuleControl`** (4 `ViewTemplate`: `Single`, `AutoSlide`, `Carousel`, `TableGrid`).
- [x] **[MOD-07]** Xây dựng **`MediaGalleryControl`** (Thư viện Ảnh `PhotoGrid` & Video `VideoPlayer`).
- [x] **[MOD-08]** Hợp nhất 5 Control Văn bản thành **`DocumentModuleControl`** (3 `ViewTemplate`: `NewestList`, `TabsByOrg`, `SearchFilter`).
- [x] **[MOD-09]** Đóng gói **`WorkScheduleControl`** (Lịch công tác lãnh đạo: `TodayWidget` & `WeeklyTable`).
- [ ] **[MOD-10]** Chuẩn hóa nhóm Control Tiện ích & Tương tác (`HTMLControl`, `NavigationControl`, `VisitorStatsControl`, `SurveyControl`, `Contact/FAQ`).

## 🔵 Giai đoạn 4: Dynamic Menu & Breadcrumb Service (`P4`)
- [ ] **[NAV-01..03]** Xây dựng `DynamicMenuService` (Đa cấp, đa vị trí, tự động đồng bộ theo cây `Sys_Pages` và phân quyền hiển thị).
- [ ] **[NAV-04..05]** Xây dựng `BreadcrumbService` & Cấu trúc SEO Schema.org BreadcrumbList.
