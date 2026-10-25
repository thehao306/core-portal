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
- [x] **[MOD-10]** Chuẩn hóa nhóm Control Tiện ích & Tương tác (`HTMLControl`, `NavigationControl`, `VisitorStatsControl`, `SurveyControl`, `Contact/FAQ`).

## 🔵 Giai đoạn 4: Dynamic Menu & Breadcrumb Service (`P4`) - (✅ ĐÃ HOÀN THÀNH 100%)
- [x] **[NAV-01..03]** Xây dựng `DynamicMenuService` (Đa cấp, đa vị trí, tự động đồng bộ theo cây `Sys_Pages` và phân quyền hiển thị).
- [x] **[NAV-04..05]** Xây dựng `BreadcrumbService` & Cấu trúc SEO Schema.org BreadcrumbList.

---

# 🚀 PHẦN 2: CÁC CHỨC NĂNG NGHIỆP VỤ BỔ SUNG (THỰC HIỆN SAU KHI XONG CORE)

## 🟣 Giai đoạn 5: Tiện Ích Tương Tác Công Dân & Dynamic Form Builder (`F1`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[E7-01]** Quản trị & Module Hiển thị Danh bạ điện tử / Sơ đồ tổ chức phân cấp (`UC 15, UC 39, UC 104`).
- [x] **[E7-02]** Quản trị & Module Hiển thị Lịch tiếp công dân định kỳ của Lãnh đạo (`UC 49, UC 108`).
- [x] **[E7-03]** Phân hệ Lấy ý kiến Dự thảo Văn bản quy phạm & tiếp nhận góp ý từng điều khoản (`UC 66, UC 95`).
- [x] **[E7-04]** Phân hệ Đối thoại trực tuyến với Lãnh đạo & Khách mời giao lưu (`UC 42, UC 43, UC 44, UC 113, UC 114`).
- [x] **[E7-05]** Quản trị & Trình phát Thư viện Audio / Podcast bản tin số địa phương (`UC 34, UC 99`).
- [x] **[E7-06]** Quản trị Dòng sự kiện nổi bật (Timeline Events gom nhóm bài viết) (`UC 45, UC 106`).
- [x] **[E7-07]** Tích hợp Nhắn tin SMS Brandname chỉ đạo điều hành khẩn cấp (`UC 41`).
- [x] **[E7-08]** Nâng cấp Dynamic Form Builder tạo biểu mẫu khảo sát tùy biến trường dữ liệu (`UC 7, UC 103`).
- [x] **[E7-09]** Quản trị Khách hàng, Đối tác liên kết và mạng lưới đơn vị (`UC 40, UC 105`).

## 🟤 Giai đoạn 6: Phân Hệ Chuyên Ngành Chính Quyền Số (Nghị Định 42) (`F2`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[E8-01]** Quản trị & Module Hiển thị Công khai Ngân sách nhà nước (chuẩn Bộ Tài chính, xuất XML) (`UC 50, UC 51, UC 92`).
- [x] **[E8-02]** Quản trị & Tra cứu Bản đồ quy hoạch số hóa (GIS/WebMap, tệp bản vẽ CAD/PDF) (`UC 52, UC 109`).
- [x] **[E8-03]** CSDL Doanh nghiệp địa phương & Import danh mục từ Excel (`UC 53, UC 110`).
- [x] **[E8-04]** Quản lý Đề án, Dự án Đầu tư công, tiến độ giải ngân & Import Excel (`UC 54, UC 111`).
- [x] **[E8-05]** Quản lý Đề tài Khoa học Công nghệ & Ứng dụng thực tế (`UC 55, UC 56, UC 57`).
- [x] **[E8-06]** CSDL Hướng dẫn Thủ tục hành chính & Dịch vụ công trực tuyến (`UC 58, UC 59, UC 60, UC 101`).
- [x] **[E8-07]** Quản trị Ấn phẩm Công báo & Trình đọc lật trang Flipbook PDF Viewer (`UC 67, UC 68, UC 96`).

