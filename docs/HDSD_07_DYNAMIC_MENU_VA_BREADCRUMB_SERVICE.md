# HƯỚNG DẪN QUẢN TRỊ & SỬ DỤNG HỆ THỐNG MENU ĐỘNG & BREADCRUMB SERVICE (`P4`)

> **Hệ thống:** Core Portal Website (`CenIT.CMS.Solution` — Kiến trúc DNN & Chuẩn ATTT)  
> **Mã giai đoạn:** `P4` (Dynamic Menu & Breadcrumb Service — `NAV-01..05`)  
> **Tài liệu tham chiếu:** [task.md](file:///D:/MyProject/core_PortalWebsite/docs/task.md) | [noidungdaxuly.md](file:///D:/MyProject/core_PortalWebsite/noidungdaxuly.md)  
> **Sơ đồ kiến trúc 300 DPI:** ![Kiến trúc Dynamic Menu & Breadcrumb Service](file:///D:/MyProject/core_PortalWebsite/docs/images/nghiem_thu_giai_doan_4_p4.png)

---

## 1. TỔNG QUAN HỆ THỐNG MENU & ĐIỀU HƯỚNG ĐA TẦNG

Trong các cổng thông tin điện tử cơ quan nhà nước, hệ thống điều hướng (Navigation) và đường dẫn cây phân cấp (Breadcrumbs) là hai thành phần then chốt giúp:
1. **Người dùng (Công dân / Doanh nghiệp):** Dễ dàng tra cứu chuyên mục, nắm bắt vị trí trang hiện tại và chuyển hướng nhanh chóng.
2. **Công cụ tìm kiếm (Google / Bing):** Thu thập và lập chỉ mục (index) toàn bộ cây phân cấp của cổng qua dữ liệu cấu trúc `Schema.org BreadcrumbList`.
3. **Quản trị viên:** Quản lý cây trang tập trung (`Sys_Pages`), tự động đồng bộ lên Menu ngang/dọc mà không phải nhập thủ công nhiều lần.
4. **An toàn thông tin:** Tự động lọc ẩn các trang/menu mật hoặc nội bộ đối với người dùng không có quyền xem (`Security Trimming`).

---

## 2. KIẾN TRÚC & TÍNH NĂNG NỔI BẬT

```
                                      ┌────────────────────────────────────────┐
                                      │   DATABASE SQL SERVER 2012 ENTERPRISE  │
                                      │  - Sys_Pages (Cây trang động DNN)      │
                                      │  - TU_Menu_Header (Menu tùy biến)      │
                                      │  - fn_Sys_HasPagePermission (VIEW)     │
                                      └──────────────────┬─────────────────────┘
                                                         │
                                    ┌────────────────────┴────────────────────┐
                                    ▼                                         ▼
                    ┌───────────────────────────────┐         ┌───────────────────────────────┐
                    │      DynamicMenuService       │         │       BreadcrumbService       │
                    │  - Mô hình Hybrid & Auto-Sync │         │  - Tự động truy vết ngược URL │
                    │  - Security Trimming (VIEW)   │         │  - Tự động ẩn trên Trang chủ  │
                    │  - Cắt tỉa nhánh rỗng Pruning │         │  - Sinh Schema.org JSON-LD    │
                    │  - Smart Reverse (chống tràn) │         │  - Responsive Bootstrap col-12│
                    │  - Bộ nhớ đệm RAM Cache 10m   │         │  - Nhúng thẻ <head> Google SEO│
                    └───────────────┬───────────────┘         └───────────────┬───────────────┘
                                    │                                         │
                    ┌───────────────┴───────────────┐                         │
                    ▼                               ▼                         ▼
         ┌─────────────────────┐         ┌─────────────────────┐    ┌─────────────────────┐
         │ Skin _Default       │         │ NavigationControl   │    │ Views/Skins/_Default│
         │ - Menu ngang Header │         │ (4 ViewTemplates)   │    │ - Breadcrumb Bar UI │
         │ - Mobile Drawer     │         │ - _TreeMenu         │    │ - JSON-LD Script    │
         │ - Menu chân trang   │         │ - _AccordionMenu    │    │   trong <head>      │
         └─────────────────────┘         │ - _QuickLinks       │    └─────────────────────┘
                                         │ - _FooterLinks      │
                                         └─────────────────────┘
```

---

## 3. NGUYÊN LÝ HOẠT ĐỘNG CỦA DYNAMIC MENU SERVICE

### 3.1. Mô hình Hỗn hợp Thông minh (Hybrid & Auto-Sync)
- **Cây trang `Sys_Pages` làm gốc:** Khi người quản trị tạo trang mới trong phần mềm quản trị Cổng và tích chọn `[x] Hiển thị trên Menu`, trang đó sẽ tự động xuất hiện trên thanh Menu mà không cần thêm bản ghi thủ công.
- **Tích hợp `TU_Menu_Header`:** Duy trì và liên kết linh hoạt với bảng menu truyền thống để hỗ trợ các menu chuyên mục tin tức sâu, menu liên kết ngoài, hoặc menu có thiết lập đặc thù.
- **Khử trùng lặp:** Tự động loại bỏ các mục menu trùng lặp theo `UrlPath` hoặc `Title`.

### 3.2. Phân quyền hiển thị (Security Trimming & Pruning)
- Trước khi trả về danh sách menu, hệ thống gọi hàm bảo mật SQL Server:  
  `dbo.fn_Sys_HasPagePermission(@PageId, @UserId, 'VIEW')`
- **Quy tắc Deny Wins:** Nếu người dùng (khách vãng lai Anonymous hoặc tài khoản đã đăng nhập) không có quyền xem trang, mục menu đó sẽ **tự động bị ẩn hoàn toàn** khỏi thanh điều hướng.
- **Cắt tỉa nhánh rỗng (Empty Pruning):** Nếu một mục menu cha chứa các mục con, nhưng tất cả mục con đều bị ẩn do không đủ quyền xem, đồng thời bản thân mục cha không có liên kết cụ thể (chỉ là `#`), hệ thống sẽ tự động cắt tỉa ẩn luôn mục cha để tránh tạo ra menu rỗng gây lỗi trải nghiệm.

### 3.3. Bộ nhớ đệm hiệu năng cao (RAM Caching)
- Kết quả cây Menu được lưu trong `HttpRuntime.Cache` với thời gian trượt (sliding expiration) 10 phút.
- Khóa Cache độc lập theo từng ngữ cảnh:  
  `DynamicMenu_{PortalId}_{Culture}_{Location}_{UserId}_{SourceType}`
- **Xóa Cache tức thì (`ClearCache`):** Khi quản trị viên cập nhật cấu hình hoặc lưu trang mới, API `DynamicMenuService.ClearCache(0)` được gọi để làm mới menu tức thì.

---

## 4. HƯỚNG DẪN CẤU HÌNH MODULE NAVIGATIONCONTROL

`NavigationControl` là module chuẩn hóa mới (thay thế hoàn toàn `VerticalMenuControl` và `MenuLienKet`) kế thừa từ `BaseControlController<NavigationConfigModel>`.

### 4.1. 4 Mẫu giao diện (ViewTemplates) hỗ trợ
1. **`_TreeMenu` (Menu cây dọc phân cấp):**
   - Phù hợp đặt ở `LeftPane` hoặc `RightPane`.
   - Hiển thị danh mục theo dạng cây có icon, hỗ trợ mở rộng/thu gọn menu con.
2. **`_AccordionMenu` (Menu Accordion gập mở Bootstrap 4):**
   - Phù hợp cho sidebar thông tin hành chính, cơ cấu tổ chức.
   - Nhấp vào tiêu đề cha để mở bung menu con, tự động đóng các nhóm khác.
3. **`_QuickLinks` (Hộp chọn liên kết nhanh Dropdown):**
   - Thường đặt ở chân trang hoặc thanh công cụ nhanh.
   - Cho phép chọn liên kết từ dropdown `<select>` và tự động mở tab mới.
4. **`_FooterLinks` (Danh sách liên kết chân trang):**
   - Dạng danh sách gọn gàng `<ul><li>` kèm icon mũi tên chuyển trang.

### 4.2. Các bước cấu hình Module trên trang
1. Đăng nhập tài khoản Ban biên tập / Quản trị viên (`User.IsEditor = true`).
2. Kích hoạt **Chế độ biên tập (Edit Mode)** trên Admin Top Bar.
3. Bấm biểu tượng ⚙️ (Bánh răng) trên khối `NavigationControl`.
4. Hộp thoại cấu hình xuất hiện:
   - **Nguồn dữ liệu:** Chọn `Cây trang động (Sys_Pages)`, `Chuyên mục tin tức`, `Menu tùy biến` hoặc `Liên kết nhanh ngoài`.
   - **Mẫu hiển thị (ViewTemplate):** Chọn 1 trong 4 mẫu trên.
   - **Tiêu đề khối:** Nhập tiêu đề hiển thị (VD: *Danh mục chuyên môn*, *Liên kết Sở Ban Ngành*).
   - **Độ sâu tối đa:** Nhập số tầng phân cấp cần hiển thị (VD: `2` hoặc `3`; nhập `0` nếu không giới hạn).
   - **CSS Class tùy biến:** Nhập các lớp Bootstrap bổ sung nếu cần (VD: `shadow-sm mb-3`).
5. Bấm **Lưu cấu hình**. Hệ thống sẽ tự động cập nhật CSDL và làm mới giao diện ngay lập tức.

---

## 5. DỊCH VỤ BREADCRUMB SERVICE & SCHEMA.ORG SEO

### 5.1. Tự động nhận diện ngữ cảnh trang
`BreadcrumbService` phân tích đường dẫn URL và tự động suy diễn chuỗi phân cấp:
- **Trang chủ (`/` hoặc `/vi-vn`):** Tự động ẩn thanh Breadcrumb để giữ giao diện thông thoáng.
- **Trang nội dung tĩnh / động:** Truy vết ngược từ `Sys_Pages` theo chuỗi `ParentId -> ParentId -> Root`.  
  *Ví dụ:* `Trang chủ > Giới thiệu > Cơ cấu tổ chức`.
- **Chuyên mục tin tức (`/chuyen-muc/{slug}`):**  
  *Ví dụ:* `Trang chủ > Tin tức > Kinh tế - Xã hội`.
- **Chi tiết bài viết (`/tin-bai/{cat}/{slug}`):**  
  *Ví dụ:* `Trang chủ > Tin tức > Kinh tế - Xã hội > Lễ khởi công dự án tuyến đường ven biển...`
- **Văn bản chỉ đạo điều hành (`/van-ban`):**  
  *Ví dụ:* `Trang chủ > Văn bản chỉ đạo điều hành > Quyết định số 123/QĐ-UBND`.
- **Thư viện ảnh / Video (`/album`, `/video`):**  
  *Ví dụ:* `Trang chủ > Thư viện hình ảnh > Album Lễ hội Văn hóa`.
- **Lịch công tác (`/lich-cong-tac`):**  
  *Ví dụ:* `Trang chủ > Lịch công tác`.
- **Tìm kiếm (`/tim-kiem?q=du+lich`):**  
  *Ví dụ:* `Trang chủ > Tìm kiếm: "du lich"`.

### 5.2. Nhúng dữ liệu cấu trúc Schema.org BreadcrumbList (JSON-LD)
Trên mỗi trang có Breadcrumb, hệ thống tự động sinh một khối script JSON-LD chèn vào thẻ `<head>`:

```html
<script type="application/ld+json">
{
  "@context": "https://schema.org",
  "@type": "BreadcrumbList",
  "itemListElement": [
    {
      "@type": "ListItem",
      "position": 1,
      "name": "Trang chủ",
      "item": "https://portal.tdt.vn/vi-vn"
    },
    {
      "@type": "ListItem",
      "position": 2,
      "name": "Tin tức",
      "item": "https://portal.tdt.vn/vi-vn/chuyen-muc"
    },
    {
      "@type": "ListItem",
      "position": 3,
      "name": "Kinh tế - Xã hội",
      "item": "https://portal.tdt.vn/vi-vn/chuyen-muc/kinh-te-xa-hoi"
    }
  ]
}
</script>
```

> [!NOTE]  
> Dữ liệu cấu trúc này giúp Google Search Console nhận diện ngay lập tức sơ đồ trang web và hiển thị Rich Snippets (đường dẫn phân cấp màu xanh bên dưới tiêu đề tìm kiếm) trên kết quả Google.

---

## 6. DANH MỤC LỖI THƯỜNG GẶP & CÁCH XỬ LÝ

| Hiện tượng | Nguyên nhân | Cách khắc phục |
| :--- | :--- | :--- |
| Trang vừa tạo trong `Sys_Pages` chưa thấy xuất hiện trên Menu | Cache RAM 10 phút chưa hết hạn | Vào cấu hình bất kỳ module Navigation hoặc gọi `DynamicMenuService.ClearCache(0)`, hoặc đợi sau 10 phút. |
| Người dùng đăng nhập không thấy menu nội bộ | Chưa được gán quyền `VIEW` trên trang đó trong `Sys_PagePermissions` | Vào quản trị Trang > Phân quyền > Cấp quyền `VIEW` cho Role tương ứng. |
| Menu dropdown ở mép phải màn hình bị tràn ra ngoài | Chưa có class `submenu-reverse` | Hệ thống tự động gán `submenu-reverse` cho các menu từ vị trí giữa trở đi. Kiểm tra lại CSS `_Header.css`. |
| Breadcrumb bài viết hiển thị tiêu đề quá dài | Tiêu đề tin gốc dài hơn 100 ký tự | Hệ thống tự động cắt tỉa về 70 ký tự kèm dấu `...` và hiển thị đầy đủ khi rê chuột vào tooltip. |
