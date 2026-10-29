# HƯỚNG DẪN QUẢN TRỊ & VẬN HÀNH: TÙY CHỈNH CỠ CHỮ 3 CẤP, KIỂM SOÁT ICON MENU & TÌM KIẾM TIN BÀI CHUẨN CỔNG TTĐT

> **Tài liệu:** `docs/HDSD_22_TUY_CHINH_CO_CHU_MENU_ICON_VA_TIM_KIEM.md`  
> **Dự án:** Nâng cấp Nền tảng Core Portal Website (`CenIT.CMS.Solution` — Mô hình DNN + Chuẩn ATTT)  
> **Cập nhật lần cuối:** 29/10/2026 21:25 (GMT+7)

---

## 1. TỔNG QUAN NÂNG CẤP HỆ THỐNG

Tài liệu này hướng dẫn chi tiết quy trình quản trị, cấu hình và vận hành 3 tính năng quan trọng vừa được chuẩn hóa theo quy chuẩn Cổng thông tin điện tử:

1. **Kiểm soát hiển thị Icon Menu:** Nhận diện và tuân thủ chặt chẽ cấu hình `IsShowIcon` trong bảng `TU_Menu_Header`. Loại bỏ hoàn toàn icon trái tim mặc định (`fas fa-heart`) khi quản trị viên chọn chế độ Chỉ hiển thị chữ (`IsShowIcon = 2`).
2. **Cơ chế Co giãn Cỡ chữ 3 Cấp:** Hỗ trợ người dùng tăng 3 cấp (+1, +2, +3) và giảm 3 cấp (-1, -2, -3) thông qua cụm 3 nút tinh gọn `[A-]`, `[A]`, `[A+]` trên Header bar, kết hợp lưu trữ `localStorage` và cách ly bảo vệ bố cục website.
3. **Bộ máy Tìm kiếm Tin bài Tối ưu:** Khắc phục lỗi thiếu Stored Procedure, giải phóng xung đột Routing DNN, chuẩn hóa font chữ `--tnt-font` và hỗ trợ từ khóa từ 2 ký tự trở lên quét qua Tiêu đề (`Headline`) và Tóm tắt (`Description`).

![Sơ đồ kiến trúc Menu Icon, Cỡ chữ 3 cấp và Tìm kiếm bài viết](images/menu_font_search_architecture.png)

---

## 2. HƯỚNG DẪN VẬN HÀNH TÍNH NĂNG

### 2.1. Cấu hình Hiển thị Icon Menu (`IsShowIcon`)
Trong bảng điều khiển Quản trị Menu Header (`TU_Menu_Header`):
- **Cấu hình `IsShowIcon = 1` (Only Icon):** Chỉ hiển thị biểu tượng icon, ẩn nhãn chữ.
- **Cấu hình `IsShowIcon = 2` (Only Text):** Chỉ hiển thị nhãn chữ, **tuyệt đối không hiển thị icon** (áp dụng cho hầu hết các menu chuyên mục để giao diện trang trọng, thanh thoát).
- **Cấu hình `IsShowIcon = 3` (Both Icon & Text):** Hiển thị cả icon và nhãn chữ (ví dụ mục "Trang chủ" có icon ngôi nhà `fas fa-home`).

### 2.2. Sử dụng Bộ Công Cụ Co Giãn Cỡ Chữ (A11Y)
Trên thanh tiện ích tiếp cận trên cùng của website:
- **Nút `[A+]` (Tăng cỡ chữ):**
  - Nhấn lần 1: Tăng cấp +1 (+10% cỡ chữ ~ 16.5px).
  - Nhấn lần 2: Tăng cấp +2 (+20% cỡ chữ ~ 18px).
  - Nhấn lần 3: Tăng cấp +3 (+30% cỡ chữ ~ 19.5px - mức tối đa).
- **Nút `[A-]` (Giảm cỡ chữ):**
  - Nhấn liên tiếp để giảm tương ứng qua các cấp -1 (-10% ~ 13.5px), -2 (-17% ~ 12.5px), -3 (-25% ~ 11.5px).
- **Nút `[A]` (Cỡ chữ chuẩn):**
  - Đưa ngay cỡ chữ về mức mặc định 100% (15px).
- **Phạm vi tác động:** Chỉ co giãn nội dung vùng đọc tin tức (`.page-content`, `.box-article`, `article`, `.dnn-pane`), bảo vệ bất biến 100% Header, Thanh menu ngang và Footer.

### 2.3. Tra Cứu & Tìm Kiếm Tin Bài
- **Đường dẫn chuẩn:** `/{culture}/tim-kiem?q={từ_khóa}` (Ví dụ: `http://portal.tdt.vn/vi-vn/tim-kiem?q=Nha+Trang`).
- **Quy tắc từ khóa:** Hỗ trợ từ khóa từ **2 ký tự trở lên** (ví dụ: "Đô", "xe", "tết", "Nha Trang").
- **Phạm vi quét:** Quét qua cả Tiêu đề (`Headline`) và Tóm tắt bài viết (`Description`) của các tin bài đang ở trạng thái Xuất bản (`StatusType = 1`).
- **Phân loại kết quả:** Tự động gom nhóm theo từng Chuyên mục, thống kê số lượng bài viết và cho phép xem chi tiết từng chuyên mục.

---

## 3. KẾT QUẢ KIỂM THỬ NGHIỆM THU (100% PASS)

Toàn bộ các ca kiểm thử tự động đã được thực thi thông qua kịch bản `scratch/test_suite_menu_font_search.py` trên môi trường IIS thực tế `http://portal.tdt.vn`:
1. `TEST 1: Kiểm tra icon Menu`: **100% PASS** (Loại bỏ toàn bộ `fa-heart` thừa).
2. `TEST 2: Kiểm tra 7 lớp CSS cỡ chữ`: **100% PASS** (Đầy đủ từ cấp -3 đến +3 và cách ly layout).
3. `TEST 3: Kiểm tra nút bấm và logic JS`: **100% PASS** (`stepPortalFontSize` hoạt động chuẩn xác).
4. `TEST 4: Kiểm tra tính năng tìm kiếm bài viết`: **100% PASS** (117 bài với 'Nha Trang', 6 bài với 'Đô', thông báo chuẩn khi < 2 ký tự hoặc kết quả rỗng).
5. `TEST 5: Kiểm thử ATTT (XSS, SQLi)`: **100% PASS** (Không crash 500, parameterized SQL, chuẩn hóa font `--tnt-font`).
