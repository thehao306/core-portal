# HƯỚNG DẪN SỬ DỤNG - HỆ SINH THÁI AI & THÔNG MINH HÓA PORTAL (GIAI ĐOẠN 7 - F3)

Tài liệu hướng dẫn quản trị viên, biên tập viên và người dân/doanh nghiệp khai thác hệ sinh thái AI, Trợ lý ảo RAG thông minh và các công cụ biên tập tự động hóa trên hệ thống **PortalT** (Core Portal Website).

---

## 1. TỔNG QUAN HỆ SINH THÁI AI TRÊN PORTALT
Hệ thống cung cấp trọn bộ 9 tính năng AI thông minh (`E9-01` đến `E9-09`) phục vụ toàn diện cả 3 nhóm đối tượng: Người dân tra cứu, Biên tập viên nội dung, và Quản trị viên hệ thống:

1. **AI Provider Factory & Multi-tenant Config (`E9-01`)**: Quản trị tập trung các nhà cung cấp AI hàng đầu (Google Gemini, FPT.AI, Vbee, OpenAI...) kèm cơ chế Fallback Sandbox nội bộ khi mất kết nối mạng.
2. **Text-to-Speech (TTS) & MP3 Caching (`E9-02`)**: Tự động chuyển đổi nội dung tin bài thành giọng đọc tiếng Việt truyền cảm, tích hợp Audio Player đa tốc độ (1.0x, 1.25x, 1.5x) và cơ chế băm SHA256 lưu trữ đệm giảm 90% tải API.
3. **Chatbot Widget Đa Giao Diện (`E9-03`)**: Cung cấp widget bong bóng nổi cố định góc phải màn hình (`_ChatbotBubble`), giao diện chuyên trang toàn màn hình (`_ChatbotFull`), và khung hiển thị lịch sử hội thoại (`_ChatbotHistory`).
4. **Kiểm Tra Chính Tả Tiếng Việt (`E9-04`)**: Tự động rà soát, phát hiện và sửa các lỗi gõ phím tiếng Việt telex, dấu thanh, từ ghép sai quy chuẩn trong quá trình biên tập.
5. **Rà Soát Từ Ngữ Nhạy Cảm & Kiểm Duyệt (`E9-05`)**: Tự động đối chiếu văn bản với từ điển nhạy cảm chính trị, vi phạm thuần phong mỹ tục hoặc thông tin chưa kiểm chứng theo quy định nhà nước.
6. **Tự Động Gợi Ý Tag SEO & Từ Khóa (`E9-06`)**: Khai phá ngữ nghĩa nội dung để sinh ra các thẻ Tag SEO trọng tâm, tối ưu hóa công cụ tìm kiếm Google.
7. **Tự Động Sinh Tóm Tắt Đoạn Sapo (`E9-07`)**: Trích xuất đoạn dẫn nhập Sapo cô đọng 150-200 từ chuẩn văn phong báo điện tử từ toàn văn bài viết.
8. **Bóc Tách Dữ Liệu PDF Công Báo (OCR) (`E9-08`)**: Tự động nhận diện số hiệu, ngày ký, cơ quan ban hành, người ký và trích yếu nội dung từ tệp PDF scan hoặc công báo điện tử.
9. **Chatbot Trợ Lý Ảo RAG TTHC & Dữ Liệu Số (`E9-09`)**: Ứng dụng kỹ thuật Retrieval-Augmented Generation (RAG) đối chiếu kho tri thức số (Thủ tục hành chính, Ngân sách, Quy hoạch đô thị, Danh bạ doanh nghiệp) để giải đáp chính xác kèm dẫn nguồn minh bạch.

---

## 2. HƯỚNG DẪN DÀNH CHO QUẢN TRỊ VIÊN (ADMINISTRATION)

### 2.1. Quản lý cấu hình AI Provider (`_ProviderSettings`)
1. Truy cập vào trang quản trị AI: `/Controls/AIAdminModule?viewTemplate=_ProviderSettings`.
2. Danh sách các nhà cung cấp trí tuệ nhân tạo được hiển thị:
   - **Google Gemini (LLM & Vision)**: Phân tích ngữ nghĩa, tóm tắt, tag SEO, hỏi đáp RAG.
   - **FPT.AI / Vbee (Vietnamese TTS)**: Giọng đọc văn bản tự nhiên theo vùng miền (Bắc/Trung/Nam).
   - **Local Sandbox (Mock Engine)**: Tự động kích hoạt phục vụ môi trường mạng nội bộ cô lập (Air-gapped) hoặc khi API ngoài hết quota.
3. Cập nhật thông số:
   - Nhập **API Key** (Mã hóa lưu trữ an toàn trong CSDL).
   - Chọn **Mô hình hoạt động** (`gemini-1.5-flash`, `gemini-2.0-flash`, v.v.).
   - Gạt trạng thái **Kích hoạt (IsActive)** và nhấn **Lưu cấu hình**.

### 2.2. Nhúng Chatbot Widget toàn cổng (`_ChatbotBubble`)
1. Trong giao diện quản trị Skin/Layout chung của cổng PortalT (hoặc Master Page), kéo thả module `AIChatbotModule` vào Footer Pane.
2. Mở hộp thoại cấu hình module:
   - **Mẫu giao diện**: Chọn `_ChatbotBubble`.
   - **Tiêu đề chào mừng**: Nhập *"Trợ lý ảo hỗ trợ thông tin PortalT"*.
   - **Màu chủ đạo (ThemeColor)**: Nhập mã màu thương hiệu (ví dụ: `#0284c7`).
   - **Vị trí hiển thị**: Góc dưới bên phải (Bottom-Right).
