# HƯỚNG DẪN SỬ DỤNG HỆ THỐNG TIỆN ÍCH TƯƠNG TÁC CÔNG DÂN & DYNAMIC FORM BUILDER (GIAI ĐOẠN 5 - F1)

> **Phân hệ:** Tiện Ích Tương Tác Công Dân & Dynamic Form Builder  
> **Căn cứ nghiệp vụ:** Use Case CTTĐT (123 Use Cases) & Chuẩn DNN Core Portal  
> **Phiên bản:** Core Portal 2.0 (Solution `PortalT.sln`)  
> **Trạng thái:** Hoàn tất 100% nghiệm thu (37/37 tiêu chí Passed)  

---

## 1. TỔNG QUAN PHÂN HỆ VÀ 9 CỤM CHỨC NĂNG

Hệ thống Tiện ích Tương tác Công dân & Dynamic Form Builder (Giai đoạn 5 - `F1`) được thiết kế nhằm nâng cao chất lượng phục vụ công dân, tăng cường tính tương tác hai chiều giữa chính quyền và nhân dân, đồng thời đáp ứng quy chuẩn kỹ thuật theo Nghị định 42/2022/NĐ-CP và tiêu chuẩn an toàn thông tin cấp độ 3.

Phân hệ bao gồm **9 cụm chức năng cốt lõi**:

| STT | Mã Tính Năng | Tên Tính Năng | Use Case Liên Quan | Controller Module | Danh Sách ViewTemplates |
|:---:|:---|:---|:---|:---|:---|
| 1 | **E7-01** | Danh bạ điện tử & Sơ đồ tổ chức phân cấp | UC 15, UC 39, UC 104 | `OrganizationModuleController` | `_OrgChart`, `_DirectoryList`, `_DepartmentGrid` |
| 2 | **E7-02** | Lịch tiếp công dân định kỳ của Lãnh đạo | UC 49, UC 108 | `CitizenReceptionModuleController` | `_MonthlyCalendar`, `_ScheduleTable`, `_CitizenGuide` |
| 3 | **E7-03** | Lấy ý kiến Dự thảo Văn bản quy phạm | UC 66, UC 95 | `DraftDocumentModuleController` | `_DraftList`, `_DraftDetail`, `_ApprovedComments` |
| 4 | **E7-04** | Đối thoại trực tuyến với Lãnh đạo & Khách mời | UC 42, 43, 44, 113, 114 | `OnlineDialogModuleController` | `_LiveSession`, `_UpcomingSessions`, `_SessionArchive` |
| 5 | **E7-05** | Thư viện Audio / Podcast bản tin số | UC 34, UC 99 | `AudioPlayerModuleController` | `_PodcastPlayer`, `_AudioGrid`, `_AudioWidget` |
| 6 | **E7-06** | Dòng sự kiện nổi bật (Timeline Events) | UC 45, UC 106 | `TimelineModuleController` | `_HorizontalTimeline`, `_VerticalTimeline` |
| 7 | **E7-07** | Nhắn tin SMS Brandname chỉ đạo điều hành | UC 41 | `SMSBrandnameModuleController` | `_SMSBroadcastBanner`, `_SMSBroadcastTicker` |
| 8 | **E7-08** | Dynamic Form Builder tạo biểu mẫu tùy biến | UC 7, UC 103 | `DynamicFormModuleController` | `_DynamicForm`, `_SurveyCards` |
| 9 | **E7-09** | Quản trị Khách hàng & Đối tác liên kết | UC 40, UC 105 | `PartnerModuleController` | `_PartnerLogoCarousel`, `_PartnerGrid` |

![Sơ đồ nghiệm thu Giai đoạn 5 F1](images/nghiem_thu_giai_doan_5_f1.png)

---

## 2. HƯỚNG DẪN CẤU HÌNH VÀ SỬ DỤNG TỪNG MODULE

