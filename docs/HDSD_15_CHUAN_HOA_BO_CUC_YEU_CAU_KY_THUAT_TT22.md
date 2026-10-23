# HƯỚNG DẪN SỬ DỤNG VÀ QUẢN TRỊ: CHUẨN HÓA BỐ CỤC, CẤU TRÚC VÀ YÊU CẦU KỸ THUẬT CỔNG THÔNG TIN ĐIỆN TỬ

> **Dự án:** Core Portal Website (DNN Architecture) - CenIT Portal Solution  
> **Căn cứ pháp lý:** Thông tư số 22/2023/TT-BTTTT của Bộ TT&TT & Thông tư số 61/2026/TT-BKHCN của Bộ KH&CN  
> **Tài liệu:** Hướng dẫn Vận hành, Quản trị và Kiểm soát Tiêu chuẩn Cấu trúc, Bố cục & Kỹ thuật  
> **Mã tài liệu:** `docs/HDSD_15_CHUAN_HOA_BO_CUC_YEU_CAU_KY_THUAT_TT22.md`  
> **Phiên bản:** 1.0 - Ngày ban hành: 23/10/2026  
> **Tác giả:** Đội ngũ Kỹ thuật & ATTT Core Portal  

---

## 1. TỔNG QUAN VỀ QUY CHUẨN BỐ CỤC & KỸ THUẬT

Cổng thông tin điện tử (Portal) và Trang thông tin điện tử của cơ quan nhà nước vận hành theo các tiêu chuẩn kỹ thuật nghiêm ngặt nhằm bảo đảm tính thống nhất, khả năng tiếp cận thông tin bình đẳng cho mọi đối tượng công dân (bao gồm người khuyết tật), và kết nối đồng bộ với Trung tâm giám sát Chính phủ số quốc gia.

Hệ thống Core Portal đã được nâng cấp toàn diện để đáp ứng 100% các tiêu chí quy định tại:
1. **Thông tư số 22/2023/TT-BTTTT** (ngày 31/12/2023 của Bộ Thông tin và Truyền thông quy định cấu trúc, bố cục, yêu cầu kỹ thuật cho cổng thông tin điện tử và trang thông tin điện tử của cơ quan nhà nước).
2. **Thông tư số 61/2026/TT-BKHCN** (ngày 15/10/2026 của Bộ Khoa học và Công nghệ quy định cấu trúc, bố cục, yêu cầu kỹ thuật cho cổng thông tin điện tử và trang thông tin điện tử theo Luật Chuyển đổi số số 148/2025/QH15).

```mermaid
graph TD
    User["Công Dân & Doanh Nghiệp"] --> HeaderBar["1. Thanh Tiện Ích Tiếp Cận (Top Accessibility Bar)<br/>- Đổi cỡ chữ A-/A/A+<br/>- Tương phản cao High Contrast<br/>- Đọc tự động Text-to-Speech<br/>- Hộp tìm kiếm nhanh Quick Search"]
    User --> MainNav["2. Khung Điều Hướng Đa Cấp (Header & Menu)<br/>- Quốc hiệu, Huy hiệu, 2 dòng tiêu đề<br/>- Menu ngang thả xuống đa cấp<br/>- Chuyển đổi đa ngôn ngữ (vi-VN, en-US)"]
    User --> BodyContent["3. Thân Trang (Main Content Layout)<br/>- Tin nổi bật, Tin chỉ đạo điều hành<br/>- Hệ thống Văn bản QPPL, Dịch vụ công<br/>- Lấy ý kiến dự thảo, Ngân sách, Bản đồ GIS"]
    User --> FooterArea["4. Chân Trang Chuẩn Pháp Lý (Footer Legal Area)<br/>- Cơ quan chủ quản, Đơn vị vận hành<br/>- Người chịu trách nhiệm nội dung (Trưởng BBT)<br/>- Giấy phép số 68/GP-TTĐT cấp ngày 15/01/2024<br/>- Thời gian cập nhật gần nhất<br/>- Mạng lưới Cổng thành viên Hub-and-Spoke<br/>- Kênh Zalo OA, Fanpage, Youtube"]
    HeaderBar -.-> EMC["5. Kết Nối Giám Sát Chính Phủ Số (EMC)<br/>- Mã theo dõi JavaScript ngầm<br/>- Badge xác thực hiển thị trực quan"]
    BodyContent -.-> DCMI["6. Siêu Dữ Liệu Dublin Core (DCMI)<br/>- 12 thẻ đặc tả theo Phụ lục IV"]
```

---

## 2. CHI TIẾT CÁC THÀNH PHẦN BỐ CỤC CHUẨN HÓA

