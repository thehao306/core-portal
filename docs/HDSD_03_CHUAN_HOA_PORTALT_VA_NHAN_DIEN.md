# HƯỚNG DẪN VẬN HÀNH: QUẢN TRỊ SOLUTION PORTALT & BỘ NHẬN DIỆN PORTAL TRUNG TÂM

---

## 1. TỔNG QUAN & MỤC ĐÍCH

Hệ thống Nền tảng Core Portal Website (`CenIT.CMS.Solution`) đã chính thức chuyển đổi và chuẩn hóa cấu trúc:
1. **Tên Solution:** Chuyển đổi từ `TayNhaTrang.sln` sang **`PortalT.sln`**, bao gồm 48 projects hoạt động trên nền tảng .NET Framework 4.8.
2. **Bộ Nhận Diện Thương Hiệu:** Chuẩn hóa toàn bộ nhãn hiển thị, tiêu đề cổng thông tin, logo, chân trang (footer), cấu hình ứng dụng (`AppSettings.config`) và bộ từ điển đa ngôn ngữ (`Lang/language.xml`) sang tên định danh: **"Portal Trung tâm"** (Tiếng Việt) / **"Portal Trung Tam"** (Tiếng Anh/Không dấu) / **"PORTAL TRUNG TÂM"** (Chữ in hoa).
3. **Bảo tồn Dữ liệu Bài viết Tin tức (CSDL SQL Server):** Theo đúng yêu cầu thống nhất với Quản trị viên, các bài viết tin tức mẫu trong bảng `News_News` được giữ nguyên vẹn nhằm bảo toàn nội dung dữ liệu lịch sử.

---

## 2. SƠ ĐỒ NGHIỆM THU KIẾN TRÚC & QUY TRÌNH CHUYỂN ĐỔI

![Sơ đồ nghiệm thu đổi tên Solution và Bộ nhận diện PortalT](images/nghiem_thu_doi_ten_solution_portalt.png)

---

## 3. QUY TẮC CHUẨN HÓA BỘ NHẬN DIỆN THƯƠNG HIỆU

Hệ thống áp dụng bảng quy tắc chuẩn hóa danh từ và nhãn hệ thống như sau:

| Danh từ cũ | Danh từ mới (Chuẩn hóa) | Định dạng áp dụng | Phạm vi áp dụng |
| :--- | :--- | :--- | :--- |
| `TayNhaTrang.sln` | **`PortalT.sln`** | File Solution | Visual Studio, MSBuild, CI/CD Script |
| `TÂY NHA TRANG` | **`PORTAL TRUNG TÂM`** | In hoa toàn bộ | Header Banner 2 (`Header_Title_2`), Tiêu đề cơ quan chủ quản |
| `Tây Nha Trang` | **`Portal Trung tâm`** | Title Case có dấu | `AppOwnerDisplayName`, `App_Title`, `Logo`, Chân trang (`Footer_OrgName`) |
| `TAY NHA TRANG` | **`PORTAL TRUNG TAM`** | In hoa không dấu | Nhãn tiếng Anh tương ứng (`en`) |
| `Tay Nha Trang` | **`Portal Trung Tam`** | Không dấu | Tiêu đề trang tiếng Anh (`en`), URL Portal, tên miền liên kết |
| `taynhatrang.khanhhoa.gov.vn` | **`portalt.khanhhoa.gov.vn`** | Tên miền thường | Cấu hình liên kết Footer, Sitemap, Robots.txt |

---

## 4. HƯỚNG DẪN BIÊN DỊCH VÀ PHÁT TRIỂN VỚI PORTALT.SLN

### 4.1. Mở Solution bằng Visual Studio
1. Đường dẫn file Solution:
   ```text
   D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\PortalT.sln
   ```
2. Mở Solution bằng **Microsoft Visual Studio 2022** (hoặc Visual Studio 2019/2026 Community).
3. Đảm bảo chế độ cấu hình biên dịch chọn: **`Release`** hoặc **`Debug`**, Platform: **`Any CPU`**.