### 2.1. Module E7-01: Danh bạ điện tử & Sơ đồ tổ chức (OrgChart)
- **Mục đích:** Quản lý cơ cấu bộ máy các phòng ban, cơ quan trực thuộc theo dạng cây (ParentId) và danh bạ nhân sự kèm chức vụ, số máy lẻ, email công vụ, ảnh đại diện.
- **Cách tích hợp lên trang:**
  1. Trong Visual Page Builder, kéo module `OrganizationModule` vào panel nội dung (`ContentPane`).
  2. Mở cửa sổ cấu hình (Config) và chọn ViewTemplate:
     - `_OrgChart`: Hiển thị cây sơ đồ tổ chức phân cấp dạng khối card tương tác.
     - `_DirectoryList`: Hiển thị danh bạ cán bộ dạng bảng tra cứu máy lẻ, email, số điện thoại.
     - `_DepartmentGrid`: Hiển thị danh sách các phòng ban dạng lưới thẻ.
  3. Lọc theo phòng ban gốc (`RootDeptId`) hoặc bật/tắt hiển thị cán bộ trực thuộc.

### 2.2. Module E7-02: Lịch tiếp công dân định kỳ của Lãnh đạo
- **Mục đích:** Minh bạch lịch tiếp công dân của Lãnh đạo UBND và các Sở/ngành theo tháng/năm, công khai kết luận chỉ đạo vụ việc và quy chế tiếp dân.
- **Các ViewTemplate:**
  - `_MonthlyCalendar`: Lịch trực quan theo tháng, hiển thị trạng thái (Chờ tiếp, Đang tiếp, Đã hoàn thành, Tạm hoãn).
  - `_ScheduleTable`: Bảng tra cứu chi tiết lịch tiếp dân, cán bộ phối hợp thụ lý và nội dung kiến nghị.
  - `_CitizenGuide`: Trích dẫn quy định của Luật Tiếp công dân, địa điểm phòng tiếp dân và hồ sơ chuẩn bị.

### 2.3. Module E7-03: Lấy ý kiến Dự thảo Văn bản quy phạm
- **Mục đích:** Đăng tải toàn văn dự thảo nghị quyết, quyết định có thời hạn; cho phép công dân, doanh nghiệp gửi ý kiến góp ý theo từng điều khoản hoặc toàn văn văn bản.
- **Quy trình tiếp nhận & duyệt:**
  1. Công dân xem toàn văn dự thảo tại `_DraftDetail`.
  2. Chọn điều khoản cần góp ý (hoặc góp ý toàn văn) và điền nội dung đề xuất sửa đổi.
  3. Nhập mã bảo mật CAPTCHA chống spam tự động (`PORTAL2026`).
  4. Sau khi gửi, ý kiến ở trạng thái Chờ duyệt (`IsApproved = 0`).
  5. Ban biên tập kiểm duyệt và phản hồi ý kiến tiếp thu trên template `_ApprovedComments`.

### 2.4. Module E7-04: Đối thoại trực tuyến với Lãnh đạo & Khách mời
- **Mục đích:** Tổ chức các phiên giao lưu trực tuyến thời gian thực (Live Q&A) giữa người dân, doanh nghiệp với Lãnh đạo địa phương.
- **Tính năng nổi bật:**
  - `_LiveSession`: Tự động nạp danh sách khách mời (ảnh đại diện, chức danh), dòng câu hỏi đã được ban biên tập duyệt và câu trả lời chính thức của khách mời.
  - Form gửi câu hỏi trực tiếp: Công dân gửi câu hỏi kèm thông tin địa phương/cơ quan, được ban biên tập phân công khách mời giải đáp ngay trong phiên.
  - `_SessionArchive`: Lưu trữ toàn văn biên bản hỏi đáp sau khi kết thúc đối thoại, hỗ trợ in ấn biên bản trực tiếp.

### 2.5. Module E7-05: Thư viện Audio / Podcast bản tin số
- **Mục đích:** Phát thanh trực tuyến bản tin thời sự, podcast tuyên truyền chính sách số hóa của địa phương.
- **Tính năng:**
  - Trình phát `_PodcastPlayer`: HTML5 Audio Player hiện đại tích hợp Playlist, hiển thị thời lượng, phát tự động và chọn bài mượt mà.
  - Hỗ trợ cả 2 nguồn âm thanh: Tệp âm thanh nội bộ (.mp3, .m4a) và liên kết phát luồng trực tiếp (Live Stream / External Podcast link).
  - `_AudioWidget`: Widget nhỏ gọn nhúng ở thanh bên (Sidebar) của mọi trang.