### 2.1. Khu vực Đầu trang (Header) & Thanh Hỗ trợ Tiếp cận (Accessibility Bar)
Tuân thủ tiêu chuẩn tiếp cận Web **WCAG 2.1 Level AA** và Phụ lục I của Thông tư:
- **Thanh Tiện ích Tiếp cận (Accessibility Bar):** Đặt nổi bật phía trên cùng của Header, bao gồm:
  * Nút `A-`: Giảm cỡ chữ xuống 88% cho người dùng muốn xem giao diện cô đọng.
  * Nút `A`: Trả về cỡ chữ tiêu chuẩn mặc định 100%.
  * Nút `A+`: Tăng cỡ chữ lên 118% hỗ trợ người cao tuổi hoặc người khiếm thị nhìn kém.
  * Nút **Độ tương phản cao (`High Contrast / Dark Mode`)**: Chuyển đổi bảng màu sang nền đen chữ vàng (`#ffff00` trên `#000000`) và liên kết cyan (`#00ffff`), đáp ứng độ tương phản trên `7:1`.
  * Nút **Đọc toàn trang (`Text-to-Speech`)**: Tích hợp Web Speech API tự động đọc nội dung bài viết và giao diện thành giọng nói tiếng Việt chuẩn.
- **Hộp Tìm kiếm Nhanh (Quick Search Box):** Ô tìm kiếm tích hợp ngay trên Header, cho phép tìm kiếm nhanh qua từ khóa tới bộ lọc bài viết, văn bản và thủ tục hành chính.

### 2.2. Khu vực Chân trang (Footer) Chuẩn Pháp Lý (Điều 4 Khoản 7)
Chân trang hiển thị đầy đủ, minh bạch các thông tin bắt buộc theo luật định:
1. **Tên cơ quan chủ quản:** `@Lang.T("Footer_GoverningBody_Value")`
2. **Đơn vị quản lý, vận hành:** `@Lang.T("Footer_OrgName")`
3. **Người chịu trách nhiệm chính về nội dung:** `@Lang.T("Footer_ContentManager_Value")` (Trưởng Ban Biên tập).
4. **Giấy phép hoạt động:** `Giấy phép số: 68/GP-TTĐT do Cục PTTH&TTĐT cấp ngày 15/01/2024`.
5. **Thông tin liên hệ hành chính:** Địa chỉ trụ sở, số điện thoại, hộp thư điện tử chính thức, tên miền website.
6. **Thời gian cập nhật gần nhất:** Hiển thị tự động ngày giờ cập nhật nội dung của cổng.
7. **Kênh mạng xã hội chính thức:** Biểu tượng liên kết tới Zalo OA, Fanpage Facebook và Kênh Youtube của cơ quan.

### 2.3. Tích hợp Hệ thống Giám sát Chính phủ số (EMC - Điều 4 Khoản 4)
- **Mã nhúng giám sát ngầm:** Tự động kích hoạt đối tượng `window._emcSettings` trong thẻ `<head>`, đồng bộ chỉ số hiệu năng và đo lường lưu lượng về hệ thống EMC quốc gia.
- **Huy hiệu kết nối (EMC Compliant Badge):** Hiển thị trực quan tại Chân trang với đèn LED xanh nhấp nháy (`emc-dot`), khẳng định trạng thái kết nối thông suốt với Hệ thống Giám sát Chính phủ số.

### 2.4. Mạng lưới Cổng Thành Viên Liên Thông (Hub-and-Spoke - Điểm g Khoản 7 Điều 4)
- Quy định: Cổng chính phải có đường dẫn tới các trang/cổng thành viên; cổng thành viên phải có đường dẫn quay về cổng chính.
- Triển khai: Dropdown điều hướng nhanh **"CỔNG THÀNH VIÊN TRỰC THUỘC"** cho phép người dân chuyển hướng trực tiếp tới các Sở chuyên ngành (Khoa học & Công nghệ, TT&TT, Tài chính, Nội vụ...) và UBND các Thành phố/Huyện trực thuộc.

