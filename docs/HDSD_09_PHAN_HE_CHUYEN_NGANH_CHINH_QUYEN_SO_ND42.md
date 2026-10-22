# HƯỚNG DẪN SỬ DỤNG - PHÂN HỆ CHUYÊN NGÀNH CHÍNH QUYỀN SỐ (NGHỊ ĐỊNH 42/2022/NĐ-CP)

Tài liệu hướng dẫn quản trị viên và người dân/doanh nghiệp khai thác 7 phân hệ chuyên ngành phục vụ công khai minh bạch thông tin chính quyền địa phương trên hệ thống **PortalT** (Core Portal Website).

---

## 1. TỔNG QUAN PHÂN HỆ
Tuân thủ **Nghị định số 42/2022/NĐ-CP** ngày 24/06/2022 của Chính phủ quy định về việc cung cấp thông tin và dịch vụ công trực tuyến của cơ quan nhà nước trên môi trường mạng, hệ thống cung cấp 7 phân hệ chuyên ngành:

1. **Công khai Ngân sách Nhà nước (`BudgetModule` - E8-01)**: Dự toán, quyết toán thu - chi ngân sách theo biểu mẫu Thông tư Bộ Tài chính, hỗ trợ tải XML dữ liệu mở và PDF/Excel.
2. **Bản đồ số Quy hoạch Đô thị GIS (`PlanningModule` - E8-02)**: Bản đồ GIS tương tác Leaflet (WGS-84), hiển thị lớp quy hoạch vùng/phân khu (GeoJSON/Polygon), tải bản vẽ kỹ thuật CAD/PDF.
3. **Danh bạ Doanh nghiệp Địa phương (`EnterpriseModule` - E8-03)**: Tra cứu thông tin pháp lý doanh nghiệp, mã số thuế, ngành nghề kinh doanh, vốn điều lệ và tình trạng hoạt động.
4. **Quản lý Đề án / Dự án Đầu tư Công (`PublicProjectModule` - E8-04)**: Giám sát danh mục dự án đầu tư công, chủ đầu tư, tiến độ giải ngân vốn NSNN và các mốc triển khai.
5. **Cơ sở dữ liệu Đề tài KH&CN (`ScienceTopicModule` - E8-05)**: Danh mục đề tài nghiên cứu khoa học, chuyển giao công nghệ, bản quyền sở hữu trí tuệ và ứng dụng thực tiễn.
6. **Thủ tục Hành chính & DVC Trực tuyến (`AdminProcedureModule` - E8-06)**: Chuẩn hóa TTHC phân cấp Một phần / Toàn trình, tích hợp nút "Nộp hồ sơ trực tuyến" liên thông Cổng Dịch vụ công Quốc gia (DVCQG).
7. **Công báo Điện tử (`OfficialGazetteModule` - E8-07)**: Phát hành số công báo định kỳ, mục lục văn bản QPPL, tích hợp trình đọc lật trang 3D Flipbook HTML5 tương thích cảm ứng PC và Mobile.

---

## 2. HƯỚNG DẪN CẤU HÌNH & QUẢN TRỊ TRÊN DNN PORTAL

### 2.1. Thêm module vào trang nội dung
1. Đăng nhập với tài khoản Quản trị cổng (`Administrator` hoặc `Host`).
2. Điều hướng tới trang chuyên trang chuyên ngành cần đặt module (ví dụ: `/chuyen-nganh/ngan-sach`).
3. Mở thanh công cụ DNN, chọn **Add Module** (hoặc chọn Control từ danh mục điều khiển).
4. Kéo thả Control tương ứng vào Pane hiển thị mong muốn.

### 2.2. Cấu hình ViewTemplate cho từng Module
Tại thanh công cụ Module Header, nhấn biểu tượng **Cài đặt (Gear/Config)**:
- **Tiêu đề Module (`ModuleTitle`)**: Nhập tiêu đề tùy biến hiển thị trên cổng.
- **Mẫu giao diện (`ViewTemplate`)**: Chọn một trong các mẫu giao diện được hỗ trợ:
  - `BudgetModule`: `_BudgetSummary` (Tổng hợp & KPI), `_BudgetTable` (Bảng số liệu chi tiết), `_BudgetReports` (Danh mục báo cáo ban hành).
  - `PlanningModule`: `_PlanningMap` (Bản đồ số Leaflet), `_PlanningGrid` (Lưới thẻ đồ án), `_PlanningDetail` (Hồ sơ quy hoạch).
  - `EnterpriseModule`: `_EnterpriseDirectory` (Danh bạ phân nhóm), `_EnterpriseSearch` (Thanh tra cứu nhanh), `_EnterpriseDetail` (Hồ sơ pháp lý doanh nghiệp).
  - `PublicProjectModule`: `_ProjectList` (Danh sách dự án), `_ProjectProgress` (Tiến độ giải ngân vốn), `_ProjectDetail` (Hồ sơ dự án & mốc tiến độ).
  - `ScienceTopicModule`: `_SciTopicList` (Danh sách đề tài), `_SciTopicDetail` (Chi tiết đề tài), `_SciTopicTransfer` (Chuyển giao công nghệ).
  - `AdminProcedureModule`: `_ProcedureSearch` (Bộ lọc tìm kiếm TTHC), `_ProcedureList` (Danh mục thủ tục), `_ProcedureDetail` (Hướng dẫn & Nộp trực tuyến).
  - `OfficialGazetteModule`: `_GazetteFlipbook` (Sách lật 3D), `_GazetteArchive` (Kho lưu trữ công báo), `_GazetteDocList` (Mục lục văn bản QPPL).
