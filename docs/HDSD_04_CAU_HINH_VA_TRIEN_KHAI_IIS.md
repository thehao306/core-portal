# HƯỚNG DẪN VẬN HÀNH: TRIỂN KHAI & CẤU HÌNH HỆ THỐNG TRÊN IIS (portal.tdt.vn)

---

## 1. TỔNG QUAN

Hệ thống Nền tảng Core Portal Website (`CenIT.CMS.Solution`) hỗ trợ triển khai linh hoạt trên cả **Full IIS của Windows** (môi trường vận hành thực tế với tên miền `http://portal.tdt.vn`) và **IIS Express** (môi trường xem thử nghiệm tức thì tại `http://localhost:8088/`).

---

## 2. SƠ ĐỒ NGHIỆM THU KIẾN TRÚC TRIỂN KHAI IIS

![Sơ đồ nghiệm thu triển khai IIS portal.tdt.vn](images/nghiem_thu_dung_iis_portal_tdt.png)

---

## 3. THÔNG SỐ CẤU HÌNH HỆ THỐNG

| Thành phần | Giá trị cấu hình | Mô tả |
| :--- | :--- | :--- |
| **Tên Website IIS** | `portal.tdt.vn` | Định danh site trong IIS Manager |
| **Application Pool** | `portal.tdt.vn` | .NET CLR Version `v4.0`, Pipeline: `Integrated` |
| **Binding** | `http/*:80:portal.tdt.vn` | Cổng 80, Host Header `portal.tdt.vn` |
| **Đường dẫn vật lý** | `D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.WebApp` | Thư mục WebApp đã build Release |
| **Ánh xạ Windows Hosts** | `127.0.0.1  portal.tdt.vn` | `C:\Windows\System32\drivers\etc\hosts` |
| **CSDL Alias Mapping** | `portal.tdt.vn` ➔ `PortalId = 0` | Bảng `Sys_PortalAliases` trong CSDL `coreportal.cenit.vn` |
| **Cổng xem nhanh tức thì** | `http://localhost:8088/` | IIS Express nền tảng AnyCPU (.NET 4.8) |

---

## 4. HƯỚNG DẪN 1-CLICK TRIỂN KHAI TRÊN FULL IIS (QUẢN TRỊ VIÊN)

Hệ thống đã tự động đóng gói toàn bộ quy trình cấu hình vào file kịch bản tự nâng quyền Administrator:

### Cách 1: Chạy file Batch tự động (Khuyến nghị)
1. Mở thư mục dự án: `D:\MyProject\core_PortalWebsite\`
2. Tìm file: **`setup_iis_portal.bat`**
3. Nhấp đúp chuột (hoặc chuột phải chọn **Run as administrator**).
4. Cửa sổ UAC của Windows sẽ bật lên hỏi xác nhận ➔ Bấm **Yes**.
5. Kịch bản sẽ tự động hoàn tất 100% trong 5 giây:
   - Tạo Application Pool `portal.tdt.vn` (.NET 4.0 Integrated, tắt idle timeout).
   - Tạo Website `portal.tdt.vn` trỏ đúng thư mục `CenIT.CMS.WebApp`.
   - Cấp quyền truy cập NTFS cho nhóm `IIS_IUSRS` và `IUSR`.
   - Tự động ghi dòng `127.0.0.1 portal.tdt.vn` vào file `hosts`.
   - Khởi động Site và AppPool trong IIS.
6. Mở trình duyệt Chrome / Edge truy cập ngay:
   ```text
   http://portal.tdt.vn/
   ```

### Cách 2: Chạy trực tiếp qua PowerShell Administrator
Mở PowerShell bằng quyền Administrator và chạy lệnh:
```powershell
& "D:\MyProject\core_PortalWebsite\scratch\setup_iis_portal.ps1"
```

---

## 5. HƯỚNG DẪN XEM NHANH QUA IIS EXPRESS (XEM TỨC THÌ)

Hệ thống đang chạy sẵn dịch vụ IIS Express daemon phục vụ xem thử nghiệm ngay:
- **Địa chỉ truy cập:**
  ```text
  http://localhost:8088/
  ```
- **Kịch bản khởi động thủ công lại IIS Express (khi cần):**
  ```powershell
  & "C:\Program Files\IIS Express\iisexpress.exe" /path:"D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.WebApp" /port:8088 /clr:v4.0
  ```

---

## 6. KIỂM TRA & BẢO ĐẢM AN TOÀN THÔNG TIN (ATTT)

Để xác thực trạng thái hoạt động của Website và cấu hình IIS, quản trị viên có thể chạy script kiểm thử tự động:

```powershell
python D:\MyProject\core_PortalWebsite\scratch\test_suite_iis.py
```

Bộ kiểm thử thực hiện xác minh tự động 6 tiêu chuẩn cốt lõi:
1. `TEST-DB-01`: Xác thực tên miền `portal.tdt.vn` đã được đăng ký trong bảng `Sys_PortalAliases` (PortalId=0).
2. `TEST-HTTP-01`: Xác thực mã phản hồi HTTP 200 OK, tải đầy đủ dung lượng (>300 KB) và hiển thị đúng thương hiệu *"Portal Trung tâm"*.
3. `TEST-UI-01`: Xác thực thẻ meta Responsive Viewport và 54 tệp stylesheet CSS liên kết hiển thị tối ưu cho PC & Mobile.
4. `TEST-SEC-01`: Xác thực đầy đủ các HTTP Security Headers (`X-Frame-Options: SAMEORIGIN`, `X-Content-Type-Options: nosniff`).
5. `TEST-SCR-01`: Xác thực tính toàn vẹn của kịch bản tự động hóa triển khai `setup_iis_portal.bat` và `setup_iis_portal.ps1`.
6. `TEST-SEC-02`: Xác thực chốt chặn an toàn `web.config` ngăn chặn thực thi mã độc/script trong các thư mục tĩnh `/Contents/` và `/Portals/`.
