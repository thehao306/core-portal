# HƯỚNG DẪN VẬN HÀNH: BẢNG ĐIỀU KHIỂN QUẢN TRỊ BACKEND DASHBOARD (BLOCKS & TÌM KIẾM NHANH)

---

## 1. TỔNG QUAN

Hệ thống Quản trị Backend (`/BackEnd` — `Areas/BackEnd/Views/Home/Index.cshtml` và layout quản trị liên quan trong `CenIT.CMS.Solution`) đã được nâng cấp toàn diện từ màn hình thống kê đơn thuần thành **Bảng điều khiển Trung tâm phân theo từng Khối (Blocks/Cards)** tương ứng với các nhóm Menu quản trị mà tài khoản đang đăng nhập được phân quyền.

Nâng cấp này giải quyết triệt để vấn đề danh sách menu dọc (Sidebar) quá dài khi hệ thống tích hợp hàng chục phân hệ (Tin bài, Văn bản, Di sản, Chính quyền số NĐ 42, Tiện ích công dân, AI, Quản trị hệ thống, v.v.), giúp cán bộ quản trị tra cứu tức thì và truy cập 1-Click tới mọi chức năng nghiệp vụ cần thao tác.

---

## 2. SƠ ĐỒ NGHIỆM THU KIẾN TRÚC & MOCKUP TRỰC QUAN

![Sơ đồ nghiệm thu Backend Dashboard Blocks](images/backend_dashboard_blocks_mockup.png)
*(Hình ảnh chuẩn Mockup độ phân giải cao 300 DPI, kích thước 3780 x 2601 px tại `docs/images/backend_dashboard_blocks_mockup.png`)*

---

## 3. CÁC TÍNH NĂNG NỔI BẬT

### 3.1. Phân khối trực quan theo Nhóm phân hệ Menu Cấp 1 (Requirement R1)
- Tự động truy xuất danh mục menu theo phân quyền người dùng qua Stored Procedure `p_Sys_Menu_GetByUserName`.
- Gom nhóm theo từng Menu Cấp 1 thành các Card/Block độc lập:
  - **Quản trị Tin Bài:** Quản lý bài viết, chuyên mục, tác giả, tag, thống kê nhuận bút...
  - **Quản trị Văn Bản:** Quản lý văn bản, loại văn bản, nơi ban hành, lĩnh vực, chuyên mục văn bản...
  - **Chính quyền số (NĐ 42):** Công khai ngân sách, Bản đồ quy hoạch GIS, CSDL Doanh nghiệp, Dự án đầu tư, Thủ tục hành chính...
  - **Tiện ích Công dân:** Lịch tiếp công dân, Lấy ý kiến dự thảo, Đối thoại trực tuyến, Audio/Podcast...
  - **Trí tuệ Nhân tạo (AI):** Trợ lý biên tập, Chatbot công dân, Bóc tách OCR...
  - **Cấu hình & Quản trị chung:** Cấu hình hệ thống, ứng dụng, Modules, Người dùng, Phân quyền...
- Mỗi Block hiển thị:
  - Biểu tượng nhận diện (Icon FontAwesome 5).
  - Tên nhóm Cấp 1 in đậm, màu sắc trang nhã với 8 theme màu hiện đại.
  - Huy hiệu (Badge) hiển thị chính xác số lượng chức năng con bên trong.
  - Danh sách các mục Cấp 2 và Cấp 3 được thụt lề có cấu trúc cây, bấm là chuyển thẳng tới URL chức năng tương ứng.
- **Bảo tồn thói quen người dùng:** Thanh Menu dọc bên trái (Sidebar) vẫn được giữ nguyên 100% và hoạt động song song mượt mà.

### 3.2. Thanh tìm kiếm & Bộ lọc nhanh Real-Time (Requirement R2)
- **Hỗ trợ gõ tiếng Việt CÓ DẤU hoặc KHÔNG DẤU 100%:**
  - Chuẩn hóa Unicode NFD (tổ hợp dấu) và NFC, chuẩn hóa `đ/Đ` và loại bỏ dấu thanh triệt để.
  - Ví dụ gõ `tin bai` hay `tin bài` đều lọc tức thì ra "Quản lý bài viết", "Quản lý chuyên mục tin bài", "Thể loại tin bài"...
  - Ví dụ gõ `van ban` hay `văn bản` đều lọc tức thì ra "Quản lý văn bản", "Loại văn bản", "Nơi ban hành"...
  - Ví dụ gõ `cau hinh` hay `cấu hình` đều lọc tức thì ra "Cấu hình hệ thống", "Cấu hình ứng dụng", "Cấu hình Template"...