## ⚪ Giai đoạn 7: Hệ Sinh Thái Trí Tuệ Nhân Tạo (AI) & Thông Minh Hóa Portal (`F3`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[E9-01]** Trung tâm Cấu hình Tham số AI đa nền tảng (Gemini / OpenAI / FPT AI / Vbee) (`UC 8, UC 116`).
- [x] **[E9-02]** Chuyển văn bản thành giọng đọc tự động (Text-to-Speech) tin bài & văn bản (`UC 19.8, UC 66.6, UC 76.7, UC 95.8, UC 117`).
- [x] **[E9-03]** Chuyển file ghi âm thành văn bản bài viết (Speech-to-Text) (`UC 118`).
- [x] **[E9-04]** Kiểm tra chính tả & ngữ pháp tiếng Việt tự động trên trình soạn thảo (`UC 119`).
- [x] **[E9-05]** Rà soát & Cảnh báo nội dung nhạy cảm, tiêu cực vi phạm chính sách (`UC 120`).
- [x] **[E9-06]** Tự động Gợi ý Từ khóa và Thẻ Tag chuẩn SEO (Auto Tagging) (`UC 121`).
- [x] **[E9-07]** Tự động Tóm tắt nội dung bài viết (Auto Summarization tạo Sapo) (`UC 122`).
- [x] **[E9-08]** Bóc tách dữ liệu PDF văn bản & Công báo tự động (OCR Doc Intelligence) (`UC 61.4, UC 68.4`).
- [x] **[E9-09]** Trợ lý ảo AI (Chatbot thông minh) tiếp nhận văn bản & giọng nói trả lời công dân (`UC 123`).

## 🟡 Giai đoạn 8: Mạng Lưới Cổng Thành Viên, Ký Số Token, Tạp Chí Số & Nhuận Bút (F4) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[E10-01]** Quản trị Bài viết dạng Tạp chí điện tử (Emagazine / Long-form visual storytelling) (`UC 20, UC 21`).
- [x] **[E10-02]** Tự động tổng hợp & Đồng bộ tin bài từ mạng lưới Cổng thành viên (`UC 23, UC 94, UC 100`).
- [x] **[E10-03]** Dashboard Báo cáo thống kê toàn mạng lưới cổng thành viên (`UC 24, UC 25`).
- [x] **[E10-04]** Quản lý Định ngạch & Quy trình Duyệt chi Nhuận bút nhiều cấp (`UC 28, UC 29, UC 30, UC 31`).
- [x] **[E10-05]** Tích hợp Ký số Điện tử USB Token / SmartCA xác thực trước xuất bản (`UC 19.7`).
- [x] **[E10-06]** Tự động Crawl RSS Feed 2.0 theo lịch ngầm định kỳ hàng ngày (`UC 9`).
- [x] **[E10-07]** Sơ đồ Cổng Trực quan tương tác đa cấp cho khách truy cập (`UC 112`).


## 🟢 Giai đoạn 9: Đồng Bộ Menu BackEnd, Tạo Tài Khoản Admin & Phân Quyền Vai Trò RBAC (`F5`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[NAV-06]** Khởi tạo tài khoản Quản trị Hệ Thống `admin` (mật khẩu PBKDF2 `Cntt@1234`, gán `ModuleId = 1`, liên kết `Administrator` + `PortalAdmin`).
- [x] **[NAV-07]** Cấp quyền quản trị toàn diện cho tài khoản `trildm.kha` (gán liên kết `Administrator` + `PortalAdmin`).
- [x] **[NAV-08]** Chuẩn hóa 5 nhóm vai trò `Sys_Roles`: `Administrator` (RoleId 1), `PortalAdmin`, `BanBienTap`, `PhongVien`, `ChuyenVien`.
- [x] **[NAV-09]** Đăng ký 23 Functions trong phân vùng `Controls` vào `Sys_Functions` và sinh 115 FunctionActions chuẩn (View, Index, Add, Edit, Delete).
- [x] **[NAV-10]** Gán phân quyền 115 FunctionActions trong `Sys_Permissions` cho 2 nhóm quyền `Administrator` và `PortalAdmin`.
- [x] **[NAV-11]** Thiết lập 4 Nhóm Menu Cấp 1 trên Sidebar BackEnd: *Chính quyền số (NĐ 42)*, *Tiện ích Công dân*, *Trí tuệ Nhân tạo (AI)*, *Mạng lưới Cổng & Xuất bản*.
- [x] **[NAV-12]** Tạo lập và ánh xạ 27 Menu con Cấp 2 tương ứng 27 module nghiệp vụ đã hoàn thành, liên kết đúng `FunctionActionId` (Action 'View').
- [x] **[NAV-13]** Tinh chỉnh 22 Control Controllers (`return ControllerContext.IsChildAction ? PartialView(...) : View(...)`) và kế thừa `BaseControlController<T>` bảo đảm nạp khung BackEnd layout mượt mà từ Sidebar.
- [x] **[NAV-14]** Đo kiểm tự động Obscura CDP: 12/12 tiêu chí PASS (100%), 0 tràn layout ngang, 0 broken images, hỗ trợ chuẩn Desktop & Mobile.
- [x] **[NAV-15]** Biên soạn tài liệu chi tiết `docs/HDSD_13_PHAN_QUYEN_VA_MENU_HE_THONG.md` và xuất 10 ảnh kiểm chứng 300 DPI vào `docs/images/menu_roles/`.


