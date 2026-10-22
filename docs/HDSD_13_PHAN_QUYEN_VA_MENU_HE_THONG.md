# HƯỚNG DẪN SỬ DỤNG VÀ QUẢN TRỊ: HỆ THỐNG MENU VÀ PHÂN QUYỀN VAI TRÒ (RBAC)

> **Dự án:** Core Portal Website (DNN Architecture) - CenIT Portal Solution  
> **Tài liệu:** Hướng dẫn cấu hình Menu Quản trị & Ma trận Phân quyền Vai trò  
> **Mã tài liệu:** `docs/HDSD_13_PHAN_QUYEN_VA_MENU_HE_THONG.md`  
> **Phiên bản:** 1.0 - Ngày ban hành: 23/10/2026  
> **Tác giả:** Đội ngũ Kỹ thuật & ATTT Core Portal  

---

## 1. TỔNG QUAN HỆ THỐNG MENU & PHÂN QUYỀN

Hệ thống quản trị BackEnd của Core Portal Website vận hành theo mô hình **Kiểm soát truy cập dựa trên vai trò (Role-Based Access Control - RBAC)** kết hợp **Phân quyền đa cấp (Hierarchical Permission Matrix)**.

Toàn bộ các tính năng, module nghiệp vụ đã hoàn thiện theo lộ trình `docs/task.md` (bao gồm Nghị định 42/2022/NĐ-CP, Tiện ích Công dân số, Bộ công cụ AI, Mạng lưới Cổng liên thông & Xuất bản đa phương tiện) đã được đồng bộ toàn diện lên hệ thống Menu BackEnd và phân quyền bảo mật chặt chẽ.

```mermaid
graph TD
    User["Tài khoản Quản trị<br/>(admin / trildm.kha)"] --> UserRole["Sys_UserRoles<br/>(Gán nhóm quyền)"]
    UserRole --> Roles["Sys_Roles<br/>(Administrator / PortalAdmin / ...)"]
    Roles --> Permissions["Sys_Permissions<br/>(Bảng ánh xạ quyền)"]
    Permissions --> FunctionActions["Sys_FunctionActions<br/>(View, Index, Add, Edit, Delete)"]
    FunctionActions --> Functions["Sys_Functions<br/>(BudgetModule, AIAdminModule, ...)"]
    FunctionActions --> Menus["Sys_Menus<br/>(Sidebar Admin Navigation)"]
    Menus --> UI["Giao diện BackEnd Admin<br/>(Desktop & Mobile Responsive)"]
```

---

## 2. DANH SÁCH TÀI KHOẢN QUẢN TRỊ HỆ THỐNG

| STT | Tên đăng nhập | Họ và tên | Email | Vai trò chính | Mật khẩu mặc định | Cơ chế mã hóa | Trạng thái |
|:---:|:---|:---|:---|:---|:---|:---|:---:|
| 1 | `admin` | Quản trị Hệ Thống | admin@coreportal.cenit.vn | Administrator, PortalAdmin | `Cntt@1234` | PBKDF2 (HMAC-SHA256, Salt 16B, 10.000 vòng) | Hoạt động |
| 2 | `trildm.kha` | Quản trị Cấp cao (Kha) | trildm.kha@coreportal.cenit.vn | Administrator, PortalAdmin | `Cntt@1234` | PBKDF2 (HMAC-SHA256, Salt 16B, 10.000 vòng) | Hoạt động |

> [!IMPORTANT]
> - Cả 2 tài khoản đều được gán `ModuleId = 1` (khu vực BackEnd) và kích hoạt đầy đủ 2 vai trò đặc quyền cao nhất: **Administrator** (toàn quyền can thiệp hệ thống) và **PortalAdmin** (toàn quyền quản trị cổng và module).
> - Ảnh đại diện (Avatar) của cả 2 tài khoản đã được chuẩn hóa liên kết vật lý tại `/Contents/imgs/avatars/{UserId}/avatar.png` nhằm ngăn chặn triệt để hiện tượng gãy link ảnh (Broken Image).

---

## 3. MA TRẬN 5 NHÓM VAI TRÒ CHUẨN HÓA (SYS_ROLES)

Hệ thống thiết lập 5 nhóm vai trò phân định rõ ràng quyền hạn và phạm vi tác nghiệp theo mô hình Ban biên tập báo điện tử và Cổng thông tin Chính phủ:

| Mã Role | Tên vai trò (Sys_Roles) | Diễn giải nghiệp vụ | Phạm vi phân quyền | Cờ hệ thống |
|:---:|:---|:---|:---|:---:|
| 1 | **Administrator** | Quản trị toàn hệ thống (Super Admin) | Toàn quyền cấu hình hệ thống, quản trị người dùng, vai trò, bảo mật, nhật ký | `IsSystemRole = 1` |
| 15 | **PortalAdmin** | Quản trị Cổng Thông tin điện tử | Toàn quyền vận hành nội dung, chuyên mục, module NĐ 42, AI, Mạng lưới Cổng | `IsSystemRole = 0` |
| 16 | **BanBienTap** | Ban biên tập / Tổng biên tập | Duyệt bài viết, duyệt chi trả nhuận bút, duyệt ý kiến phản ánh, ký số công văn | `IsSystemRole = 0` |
| 17 | **PhongVien** | Phóng viên, Biên tập viên, CTV | Tạo mới, chỉnh sửa bản thảo bài viết, xem thống kê nhuận bút cá nhân | `IsSystemRole = 0` |
| 18 | **ChuyenVien** | Chuyên viên nghiệp vụ chuyên trách | Vận hành số liệu chuyên ngành (Ngân sách, GIS quy hoạch, Doanh nghiệp, DVC) | `IsSystemRole = 0` |

---

## 4. CẤU TRÚC 4 NHÓM MENU CHUYÊN ĐỀ MỚI TRÊN SIDEBAR

Toàn bộ 27 tính năng nghiệp vụ hoàn thành theo `task.md` được sắp xếp khoa học vào 4 Nhóm Menu Cấp 1 trên Sidebar:

```mermaid
mindmap
  root((Menu BackEnd Core Portal))
    Chính quyền số NĐ 42
      Công khai ngân sách
      Bản đồ quy hoạch đô thị GIS
      CSDL Doanh nghiệp địa phương
      Đề án & Dự án đầu tư công
      Đề tài Khoa học & Công nghệ
      Thủ tục hành chính & DVC trực tuyến
      Ấn phẩm Công báo & Flipbook
    Tiện ích Công dân
      Danh bạ & Sơ đồ tổ chức
      Lịch tiếp công dân lãnh đạo
      Lấy ý kiến Dự thảo văn bản
      Đối thoại trực tuyến
      Thư viện Audio & Podcast
      Dòng sự kiện nổi bật Timeline
      Biểu mẫu khảo sát Form Builder
      Khách hàng & Đối tác liên kết
      Phát thanh khẩn cấp SMS Brandname
    Trí tuệ Nhân tạo AI
      Cấu hình Tham số AI Provider
      Trợ lý Biên tập & Rà soát nội dung
      Trợ lý ảo Chatbot công dân
      Bóc tách tài liệu OCR Doc Intelligence
    Mạng lưới Cổng & Xuất bản
      Mạng lưới Cổng thành viên & Sync
      Dashboard Báo cáo Toàn mạng lưới
      Tạp chí điện tử Emagazine
      Quản lý & Duyệt chi Nhuận bút
      Ký số Điện tử USB Token / SmartCA
      Thu thập tin tự động RSS 2.0
      Sơ đồ Cổng Trực quan Sitemap
```

### 4.1. Nhóm 1: Chính quyền số (NĐ 42) — Vị trí 6
*Icon:* `fas fa-landmark`  
*Mục đích:* Đáp ứng đầy đủ quy định tại Nghị định số 42/2022/NĐ-CP về cung cấp thông tin và dịch vụ công trực tuyến của cơ quan nhà nước trên môi trường mạng.

| STT | Tên Menu con | Đường dẫn (Link) | Icon đại diện | FunctionName |
|:---:|:---|:---|:---|:---|
| 1 | Công khai ngân sách | `/Controls/BudgetModule` | `fas fa-file-invoice-dollar` | `BudgetModule` |
| 2 | Bản đồ quy hoạch đô thị (GIS) | `/Controls/PlanningModule` | `fas fa-map-marked-alt` | `PlanningModule` |
| 3 | CSDL Doanh nghiệp địa phương | `/Controls/EnterpriseModule` | `fas fa-building` | `EnterpriseModule` |
| 4 | Đề án & Dự án đầu tư công | `/Controls/PublicProjectModule` | `fas fa-hard-hat` | `PublicProjectModule` |
| 5 | Đề tài Khoa học & Công nghệ | `/Controls/ScienceTopicModule` | `fas fa-flask` | `ScienceTopicModule` |
| 6 | Thủ tục hành chính & DVC trực tuyến | `/Controls/AdminProcedureModule` | `fas fa-clipboard-check` | `AdminProcedureModule` |
| 7 | Ấn phẩm Công báo & Flipbook | `/Controls/OfficialGazetteModule` | `fas fa-book-reader` | `OfficialGazetteModule` |

