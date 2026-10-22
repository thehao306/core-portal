# Nhật Ký Nội Dung Đã Xử Lý (`noidungdaxuly.md`)

> **Dự án:** Nâng cấp Nền tảng Core Portal Website (`CenIT.CMS.Solution` — Mô hình DNN + Chuẩn ATTT)
> **Thư mục làm việc:** `d:\SVN\core_PortalWebsite`
> **Cơ sở dữ liệu:** `10.57.30.16` / `coreportal.cenit.vn`
> **Cập nhật lần cuối:** 22/10/2026 08:20 (GMT+7)

---

## 1. Hạng Mục 1: Chuyển Đổi SQL Server, Tinh Gọn Dữ Liệu Tin Bài / Log / File Vật Lý & Đẩy Lên GitHub (✅ ĐÃ HOÀN THÀNH)

### 1.1. Cập nhật cấu hình kết nối SQL Server (`10.57.30.16`)
- **Các file đã cập nhật:**
  - `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config`
  - `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/bin/CenIT.CMS.WebApp.dll.config`
- **Nội dung xử lý:**
  - Thay chuỗi kết nối `CMSConn` sang máy chủ `10.57.30.16`, Database `coreportal.cenit.vn`, User `coreportal.cenit.vn`.
  - Kiểm tra kết nối thành công tới SQL Server 2012 (quyền `db_owner`).

### 1.2. Giữ lại tối đa 10 tin bài mới nhất mỗi chuyên mục & xóa dữ liệu phụ thuộc
- **Tiêu chí giữ lại:** Với mỗi `CatID` trong bảng `News_News`, sắp xếp theo `Published DESC, ScheduleDate DESC, ID DESC` và giữ lại tối đa 10 tin bài đầu tiên.
- **Kết quả thực thi trên Database `coreportal.cenit.vn`:**
  - **Số lượng tin bài giữ lại:** `347` tin bài (trên 51 chuyên mục).
  - **Số lượng tin bài đã xóa:** `1.437` tin bài (tổng ban đầu 1.784 bài).
  - **Dữ liệu liên quan ở các bảng phụ đã xóa sạch theo 1.437 bài viết:**
    - `TU_Tags_News`: xóa `2.456` dòng.
    - `News_Tags_Tmp`: xóa `1.215` dòng.
    - `News_Map`: xóa `121` dòng.
    - `News_News_MucLuc`: xóa `548` dòng.
    - `News_DanhGia`: xóa `14` dòng.
    - `News_Comment`: xóa `0` dòng.
    - `News_Log`: xóa `5.219` dòng.
    - `News_News_BACKUP`: xóa `1.391` dòng.

### 1.3. Xóa sạch dữ liệu bảng nhật ký `ModLog`
- Đã thực thi `TRUNCATE TABLE dbo.ModLog` (xóa toàn bộ **144.493** bản ghi log cũ, đưa về `0` dòng).

### 1.4. Dọn dẹp file hình ảnh và tệp đính kèm vật lý của các tin bài đã xóa
- Đã đối chiếu toàn bộ đường dẫn ảnh đại diện (`Image`), nội dung bài viết (`Details`), tệp đính kèm (`FileAttachment`) và bản ghi âm (`Record`) của 1.437 bài bị xóa (loại trừ các file còn được tham chiếu bởi 347 bài giữ lại hoặc các bảng hệ thống khác).
- **Kết quả:** Đã xóa **440 file vật lý** trong `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Contents/` (gồm ảnh gốc, ảnh thumbnail, tài liệu đính kèm và file âm thanh).

### 1.5. Đồng bộ mã nguồn lên GitHub
- Đã commit và push toàn bộ thay đổi lên kho lưu trữ `https://github.com/KDGP-KHA/core_PortalWebsite.git` (nhánh `main`, commit `e19bb21`).

---

## 2. Hạng Mục 2: Đánh Giá Bộ Core, Thiết Kế Kiến Trúc Portal (Mô Hình DNN), Phân Quyền 5 Tầng, Kiểm Soát 5 Chốt Chặn & Rà Soát ATTT (✅ ĐÃ HOÀN THÀNH)