- **Lớp CSS tùy biến (`CustomCssClass`)**: Bổ sung class giao diện riêng nếu cần tích hợp Skin/Theme.
- Nhấn **Lưu cấu hình** để áp dụng.

---

## 3. HƯỚNG DẪN KHAI THÁC DÀNH CHO CÔNG DÂN & DOANH NGHIỆP

### 3.1. Tra cứu và Xuất Dữ liệu Ngân sách Nhà nước
1. Truy cập trang Ngân sách Nhà nước.
2. Lựa chọn **Năm ngân sách** (2026, 2025, 2024...) tại menu thả xuống.
3. Xem thẻ tóm tắt KPI: Tổng dự toán thu, Tổng dự toán chi, Tỷ lệ cân đối.
4. Xem bảng chi tiết chỉ tiêu kinh tế theo chuẩn biểu mẫu Thông tư Bộ Tài chính.
5. Nhấn nút **Xuất XML (BTC)** để tải tệp dữ liệu mở định dạng XML tiêu chuẩn.
6. Nhấn nút **Tải tệp đính kèm (PDF)** để tải toàn văn quyết định phê duyệt.

### 3.2. Khai thác Bản đồ số Quy hoạch Đô thị (GIS)
1. Truy cập trang Quy hoạch Đô thị.
2. Chọn loại quy hoạch: Quy hoạch chung (1/10000), Quy hoạch phân khu (1/2000), Quy hoạch chi tiết (1/500).
3. Bản đồ số Leaflet hiển thị ranh giới đồ án bằng đường viền màu xanh lá cây và các phân khu chức năng bằng đa giác màu xanh dương.
4. Nhấn trực tiếp vào từng vùng/thửa đất trên bản đồ để xem Pop-up thông tin:
   - Tên phân khu, Chức năng sử dụng đất.
   - Mật độ xây dựng (%), Chiều cao tối đa (m), Tầng cao tối đa.
5. Nhấn nút **Tải bản vẽ CAD** hoặc **Thuyết minh PDF** để tải tài liệu kỹ thuật.

### 3.3. Tra cứu Thủ tục Hành chính & Nộp Hồ sơ Trực tuyến
1. Truy cập chuyên mục Thủ tục Hành chính.
2. Chọn **Cơ quan giải quyết** (UBND Tỉnh/Thành phố, Sở Thông tin & Truyền thông, Sở Kế hoạch & Đầu tư, Sở Xây dựng...) hoặc **Lĩnh vực**.
3. Chọn mức độ dịch vụ: **DVC Một phần** hoặc **DVC Toàn trình**.
4. Nhấn **Xem hướng dẫn** để nắm rõ trình tự thực hiện, thời hạn giải quyết và căn cứ pháp lý.
5. Tải biểu mẫu tờ khai chuẩn `.docx` tại mục **Biểu mẫu tờ khai đính kèm**.
6. Nhấn nút **Nộp hồ sơ trực tuyến qua Cổng DVCQG** để tự động chuyển tiếp sang Cổng Dịch vụ công Quốc gia với đúng mã thủ tục hành chính.

### 3.4. Đọc Công báo Điện tử 3D Flipbook
1. Truy cập chuyên mục Công báo Điện tử.
2. Chọn năm phát hành và số công báo mong muốn.
3. Trình đọc Flipbook HTML5 hiển thị giao diện 2 trang sách lật trực quan:
   - Trên máy tính: Nhấn mũi tên Trái/Phải hoặc click mép trang để lật.
   - Trên thiết bị di động/màn hình cảm ứng: Vuốt ngón tay (Swipe) sang trái/phải để lật trang.
4. Nhấn **Mục lục văn bản** để chuyển nhanh đến văn bản QPPL cần tra cứu.
5. Nhấn **Tải file PDF gốc** để lưu trữ tài liệu có chữ ký số.

---

## 4. BẢO TRÌ VÀ SAO LƯU DỮ LIỆU
- **CSDL SQL Server**: 14 bảng dữ liệu lưu trữ tại database `coreportal.cenit.vn`. Sao lưu định kỳ theo kịch bản backup DB chung của cổng.
- **Tệp đính kèm & Bản đồ**: Tệp GeoJSON, CAD, PDF lưu trữ trong thư mục `/Uploads/GovSpecialized/` trên máy chủ web.
