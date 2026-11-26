# Core Portal Website (`CenIT.CMS.Solution`)

Hệ thống Cổng Thông tin Điện tử đa cổng (Multi-Portal CMS) xây dựng trên nền tảng **ASP.NET MVC 5 (.NET Framework 4.8)** và **SQL Server 2012+**.

---

## 1. Yêu cầu môi trường

- **Hệ điều hành:** Windows 10 / 11 hoặc Windows Server 2016+.
- **Runtime & IDE:**
  - **.NET Framework 4.8** (Runtime & Developer Pack).
  - **Visual Studio 2019 / 2022** (bật workload *ASP.NET and web development*) hoặc MSBuild.
- **Cơ sở dữ liệu:** **SQL Server 2012 trở lên** (Express / Standard / Enterprise) kèm **SSMS** hoặc `sqlcmd`.
- **Web Server (chọn 1 trong 2):**
  - **IIS Express** (cài sẵn cùng Visual Studio, dùng để chạy thử nhanh).
  - **Full IIS** (bật trong *Turn Windows features on or off* → *Internet Information Services* → *Application Development Features* → *ASP.NET 4.8*).

---

## 2. Bước 1: Tải mã nguồn

```bash
git clone https://github.com/chipson2k/core-portal.git
cd core-portal
```

---

## 3. Bước 2: Khôi phục Cơ sở dữ liệu (SQL Server)

File backup đầy đủ của CSDL đã được đóng gói sẵn trong repo tại **`database/coreportal.cenit.vn_full.sql`** (~75 MB, gồm toàn bộ `140` bảng, `597` stored procedure, `39` function, `125` synonym, `39` user-defined table type và dữ liệu của `127` bảng).

1. Tạo một database rỗng trên SQL Server (ví dụ `coreportal.cenit.vn`):
   ```sql
   CREATE DATABASE [coreportal.cenit.vn];
   ```
2. Nạp file backup CSDL vào database vừa tạo bằng `sqlcmd` với `-f 65001` để giữ chuẩn tiếng Việt UTF-8 (khuyên dùng thay vì mở file 75 MB trực tiếp trong SSMS để tránh tràn RAM):
   ```powershell
   sqlcmd -S "<TEN_SERVER_SQL>" -d "coreportal.cenit.vn" -E -f 65001 -i "database\coreportal.cenit.vn_full.sql" -o "db_restore.log"
   ```
   *(Nếu đăng nhập bằng SQL Login thay vì Windows Authentication `-E`, đổi `-E` thành `-U "<sql_user>" -P "<sql_password>"`.)*
3. Kiểm tra lại số lượng bảng sau khi khôi phục:
   ```sql
   SELECT COUNT(*) AS TableCount FROM sys.tables WHERE is_ms_shipped = 0;
   ```

---

## 4. Bước 3: Cấu hình chuỗi kết nối & ứng dụng

Mở tệp `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config` và cập nhật thẻ `<connectionStrings>` (`name="CMSConn"`) trỏ tới SQL Server của bạn:

```xml
<connectionStrings>
  <add name="CMSConn"
       connectionString="Data Source=<TEN_SERVER_SQL>;Initial Catalog=coreportal.cenit.vn;User Id=<sql_user>;Password=<sql_password>;Persist Security Info=False;Connect Timeout=200;Pooling=true;Max Pool Size=200" />
</connectionStrings>
```

> **Lưu ý:**
> - Nếu chạy local bằng Windows Authentication, có thể thay `User Id=...;Password=...;` bằng `Integrated Security=True;` và cấp quyền `db_owner` cho tài khoản chạy IIS/AppPool.
> - Nếu sau này chuyển sang bản đã bật mã hóa DPAPI (`DataProtectionConfigurationProvider`) trên máy chủ khác, bắt buộc thay khối `<EncryptedData>` bằng chuỗi kết nối mới hoặc mã hóa lại trên chính máy chủ đó bằng `aspnet_regiis -pef "connectionStrings" "<duong_dan_WebApp>"`.
> - Kiểm tra thêm `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config` nếu cần điều chỉnh đường dẫn thư mục lưu tệp hoặc cấu hình SMTP/Email.

---

## 5. Bước 4: Build Solution

1. Mở solution `source/CenIT.CMS.Solution/PortalT.sln` bằng **Visual Studio**.
2. Chọn cấu hình **Release** (hoặc **Debug**) / **Any CPU**.
3. Chuột phải Solution → **Restore NuGet Packages** (các gói đã được lưu sẵn trong thư mục `source/CenIT.CMS.Solution/packages/`).
4. Chọn **Build Solution** (`Ctrl+Shift+B`) và đặt **`CenIT.CMS.WebApp`** làm **Startup Project**.

---

## 6. Bước 5: Chạy Website

### Cách A: Chạy nhanh bằng IIS Express

Nhấn `F5` / `Ctrl+F5` trong Visual Studio, hoặc chạy trực tiếp qua PowerShell:

```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"<duong_dan_repo>\source\CenIT.CMS.Solution\CenIT.CMS.WebApp" /port:8088 /clr:v4.0
```

Mở trình duyệt truy cập: `http://localhost:8088/`

### Cách B: Triển khai trên Full IIS

1. Mở **IIS Manager**, tạo **Application Pool** tên `portal.tdt.vn`:
   - `.NET CLR Version`: `v4.0`
   - `Managed Pipeline Mode`: `Integrated`
2. Tạo **Website** tên `portal.tdt.vn`:
   - **Physical path:** `<duong_dan_repo>\source\CenIT.CMS.Solution\CenIT.CMS.WebApp`
   - **Binding:** `http`, Port `80`, Host name `portal.tdt.vn`
3. Cấp quyền thư mục cho `IIS_IUSRS` / `IIS AppPool\portal.tdt.vn` quyền **Read & Execute** trên `CenIT.CMS.WebApp` (và quyền **Modify** cho các thư mục upload như `Contents/`, `Portals/`, `Logs/`).
4. Mở tệp `C:\Windows\System32\drivers\etc\hosts` bằng quyền **Administrator** và thêm ánh xạ tên miền:
   ```text
   127.0.0.1  portal.tdt.vn
   127.0.0.1  khanhhoa.portal.vn
   ```
   *(Nếu sử dụng thêm các Cổng thành viên, khai báo bổ sung các alias tương ứng trong bảng `Sys_PortalAliases` của CSDL).*
5. Truy cập:
   - **Trang chủ (FrontEnd):** `http://portal.tdt.vn/` (hoặc `http://localhost:8088/`)
   - **Trang quản trị (BackEnd):** `http://portal.tdt.vn/BackEnd` (hoặc `/Account/Login`)

---

## 7. Tài liệu tham khảo trong repository

- `docs/HDSD_00_CAM_NANG_BAT_DAU_NHANH_CHO_NGUOI_MOI.md` — Hướng dẫn nhanh khởi tạo Portal, Chuyên mục, thiết kế Panel/Control và đăng tin bài.
- `docs/HDSD_04_CAU_HINH_VA_TRIEN_KHAI_IIS.md` — Chi tiết cấu hình và kiểm thử IIS.
- `docs/HDSD_01_AN_TOAN_THONG_TIN.md` — Các cấu hình & chốt chặn an toàn thông tin.
- `docs/HDSD_17_HUONG_DAN_CODE_TOAN_DIEN_CORE_PORTAL.md` — Kiến trúc phát triển module, Skin và Control.

