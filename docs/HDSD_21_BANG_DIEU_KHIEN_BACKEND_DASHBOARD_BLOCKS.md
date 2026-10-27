# HƯỚNG DẪN VẬN HÀNH: BẢNG ĐIỀU KHIỂN QUẢN TRỊ BACKEND DASHBOARD (BLOCKS & TÌM KIẾM NHANH)

---

## 1. TỔNG QUAN

Hệ thống Quản trị Backend (`/BackEnd` — `Areas/BackEnd/Views/Home/Index.cshtml`) trong nền tảng Core Portal Website (`CenIT.CMS.Solution`) đã được nâng cấp toàn diện từ màn hình thống kê đơn thuần thành **Bảng điều khiển Trung tâm phân theo từng Khối (Blocks/Cards)** tương ứng với các nhóm Menu quản trị mà tài khoản đang đăng nhập được phân quyền.

Nâng cấp này giải quyết triệt để vấn đề danh sách menu dọc (Sidebar) quá dài khi hệ thống tích hợp hàng chục phân hệ (Tin bài, Văn bản, Di sản, Chính quyền số NĐ 42, Tiện ích công dân, AI, Quản trị hệ thống, v.v.), giúp cán bộ quản trị tra cứu tức thì và truy cập 1-Click tới mọi chức năng nghiệp vụ cần thao tác.

---

## 2. SƠ ĐỒ NGHIỆM THU KIẾN TRÚC & MOCKUP TRỰC QUAN

![Sơ đồ nghiệm thu Backend Dashboard Blocks](images/backend_dashboard_blocks_mockup.png)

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
  - Tên nhóm Cấp 1 in đậm, màu sắc trang nhã.
  - Huy hiệu (Badge) hiển thị chính xác số lượng chức năng con bên trong.
  - Danh sách các mục Cấp 2 và Cấp 3 được thụt lề có cấu trúc cây, bấm là chuyển thẳng tới URL chức năng tương ứng.
- **Bảo tồn thói quen người dùng:** Thanh Menu dọc bên trái (Sidebar) vẫn được giữ nguyên 100% và hoạt động song song mượt mà.

### 3.2. Thanh tìm kiếm & Bộ lọc nhanh Real-Time (Requirement R2)
- **Hỗ trợ gõ tiếng Việt CÓ DẤU hoặc KHÔNG DẤU 100%:**
  - Ví dụ gõ `tin bai` hay `tin bài` đều lọc tức thì ra "Quản lý bài viết", "Quản lý chuyên mục tin bài", "Thể loại tin bài"...
  - Ví dụ gõ `van ban` hay `văn bản` đều lọc tức thì ra "Quản lý văn bản", "Loại văn bản", "Nơi ban hành"...
  - Ví dụ gõ `cau hinh` hay `cấu hình` đều lọc tức thì ra "Cấu hình hệ thống", "Cấu hình ứng dụng", "Cấu hình Template"...
- **Lọc theo nhóm qua Dropdown:** Cho phép chọn xem duy nhất 1 nhóm phân hệ cụ thể hoặc Tất cả các nhóm.
- **Phản hồi tức thì 0ms (Client-side Engine):** Không phát sinh request lên server khi người dùng gõ từ khóa, ẩn/hiển thị tức thời các item và block.
- **Bộ đếm kết quả:** Cập nhật theo thời gian thực: *"Tìm thấy X chức năng trong Y nhóm"*.
- **Phím tắt nhanh:** Bấm `Ctrl + K` hoặc phím `/` ở bất kỳ đâu để nhảy ngay con trỏ vào ô tìm kiếm.

### 3.3. Tích hợp 2 Tab chuyển đổi tiện ích
- **Tab 1 — "Phân hệ Chức năng":** Bảng điều khiển Khối và thanh Tìm kiếm nhanh (mặc định mở).
- **Tab 2 — "Báo cáo & Thống kê tháng":** Bảng biểu số liệu thống kê tác giả, nhuận bút, số lượng tin bài và văn bản theo tháng với bộ chọn Datepicker tiếng Việt.

---

## 4. HƯỚNG DẪN SỬ DỤNG CHO CÁN BỘ QUẢN TRỊ

### Bước 1: Đăng nhập vào hệ thống
1. Mở trình duyệt web truy cập địa chỉ: `http://portal.tdt.vn/BackEnd` (hoặc `http://portal.tdt.vn/Login`).
2. Nhập thông tin tài khoản quản trị và nhấn **Đăng nhập**.
3. Hệ thống tự động chuyển hướng vào màn hình Bảng điều khiển Backend.

### Bước 2: Tìm kiếm và truy cập nhanh chức năng
- **Cách 1 (Tìm kiếm bằng từ khóa):**
  - Nhấp chuột vào ô tìm kiếm ở đầu trang (hoặc nhấn phím `Ctrl + K`).
  - Gõ tên chức năng cần tìm (ví dụ: `bai viet`, `van ban`, `nguoi dung`, `chuyen muc`...).
  - Các khối và chức năng không liên quan sẽ tự động ẩn đi, các chức năng khớp từ khóa sẽ hiển thị nổi bật.
  - Nhấp trực tiếp vào tên chức năng để chuyển ngay tới trang làm việc.
