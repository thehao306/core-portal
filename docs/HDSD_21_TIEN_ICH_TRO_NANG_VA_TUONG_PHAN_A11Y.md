# HƯỚNG DẪN VẬN HÀNH TIỆN ÍCH TRỢ NĂNG (A11Y) & BẢO TOÀN GIAO DIỆN CỔNG TTĐT

> **Tài liệu:** `docs/HDSD_21_TIEN_ICH_TRO_NANG_VA_TUONG_PHAN_A11Y.md`  
> **Dự án:** Core Portal Website (`CenIT.CMS.Solution` — Kiến trúc DNN & Chuẩn ATTT)  
> **Tiêu chuẩn tuân thủ:** Thông tư 22/2023/TT-BTTTT & WCAG 2.1 AA / AAA  

---

## 1. Mục Đích & Nguyên Lý Cách Ly Layout

Để hỗ trợ người cao tuổi và người khiếm thị theo đúng quy định của Nhà nước mà không làm biến dạng mỹ thuật và màu cờ sắc áo của Cổng TTĐT, hệ thống áp dụng cơ chế **Cách ly khu vực áp dụng (Scoped Layout Isolation)**:

![Sơ đồ kiến trúc cách ly giao diện trợ năng](images/accessibility_layout_isolation.png)

1. **Khu vực bảo vệ bất biến (Protected Chrome Area):**
   - **Header & Banner:** Quốc huy, tên cơ quan chính quyền (`.gov-title-1`, `.gov-title-2`), dải màu vàng kim (`#f7ce6f`) và ảnh phong cảnh slide được bảo toàn 100% màu sắc và vị trí.
   - **Thanh Menu ngang:** Cố định tuyệt đối trên **1 hàng duy nhất** (`flex-wrap: nowrap !important;`), không bị co giãn vỡ dòng khi người dùng phóng to cỡ chữ.
   - **Chân trang (Footer):** Giữ nguyên thông tin bản quyền và liên kết hạ tầng.

2. **Khu vực áp dụng trợ năng (Target Content Area):**
   - Áp dụng phạm vi hẹp cho các khối đọc nội dung: `.page-content`, `.box-article`, `.dnn-pane`, `article`, `.detail-content`.

---

## 2. Chi Tiết Tính Năng

### 2.1. Tăng Giảm Cỡ Chữ (Font Size Accessibility)
- **`A-` (Cỡ nhỏ - 13.5px):** Dành cho màn hình độ phân giải thấp hoặc người muốn đọc nhiều thông tin trên 1 màn hình.
- **`A` (Cỡ chuẩn - 15px):** Cỡ chữ mặc định theo typography chính quyền.
- **`A+` (Cỡ lớn - 17px, line-height 1.65):** Giúp người cao tuổi dễ đọc các bài báo, tin tức mà không cần zoom toàn bộ trình duyệt. Cỡ chữ trong Menu và Header vẫn giữ chuẩn, ngăn ngừa hoàn toàn hiện tượng vỡ khung.

### 2.2. Chế Độ Tương Phản Cao Chuẩn Cổng TTĐT (High Contrast Reading Mode)
- **Phong cách:** Chuyển sang nền sáng tinh khiết `#ffffff`, chữ đen tuyền đậm nét `#000000` (font-weight 500) và liên kết màu xanh đậm `#002d9c` có gạch chân.
- **Đạt chuẩn:** Đạt tỷ lệ tương phản độ chói $> 7:1$ (chuẩn khắt khe nhất của WCAG AAA).
- **Khắc phục lỗi cũ:** Loại bỏ hoàn toàn bảng màu neon vàng trên nền đen làm sai lệch mã màu logo, banner và giao diện.

---

## 3. Lưu Trữ Trạng Thái Người Dùng
- Trạng thái được lưu trong `localStorage` (`portal_font_size` và `portal_high_contrast`), tự động ghi nhớ và kích hoạt lại khi người dùng duyệt qua các chuyên mục khác nhau.
- Nút bấm trên thanh Header tự động phản hồi trạng thái sáng màu vàng kim (`.active`) để thông báo tính năng đang bật.