### 2.5. Siêu Dữ Liệu Đặc Tả Dublin Core Metadata (Phụ lục IV)
Nhúng trực tiếp vào thẻ `<head>` của trang chủ và các trang bài viết:
```html
<link rel="schema.DC" href="http://purl.org/dc/elements/1.1/" />
<meta name="DC.Title" content="Portal T - Cổng Thông Tin Điện Tử Chính Quyền Số" />
<meta name="DC.Creator" content="Portal T - Ban Biên Tập" />
<meta name="DC.Subject" content="chinh quyen so, tin tuc, dich vu cong, thu tuc hanh chinh" />
<meta name="DC.Description" content="Cổng Thông Tin Điện Tử Chính Quyền Số Portal T" />
<meta name="DC.Publisher" content="Ủy ban nhân dân Portal T" />
<meta name="DC.Date" scheme="W3CDTF" content="2026-10-23" />
<meta name="DC.Type" scheme="DCMIType" content="Text" />
<meta name="DC.Format" scheme="IMT" content="text/html" />
<meta name="DC.Identifier" scheme="URI" content="http://localhost:8088/" />
<meta name="DC.Language" scheme="RFC3066" content="vi-VN" />
<meta name="DC.Coverage" content="Việt Nam" />
<meta name="DC.Rights" content="Bản quyền thuộc về Portal T" />
```

---

## 3. HƯỚNG DẪN CẤU HÌNH DÀNH CHO QUẢN TRỊ VIÊN

Quản trị viên có thể tùy biến các thông số pháp lý trực tiếp tại bảng `Sys_Messages` hoặc `Sys_Configs` trên cơ sở dữ liệu:

| Khóa Cấu Hình | Bảng Lưu Trữ | Giá Trị Mẫu | Mô Tả Nghiệp Vụ |
|:---|:---:|:---|:---|
| `Footer_License_Value` | `Sys_Messages` | `Giấy phép số: 68/GP-TTĐT do Cục PTTH&TTĐT cấp ngày 15/01/2024` | Thông tin số giấy phép hoặc Quyết định thành lập cổng |
| `Footer_ContentManager_Value` | `Sys_Messages` | `Trưởng Ban Biên Tập: Giám đốc Cổng Thông tin điện tử Portal T` | Họ tên và chức danh người chịu trách nhiệm chính xuất bản |
| `Footer_EMC_Label` | `Sys_Messages` | `Đã kết nối Hệ thống Giám sát, đo lường Chính phủ số (Hệ thống EMC)` | Nhãn giải thích trạng thái EMC |
| `EMC_Tracking_Code` | `Sys_Configs` | `<script id="emc-tracking">...</script>` | Đoạn mã Script do Bộ TT&TT / Cục Chuyển đổi số cấp |
| `Portal_Social_Zalo` | `Sys_Configs` | `https://zalo.me/portalt_official` | Đường dẫn tài khoản Zalo OA cơ quan |
| `Portal_Social_Facebook` | `Sys_Configs` | `https://facebook.com/portalt.official` | Đường dẫn trang Fanpage chính thức |

> [!NOTE]
> Sau khi điều chỉnh dữ liệu trong CSDL, quản trị viên chỉ cần thực hiện **Recycle Application Pool** trên IIS hoặc khởi động lại IIS Express để làm tươi bộ nhớ đệm In-Memory RAM.

---

## 4. KẾT QUẢ ĐO KIỂM OBSCURA CDP & TÍNH NĂNG TƯƠNG TÁC

Kiểm thử tự động trên giao thức Chrome DevTools Protocol (`ws://127.0.0.1:9222`):
- **Desktop (1920x1080):** 100% các thành phần Header, Accessibility, EMC Badge, License và Dropdown cổng thành viên hiển thị chuẩn xác.
- **Tương tác Accessibility:**
  * Kích hoạt `A+`: Thẻ `<body>` nhận class `portal-font-lg`, toàn bộ font chữ tự động tăng tỷ lệ mượt mà.
  * Kích hoạt `High Contrast`: Thẻ `<body>` nhận class `portal-high-contrast`, nền chuyển sang màu đen sâu và chữ vàng tương phản cao.
- **Mobile Responsive (375x812):** Giao diện co giãn tự động theo chuẩn Responsive Design, không xuất hiện thanh cuộn ngang (`scrollWidth = clientWidth = 375px`).

---

## 5. DANH MỤC HÌNH ẢNH MINH CHỨNG (300 DPI)

Toàn bộ ảnh chụp kiểm thử thực tế và sơ đồ kiến trúc 300 DPI được lưu trữ tại `docs/images/compliance_tt22/`:
1. `01_frontend_home_standard_desktop.png`: Giao diện Cổng chuẩn mực trên Desktop 1920x1080.
2. `02_frontend_home_high_contrast_desktop.png`: Giao diện chế độ Tương phản cao (High Contrast / Dark Mode).
3. `03_frontend_home_mobile.png`: Giao diện Cổng trên thiết bị di động (Mobile 375x812).
4. `04_backend_dashboard_desktop.png`: Giao diện Quản trị BackEnd Dashboard.
5. `05_compliance_architecture_300dpi.png`: Sơ đồ kiến trúc cấu trúc, bố cục và yêu cầu kỹ thuật độ phân giải cao 300 DPI.