- **Cách 2 (Lọc theo nhóm):**
  - Nhấp vào hộp chọn bên cạnh ô tìm kiếm.
  - Chọn nhóm phân hệ mong muốn (ví dụ: *Quản trị Tin Bài*).
  - Màn hình sẽ chỉ giữ lại khối chức năng của nhóm đã chọn.
- **Cách 3 (Duyệt theo Card):**
  - Cuộn trang và tìm đến Khối phân hệ cần thao tác.
  - Nhấp vào chức năng con bên trong Card.

### Bước 3: Xem báo cáo thống kê tháng
1. Nhấp vào tab **"Báo cáo & Thống kê tháng"** bên cạnh tab "Phân hệ Chức năng".
2. Chọn tháng cần xem báo cáo tại ô chọn ngày tháng (định dạng `MM/yyyy`).
3. Nhấn nút **Xem** để tải số liệu thống kê chi tiết về nhuận bút, chuyên mục tin và văn bản.

---

## 5. BẢO ĐẢM AN TOÀN THÔNG TIN (ATTT)

- **Kiểm soát truy cập (Access Control / IDOR Prevention):** Danh sách nhóm và chức năng trên Dashboard được nạp từ Session và quyền hạn thực tế của tài khoản đang đăng nhập; tuyệt đối không hiển thị chức năng vượt quyền.
- **Chống Stored/Reflected XSS:** Toàn bộ tên chức năng, đường dẫn và biểu tượng đều được lọc qua hàm chuẩn hóa `HttpUtility.HtmlAttributeEncode` và Razor Escaping engine.
- **Chống CSRF:** Form và các request AJAX liên quan đều yêu cầu `[ValidateAntiForgeryToken]`.
- **Chống SQL Injection:** Truy vấn phân quyền menu qua Stored Procedure tham số hóa `p_Sys_Menu_GetByUserName`.

---

## 6. KẾT QUẢ KIỂM THỬ THỰC TẾ (13/13 TEST CASES PASSED)

Bộ kiểm thử tự động chuyên sâu `scratch/comprehensive_reviewer_test_suite.py` đã thực thi kiểm tra trực tiếp trên môi trường Full IIS `http://portal.tdt.vn/BackEnd` với kết quả:

| Mã kiểm thử | Tên bài kiểm thử | Trạng thái | Ghi chú nghiệm thu |
| :--- | :--- | :---: | :--- |
| `TEST-AUTH-01` | Trích xuất Token đăng nhập | **PASSED** | Đạt, trích xuất token chống CSRF thành công |
| `TEST-AUTH-02` | Xác thực đăng nhập Admin | **PASSED** | Đạt, phát hành cookie `.ASPXAUTH` thành công |
| `TEST-HTTP-01` | Mã phản hồi HTTP 200 OK | **PASSED** | Đạt, truy cập `/BackEnd` trả về mã 200 OK (179 KB) |
| `TEST-UI-01` | Thanh Menu Sidebar bên trái | **PASSED** | Đạt, Sidebar giữ nguyên 78 mục menu dọc |
| `TEST-BLOCKS-01` | Hiển thị các Block phân nhóm | **PASSED** | Đạt, hiển thị đầy đủ 12 nhóm chức năng phân quyền |
| `TEST-CONSIST-01` | Khớp nối số liệu Badge và Body | **PASSED** | Đạt 100% khớp nối giữa huy hiệu đếm và số nút truy cập |
| `TEST-SEARCH-01` | Tìm kiếm khối liên kết trực tiếp (Trang chủ) | **PASSED** | Đạt, tìm kiếm 'Trang chủ' ra chính xác 1 khối và 1 nút |
| `TEST-SEARCH-02` | Tìm kiếm tiếng Việt tổ hợp NFD | **PASSED** | Đạt, chuẩn hóa NFD tìm kiếm 'hệ thống' chuẩn xác |
| `TEST-SEARCH-03` | Tính tương đương có dấu và không dấu | **PASSED** | Đạt 100% đối sánh giữa các cặp từ khóa tiếng Việt |
| `TEST-FILTER-01` | Lọc nhóm chức năng qua Dropdown | **PASSED** | Đạt, toàn bộ 12 nhóm lọc ra đúng khối tương ứng |
| `TEST-ATTT-01` | Phòng chống lỗ hổng DOM XSS | **PASSED** | Đạt, từ khóa tìm kiếm được escape qua `.text()` an toàn |
| `TEST-RESP-01` | Khung lưới hiển thị Responsive | **PASSED** | Đạt, hiển thị 3 cột trên PC (col-xl-4), 1 cột Mobile (col-12) |
| `TEST-TABS-01` | Tích hợp 2 Tab & Thống kê tháng | **PASSED** | Đạt, Tab Phân hệ & Tab Thống kê số liệu hoạt động hoàn hảo |


---
