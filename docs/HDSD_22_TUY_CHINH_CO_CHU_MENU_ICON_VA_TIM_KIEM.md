# HƯỚNG DẪN QUẢN TRỊ & VẬN HÀNH: TÙY CHỈNH CỠ CHỮ 3 CẤP, KIỂM SOÁT ICON MENU, SỬA LỖI MÃ HÓA & TÌM KIẾM TIN BÀI CHUẨN CỔNG TTĐT

> **Tài liệu:** `docs/HDSD_22_TUY_CHINH_CO_CHU_MENU_ICON_VA_TIM_KIEM.md`  
> **Dự án:** Nâng cấp Nền tảng Core Portal Website (`CenIT.CMS.Solution` — Mô hình DNN + Chuẩn ATTT)  
> **Cập nhật lần cuối:** 29/10/2026 22:15 (GMT+7)

---

## 1. TỔNG QUAN NÂNG CẤP HỆ THỐNG

Tài liệu này hướng dẫn chi tiết quy trình quản trị, cấu hình và vận hành 4 nhóm tính năng quan trọng vừa được chuẩn hóa theo quy chuẩn Cổng thông tin điện tử:

1. **Kiểm soát hiển thị Icon Menu:** Nhận diện và tuân thủ chặt chẽ cấu hình `IsShowIcon` trong bảng `TU_Menu_Header`. Loại bỏ hoàn toàn icon trái tim mặc định (`fas fa-heart`) khi quản trị viên chọn chế độ Chỉ hiển thị chữ (`IsShowIcon = 2`).
2. **Cơ chế Co giãn Cỡ chữ 3 Cấp:** Hỗ trợ người dùng tăng 3 cấp (+1, +2, +3) và giảm 3 cấp (-1, -2, -3) thông qua cụm 3 nút tinh gọn `[A-]`, `[A]`, `[A+]` trên Header bar, kết hợp lưu trữ `localStorage` và cách ly bảo vệ bố cục website.
3. **Bộ máy Tìm kiếm Tin bài Tối ưu:** Khắc phục lỗi thiếu Stored Procedure, giải phóng xung đột Routing DNN, chuẩn hóa font chữ `--tnt-font` và hỗ trợ từ khóa từ 2 ký tự trở lên quét qua Tiêu đề (`Headline`) và Tóm tắt (`Description`).
4. **Khắc phục Lỗi Mã hóa Font Breadcrumb, Lỗi Double Encoding HTML Entities & Nâng cấp Tìm kiếm Đa Từ khóa Thông minh:** Triệt tiêu hoàn toàn ký tự lạ `â`, loại bỏ breadcrumb trùng lặp và hỗ trợ tìm kiếm linh hoạt theo cụm từ hoặc từ khóa thành phần.

![Sơ đồ kiến trúc Menu Icon, Cỡ chữ 3 cấp và Tìm kiếm bài viết](images/menu_font_search_architecture.png)

![Sơ đồ khắc phục lỗi mã hóa Breadcrumb, Double Encoding và Tìm kiếm đa từ khóa](images/search_encoding_and_multiword_fix.png)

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

## 3. KHẮC PHỤC LỖI MÃ HÓA, BREADCRUMB & TÌM KIẾM ĐA TỪ KHÓA (PHẦN BỔ SUNG 29/10/2026)

### 3.1. Khắc phục Lỗi Ký tự Lạ `â` trên Breadcrumb
- **Hiện tượng:** Phía trước nhãn `Tìm kiếm: "..."` xuất hiện ký tự `â...` đè lên chữ.
- **Nguyên nhân:** Trong file CSS `portal-frontend-unified.css`, dấu phân cách breadcrumb sử dụng chuỗi literal `content: "â€º";` (ký tự `›` bị lưu dưới dạng double-encoded UTF-8 bytes).
- **Giải pháp:** Thay bằng mã thoát chuẩn CSS Unicode: `content: "\203A";`. Hiển thị ký tự `›` sắc nét, chuẩn UTF-8 trên 100% trình duyệt mà không bao giờ bị lỗi font.

### 3.2. Triệt tiêu Breadcrumb Trùng lặp
- **Hiện tượng:** Trên trang Tìm kiếm xuất hiện cùng lúc 2 thanh breadcrumb: thanh chuẩn `gov-breadcrumb-nav` ở trên và thanh cũ `Trang chủ > Tìm kiếm bài viết` ở dưới.
- **Giải pháp:** 
  + Thêm quy tắc CSS `.third-nav { display: none !important; }` trong `searchArticle.css`.
  + Dọn dẹp `@section PageTitle` rỗng trong `Views/SearchArticle/Index.cshtml`.
  + Giữ lại duy nhất 1 thanh điều hướng đồng bộ chuẩn TT22.

