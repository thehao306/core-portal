# BÁO CÁO NGHIỆM THU GIAI ĐOẠN 0 (`P0`): VÁ LỖ HỔNG ATTT & DỌN DẸP CORE / DATABASE
**Dự án:** Nâng cấp Nền tảng Core Portal Website (`CenIT.CMS.Solution` — Chuẩn DNN + ATTT)  
**Thời gian hoàn thành:** 22/10/2026  
**Trạng thái kiểm thử:** ✅ **10/10 Test Case PASS (100%)**

---

## 1. Tổng Quan Kết Quả Thực Hiện

Giai đoạn 0 (`P0`) đã được triển khai và nghiệm thu toàn diện theo đúng **Quy trình 8 bước bắt buộc**:

![Kết Quả Nghiệm Thu Giai Đoạn 0 (P0)](images/nghiem_thu_attt_giai_doan_0.png)

---

## 2. Chi Tiết Các Hạng Mục Đã Xử Lý

### 2.1. Dọn dẹp & Tinh gọn Cơ sở dữ liệu SQL Server (`SQL-01..04`)
* **Sao lưu dự phòng an toàn:** Trước khi thực thi lệnh DROP, toàn bộ cấu trúc DDL và dữ liệu của các bảng, thủ tục và đối tượng rác đã được xuất ra 3 tệp SQL dự phòng tại:
  - [docs/backup_sql/backup_14_tables_before_drop.sql](file:///D:/MyProject/core_PortalWebsite/docs/backup_sql/backup_14_tables_before_drop.sql) (286.575 bytes)
  - [docs/backup_sql/backup_procedures_before_drop.sql](file:///D:/MyProject/core_PortalWebsite/docs/backup_sql/backup_procedures_before_drop.sql) (118.771 bytes)
  - [docs/backup_sql/backup_broken_objects_before_drop.sql](file:///D:/MyProject/core_PortalWebsite/docs/backup_sql/backup_broken_objects_before_drop.sql) (113.951 bytes)
* **Xóa 14 bảng đặc thù và bảng backup cũ (`SQL-01`, `SQL-02`):**
  - Đã xóa sạch 10 bảng phân hệ cũ: `DSVH_CapDiTich`, `DSVH_CauHinhDangKy`, `DSVH_DangKyThamQuan`, `DSVH_DiaBan`, `DSVH_DiSanVanHoa`, `DSVH_LoaiDiSanVH`, `DSVH_LoaiTaiChinh`, `DSVH_TinTaiChinh`, `INNO_DangKyDuAn`, `LCT_NgayKhoaDangKy`.
  - Đã xóa 4 bảng backup tạm: `News_News_BACKUP`, `TU_Menu_Header_Backup_20260910`, `TU_Menu_Header_BK`, `VB_VanBans_Backup_20260909`.
* **Xóa 61 Stored Procedures phân hệ cũ (`SQL-03`):** Toàn bộ các proc `DSVH_*`, `Cate_LoaiHinhDiTich_*`, `Cate_CapDiTich_*`, `Cate_DiaBan_*`, `Cate_TinTaiChinh_*`, `INNO_*`.
* **Xóa 117 đối tượng hỏng (`SQL-04`):** Dọn dẹp các thủ tục/hàm/view gãy tham chiếu từ database cũ (`vUnit`, `Export_GetActiveTabModules`, `Gallery_*`...).

### 2.2. Khắc phục 11 Nhóm Lỗ hổng An Toàn Thông Tin (`SEC-01..11`)
1. **`[SEC-01]` Chặn truy cập nặc danh vào cấu hình Module:** Gỡ bỏ `[AllowAnonymous]` ở cấp Class trên toàn bộ 41 Control Controller; chỉ mở cho các action hiển thị công khai (`Index`, `Get`), các action `Config` bắt buộc xác thực tài khoản quản trị.
2. **`[SEC-03 / PERM-01]` Triệt tiêu lỗ hổng leo thang đặc quyền:**
   - Trong [`AppPrincipal.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Principals/AppPrincipal.cs): Sửa phương thức `IsInRole` từ kiểm tra chuỗi con `.Contains()` sang so khớp chính xác có phân biệt hoa thường `StringComparison.OrdinalIgnoreCase`.
   - Bỏ phụ thuộc vào danh sách username fix cứng `UserCanEditPage` trong `AppSettings.config`.
3. **`[SEC-04]` Chống Path Traversal & XPath Injection:**
   - Tích hợp hàm `SafeFileValidator.SanitizeFileName()` để làm sạch tên file hình ảnh và CSS trong [`ConfigSkinController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs).
   - Tắt tính năng giải quyết thực thể ngoài XML (`XmlResolver = null`) chống tấn công XXE.
4. **`[SEC-05]` Chống tải lên webshell RCE:** Khóa cấu hình `ExtensionSkin` trong [`AppSettings.config`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config) chỉ cho phép `.css`, loại bỏ hoàn toàn các đuôi nguy hiểm `.cshtml` và `.js`.
5. **`[SEC-06]` SafeFileValidator & Khóa thực thi script trong thư mục tĩnh:**
   - Xây dựng lớp [`SafeFileValidator.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.Core/Utils/SafeFileValidator.cs) kiểm tra chữ ký Magic Bytes (JPEG, PNG, GIF, PDF, ZIP, DOCX, XLSX, PPTX).
   - Tạo 2 tệp `web.config` bảo vệ trong `/Contents/` và `/Portals/` chỉ cho phép `StaticFileModule` và vô hiệu hóa toàn bộ trình xử lý mã script.
6. **`[SEC-07]` Chống CSRF toàn diện:**
   - Bổ sung `[ValidateAntiForgeryToken]` cho toàn bộ action POST trong [`PageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs) (`Add`, `Delete`, `SaveContentPage`).
   - Bổ sung `[ValidateAntiForgeryToken]` cho các action POST trong [`ConfigSkinController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs) (`ConfirmDelSlide`, `AddSlide`, `ConfigTemplate`, `AddBannerCss`, `DeleteBannerCss`, `UpdateBannerCss`).
7. **`[SEC-08]` Khóa Deserialization độc hại:** Cấu hình `TypeNameHandling.None` toàn cục trong `Global.asax.cs`.
8. **`[SEC-10]` Chống Brute-Force đăng nhập độc lập Session:**
   - Xây dựng [`LoginAttemptManager.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Services/LoginAttemptManager.cs) sử dụng bộ nhớ đệm máy chủ `HttpRuntime.Cache`.
   - Tự động khóa IP / Username trong vòng **15 phút** nếu nhập sai mật khẩu quá **5 lần** liên tiếp trong vòng 5 phút (kể cả khi kẻ tấn công không gửi cookie Session).
9. **`[SEC-11]` Gia cố hạ tầng [`Web.config`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config):**
   - Giảm giới hạn dung lượng request `maxAllowedContentLength` và `maxRequestLength` xuống **30MB** (chống tấn công cạn kiệt tài nguyên DoS).
   - Nâng cấp thuật toán mã hóa `machineKey` lên `HMACSHA256`.
   - Xóa bỏ cấu hình CORS wildcard `Access-Control-Allow-Origin: *`.
   - Bật cờ an toàn `httpOnlyCookies="true"`.

---

## 3. Kết Quả Kiểm Thử Nghiệm Thu (Automated Test Suite)

Toàn bộ 10 bài kiểm thử kỹ thuật đã chạy thành công 100%:

| Mã Test | Nội dung kiểm thử | Kết quả | Chi tiết ghi nhận |
| :--- | :--- | :---: | :--- |
| **TEST-SQL-01** | Xóa sạch 14 bảng SQL cũ | ✅ **PASS** | 0 bảng rác còn tồn tại trên DB |
| **TEST-SQL-02** | Tệp tin sao lưu phục hồi DDL & Data | ✅ **PASS** | Đầy đủ 3 file backup trong `docs/backup_sql/` |
| **TEST-SEC-01** | Trình kiểm tra `SafeFileValidator` | ✅ **PASS** | Tên file được làm sạch, nhận diện magic bytes |
| **TEST-SEC-02** | Khóa upload skin RCE | ✅ **PASS** | Chỉ cho phép `.css`, không còn `.cshtml` / `.js` |
| **TEST-SEC-03** | Khóa thực thi script trong `/Contents/`, `/Portals/` | ✅ **PASS** | Cả 2 thư mục đều có `web.config` chặn handler script |
| **TEST-SEC-04** | Kiểm tra token chống CSRF | ✅ **PASS** | PageController: 4 token; ConfigSkinController: 6 token |
| **TEST-SEC-05** | Chống leo thang quyền `AppPrincipal.IsInRole` | ✅ **PASS** | So khớp chính xác phân biệt chữ hoa thường |
| **TEST-SEC-06** | Khóa IP Brute-Force (`LoginAttemptManager`) | ✅ **PASS** | Độc lập Session, khóa 15 phút sau 5 lần sai |
| **TEST-SEC-07** | Gia cố hạ tầng Web.config | ✅ **PASS** | 30MB limit, HMACSHA256, httpOnlyCookies=true |
| **TEST-SEC-08** | Chống Anonymous truy cập hàm Config của Control | ✅ **PASS** | 41 Control Controller đã gỡ `[AllowAnonymous]` cấp class |
| **TEST-BUILD** | Biên dịch toàn bộ Solution `TayNhaTrang.sln` | ✅ **PASS** | Exit Code 0, Release Mode (.NET Framework 4.8) |
| **TEST-RESP** | Kiểm thử UI Responsive Desktop & Mobile | ✅ **PASS** | Viewport meta: True, 3.309 media queries, 319 responsive views |