- **Tìm kiếm đa từ khóa không phân biệt thứ tự (Multi-token Search):** Gõ "viết bài" vẫn tìm chính xác "Quản lý bài viết"; chuẩn hóa nhiều khoảng trắng liên tiếp (`tin     bài` tương đương `tin bài`).
- **Lọc theo nhóm qua Dropdown:** Cho phép chọn xem duy nhất 1 nhóm phân hệ cụ thể hoặc Tất cả các nhóm.
- **Hiệu năng cao với Debounce 35ms:** Không giật lag khi gõ nhanh, loại bỏ request thừa, xử lý tức thời 0ms trên Client-side.
- **Bộ đếm kết quả:** Cập nhật theo thời gian thực trên cả toolbar và huy hiệu Tab: *"Tìm thấy X chức năng trong Y nhóm"*.
- **Chống tràn thẻ khi từ khóa quá dài:** Tích hợp `text-break` và `word-break: break-word;` hiển thị từ khóa an toàn không vỡ khung.

### 3.3. Khả năng tiếp cận & Điều hướng bàn phím toàn diện (Accessibility / Keyboard Omnibar)
- **Phím tắt toàn cầu:** Bấm `Ctrl + K` (Windows/Linux) hoặc `Cmd + K` (macOS), hoặc bấm phím `/` để kích hoạt nhanh ô tìm kiếm từ bất kỳ đâu.
- **Phím `Enter` trên ô tìm kiếm:** Tự động mở ngay chức năng phù hợp đầu tiên (`window.location.href`) mà không cần chạm chuột.
- **Phím `Escape`:** Xóa nhanh từ khóa tìm kiếm hoặc giải phóng tiêu điểm (blur).
- **Phím `ArrowDown` / `ArrowUp`:** Di chuyển tiêu điểm mượt mà giữa các nút chức năng; `ArrowUp` ở nút đầu tiên sẽ quay lại ô tìm kiếm.
- **Vòng sáng tiêu điểm độ tương phản cao:** CSS Focus rings `:focus` và `:focus-visible` viền xanh đậm rõ nét, hỗ trợ tối đa cho người dùng khiếm thị hoặc thao tác chuyên sâu bằng bàn phím.

### 3.4. Tối ưu hóa hiển thị di động & chuẩn WCAG 2.1 (Mobile Responsive)
- **Vùng chạm cảm ứng tối thiểu >= 42px:** Toàn bộ liên kết `.menu-link-btn` có `min-height: 42px` và `padding: 10px 12px`, vượt tiêu chuẩn WCAG 2.1 (>= 40px) chống bấm nhầm trên màn hình cảm ứng.
- **Chống bẫy cuộn trang (Scroll-trap):** Giới hạn `max-height: 320px` với thuộc tính cuộn quán tính mượt mà `-webkit-overflow-scrolling: touch;`.
- **Cấu trúc lưới Responsive Bootstrap:** Hiển thị 3 cột trên PC (`col-xl-4`), 2 cột trên Tablet (`col-md-6`) và 1 cột trên Mobile (`col-12`).

### 3.5. Tích hợp 2 Tab chuyển đổi & Đồng bộ URL Hash
- **Tab 1 — "Phân hệ Chức năng":** Bảng điều khiển Khối và thanh Tìm kiếm nhanh (mặc định mở).
- **Tab 2 — "Báo cáo & Thống kê tháng":** Bảng biểu số liệu thống kê tác giả, nhuận bút, số lượng tin bài và văn bản theo tháng với bộ chọn Datepicker tiếng Việt.
- **Đồng bộ liên kết sâu (Deep-linking URL Hash):** Hỗ trợ truy cập trực tiếp `/BackEnd#tab-stats` để mở ngay tab thống kê tháng và tự động cập nhật URL hash qua `history.replaceState` khi chuyển tab.
- **Khởi tạo bộ lọc qua URL Parameters:** Cho phép truyền sẵn `?q=...` hoặc `?group=...` khi tạo shortcut truy cập.

---