### 2.6. Module E7-06: Dòng sự kiện nổi bật (Timeline Events)
- **Mục đích:** Gom nhóm các tin bài, mốc son lịch sử hoặc sự kiện chính trị - kinh tế lớn theo trục thời gian.
- **Giao diện:**
  - `_VerticalTimeline`: Dòng thời gian chạy dọc, điểm mốc tròn màu sắc kèm tiêu đề và tóm tắt sự kiện, tương thích 100% màn hình mobile.
  - `_HorizontalTimeline`: Dòng sự kiện trượt ngang, hỗ trợ cuộn cảm ứng (Touch Scroll) trên điện thoại và máy tính bảng.

### 2.7. Module E7-07: Nhắn tin SMS Brandname chỉ đạo điều hành
- **Mục đích:** Tích hợp cổng SMS Brandname gửi thông báo khẩn cấp (bão lũ, thiên tai, triệu tập họp đột xuất).
- **Cơ chế Gateway:**
  - Hỗ trợ kết nối API SMS Gateway (VNPT, Viettel) và chế độ Mock/Sandbox test nội bộ an toàn.
  - Hiển thị thông báo khẩn cấp trên Cổng qua 2 hình thức:
    - `_SMSBroadcastBanner`: Banner cảnh báo đỏ nổi bật ở đầu trang có nút đóng.
    - `_SMSBroadcastTicker`: Dòng chữ chạy khẩn cấp (`marquee`) chuyển động liên tục.

### 2.8. Module E7-08: Dynamic Form Builder tạo biểu mẫu tùy biến
- **Mục đích:** Cho phép tạo mọi loại biểu mẫu khảo sát, nộp đơn trực tuyến, thu thập phản hồi mà không cần viết lại mã nguồn.
- **Hỗ trợ đầy đủ các loại trường dữ liệu:**
  - `text`, `textarea`, `email`, `number`, `date`, `select` (dropdown), `radio`, `checkbox`, `file`.
  - Cấu hình độ rộng cột Bootstrap (`ColumnWidth`: 12, 6, 4).
  - Kiểm tra ràng buộc bắt buộc (`IsRequired`), biểu thức chính quy (`ValidationRegex`) và thông báo lỗi tùy biến (`ErrorMessage`).
  - Tích hợp CAPTCHA bảo vệ và lưu trữ toàn bộ dữ liệu phản hồi vào `DF_Submissions` / `DF_SubmissionValues`.

### 2.9. Module E7-09: Quản trị Khách hàng & Đối tác liên kết
- **Mục đích:** Quảng bá hình ảnh các cơ quan liên kết, đối tác chiến lược, đơn vị thành viên và nhà tài trợ.
- **ViewTemplate:**
  - `_PartnerLogoCarousel`: Thanh trượt logo hiệu ứng grayscale hover, chuyển động mượt mà.
  - `_PartnerGrid`: Lưới hiển thị logo đối tác kèm phân loại và liên kết ngoài.

---

## 3. TIÊU CHUẨN AN TOÀN THÔNG TIN (ATTT) ĐÃ ÁP DỤNG

1. **Chống SQL Injection (SQLi):** 100% thao tác truy vấn cơ sở dữ liệu đều sử dụng Stored Procedures và SqlCommand Parameterized, tuyệt đối không nối chuỗi động.
2. **Chống Cross-Site Scripting (XSS):** Toàn bộ nội dung nhập từ công dân (góp ý dự thảo, câu hỏi đối thoại, nộp biểu mẫu) đều được Razor HTML Encode an toàn.
3. **Chống Cross-Site Request Forgery (CSRF):** Mọi hành động gửi biểu mẫu POST (`SubmitComment`, `SubmitQuestion`, `Submit`) đều bắt buộc kèm `@Html.AntiForgeryToken()` và thuộc tính `[ValidateAntiForgeryToken]`. Khi phát hiện request giả mạo, `Global.asax.cs` tự động bắt `HttpAntiForgeryException` và kích hoạt phản hồi an toàn.
4. **Chống Path Traversal / Local File Inclusion (LFI):** Mọi tham số `viewTemplate` truyền vào URL đều được kiểm tra chặt chẽ qua tập whitelist `AllowedTemplates` của từng Controller. Nếu giá trị không hợp lệ, hệ thống tự động fallback về template mặc định an toàn.
5. **Cách ly dữ liệu đa cổng (Multi-Tenant Isolation):** Toàn bộ bảng dữ liệu và Stored Procedure đều ràng buộc theo `PortalId`, ngăn chặn hoàn toàn rò rỉ dữ liệu giữa các cổng thành viên.