## 🔵 Giai Đoạn 10: Chuẩn Hóa Cấu Trúc, Bố Cục & Yêu Cầu Kỹ Thuật Theo TT 22/2023/TT-BTTTT & TT 61/2026/TT-BKHCN (`F6`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[COMPL-01]** Thanh công cụ Tiếp cận người khuyết tật (Accessibility Toolbar: A-, A, A+, High Contrast / Dark Mode, Web Speech API Text-to-Speech) chuẩn WCAG 2.1 AA (`_Header.cshtml`).
- [x] **[COMPL-02]** Hộp tìm kiếm nhanh toàn văn Header `/tim-kiem?q=...` thân thiện SEO và bảo vệ XSS (`_Header.cshtml`).
- [x] **[COMPL-03]** Chân trang pháp lý chuẩn hóa (Cơ quan chủ quản, Người chịu trách nhiệm, Giấy phép 68/GP-TTĐT do Cục PTTH&TTĐT cấp ngày 15/01/2024, Thời gian cập nhật lần cuối) (`_Footer.cshtml`).
- [x] **[COMPL-04]** Tích hợp Giám sát trực tuyến EMC (Mã script tracking trong `<head>` và Huy hiệu EMC trạng thái trực tuyến pulsing badge tại Footer) theo Điều 4 Khoản 4 (`_Default.cshtml`, `_Footer.cshtml`).
- [x] **[COMPL-05]** Mô hình Hub-and-Spoke điều hướng 2 chiều mạng lưới Cổng thành viên theo Điểm g Khoản 7 Điều 4 (`_Footer.cshtml`).
- [x] **[COMPL-06]** Khai báo 12 thẻ Siêu dữ liệu chuẩn Dublin Core (DCMI) trong thẻ `<head>` theo Phụ lục IV (`_Default.cshtml`).
- [x] **[COMPL-07]** CSS tập trung hóa tại SECTION 9 của `portal-frontend-unified.css`.
- [x] **[COMPL-08]** Kiểm thử tự động Obscura CDP: 100% PASS trên cả Desktop (1920x1080) và Mobile (375x812, 0 tràn ngang).
- [x] **[COMPL-09]** Biên soạn `docs/HDSD_15_CHUAN_HOA_BO_CUC_YEU_CAU_KY_THUAT_TT22.md`, Báo cáo nghiệm thu `docs/BaoCao_NghiemThu_ChuanHoa_BoCuc_TT22_BKHCN.md` và xuất 5 ảnh kiểm chứng + Sơ đồ kiến trúc 300 DPI tại `docs/images/compliance_tt22/`.