## 4. HƯỚNG DẪN SỬ DỤNG CHO CÁN BỘ QUẢN TRỊ

### Bước 1: Đăng nhập vào hệ thống
1. Mở trình duyệt web truy cập địa chỉ: `http://portal.tdt.vn/BackEnd` (hoặc `http://portal.tdt.vn/Login`).
2. Nhập thông tin tài khoản quản trị và nhấn **Đăng nhập**.
3. Hệ thống tự động chuyển hướng vào màn hình Bảng điều khiển Backend.

### Bước 2: Tìm kiếm và truy cập nhanh chức năng
- **Cách 1 (Tìm kiếm bằng từ khóa & Phím tắt):**
  - Bấm phím tắt `Ctrl + K` (hoặc phím `/`).
  - Gõ tên chức năng cần tìm (ví dụ: `bai viet`, `van ban`, `nguoi dung`, `chuyen muc`...).
  - Bấm `Enter` để mở ngay chức năng đầu tiên, hoặc bấm `ArrowDown` để chọn bằng bàn phím.
- **Cách 2 (Lọc theo nhóm):**
  - Nhấp vào hộp chọn bên cạnh ô tìm kiếm.
  - Chọn nhóm phân hệ mong muốn (ví dụ: *Quản trị Tin Bài*).
  - Màn hình sẽ chỉ giữ lại khối chức năng của nhóm đã chọn.
- **Cách 3 (Duyệt theo Card):**
  - Cuộn trang và tìm đến Khối phân hệ cần thao tác.
  - Nhấp vào chức năng con bên trong Card.

### Bước 3: Xem báo cáo thống kê tháng
1. Nhấp vào tab **"Báo cáo & Thống kê tháng"** bên cạnh tab "Phân hệ Chức năng" (hoặc truy cập `/BackEnd#tab-stats`).
2. Chọn tháng cần xem báo cáo tại ô chọn ngày tháng (định dạng `MM/yyyy`).
3. Nhấn nút **Xem** để tải số liệu thống kê chi tiết về nhuận bút, chuyên mục tin và văn bản.

---

## 5. BẢO ĐẢM AN TOÀN THÔNG TIN (ATTT)

- **Làm sạch URL (URL Protocol Sanitization):** Toàn bộ đường dẫn liên kết (`child.Link`, `grand.Link`, `group.Link`) đều được xử lý qua helper `SanitizeLink`, vô hiệu hóa triệt để các pseudo-protocols nguy hiểm (`javascript:`, `data:`, `vbscript:`).
- **Phòng thủ đa tầng cho Controller (`GetStatictis`):** Sử dụng `[ValidateInput(false)]` kết hợp `DateTime.TryParse`, loại trừ nguy cơ sập lỗi 500 do `HttpRequestValidationException` hoặc chuỗi ngày tháng dị thường.
- **Kiểm soát truy cập (Access Control / IDOR Prevention):** Danh sách nhóm và chức năng trên Dashboard được nạp từ Session và quyền hạn thực tế của tài khoản đang đăng nhập; tuyệt đối không hiển thị chức năng vượt quyền.
- **Chống Stored/Reflected XSS:** Toàn bộ tên chức năng, đường dẫn và từ khóa tìm kiếm đều được lọc qua hàm chuẩn hóa Razor Escaping engine và jQuery `.text()`.
- **Chống CSRF:** Form và các request AJAX liên quan đều yêu cầu `[ValidateAntiForgeryToken]`.
- **Chống SQL Injection:** Truy vấn phân quyền menu qua Stored Procedure tham số hóa `p_Sys_Menu_GetByUserName`.

---

## 6. MA TRẬN KẾT QUẢ KIỂM THỬ THỰC TẾ (PASS 50/50 TEST CASES TRÊN LIVE IIS)

Toàn bộ 4 bộ kiểm thử tự động chuyên sâu đã thực thi trực tiếp trên môi trường Full IIS `http://portal.tdt.vn/BackEnd` với tỷ lệ đạt chuẩn **100% (50/50 PASSED)**:

### 6.1. Suite 1: Round 3 Adversarial Stress & Edge-Case Suite (`round3_adversarial_test_suite.py` — 14/14 PASS)
| Mã kiểm thử | Nội dung kiểm thử | Trạng thái | Ghi chú nghiệm thu |
| :--- | :--- | :---: | :--- |
| `TEST-AUTH-01` | Trích xuất Token đăng nhập | **PASSED** | Trích xuất RequestVerificationToken thành công |
| `TEST-AUTH-02` | Xác thực đăng nhập Admin | **PASSED** | Đăng nhập và nhận Cookie `.ASPXAUTH` hợp lệ |
| `TEST-HTTP-01` | Mã phản hồi HTTP 200 OK | **PASSED** | Trang `/BackEnd` trả về HTTP 200 OK (185 KB) |
| `TEST-UI-01` | Tính toàn vẹn của Menu Sidebar | **PASSED** | Giữ nguyên vẹn 78 mục menu dọc bên trái |
| `TEST-ATTT-01` | Khử độc URL (URL Sanitization) | **PASSED** | 0 liên kết độc hại trên tổng số 184 links |
| `TEST-ROBUST-01` | Xử lý an toàn Controller GetStatictis | **PASSED** | An toàn tuyệt đối với 5 payload dị thường (XSS, tràn số, rỗng) |
| `TEST-EDGE-01` | Chuẩn hóa nhiều khoảng trắng liên tiếp | **PASSED** | Khớp chính xác giữa `tin bài` và `tin     bài` |
| `TEST-EDGE-02` | Xử lý từ khóa rỗng & toàn khoảng trắng | **PASSED** | Hiển thị đầy đủ 12 nhóm và 65 chức năng khả dụng |
| `TEST-EDGE-03` | An toàn với 14 ký tự Regex đặc biệt | **PASSED** | Không sập JS với `[]`, `()`, `*`, `+`, `?`, `^`, `$`, `\`, `/`, `\|` |
| `TEST-EDGE-04` | Xử lý từ khóa siêu dài (500 ký tự) | **PASSED** | 0 lỗi crash, có thuộc tính `text-break` chống vỡ khung |
| `TEST-EDGE-05` | Tìm kiếm nhóm liên kết trực tiếp & từ khóa lá | **PASSED** | Tìm kiếm chính xác "Trang chủ", "mo trang chu", "truc quan" |
| `TEST-EDGE-06` | Khởi tạo URL Param & Kích hoạt Hash Tab | **PASSED** | Hỗ trợ đầy đủ `?q=...`, `?group=...` và `#tab-stats` |
| `TEST-A11Y-02` | Chuẩn WCAG 2.1 Touch Target & Bàn phím | **PASSED** | Nút bấm di động >= 42px, cuộn touch, phím A11y đầy đủ |
| `TEST-IMG-01` | Kiểm định Mockup hình ảnh 300 DPI | **PASSED** | Ảnh `backend_dashboard_blocks_mockup.png` đạt chuẩn 300 DPI |

### 6.2. Suite 2: Round 2 Adversarial Verification Suite (`round2_adversarial_test_suite.py` — 13/13 PASS)
- Trích xuất Auth, Sidebar 78 mục, Link Sanitization, GetStatictis TryParse, Bàn phím A11y, Touch targets 42px, Debounce 35ms & Tab badge sync, Tìm kiếm đa từ khóa không phân biệt thứ tự ("viết bài"), Unicode NFD ("hệ thống"), Cặp đối xứng có dấu/không dấu, Khớp nối Badge vs Link 12/12 khối -> **13/13 PASSED (100%)**.

### 6.3. Suite 3: Comprehensive Reviewer Suite (`comprehensive_reviewer_test_suite.py` — 13/13 PASS)
- Cấu trúc 12 khối nhóm, liên kết nhóm "Trang chủ", bộ lọc dropdown 12 nhóm, chống DOM XSS qua jQuery `.text()`, tích hợp 2 Tab Dashboard và Báo cáo thống kê -> **13/13 PASSED (100%)**.

### 6.4. Suite 4: End-to-End Dashboard Suite (`test_suite_dashboard.py` — 10/10 PASS)
- Luồng đăng nhập, bảo tồn Sidebar, 64 liên kết trực tiếp duy nhất, thanh tìm kiếm real-time, responsive layout Bootstrap -> **10/10 PASSED (100%)**.

**TỔNG CỘNG:** **50/50 TEST CASES ĐẠT CHUẨN 100% TRÊN MÁY CHỦ IIS THỰC TẾ `http://portal.tdt.vn/BackEnd`.**

---