3. Nhấn **Lưu cấu hình**. Bong bóng chat sẽ tự động xuất hiện cố định trên mọi trang con của cổng thông tin.

---

## 3. HƯỚNG DẪN DÀNH CHO BIÊN TẬP VIÊN (CONTENT ASSISTANT)

Khi nhập liệu hoặc duyệt bài viết trong trang quản trị CMS, biên tập viên mở widget **Trợ lý Biên tập AI (`_ContentAssistant`)**:

### 3.1. Rà soát chính tả tiếng Việt tự động (E9-04)
1. Dán nội dung bài viết vào khung văn bản.
2. Nhấn nút **"Kiểm tra chính tả"**:
   - Hệ thống tự động phân tích và highlight các từ viết sai chính tả (ví dụ: *"thủ tực"* -> *"thủ tục"*, *"doang nghiệp"* -> *"doanh nghiệp"*).
   - Nhấn **"Áp dụng sửa lỗi"** để cập nhật lại nội dung đã sửa chuẩn xác vào văn bản.

### 3.2. Rà soát kiểm duyệt an toàn nội dung (E9-05)
1. Nhấn nút **"Kiểm tra nhạy cảm & quy chế"**:
   - Hệ thống quét nội dung đối chiếu với kho từ điển quy chế.
   - Nếu phát hiện từ ngữ vi phạm, hệ thống hiển thị cảnh báo đỏ và danh sách cụm từ bị cấm/nhạy cảm, giúp biên tập viên ngăn chặn sự cố thông tin trước khi xuất bản.

### 3.3. Tự động sinh Tag SEO và Sapo (E9-06, E9-07)
1. Nhấn nút **"Tạo Tag SEO"**: AI đề xuất danh sách 3-5 thẻ Tag phù hợp nhất với nội dung.
2. Nhấn nút **"Tóm tắt đoạn Sapo"**: AI sinh một đoạn mở đầu ngắn gọn, hấp dẫn, đúng phong cách tin tức báo chí.

### 3.4. Bóc tách tệp PDF Công báo tự động (OCR - E9-08)
1. Tải tệp PDF công báo hoặc quét văn bản chỉ đạo điều hành lên widget `_OcrExtractor`.
2. Nhấn **"Bóc tách thông tin tự động"**:
   - Tự động điền: **Số văn bản**, **Ngày ban hành**, **Cơ quan ban hành**, **Người ký**, **Trích yếu nội dung**.
   - Tiết kiệm 80% thời gian nhập liệu thủ công cho biên tập viên văn bản pháp quy.

---

## 4. HƯỚNG DẪN DÀNH CHO CÔNG DÂN & DOANH NGHIỆP

### 4.1. Tương tác với Trợ lý ảo AI (Chatbot RAG)
1. Nhấp chuột vào biểu tượng **Bong bóng Trợ lý ảo** ở góc dưới bên phải màn hình.
2. Cửa sổ chat mở ra với các gợi ý tra cứu nhanh:
   - *"Thủ tục cấp giấy phép xây dựng nhà ở riêng lẻ gồm những gì?"*
   - *"Tra cứu dự toán ngân sách tỉnh năm 2026?"*
   - *"Thông tin chỉ giới và mật độ quy hoạch phân khu A?"*
   - *"Điều kiện thành lập doanh nghiệp công nghệ số?"*
3. Nhập câu hỏi tự nhiên bằng tiếng Việt vào ô chat và nhấn Enter (hoặc nhấn gửi).
4. Trợ lý ảo trả lời ngay lập tức với đầy đủ:
   - Các bước thực hiện chi tiết, thời gian giải quyết, lệ phí theo quy định.
   - **Trích dẫn nguồn minh bạch (Citations)** có kèm đường link để công dân nhấp vào xem văn bản gốc hoặc nộp hồ sơ trực tuyến.

### 4.2. Nghe bản tin âm thanh (Text-to-Speech)
1. Tại đầu mỗi bài viết tin tức hoặc văn bản chính sách, xuất hiện thanh công cụ **"Nghe đọc bản tin"**.
2. Nhấn nút **Play (Phát)** để nghe giọng đọc truyền cảm.
3. Người dùng có thể tùy chỉnh:
   - **Tốc độ đọc**: Lựa chọn 1.0x (chuẩn), 1.25x (nhanh vừa), 1.5x (nhanh).
   - Tải tệp âm thanh MP3 về thiết bị nghe ngoại tuyến nếu cần.

---

## 5. BẢO MẬT VÀ AN TOÀN THÔNG TIN (ATTT)
- **Bảo vệ API Key**: Mã khóa API được mã hóa trong cơ sở dữ liệu SQL Server, không bao giờ lộ ra ngoài Client / JavaScript.
- **Phân quyền chặt chẽ**: Chỉ có tài khoản có vai trò Quản trị viên (`Admin`) mới được truy cập giao diện cấu hình Provider và lưu trữ cấu hình.
- **Chống gian lận & spam**: Hệ thống giới hạn tần suất truy vấn (Rate Limiting) trên từng phiên chat của người dùng nhằm ngăn ngừa tấn công DoS dịch vụ AI.
- **Mã hóa dữ liệu**: Mọi nội dung câu hỏi và phản hồi từ người dân đều được mã hóa HTML entity ngăn chặn hoàn toàn nguy cơ tấn công XSS và SQL Injection.