## 🟣 Giai Đoạn 11: Chuẩn Hóa Font Chữ Toàn Site & Xử Lý Avatar Header BackEnd (`F7`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[FONT-01]** Chuẩn hóa toàn bộ phông chữ FrontEnd về Roboto Sans-serif tiếng Việt sắc nét, triệt tiêu font có chân serif / Times New Roman (`portal-frontend-unified.css`).
- [x] **[FONT-02]** Nạp Google Fonts Roboto (`subset=vietnamese`) và font cục bộ dự phòng offline `minify-font.css` trong cả `_Layout.cshtml` (BackEnd) và `_Default.cshtml` (FrontEnd).
- [x] **[FONT-03]** Chuẩn hóa Typography toàn cục cho toàn bộ phân hệ quản trị BackEnd (`portal-backend-unified.css`).
- [x] **[FONT-04]** Khắc phục lỗi bảng mã (mojibake) tên hiển thị `FullName` tài khoản `admin` (UserId 72) trong CSDL `Sys_Users`.
- [x] **[AVATAR-01]** Bổ sung xử lý đường dẫn avatar linh hoạt và an toàn trong `AppMemberShipProvider.cs` (`IssueAuthCookie`), triệt tiêu lỗi HTTP 404 gãy ảnh avatar.
- [x] **[AVATAR-02]** Cập nhật thẻ `<img>` avatar Header BackEnd Desktop & Mobile với fallback an toàn và sự kiện `onerror` nội bộ (`_Header.cshtml`).
- [x] **[AVATAR-03]** Đo kiểm tự động Obscura CDP: 100% PASS trên tất cả kịch bản (FrontEnd Desktop, FrontEnd Mobile, Login, BackEnd Header Admin, BackEnd Header trildm.kha, BackEnd Mobile Header).
- [x] **[DOC-01]** Biên soạn `docs/HDSD_16_CHUAN_HOA_FONT_CHU_VA_XU_LY_AVATAR_HEADER.md`, Báo cáo nghiệm thu `docs/BaoCao_NghiemThu_ChuanHoa_Font_Va_Avatar_Header.md`, xuất 7 ảnh minh chứng và sơ đồ kiến trúc 300 DPI tại `docs/images/font_avatar_fix/`.


## 🟢 Giai Đoạn 12: Cẩm Nang Hướng Dẫn Code Toàn Diện (`HDSD_17`), Đa Cổng (`Multi-Portal`) & Tích Hợp `cloudflare/security-audit-skill` (`F8`) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
- [x] **[BL-01]** Xây dựng HDSD Cách thực hiện code 1 Control để kéo thả chuẩn DNN (`BaseControlController<T>`, `IMultiPortalControlConfig`, `AllowedTemplates`, `ControlSetting.xml`).
- [x] **[BL-02]** Xây dựng HDSD Cách khai báo các Page (`Sys_Pages`, `PortalPageRoute`, 5 Skin Layouts, SEO/DCMI, `Sys_PagePermissions` *Deny Wins*).
- [x] **[BL-03]** Xây dựng HDSD Cách khai báo các Portal (`Sys_Portals`, `/Portals/{PortalId}/`) và kéo thả Control trên Visual Page Builder 3 chế độ.
- [x] **[BL-04]** Xây dựng HDSD Các định nghĩa Table Database (4 phân lớp CSDL `coreportal.cenit.vn` & `Sys_StoredProcedures.xml`).
- [x] **[BL-05]** Nâng cấp `PortalContext.ResolveFromRequest` (tra cứu `Sys_PortalAliases` + Cache RAM + Regex chống Host Header Injection) & HDSD gán Domain trỏ tới đúng Portal.
- [x] **[BL-06]** Xây dựng các Control áp dụng cho 1 hoặc nhiều Portal (`IMultiPortalControlConfig`, `_PortalScopeConfig.cshtml`, `p_FrontEnd_GetNews_MultiPortal`).
- [x] **[BL-07]** Điều chỉnh Post Tin bài và nội dung liên quan áp dụng cho 1 hoặc nhiều Portal (`News_News_Portals`, `Sys_Content_Portals`, `MultiPortalPublishController`, `_MultiPortalPublishWidget.cshtml`).
- [x] **[BL-08]** Tích hợp `cloudflare/security-audit-skill` vào `.agents/skills/security-audit/`, thực thi đủ 6 Pha kiểm toán (`PASS: 12 coverage units valid`, `PASS: 11 findings valid`) và vá trực tiếp 7 lỗ hổng `confirmed` trên 10 Controllers.
- [x] **[DOC-17]** Biên soạn `docs/HDSD_17_HUONG_DAN_CODE_TOAN_DIEN_CORE_PORTAL.md`, `docs/Backlog_HuongDanCode_MultiPortal_Va_SecurityAudit.md`, `docs/BaoCao_NghiemThu_HuongDanCode_MultiPortal_Va_SecurityAudit.md` và xuất 5 sơ đồ 300 DPI vào `docs/images/dev_guide/`.
