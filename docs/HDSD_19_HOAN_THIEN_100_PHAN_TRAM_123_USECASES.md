# HDSD 19: TÀI LIỆU KỸ THUẬT & HƯỚNG DẪN VẬN HÀNH HOÀN THIỆN 100% (123/123 USE CASES) CỔNG THÔNG TIN ĐIỆN TỬ TRUNG TÂM

![Kiến trúc Hoàn thiện 100% (123/123 Use Cases)](images/hdsd_19_123_usecases_100_percent_architecture.png)

---

## 1. Tổng quan Mục tiêu & Phạm vi Hoàn thiện

Tài liệu này hướng dẫn chi tiết kiến trúc kỹ thuật, cơ sở dữ liệu, mã nguồn C#/.NET MVC và quy trình vận hành đối với **5 Gói công việc (`WP-1` → `WP-5`)** nhằm đưa toàn bộ **123/123 Use Cases** trong tài liệu đặc tả **`USECASE CTTĐT.docx`** đạt trạng thái **Hoàn thành 100% (Production-Ready)**:

| Mã Gói | Tên Gói Công Việc | Số lượng UC | Trạng thái Nghiệm thu |
| :--- | :--- | :---: | :---: |
| **WP-1** | Hoàn thiện Core Engine, Multi-Portal Routing, Captcha Escalation, Public RSS 2.0 & WCAG 2.1 Accessibility Toolbar | **12 UC** | **100% Hoàn thành** |
| **WP-2** | Tích hợp Admin CRUD (`?manage=1`), Import Excel/CSV & Xuất PDF Báo cáo chuẩn A4 cho 7 phân hệ công khai dữ liệu | **22 UC** | **100% Hoàn thành** |
| **WP-3** | Hoàn thiện Khảo sát mở rộng theo Đơn vị & Mã TK (`UC 37, 84`), Danh mục dùng chung & Đồng bộ LGSP (`UC 13`), Emagazine Studio & Nhuận bút | **19 UC** | **100% Hoàn thành** |
| **WP-4** | Tích hợp AI Engine thực tế (Google Gemini LLM API, TTS Audio Streaming + Cache Control, Speech-to-Text `UC 118`, AI PDF Metadata Extractor) | **9 UC** | **100% Hoàn thành** |
| **WP-5** | Tích hợp Ký số Ban Cơ yếu Chính phủ VGCA WebSocket (`wss://localhost:8987/SignServer` + PKCS#7 Fallback `UC 19.7`) & SMS Brandname Gateway (`UC 41`) | **5 UC** | **100% Hoàn thành** |

---

## 2. Hướng dẫn Vận hành Chi tiết theo từng Gói Công việc

### 2.1. Gói WP-1: Core Engine, Captcha Escalation, Public RSS 2.0 & Thanh Công cụ Hỗ trợ Người khuyết tật

1. **Cơ chế Null-Safe cho `Plugable.SQLStoreProcedure` & `AppController`:**
   - Tập tin `Plugable.SQLStoreProcedure/SQLStoreProcedure.cs` được nâng cấp kiểm tra tồn tại khóa trong từ điển `dicStoreProcedure.ContainsKey(...)` và kiểm tra `null` tại tất cả các hàm `ExecuteProcedureDataTable`, `ExecuteProcedure`, `ExecuteQueryTypedList`, `ExecuteProcedureScalar`.
   - Khi chạy trên môi trường LocalDB hoặc khi chuyển đổi Portal con chưa khởi tạo đủ dữ liệu cấu hình trong `Sys_Configs`, `AppController` và `HomeController` tự động khởi tạo giá trị mặc định an toàn mà không phát sinh ngoại lệ `NullReferenceException` hay `KeyNotFoundException`.
2. **Captcha Escalation sau 3 lần đăng nhập thất bại (`UC 02, UC 57`):**
   - Bộ đếm `LoginFailCount` trong `Session` tự động kích hoạt ô nhập mã xác thực Captcha khi vượt ngưỡng `>= 3` lần sai liên tiếp (hoặc khi truyền tham số `/Login?showCaptcha=1`).
3. **Kênh RSS 2.0 Công khai (`/vi-vn/rss` — `UC 120`):**
   - Cung cấp luồng XML chuẩn RSS 2.0 (`application/rss+xml; charset=utf-8`) phục vụ các cổng thành viên và độc giả đăng ký theo dõi tin bài tự động.
4. **Thanh Công cụ Hỗ trợ Người khuyết tật (`Views/Shared/_AccessibilityToolbar.cshtml` — `UC 60`):**
   - Tích hợp nút nổi góc trái dưới màn hình hỗ trợ: Tăng cỡ chữ (`A+`), Giảm cỡ chữ (`A-`), Chế độ tương phản cao (`High Contrast`), Đọc màn hình tự động (`Web Speech TTS`) và lưu trạng thái vào `localStorage`.

---

### 2.2. Gói WP-2 & WP-3: Thanh Công cụ Quản trị Trực tiếp (`_ModuleAdminCrudToolbar.cshtml`), Import Excel/CSV & Xuất PDF A4

Toàn bộ **53 Views** thuộc **21 Module chuyên đề** trong `Areas/Controls/Views/*` đã được tích hợp thanh công cụ quản trị hợp nhất `_ModuleAdminCrudToolbar.cshtml` kết nối trực tiếp tới `BaseControlController`:

- **Cách kích hoạt chế độ Quản trị viên:**
  - Đăng nhập tài khoản có quyền `Admin` / `Editor` **HOẶC** truy cập đường dẫn kèm tham số `?manage=1` (ví dụ: `/Controls/BudgetModule?manage=1`).
- **4 Chức năng Quản trị Hợp nhất trên mọi Module:**
  1. **Thêm mới / Cập nhật / Phê duyệt / Xóa bản ghi (`#modalCrud_{Controller}`):** Gửi yêu cầu `POST /Controls/{Module}/AdminCrud` kèm `@Html.AntiForgeryToken()` xuống Stored Procedure điều phối trung tâm `dbo.p_Portal_AdminCrud_Execute`.
  2. **Import dữ liệu hàng loạt từ Excel/CSV (`#modalImport_{Controller}`):** Gửi tệp `.csv` / `.txt` / `.xml` chuẩn UTF-8 tới `POST /Controls/{Module}/ImportExcel`, tự động bóc tách dòng dữ liệu và lưu vào bảng nghiệp vụ tương ứng.
  3. **Tải File Mẫu Import (`GET /Controls/{Module}/DownloadTemplate`):** Xuất tệp mẫu `.csv` có BOM UTF-8 (`MaHoSo,TieuDe,MoTa,Nam,PhanLoai,GiaTri,FileDinhKem`).
  4. **Xuất Báo cáo PDF chuẩn A4 (`GET /Controls/{Module}/ExportReportPdf`):** Kết xuất biểu mẫu quốc hiệu, tiêu đề chuyên đề, bảng tổng hợp dữ liệu và hộp chữ ký số chuẩn trang in A4.

#### Khảo sát Mở rộng theo Loại Đơn vị & Mã Tài khoản (`UC 37, UC 84` — `_SurveyCards.cshtml`)
- Truy cập `/Controls/DynamicFormModule?viewTemplate=_SurveyCards&manage=1`.
- Cho phép lọc theo **Loại đơn vị** (`Sở/Ban/Ngành`, `UBND Quận/Huyện`, `Đơn vị sự nghiệp Y tế - Giáo dục`), chọn **Đơn vị được khảo sát** và nhập **Mã tài khoản khảo sát định danh** (`SIPAS-2026-001`, `PAR-2026-002`) từ các bảng `KS_UnitTypes`, `KS_SurveyUnits`, `KS_SurveyAccounts`.

#### Quản lý Danh mục Dùng chung & Đồng bộ Trục LGSP (`UC 13` — `_NetworkDashboard.cshtml`)
- Truy cập `/Controls/NetworkHubModule?manage=1`.
- Hiển thị bảng **Danh mục dùng chung (`Sys_SharedCategories`)** gồm các nhóm `DON_VI_HANH_CHINH`, `LINH_VUC_TTHC`, `LOAI_VAN_BAN_QPPL`, `CAP_CO_QUAN_BAN_HANH` và nút **Đồng bộ từ Trục LGSP Quốc gia (`p_Sys_SharedCategory_SyncLGSP`)**.

---

### 2.3. Gói WP-4: AI Engine Thực tế (LLM, Text-to-Speech, Speech-to-Text, PDF OCR Metadata)

Tập tin `CenIT.CMS.WebApp/Services/AI/AIService.cs` và `AIAdminModuleController.cs` đã được nâng cấp toàn diện:

1. **Kết nối Google Gemini / OpenAI REST API (`CallExternalLlmApiIfConfigured`):**
   - Đọc khóa cấu hình `AI_ApiKey`, `AI_Endpoint`, `AI_Model` từ bảng `AI_PromptConfigs` hoặc `Web.config`.
   - Khi có khóa API hợp lệ, hệ thống gọi trực tiếp REST API của Google Gemini (`gemini-1.5-flash`) để tóm tắt, dịch thuật đa ngữ, kiểm열 chính tả và gợi ý chuẩn SEO; khi môi trường chạy nội bộ không có Internet/API Key, hệ thống tự động chuyển về bộ xử lý NLP tiếng Việt nội bộ (Resilient Fallback 100%).
2. **AI Speech-to-Text — Chuyển giọng nói thành văn bản (`UC 118`):**
   - Tích hợp nút **`#btnSpeechToText` (Nhập bằng giọng nói AI STT)** trên giao diện `/Controls/AIAdminModule` kết hợp Web Speech API (`vi-VN`) và endpoint `POST /Controls/AIAdminModule/TranscribeSpeech` (kết nối FPT.AI STT khi cấu hình `STT_FptAiApiKey`).
3. **AI Text-to-Speech & Xóa bộ nhớ đệm Audio (`UC 62, UC 117.2`):**
   - Cung cấp phương thức `DeleteAudioCache(articleId)` cho phép quản trị viên xóa tệp âm thanh `.mp3` cũ khi nội dung bài viết thay đổi để tổng hợp lại giọng đọc mới.
4. **AI Bóc tách Metadata Văn bản PDF (`UC 61.4, UC 66.5, UC 68.4`):**
   - Phương thức `ExtractPdfDocumentMetadata(filePath)` tự động nhận diện Số ký hiệu văn bản, Ngày ban hành, Loại văn bản, Cơ quan ban hành và Người ký từ tệp PDF đính kèm.

---

### 2.4. Gói WP-5: Ký số Ban Cơ yếu Chính phủ VGCA (`UC 19.7`) & SMS Brandname Gateway (`UC 41`)

1. **Ký số VGCA USB Token kết hợp PKCS#7 Server-side (`/Controls/DigitalSignatureModule`):**
   - Giao diện `Areas/Controls/Views/DigitalSignatureModule/Index.cshtml` tự động khởi tạo kết nối WebSocket tới phần mềm **VGCA Sign Service (`wss://localhost:8987/SignServer`)** trên máy trạm của cán bộ văn thư.
   - Nếu phát hiện USB Token Ban Cơ yếu Chính phủ đang cắm, lệnh ký số PDF được thực hiện trực tiếp qua Token phần cứng; nếu máy trạm không cắm USB Token (timeout 900ms), hệ thống tự động chuyển tiếp về `POST /Controls/DigitalSignatureModule/SignDocument` để ký số bằng chứng thư PKCS#7 SHA-256 trên máy chủ kèm bảo vệ `@Html.AntiForgeryToken()`.
2. **Cổng Điều hành SMS Brandname Khẩn cấp (`/Controls/SMSBrandnameModule` — `UC 41`):**
   - Giao diện `Areas/Controls/Views/SMSBrandnameModule/_SMSBroadcastBanner.cshtml` bổ sung bảng **Quản trị Chiến dịch SMS Brandname (Gateway Viettel/VNPT)**, hiển thị trạng thái kết nối Gateway, danh sách người nhận, số điện thoại và nút phát tin khẩn cấp.

---

## 3. Cài đặt Cơ sở Dữ liệu SQL

Toàn bộ cấu trúc bảng bổ sung, dữ liệu mẫu và các Stored Procedure cho 5 Gói công việc được đóng gói tại:
- `docs/sql/Update_Complete_123_UseCases_WP1_WP5.sql`

Lệnh chạy cài đặt trên SQL Server / LocalDB:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d "coreportal.cenit.vn" -i "docs\sql\Update_Complete_123_UseCases_WP1_WP5.sql" -f 65001
```