### 4.2. Nhóm 2: Tiện ích Công dân — Vị trí 7
*Icon:* `fas fa-users-cog`  
*Mục đích:* Tăng cường tương tác hai chiều giữa chính quyền và người dân, minh bạch thông tin lãnh đạo và hỗ trợ đa phương tiện.

| STT | Tên Menu con | Đường dẫn (Link) | Icon đại diện | FunctionName |
|:---:|:---|:---|:---|:---|
| 1 | Danh bạ & Sơ đồ tổ chức | `/Controls/OrganizationModule` | `fas fa-sitemap` | `OrganizationModule` |
| 2 | Lịch tiếp công dân lãnh đạo | `/Controls/CitizenReceptionModule` | `far fa-calendar-alt` | `CitizenReceptionModule` |
| 3 | Lấy ý kiến Dự thảo văn bản | `/Controls/DraftDocumentModule` | `fas fa-comments` | `DraftDocumentModule` |
| 4 | Đối thoại trực tuyến | `/Controls/OnlineDialogModule` | `fas fa-headset` | `OnlineDialogModule` |
| 5 | Thư viện Audio / Podcast | `/Controls/AudioPlayerModule` | `fas fa-podcast` | `AudioPlayerModule` |
| 6 | Dòng sự kiện nổi bật (Timeline) | `/Controls/TimelineModule` | `fas fa-stream` | `TimelineModule` |
| 7 | Biểu mẫu khảo sát (Form Builder) | `/Controls/DynamicFormModule` | `fas fa-poll-h` | `DynamicFormModule` |
| 8 | Khách hàng & Đối tác liên kết | `/Controls/PartnerModule` | `fas fa-handshake` | `PartnerModule` |
| 9 | Phát thanh khẩn cấp SMS Brandname | `/Controls/SMSBrandnameModule` | `fas fa-sms` | `SMSBrandnameModule` |

### 4.3. Nhóm 3: Trí tuệ Nhân tạo (AI) — Vị trí 8
*Icon:* `fas fa-robot`  
*Mục đích:* Ứng dụng AI đa nhà cung cấp (Gemini, OpenAI, Claude, Local LLM) hỗ trợ biên tập viên, bóc tách OCR tài liệu và tự động giải đáp công dân 24/7.

| STT | Tên Menu con | Đường dẫn (Link) | Icon đại diện | FunctionName |
|:---:|:---|:---|:---|:---|
| 1 | Cấu hình Tham số AI Provider | `/Controls/AIAdminModule?viewTemplate=_ProviderSettings` | `fas fa-sliders-h` | `AIAdminModule` |
| 2 | Trợ lý Biên tập & Rà soát nội dung | `/Controls/AIAdminModule?viewTemplate=_ContentAssistant` | `fas fa-magic` | `AIAdminModule` |
| 3 | Trợ lý ảo Chatbot công dân | `/Controls/AIChatbotModule` | `fas fa-comments-dollar` | `AIChatbotModule` |
| 4 | Bóc tách tài liệu OCR Doc Intelligence | `/Controls/AIAdminModule?viewTemplate=_OcrExtractor` | `fas fa-file-invoice` | `AIAdminModule` |

### 4.4. Nhóm 4: Mạng lưới Cổng & Xuất bản — Vị trí 9
*Icon:* `fas fa-network-wired`  
*Mục đích:* Quản trị mô hình Cổng thông tin mẹ - con (Parent-Child Hub), đồng bộ tin bài liên cổng, tính toán chi trả nhuận bút, ký số văn bản điện tử và biên tập tạp chí tương tác.