### 4.2. Biên dịch bằng Dòng lệnh (MSBuild CLI)
Chạy PowerShell với quyền Administrator:
```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\PortalT.sln" /p:Configuration=Release /p:TargetFrameworkVersion=v4.8 /v:m /m
```
- **Thời gian biên dịch:** ~8 - 10 giây.
- **Kết quả kỳ vọng:** `Exit Code 0`, toàn bộ 48 projects được biên dịch thành công 100% không phát sinh cảnh báo lỗi.

---

## 5. HƯỚNG DẪN CẤU HÌNH BỘ NHẬN DIỆN TRONG HỆ THỐNG

### 5.1. File cấu hình ứng dụng (`Configs/AppSettings.config`)
Đường dẫn: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config`
```xml
<!-- Tên định danh ứng dụng & Email quản trị -->
<add key="AppOwnerDisplayName" value="Portal Trung tâm" />
<add key="Email_UserCredentialName" value="Portal Trung tâm" />
```

### 5.2. File ngôn ngữ giao diện (`Lang/language.xml`)
Đường dẫn: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Lang/language.xml`
- **Tiêu đề cổng và Header Banner:**
  ```xml
  <text key="Header_Title_2">
      <vi>UBND PORTAL TRUNG TÂM</vi>
      <en>PORTAL TRUNG TAM PEOPLE'S COMMITTEE</en>
  </text>
  <text key="App_Title">
      <vi>Cổng Thông Tin Điện Tử Portal Trung tâm</vi>
      <en>Portal Trung Tam Web Portal</en>
  </text>
  ```
- **Logo hệ thống:**
  ```xml
  <text key="Logo">
      <vi>Portal Trung tâm</vi>
      <en>Portal Trung Tam</en>
  </text>
  ```
- **Chân trang (Footer):**
  ```xml
  <text key="Footer_OrgName">
      <vi>Ủy ban nhân dân Portal Trung tâm</vi>
      <en>People's Committee of Portal Trung Tam</en>
  </text>
  <text key="Footer_GoverningBody_Value">
      <vi>UBND Portal Trung tâm</vi>
      <en>Portal Trung Tam People's Committee</en>
  </text>
  ```

---

## 6. KIỂM THỦ TỰ ĐỘNG & BẢO ĐẢM AN TOÀN THÔNG TIN (ATTT)

Để xác thực hệ thống sau bất kỳ lần cập nhật mã nguồn hoặc cấu hình nào, quản trị viên có thể chạy bộ kiểm thử tự động:

```powershell
python D:\MyProject\core_PortalWebsite\scratch\test_suite_portalt.py
```

Bộ kiểm thử thực hiện xác minh tự động 8 tiêu chí cốt lõi:
1. `TEST-SLN-01`: Xác thực file `PortalT.sln` tồn tại, loại bỏ hoàn toàn liên kết cũ.
2. `TEST-BUILD-01`: Xác thực biên dịch MSBuild Release 48 projects đạt Exit Code 0.
3. `TEST-CFG-01`: Xác thực cấu hình `AppSettings.config` đạt chuẩn nhận diện Portal Trung tâm.
4. `TEST-LANG-01`: Xác thực từ điển Tiếng Việt hiển thị đồng bộ `Portal Trung tâm`.
5. `TEST-LANG-02`: Xác thực từ điển Tiếng Anh hiển thị `Portal Trung Tam`.
6. `TEST-UI-01`: Xác thực thẻ Responsive Viewport và Media Queries cho PC & Mobile.
7. `TEST-DB-01`: Xác thực kết nối CSDL SQL Server 2012 và bản ghi mặc định `PortalId=0`.
8. `TEST-ATTT-01`: Xác thực các chốt chặn thực thi script trong `/Contents/`, `/Portals/` và lớp kiểm tra file `SafeFileValidator`.