### 2.1. Các tài liệu kỹ thuật & hồ sơ thiết kế đã xây dựng
1. **Đánh giá hiện trạng Core & Product Backlog 6 Epic:**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\portal_core_evaluation_and_backlog.md`
2. **Kế hoạch Kỹ thuật Tổng thể 4 Tầng + Phân quyền 5 Tầng + Kiểm soát 5 Chốt chặn + ATTT:**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\portal_technical_plan.md`
3. **Bảng Checklist theo dõi tiến độ thực thi (`task.md`):**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\task.md`

### 2.2. Các phát hiện kỹ thuật & giải pháp trọng tâm đã thiết lập
1. **Rà soát Lỗ hổng An Toàn Thông Tin (ATTT) thực tế trong mã nguồn (`SEC-01..11`):**
   - **`[SEC-01]`:** 33 Controller trong `CenIT.CMS.Controls.*` đang gắn `[AllowAnonymous]` ở cấp Class, làm hở quyền truy cập hàm `Config`.
   - **`[SEC-02]`:** Chưa kiểm tra quyền xem Trang (`PageId`) khi gọi trực tiếp Child Action / AJAX của Control.
   - **`[SEC-03 / PERM-01]`:** Lỗi leo thang đặc quyền trong `AppPrincipal.IsInRole` (`Roles.Any(role.Contains)` khiến role `"User"` khớp với `"SuperUser"`) và fix cứng danh sách `UserCanEditPage` trong `AppSettings.config`.
   - **`[SEC-04]`:** Lỗi Path Traversal (`File.Delete(Path.Combine(...))` không lọc tên file) và XPath Injection trong `ConfigSkinController.cs`.
   - **`[SEC-05 & SEC-06]`:** `ExtensionSkin` trong `AppSettings.config` đang cho phép `.cshtml`, `.js` (nguy cơ RCE) và kiểm tra đuôi file bằng `.Contains()` thay vì so khớp chính xác + kiểm tra Magic Bytes + chặn thực thi script trong `/Contents/` và `/Portals/`.
   - **`[SEC-07]`:** Thiếu `[ValidateAntiForgeryToken]` trên `PageController.Add`, `PageController.Delete`, `PageController.SaveContentPage` và 6 hàm `POST` trong `ConfigSkinController`.
   - **`[SEC-08]`:** `XmlDocument` và `XmlReader` chưa tắt `XmlResolver` / DTD (nguy cơ XXE); cần khóa `TypeNameHandling.None` cho JSON.
   - **`[SEC-09]`:** Cần lọc Stored XSS cho nội dung HTML/bình luận/góp ý và giới hạn quyền sửa `StyleDungChung`/`ScriptHeader`.
   - **`[SEC-10]`:** Bộ đếm chống Brute-Force trong `AccountController.cs` đang lưu vào `Session` (bị lách nếu không gửi cookie Session) và đoạn kiểm tra khóa IP trong `Global.asax.cs` đang bị đóng comment.
   - **`[SEC-11]`:** `Web.config` đang để `maxAllowedContentLength="2147483647"` (2GB) toàn cục gây nguy cơ DoS, `machineKey` dùng `SHA1`, và mở `Access-Control-Allow-Origin: *` toàn trang.

2. **Thiết kế Kiến trúc Phân quyền 5 Tầng (`PERM-01..06`) & 5 Chốt chặn Kiểm soát Chặt chẽ (`GOV-01..05`):**
   - **5 Tầng Phân quyền:**
     1. Tầng Hệ thống & Portal (`SuperUser` vs `Portal Admin` + Pseudo-Roles `All Users`, `Authenticated Users`, `Unauthenticated Users`).
     2. Tầng Trang (`Sys_PagePermissions`: `VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` với quy tắc `Deny Wins` và kế thừa từ Trang cha).
     3. Tầng Module/Control (`Sys_ControlPermissions`: `VIEW`, `CONFIG`, `EDIT_CONTENT` + kế thừa từ Trang).
     4. Tầng Chức năng BackEnd (`Sys_Permissions` mở rộng `Approve`, `Publish`, `Permission`, `Export` + Cache RAM `SysPermissionCache`).
     5. Tầng Dữ liệu & Chuyên mục (`Sys_CategoryPermissions`: Phóng viên → Biên tập viên → Duyệt/Xuất bản).
   - **5 Chốt chặn Kiểm soát Nội dung (`GOV-01..05`):**
     1. `GOV-01`: Hàm kiểm tra quyền ngay trong Stored Procedure SQL Server (`fn_Sys_HasCategoryPermission`, `fn_Sys_HasPagePermission`) — tự động trả về `-403` và ghi log nếu C# bỏ sót.
     2. `GOV-02`: Máy trạng thái xuất bản cứng (`Draft` → `PendingReview` → `PendingApproval` → `Published` → `Unpublished`) — khóa không cho sửa đè trực tiếp bài đang `Published`.
     3. `GOV-03`: Chống Mass Assignment / Over-posting bằng InputModel tách biệt.
     4. `GOV-04`: Lưu lịch sử phiên bản (`Sys_ContentRevisions` Snapshot JSON) và hỗ trợ khôi phục 1-Click Rollback.
     5. `GOV-05`: Xóa mềm 2 cấp (Thùng rác có lưu người xóa & lý do xóa).

---

## 3. Hạng Mục 3: Triển Khai Thực Thi Backlog Bằng Hệ Thống Đa Tác Tử (`teamwork_preview`) (🔄 ĐANG THỰC THI)

- **Đã thực hiện:**
  - Xây dựng đặc tả nhiệm vụ & tiêu chí nghiệm thu tự động trong `prompt_draft.md` và `.agents/teamwork/ORIGINAL_REQUEST.md`.
  - Biên dịch kiểm tra `TayNhaTrang.sln` ở chế độ `Release` và khởi tạo **Project Orchestrator (`48646bbf-8616-4ec3-93bc-11b273bd2fab`)** cùng 3 nhóm khảo sát chuyên sâu (`explorer_survey_1`, `explorer_survey_2`, `explorer_survey_3`) cho các Giai đoạn 0 → 3.
- **Đang tiếp tục thực thi (Tự động cập nhật vào file này sau mỗi Giai đoạn hoàn thành):**
  - [ ] **Giai đoạn 0 (`P0`):** Vá 11 nhóm lỗ hổng ATTT (`SEC-01..11`) & Dọn dẹp bảng/proc/project rác (`SQL-01..04`, `MOD-01..02`).
  - [ ] **Giai đoạn 1 (`P1`):** Nâng cấp Schema SQL Portal (`SQL-05..18`), Core Engine (`CORE-01..05`), Phân quyền 5 tầng (`PERM-01..06`) & 5 Chốt chặn (`GOV-01..05`).
  - [ ] **Giai đoạn 2 (`P2`):** Dynamic Page Router, 5 Skin Layouts, 3 Containers & Visual Page Builder (`UI-01..08`).
  - [ ] **Giai đoạn 3 (`P3`):** Hợp nhất & Chuẩn hóa hệ thống Module/Control theo `ViewTemplate` (`MOD-03..10`).