| STT | Tên Menu con | Đường dẫn (Link) | Icon đại diện | FunctionName |
|:---:|:---|:---|:---|:---|
| 1 | Mạng lưới Cổng thành viên & Sync | `/Controls/NetworkHubModule?viewTemplate=_NetworkPortalList` | `fas fa-network-wired` | `NetworkHubModule` |
| 2 | Dashboard Báo cáo Toàn mạng lưới | `/Controls/NetworkHubModule?viewTemplate=_NetworkDashboard` | `fas fa-tachometer-alt` | `NetworkHubModule` |
| 3 | Tạp chí điện tử Emagazine | `/Controls/EmagazineModule` | `fas fa-newspaper` | `EmagazineModule` |
| 4 | Quản lý & Duyệt chi Nhuận bút | `/Controls/RoyaltyAdminModule` | `fas fa-money-bill-wave` | `RoyaltyAdminModule` |
| 5 | Ký số Điện tử USB Token / SmartCA | `/Controls/DigitalSignatureModule` | `fas fa-file-signature` | `DigitalSignatureModule` |
| 6 | Thu thập tin tự động RSS 2.0 | `/Controls/RssCrawlerModule` | `fas fa-rss-square` | `RssCrawlerModule` |
| 7 | Sơ đồ Cổng Trực quan (Sitemap) | `/Controls/NetworkHubModule?viewTemplate=_NetworkSitemap` | `fas fa-project-diagram` | `NetworkHubModule` |

---

## 5. DANH MỤC 23 FUNCTIONS VÀ 115 FUNCTION ACTIONS (RBAC)

Toàn bộ 23 Controllers chức năng thuộc phân vùng `Controls` đã được đăng ký vào bảng `Sys_Functions`. Mỗi Function đều được tạo lập đầy đủ 5 thao tác chuẩn trong `Sys_FunctionActions`:
1. `View`: Quyền xem danh sách hoặc giao diện chức năng.
2. `Index`: Quyền tìm kiếm, lọc và phân trang dữ liệu.
3. `Add`: Quyền thêm mới bản ghi.
4. `Edit`: Quyền chỉnh sửa bản ghi hiện có.
5. `Delete`: Quyền xóa bản ghi.

Tất cả 115 FunctionActions này đã được cấp phát hoàn chỉnh trong `Sys_Permissions` cho 2 vai trò `Administrator` và `PortalAdmin`.

---

## 6. KIỂM THỬ TỰ ĐỘNG BẢO ĐẢM CHẤT LƯỢNG (OBSCURA CDP)

Hệ thống đã trải qua quy trình đo kiểm tự động thông qua công cụ Chrome DevTools Protocol (`obscura`), xác nhận 100% tiêu chí đạt chuẩn:

| STT | Tiêu chí kiểm thử | Môi trường kiểm thử | Kết quả đo kiểm | Đánh giá |
|:---:|:---|:---|:---|:---:|
| 1 | Đăng nhập tài khoản `admin` | Desktop (1920x1080) | Thành công (HTTP 200, Session Cookie hợp lệ) | **PASS** |
| 2 | Hiển thị 4 nhóm Menu mới trên Sidebar (`admin`) | Desktop (1920x1080) | 4/4 nhóm hiển thị chuẩn Unicode tiếng Việt, 0 gãy ảnh | **PASS** |
| 3 | Kiểm thử Responsive trên Mobile | Mobile (375x812 - iPhone X) | ScrollWidth = 375px = ClientWidth, không vỡ layout ngang | **PASS** |
| 4 | Module Công khai ngân sách | Desktop (1920x1080) | Nạp khung quản trị, có Sidebar, 0 broken images | **PASS** |
| 5 | Module Bản đồ quy hoạch đô thị GIS | Desktop (1920x1080) | Nạp Leaflet map, nạp marker CDN đúng đường dẫn, 0 broken images | **PASS** |
| 6 | Module Danh bạ điện tử OrgChart | Desktop (1920x1080) | Nạp sơ đồ lãnh đạo, nạp ảnh đại diện dự phòng, 0 broken images | **PASS** |
| 7 | Module Cấu hình Tham số AI Provider | Desktop (1920x1080) | Nạp form API Key, Toggle Nhà cung cấp, 0 broken images | **PASS** |
| 8 | Module Mạng lưới Cổng thành viên & Sync | Desktop (1920x1080) | Nạp danh sách Portal con, trạng thái đồng bộ, 0 broken images | **PASS** |
| 9 | Module Quản lý & Duyệt chi Nhuận bút | Desktop (1920x1080) | Nạp bảng tính tiền theo hệ số K và thể loại, 0 broken images | **PASS** |
| 10 | Module Ký số Điện tử SmartCA / Token | Desktop (1920x1080) | Nạp thư viện ký số, chứng thư số điện tử, 0 broken images | **PASS** |
| 11 | Đăng nhập tài khoản `trildm.kha` | Desktop (1920x1080) | Thành công (Chuyển phiên mượt mà, phân quyền đầy đủ) | **PASS** |
| 12 | Hiển thị 4 nhóm Menu mới cho `trildm.kha` | Desktop (1920x1080) | 4/4 nhóm hiển thị đầy đủ trên Sidebar, 0 gãy ảnh | **PASS** |