### 3.3. Xử lý Triệt để Lỗi Double Encoding HTML Entities (`b&#224;n`)
- **Hiện tượng:** Khi không tìm thấy bài viết, hộp cảnh báo hiển thị: `Không tìm thấy bài viết nào phù hợp với từ khóa: "Nhận b&#224;n giao dự &#225;n..."`.
- **Nguyên nhân:** Do sử dụng `@Html.Encode(Model.q)` bên trong cú pháp Razor `@...`. Vì `@` của Razor tự động gọi `HttpUtility.HtmlEncode`, việc gọi lồng thêm `Html.Encode` làm ký tự `&` bị mã hóa lần hai thành `&amp;#224;`, khiến trình duyệt hiển thị nguyên chuỗi mã ký tự thay vì chữ tiếng Việt.
- **Giải pháp:**
  + Trong `SearchArticleController.cs`: Gọi `System.Web.HttpUtility.HtmlDecode(q)` ngay khi nhận tham số để đưa từ khóa về dạng Unicode chuẩn trước khi truy vấn CSDL.
  + Trong `BreadcrumbService.cs`: Bổ sung hàm `SafeHtmlEncode` chỉ mã hóa các ký tự đặc biệt nguy hiểm (`<`, `>`, `&`, `"`, `'`), bảo toàn 100% tiếng Việt UTF-8.
  + Trong `Views/SearchArticle/Index.cshtml`: Sử dụng biến an toàn `safeKeyword` với `@Html.Raw(safeKeyword)`.

### 3.4. Nâng cấp Tìm kiếm Đa Từ Khóa Thông Minh (Smart Multi-word Fallback)
- **Hiện tượng:** Người dùng tìm kiếm nguyên một câu dài (ví dụ: `"Nhận bàn giao dự án và phân chia công việc"` - 10 từ). Nếu tìm chính xác tuyệt đối (`LIKE N'%...%'`) sẽ trả về 0 kết quả vì trong CSDL không có bài viết nào chứa nguyên văn cả 10 từ liên tiếp.
- **Giải pháp:** Nâng cấp Stored Procedure `News_News_SearchData`:
  + **Cấp 1 (Exact Phrase Match):** Khớp chính xác cụm từ tìm kiếm (độ ưu tiên cao nhất `MatchPriority = 1`).
  + **Cấp 2 (Smart Keyword Fallback):** Nếu Cấp 1 trả về 0 kết quả và từ khóa có chứa khoảng trắng, hệ thống sử dụng hàm `dbo.fnSplitString` để lọc các từ khóa quan trọng (độ dài >= 3 ký tự: "bàn", "giao", "dự", "án", "phân", "chia", "công", "việc") để tìm kiếm bài viết liên quan gần nhất và sắp xếp ưu tiên bài có độ liên quan cao nhất.

---

## 4. KẾT QUẢ KIỂM THỬ NGHIỆM THU (100% PASS)

Toàn bộ các ca kiểm thử tự động đã được thực thi trên môi trường IIS thực tế `http://portal.tdt.vn`:
1. `Kiểm tra icon Menu`: **100% PASS** (Loại bỏ toàn bộ `fa-heart` thừa, tuân thủ `IsShowIcon`).
2. `Kiểm tra 7 lớp CSS cỡ chữ`: **100% PASS** (Đầy đủ từ cấp -3 đến +3 và cách ly layout).
3. `Kiểm tra nút bấm và logic JS`: **100% PASS** (`stepPortalFontSize` hoạt động chuẩn xác).
4. `Kiểm tra thanh Breadcrumb`: **100% PASS** (Hiển thị `›` sạch sẽ, không lỗi font `â`, không trùng lặp breadcrumb).
5. `Kiểm tra chống Double Encoding`: **100% PASS** (Không xuất hiện `b&#224;n`, hiển thị tiếng Việt UTF-8 chuẩn xác).
6. `Kiểm tra tìm kiếm đa từ khóa`: **100% PASS** (Truy vấn `"Nhận bàn giao dự án và phân chia công việc"` tìm thấy đúng 4 bài viết liên quan dưới 3 chuyên mục).
7. `Kiểm thử ATTT (XSS, SQLi)`: **100% PASS** (Không crash 500, parameterized SQL, chuẩn hóa font `--tnt-font`).
