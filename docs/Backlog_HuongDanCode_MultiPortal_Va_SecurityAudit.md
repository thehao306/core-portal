# PRODUCT BACKLOG: HƯỚNG DẪN CODE CORE PORTAL, ĐA CỔNG (MULTI-PORTAL) & TÍCH HỢP CLOUDFLARE SECURITY AUDIT SKILL

> **Dự án:** Nền tảng Core Portal Website (`PortalT.sln` — Kiến trúc DNN + Chuẩn ATTT)  
> **Thư mục mã nguồn:** `D:\MyProject\core_PortalWebsite`  
> **Cơ sở dữ liệu:** `10.57.30.16` / `coreportal.cenit.vn`  
> **Quy trình áp dụng:** Tuân thủ nghiêm ngặt Quy trình 8 Bước bắt buộc tại [`AGENTS.md`](file:///c:/Users/K/Downloads/Telegram%20Desktop/e89c8e99-b9c2-4aef-a93f-a883c786d721/T%C3%A0i%20li%E1%BB%87u%20%C4%91%E1%BB%93ng%20b%E1%BB%99%20gi%E1%BA%A5y%20t%E1%BB%9D/AGENTS.md)  
> **Ngày lập Backlog:** 25/10/2026  

---

## 1. Kiến Trúc Tổng Thể Của Backlog (8 Hạng Mục Trọng Tâm)

```mermaid
flowchart TD
    subgraph EpicA["EPIC A: BỘ TÀI LIỆU HƯỚNG DẪN CODE (DEVELOPER HANDBOOK - MỤC 1..5)"]
        BL01["BL-01 (Mục 1): HDSD Code 1 Control Kéo Thả<br/>(BaseControlController, XML, ViewTemplate)"]
        BL02["BL-02 (Mục 2): HDSD Khai Báo Các Page<br/>(Sys_Pages, PortalPageRoute, Skin, RBAC)"]
        BL03["BL-03 (Mục 3): HDSD Khai Báo Portal & Kéo Thả<br/>(Sys_Portals, Visual Builder 3 Modes)"]
        BL04["BL-04 (Mục 4): HDSD Định Nghĩa Table Database<br/>(Schema Multi-Portal, 5 Tầng Quyền, XML Proc)"]
        BL05["BL-05 (Mục 5): HDSD Gán Domain Trỏ Đúng Portal<br/>(Sys_PortalAliases, IIS Binding, PortalContext)"]
    end

    subgraph EpicB["EPIC B: MỞ RỘNG ĐA CỔNG - MULTI-PORTAL ENGINE (MỤC 6..7)"]
        BL06["BL-06 (Mục 6): Xây Dựng Control Cho 1 Hoặc Nhiều Portal<br/>(PortalScopeMode: Current / Selected / AllPortals)"]
        BL07["BL-07 (Mục 7): Điều Chỉnh Post Tin Bài & Nội Dung Đa Portal<br/>(News_News_Portals, Cross-Portal Publishing & Workflow)"]
    end

    subgraph EpicC["EPIC C: KIỂM TOÁN ATTT THEO CLOUDFLARE SKILL (MỤC 8)"]
        BL08["BL-08 (Mục 8): Tích Hợp cloudflare/security-audit-skill<br/>(6 Pha: Recon -> Coverage Ledger -> Hunting -> Adversarial Verify -> Fix)"]
    end

    EpicA --> EpicB --> EpicC
```

---

## 2. Danh Mục Chi Tiết Các Hạng Mục Trong Backlog

### EPIC A: Xây Dựng Bộ Tài Liệu Hướng Dẫn Code Tập Trung (Developer Coding Guide — Hạng mục 1 đến 5)
*Mục tiêu: Đóng gói toàn bộ quy chuẩn lập trình, khai báo trang, khai báo cổng, thiết kế CSDL và định tuyến tên miền thành 01 bộ Cẩm nang Hướng dẫn Code (`docs/HDSD_17_HUONG_DAN_CODE_TOAN_DIEN_CORE_PORTAL.md`) kèm ví dụ code thực tế từ `PortalT.sln` và sơ đồ kiến trúc 300 DPI.*

| Mã Backlog | Hạng mục yêu cầu | Nội dung kỹ thuật & Đầu việc chi tiết | Thành phần mã nguồn / Bảng liên quan | Độ ưu tiên |
| :--- | :--- | :--- | :--- | :---: |
| **BL-01**<br>*(Mục 1)* | **Xây dựng HDSD Cách thực hiện code 1 Control để kéo thả** | 1. Quy trình 6 bước tạo mới một Module/Control chuẩn DNN.<br>2. Thiết kế `ConfigModel` (JSON Serialization an toàn với `TypeNameHandling.None`).<br>3. Kế thừa [`BaseControlController<TConfigModel>`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/BaseControlController.cs), cài đặt `Index` (ChildAction/AJAX), `Config` (GET), `SaveConfig` (POST + `[ValidateAntiForgeryToken]` + `User.IsEditor`).<br>4. Khai báo Whitelist `AllowedTemplates` chống Path Traversal/LFI.<br>5. Tạo Razor Views (`Index.cshtml`, `_Config.cshtml`, các `_ViewTemplate.cshtml` chuẩn Bootstrap responsive).<br>6. Khai báo Descriptor XML trong `Configs/Controls/<ControlName>/ControlSetting.xml` để hiển thị trên Offcanvas Drawer kéo thả. | - `BaseControlController.cs`<br>- `Areas/Controls/Controllers/*`<br>- `Areas/Controls/Models/*`<br>- `Areas/Controls/Views/*`<br>- `Configs/Controls/*.xml`<br>- `Views/Control/_Control.cshtml` | **P0** |
| **BL-02**<br>*(Mục 2)* | **Xây dựng HDSD Cách khai báo các Page** | 1. Cấu trúc cây trang động (DNN Tabs) trong bảng `Sys_Pages` (`PageId`, `ParentId`, `PortalId`, `UrlPath`, `SkinSrc`, `IsVisible`, `ShowInMenu`).<br>2. Cơ chế hoạt động của [`PortalPageRoute.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Routing/PortalPageRoute.cs) (thuật toán *Longest Prefix Match*, bóc tách culture `vi-vn`/`en-us` và tham số `cate`, `slug`, `detail`).<br>3. Cách gán 1 trong 5 Skin Layouts (`HomeLayout`, `TwoColRight`, `TwoColLeft`, `ThreeCol`, `FullWidth`) và khai báo các vùng `Named Panes`.<br>4. Thiết lập SEO & 12 thẻ siêu dữ liệu Dublin Core (DCMI), đồng bộ tự động với `DynamicMenuService` và `BreadcrumbService`.<br>5. Khai báo phân quyền xem/sửa trang trong `Sys_PagePermissions` (`VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` — nguyên tắc *Deny Wins*). | - `PortalPageRoute.cs`<br>- `PortalPageController.cs`<br>- `PagePermissionService.cs`<br>- `DynamicMenuService.cs`<br>- Bảng `Sys_Pages`, `Sys_PagePermissions` | **P0** |
| **BL-03**<br>*(Mục 3)* | **Xây dựng HDSD Cách khai báo các Portal và cách kéo thả Control** | 1. Quy trình khởi tạo Portal mới trong `Sys_Portals` (`PortalId`, `PortalCode`, `PortalName`, `DefaultLanguage`, `DefaultSkin`, `DefaultContainer`, `HomeDirectory`).<br>2. Khởi tạo cấu trúc thư mục vật lý cô lập `/Portals/{PortalId}/` kèm file `web.config` khóa thực thi script.<br>3. Cơ chế nhân bản cây trang chuẩn từ `Sys_PageTemplates` cho Portal mới.<br>4. Hướng dẫn sử dụng **Visual Page Builder** (`_AdminTopBar.cshtml`, `_Pane.cshtml`): chuyển đổi 3 chế độ (*View Mode*, *Edit Mode*, *Layout Mode*), mở Offcanvas Drawer tìm kiếm Control, kéo thả (jQuery UI Sortable) vào từng `PaneName`.<br>5. Cấu hình `ContainerSrc` (`DefaultBox`, `Blank`, `GovAccentBox`) và cờ `DisplayOnAllPages` trong `Sys_PagePanelControls`. | - `PortalSettings.cs`<br>- `Views/Shared/_AdminTopBar.cshtml`<br>- `Views/Shared/_Pane.cshtml`<br>- `Views/Containers/*.cshtml`<br>- Bảng `Sys_Portals`, `Sys_PagePanels`, `Sys_PagePanelControls` | **P0** |
| **BL-04**<br>*(Mục 4)* | **Xây dựng HDSD Các định nghĩa Table Database** | 1. Đặc tả Từ điển Dữ liệu (Data Dictionary) & Sơ đồ ERD cho 4 phân lớp bảng:<br>  - **Lớp 1 (Core Multi-Portal & Page Engine):** `Sys_Portals`, `Sys_PortalAliases`, `Sys_Pages`, `Sys_PagePanels`, `Sys_PagePanelControls`, `Sys_ControlConfigs`, `Sys_PageTemplates`.<br>  - **Lớp 2 (RBAC 5 Tầng & 5 Chốt chặn Governance):** `Sys_Users`, `Sys_Roles`, `Sys_PagePermissions`, `Sys_ControlPermissions`, `Sys_CategoryPermissions`, `Sys_Permissions`, `Sys_ContentRevisions`, `Sys_SecurityAuditLogs`, `Sys_LoginAttempts`.<br>  - **Lớp 3 (Nghiệp vụ Cốt lõi & Đa cổng):** `News_Category`, `News_News`, `TU_Banner`, `TU_Menu_Header`, `VB_VanBan`, `LichCongTac`...<br>  - **Lớp 4 (Tương tác công dân, Chính quyền số NĐ42, AI & Mạng lưới cổng):** Các bảng Giai đoạn 5, 6, 7, 8.<br>2. Quy tắc chuẩn khi tạo bảng mới (bắt buộc có `PortalId`, cột Audit, Soft-Delete) và quy trình khai báo Stored Procedure vào `Configs/Sql/Sys_StoredProcedures.xml`. | - Toàn bộ Schema trên `coreportal.cenit.vn`<br>- `Configs/Sql/Sys_StoredProcedures.xml`<br>- Các hàm `fn_Sys_HasPagePermission`, `fn_Sys_HasCategoryPermission`<br>- Thủ tục `p_Sys_News_SaveWithGate` | **P0** |
| **BL-05**<br>*(Mục 5)* | **Xây dựng HDSD & Hoàn thiện cơ chế Gán Domain để trỏ tới đúng Portal** | 1. **Nâng cấp Code Core:** Cập nhật [`PortalContext.ResolveFromRequest`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Portal/PortalContext.cs#L36-L45) để tra cứu động `Host` / `Authority` (kèm hỗ trợ虚拟 Sub-path hoặc Port) từ bảng `Sys_PortalAliases` JOIN `Sys_Portals` (có bộ nhớ đệm RAM `HttpRuntime.Cache` tự làm tươi) thay vì chỉ trả về `GetDefaultPortal()` (Portal 0) như hiện tại.<br>2. Xử lý Redirect 301 từ Alias phụ (`IsPrimary = 0`) về Domain chính (`IsPrimary = 1`) chuẩn SEO.<br>3. Biên soạn HDSD toàn trình: Khai báo DNS (A/CNAME) → Cấu hình IIS Host Header Binding & SSL/SNI → Khai báo `Sys_PortalAliases` → Kiểm thử phân giải đúng `PortalContext.Current.PortalId`. | - `TSFramework.App/Portal/PortalContext.cs`<br>- Bảng `Sys_PortalAliases`, `Sys_Portals`<br>- Thủ tục `p_Sys_Portal_ResolveByAlias`<br>- Script IIS `setup_iis_portal.ps1` | **P0** |

---

### EPIC B: Xây Dựng Control & Nghiệp Vụ Đăng Tin Bài Áp Dụng Cho 1 Hoặc Nhiều Portal (Multi-Portal Sharing — Hạng mục 6 & 7)
*Mục tiêu: Cho phép một Control hoặc một Tin bài/Thông báo/Văn bản/Banner có thể hoạt động độc lập ở 1 Portal HOẶC chia sẻ/xuất bản đồng thời lên nhiều Portal thành viên trong mạng lưới.*

| Mã Backlog | Hạng mục yêu cầu | Nội dung kỹ thuật & Đầu việc chi tiết | Thành phần mã nguồn / Bảng liên quan | Độ ưu tiên |
| :--- | :--- | :--- | :--- | :---: |
| **BL-06**<br>*(Mục 6)* | **Xây dựng các Control áp dụng cho 1 hoặc nhiều Portal** | 1. **Chuẩn hóa Base Config Model:** Bổ sung cấu hình phạm vi cổng (`PortalScopeMode`) vào lớp cơ sở cấu hình Control (`BasePortalControlConfigModel` hoặc các Model cấu hình `ArticleListConfigModel`, `NotificationConfigModel`, `BannerModuleConfigModel`, `DocumentModuleConfigModel`, `MediaGalleryConfigModel`, `WorkScheduleConfigModel`):<br>  - `0 (CurrentPortal)`: Chỉ lấy dữ liệu của `PortalContext.Current.PortalId`.<br>  - `1 (SelectedPortals)`: Lấy dữ liệu tổng hợp từ danh sách cổng được chọn (`PortalIds = "0,1,2"`).<br>  - `2 (AllPortals)`: Lấy dữ liệu liên thông toàn bộ mạng lưới cổng (`PortalId` bất kỳ).<br>2. **Cập nhật UI Popup `_Config.cshtml`:** Bổ sung bộ chọn chế độ Portal và Multi-select danh sách các Portal (`Sys_Portals`) ngay trong màn hình cấu hình Control.<br>3. **Cập nhật Tầng SQL / Service:** Nâng cấp các Stored Procedure truy vấn dữ liệu của Control nhận tham số `@PortalId` / `@PortalIds` để lọc hoặc gộp dữ liệu chính xác theo cấu hình. | - `BaseControlController.cs`<br>- `Areas/Controls/Models/*ConfigModel.cs`<br>- `Areas/Controls/Views/*/_Config.cshtml`<br>- Các Stored Procedure lấy danh sách tin/thông báo/văn bản/banner | **P0** |
| **BL-07**<br>*(Mục 7)* | **Điều chỉnh Post Tin bài (và nội dung liên quan) áp dụng cho 1 hoặc nhiều Portal** | 1. **Thiết kế Bảng Ánh xạ Đa Cổng (`News_News_Portals`):**<br>  - Lưu quan hệ `1-N` giữa bài viết gốc (`NewsId` trong `News_News`) và các Portal đích (`PortalId`, `TargetCatId`, `ApprovalStatus`, `PublishedDate`, `IsFeaturedOnPortal`, `CreatedBy`).<br>  - Mở rộng tương tự (hoặc dùng bảng ánh xạ chung `Sys_Content_Portals`) cho Thông báo, Văn bản, Banner, Sự kiện nếu cần.<br>2. **Nâng cấp Stored Procedure Lưu & Xuất bản (`p_Sys_News_SaveWithGate` & `p_News_PublishMultiPortal`):**<br>  - Kiểm tra quyền biên tập/xuất bản của User trên từng Portal đích (`fn_Sys_HasCategoryPermission`).<br>  - Cho phép cơ chế: **(a)** Xuất bản thẳng sang các Portal mà User có quyền Publish, hoặc **(b)** Đẩy vào hàng đợi *Chờ duyệt (`PendingApproval`)* tại Portal thành viên nếu User chỉ có quyền gửi bài liên cổng.<br>3. **Nâng cấp Giao diện Quản trị Đăng/Sửa Tin Bài (BackEnd):**<br>  - Bổ sung khối **"Phạm vi xuất bản Portal (Multi-Portal Publishing)"** trên màn hình Soạn thảo tin bài: chọn 1 Portal hiện tại, tích chọn nhiều Portal thành viên, hoặc chọn *"Tất cả Portal"*, kèm chọn Chuyên mục tương ứng ở từng Portal.<br>  - Hiển thị nhãn (Badge) danh sách các Portal mà bài viết đang được đăng tải ngay trên lưới Quản lý Tin bài (`ManageNews`). | - Bảng `News_News`, `News_News_Portals` (Mới)<br>- Thủ tục `p_Sys_News_SaveWithGate`, `p_News_SyncMultiPortal`<br>- `CenIT.CMS.Module.BackEnd` (Controller & View Quản lý Tin bài)<br>- `ArticleListController`, `ArticleViewController` | **P0** |

---

### EPIC C: Đọc & Áp Dụng `cloudflare/security-audit-skill` Vào Source Code (Hạng mục 8)
*Mục tiêu: Tích hợp phương pháp luận kiểm toán bảo mật đa pha của Cloudflare (`https://github.com/cloudflare/security-audit-skill`) vào dự án và thực thi kiểm toán + vá lỗi trực tiếp trên source code `PortalT.sln`.*

| Mã Backlog | Hạng mục yêu cầu | Nội dung kỹ thuật & Đầu việc chi tiết | Thành phần mã nguồn / Công cụ liên quan | Độ ưu tiên |
| :--- | :--- | :--- | :--- | :---: |
| **BL-08.1**<br>*(Mục 8 - P1)* | **Tích hợp bộ Skill `cloudflare/security-audit-skill` vào Workspace** | 1. Tải và cài đặt toàn bộ bộ tài liệu & công cụ kiểm định của `cloudflare/security-audit-skill` vào `.agents/skills/security-audit/` (bao gồm `SKILL.md`, 11 tài liệu chuyên đề tấn công, `report-schema.json`, `validate-coverage-ledger.cjs`, `validate-findings.cjs`). | - `.agents/skills/security-audit/*` | **P0** |
| **BL-08.2**<br>*(Mục 8 - P2)* | **Thực thi Pha 1 & Pha 2: Reconnaissance & Coverage Ledger** | 1. Khởi tạo hồ sơ kiến trúc bảo mật `docs/security-audit/architecture.md` (xác định Trust Boundaries, Entrypoints, Auth/Session, Multi-Portal Data Isolation, File Upload, AI/LLM Connectors).<br>2. Lập sổ cái độ phủ `docs/security-audit/coverage-ledger.json` bao quát toàn bộ các unit trong `TSFramework`, `CenIT.CMS.Module.BackEnd`, `CenIT.CMS.WebApp` và 23 Unified Controls.<br>3. Chạy `node validate-coverage-ledger.cjs` đảm bảo hợp lệ 100%. | - `docs/security-audit/architecture.md`<br>- `docs/security-audit/coverage-ledger.json`<br>- `validate-coverage-ledger.cjs` | **P0** |
| **BL-08.3**<br>*(Mục 8 - P3)* | **Thực thi Pha 3 & Pha 4: Coverage-Led Hunting & Adversarial Validation** | 1. Quét sâu mã nguồn theo các danh mục của Cloudflare Skill:<br>  - `WEB-PROTOCOL-AND-AUTH.md` (Auth bypass, Host Header Poisoning trong `PortalContext`, CSRF, Open Redirect).<br>  - `DATA-ISOLATION-AND-LIFECYCLE.md` (Cross-Portal IDOR / Tenant Isolation giữa các `PortalId` khi xem/sửa/xóa tin bài, cấu hình control, upload file).<br>  - `CLIENT-SIDE.md` (DOM XSS, Stored XSS trong tin bài đa cổng, JSON-LD injection).<br>  - `AI-AND-LLM.md` (Prompt Injection, SSRF hoặc lộ API Key trong các module AI Giai đoạn 7).<br>  - `RESOURCE-EXHAUSTION-AND-AVAILABILITY.md` (ReDoS, Unbounded queries, Cache poisoning).<br>2. Thực hiện *Adversarial Verification* (kiểm chứng đối kháng tìm bằng chứng phản bác để loại bỏ False Positives), xuất `docs/security-audit/findings.json` chuẩn `report-schema.json` và chạy `node validate-findings.cjs`. | - `docs/security-audit/findings.json`<br>- `validate-findings.cjs` | **P0** |
| **BL-08.4**<br>*(Mục 8 - P4)* | **Thực thi Pha 5 & Pha 6: Vá Lỗi Source Code (Remediation) & Xuất Báo Cáo** | 1. Trực tiếp sửa (patch) toàn bộ các lỗ hổng/điểm yếu được xác nhận (`confirmed`) trong source code C#, SQL Stored Procedures và Razor Views.<br>2. Biên dịch lại `PortalT.sln` (Release, 0 lỗi), chạy lại test suite tự động và trình kiểm định `validate-findings.cjs` / `validate-coverage-ledger.cjs`.<br>3. Xuất bộ báo cáo `docs/security-audit/REPORT.md` và `FINDINGS-DETAIL.md`. | - Toàn bộ `PortalT.sln`<br>- `docs/security-audit/REPORT.md`<br>- `docs/security-audit/FINDINGS-DETAIL.md` | **P0** |

---

## 3. Kế Hoạch Kiểm Thử & Nghiệm Thu Theo Quy Trình 8 Bước (`AGENTS.md`)

Mọi hạng mục từ `BL-01` đến `BL-08` khi triển khai đều đi qua 8 bước nghiêm ngặt:
1. **Bước 1 (Làm rõ yêu cầu):** Thống nhất với Người dùng các điểm thiết kế chi tiết trước khi code.
2. **Bước 2 (Code triển khai & Biên soạn HDSD Code):** Viết code C#, SQL, Razor, tích hợp Cloudflare Security Audit Skill và biên soạn tài liệu hướng dẫn code đầy đủ.
3. **Bước 3 (Test UI Responsive):** Kiểm thử giao diện cấu hình Control đa Portal, màn hình Post tin bài đa Portal, Visual Page Builder trên cả PC (1920x1080) và Mobile (375x812).
4. **Bước 4 (Unit Test & Kiểm thử Logic / SQL):** Kiểm thử phân giải Domain -> `PortalId`, truy vấn Control 1/nhiều Portal, đăng bài 1/nhiều Portal, và chạy `validate-coverage-ledger.cjs` + `validate-findings.cjs`.
5. **Bước 5 (Kiểm thử An Toàn Thông Tin - ATTT):** Kiểm thử Host Header Injection khi phân giải Domain, Cross-Portal IDOR (Tenant Isolation), CSRF, XSS, SQLi theo chuẩn Cloudflare Security Audit Skill.
6. **Bước 6 (Vòng lặp sửa lỗi - Fix Loop):** Sửa lỗi và Re-test đến khi Pass 100%.
7. **Bước 7 (Sinh hình ảnh 300 DPI & Xuất HDSD):** Sinh sơ đồ kiến trúc 300 DPI vào `docs/images/` và xuất file hướng dẫn code tổng hợp vào `docs/`.
8. **Bước 8 (Cập nhật tiến độ & Đồng bộ GitHub):** Cập nhật `noidungdaxuly.md`, `docs/task.md`, commit và `git push origin main`.