**Tổng kết:** Đạt **12/12 tiêu chí (100% PASS)**.

---

## 7. HÌNH ẢNH MINH HỌA GIAO DIỆN HỆ THỐNG

Dưới đây là một số hình ảnh chụp trực quan từ hệ thống quản trị sau khi hoàn tất đồng bộ Menu và phân quyền:

### 7.1. Bảng điều khiển BackEnd với 4 Nhóm Menu mới (Tài khoản `admin`)
![Dashboard Admin](images/menu_roles/admin_desktop_dashboard.png)

### 7.2. Giao diện BackEnd hiển thị chuẩn Responsive trên thiết bị di động (Mobile 375x812)
![Mobile Responsive](images/menu_roles/admin_mobile_dashboard.png)

### 7.3. Giao diện BackEnd với tài khoản `trildm.kha`
![Dashboard trildm.kha](images/menu_roles/trildm_kha_desktop_dashboard.png)

### 7.4. Module Công khai ngân sách theo NĐ 42
![Budget Module](images/menu_roles/mod_budget.png)

### 7.5. Module Bản đồ Quy hoạch Đô thị tích hợp GIS
![Planning GIS Module](images/menu_roles/mod_planning.png)

### 7.6. Module Danh bạ điện tử & Sơ đồ Tổ chức OrgChart
![Organization Module](images/menu_roles/mod_organization.png)

### 7.7. Module Cấu hình Tham số AI Provider
![AI Provider Settings](images/menu_roles/mod_ai_config.png)

### 7.8. Module Mạng lưới Cổng thành viên & Đồng bộ nội dung
![Network Hub Module](images/menu_roles/mod_network_hub.png)

### 7.9. Module Quản lý & Duyệt chi Nhuận bút
![Royalty Module](images/menu_roles/mod_royalty.png)

### 7.10. Module Ký số Điện tử USB Token / SmartCA
![Digital Signature Module](images/menu_roles/mod_digitalsig.png)

---

## 8. HƯỚNG DẪN DÀNH CHO QUẢN TRỊ VIÊN HỆ THỐNG

### 8.1. Đăng nhập và Truy cập
1. Truy cập đường dẫn: `http://<domain-or-ip>:8088/Login`.
2. Nhập thông tin đăng nhập:
   - Tên đăng nhập: `admin` hoặc `trildm.kha`
   - Mật khẩu: `Cntt@1234`
3. Nhấn **Đăng nhập**. Hệ thống sẽ tự động chuyển hướng vào màn hình điều khiển trung tâm `/BackEnd`.

### 8.2. Thay đổi Mật khẩu Quản trị
1. Tại góc trên bên phải hoặc trên thanh Sidebar, nhấp vào tên tài khoản người dùng (`User.FullName`).
2. Chọn biểu tượng chiếc chìa khóa (`Đổi mật khẩu`).
3. Nhập mật khẩu hiện tại (`Cntt@1234`) và nhập mật khẩu mới đảm bảo tiêu chuẩn ATTT:
   - Tối thiểu 8 ký tự.
   - Bao gồm chữ hoa, chữ thường, chữ số và ký tự đặc biệt (`!@#$%^&*`).
4. Nhấn **Cập nhật**. Hệ thống tự động mã hóa PBKDF2 và cập nhật vào CSDL.

### 8.3. Phân quyền cho Người dùng Mới
1. Điều hướng đến Menu: `Quản trị chung` -> `Người dùng` (`/BackEnd/User`).
2. Chọn người dùng cần phân quyền hoặc thêm mới người dùng.
3. Trong tab **Nhóm quyền**, tích chọn các vai trò phù hợp:
   - Nếu là chuyên viên vận hành số liệu NĐ 42: tích chọn `ChuyenVien`.
   - Nếu là phóng viên/cộng tác viên: tích chọn `PhongVien`.
   - Nếu là thành viên ban biên tập/duyệt tin: tích chọn `BanBienTap`.
   - Nếu là quản trị cổng: tích chọn `PortalAdmin`.
4. Nhấn **Lưu thông tin**. Menu và quyền truy cập của người dùng sẽ có hiệu lực ngay trong phiên làm việc kế tiếp.
