# HƯỚNG DẪN QUẢN TRỊ & VẬN HÀNH 11 CHỐT CHẶN AN TOÀN THÔNG TIN (ATTT)
**Nền tảng:** Core Portal Website (`CenIT.CMS.Solution` — Chuẩn DNN + ATTT Cấp độ 3)  
**Tài liệu tham chiếu:** [portal_technical_plan.md](file:///D:/MyProject/core_PortalWebsite/docs/portal_technical_plan.md)  
**Cập nhật lần cuối:** 22/10/2026

---

## 1. Tổng Quan Ma Trận 11 Chốt Chặn Bảo Mật

Hệ thống được thiết kế theo nguyên lý **Defense-in-Depth (Phòng thủ đa tầng)**, bảo vệ từ tầng cấu hình máy chủ Web, tầng lọc mã nguồn ứng dụng (C# MVC) đến tầng truy vấn Cơ sở dữ liệu (SQL Server).

![Ma Trận 11 Chốt Chặn An Toàn Thông Tin](images/ma_tran_11_chot_chan_attt.png)

---

## 2. Chi Tiết Các Chốt Chặn & Hướng Dẫn Vận Hành

### 2.1. Chốt chặn Kiểm soát Truy cập & Phân quyền (`SEC-01`, `SEC-02`, `SEC-03`)
* **Mục đích:** Triệt tiêu hoàn toàn khả năng người dùng nặc danh hoặc người dùng quyền thấp truy cập vào trang quản trị/cấu hình Module.
* **Cơ chế:**
  - Gỡ bỏ thuộc tính `[AllowAnonymous]` ở cấp Controller trên toàn bộ 33 Module Control.
  - Các hàm cấu hình (`Config` GET/POST) bắt buộc phải kiểm tra quyền quản trị trang (`CanEditPage` hoặc `CanConfigControl`).
  - Sửa thuật toán `AppPrincipal.IsInRole`: Thay thế phép so khớp chuỗi lỏng lẻo `.Contains()` bằng so khớp chính xác có phân biệt chữ hoa/thường, loại bỏ nguy cơ tài khoản thường mang role `"User"` leo thang thành `"SuperUser"`.
  - Loại bỏ hoàn toàn danh sách tài khoản fix cứng trong `AppSettings.config`, chuyển sang phân quyền động theo Database.

### 2.2. Chốt chặn Upload Tệp tin & Chống RCE (`SEC-04`, `SEC-05`, `SEC-06`)
* **Mục đích:** Ngăn chặn kẻ tấn công tải lên webshell (`.cshtml`, `.aspx`, `.ashx`, `.js`) hoặc dùng kỹ thuật Path Traversal để ghi/xóa file hệ thống.
* **Cơ chế triển khai:**
  - **Lọc đuôi file nghiêm ngặt:** Loại bỏ hoàn toàn định dạng thực thi mã script khỏi cấu hình upload Skin/Theme.
  - **Kiểm tra Chữ ký tệp (Magic Bytes):** Sử dụng `SafeFileValidator` để đọc byte đầu của tệp tin tải lên, đảm bảo tệp ảnh thực sự là JPEG/PNG/WebP, không bị đổi đuôi giả mạo.
  - **Khóa thực thi Script cấp máy chủ:** Đặt file `web.config` bảo vệ bên trong các thư mục tĩnh `/Contents/` và `/Portals/` với cấu hình:
    ```xml
    <configuration>
      <system.webServer>
        <handlers>
          <clear />
          <add name="StaticFile" path="*" verb="*" modules="StaticFileModule" resourceType="Either" />
        </handlers>
      </system.webServer>
    </configuration>
    ```

### 2.3. Chốt chặn Tấn công Web Phổ biến (`SEC-07`, `SEC-08`, `SEC-09`)
* **Chống CSRF (`SEC-07`):** Bổ sung token `[ValidateAntiForgeryToken]` cho 100% các action POST tạo mới, cập nhật, xóa dữ liệu trên hệ thống.
* **Chống XXE & Deserialization (`SEC-08`):** Cấu hình `XmlReaderSettings` với `DtdProcessing = DtdProcessing.Prohibit` và `XmlResolver = null`. Khóa cứng `TypeNameHandling = TypeNameHandling.None` khi xử lý JSON từ client.
* **Chống Stored XSS (`SEC-09`):** Sử dụng bộ lọc HTML Sanitizer để làm sạch các thẻ `<script>`, `<iframe>`, `onload/onerror` trước khi lưu vào Cơ sở dữ liệu đối với bài viết, bình luận, và phản ánh kiến nghị.

### 2.4. Chốt chặn Brute-Force & Gia cố Hạ Tầng (`SEC-10`, `SEC-11`)
* **Chống dò quét mật khẩu:** Lưu lịch sử các lần đăng nhập sai theo cặp `(IPAddress, UserName)` trong DB và RAM Cache. Tự động khóa IP tạm thời sau 5 lần đăng nhập thất bại liên tiếp mà không phụ thuộc vào Cookie/Session của trình duyệt.
* **Gia cố Header & Web.config:**
  - Giảm hạn mức request payload `maxAllowedContentLength` xuống mức tiêu chuẩn (30MB), chống tấn công cạn kiệt tài nguyên (DoS).
  - Nâng cấp thuật toán mã hóa `machineKey` lên `HMACSHA256` và `AES`.
  - Kích hoạt cờ `httpOnlyCookies="true"` và `requireSSL="true"`.
  - Hủy bỏ cấu hình cho phép mọi nguồn gốc `Access-Control-Allow-Origin: *`.

---

## 3. Quy Trình Kiểm Thử & Nghiệm Thu ATTT

Mỗi khi cập nhật hệ thống, quản trị viên thực hiện kiểm tra theo checklist sau:

| Mã kiểm thử | Nội dung kiểm tra | Kết quả mong đợi |
| :--- | :--- | :--- |
| **TEST-SEC-01** | Truy cập trực tiếp link `/Controls/Banner/Config` mà không đăng nhập | Trả về HTTP 401/403 hoặc chuyển hướng về trang Đăng nhập |
| **TEST-SEC-04** | Gửi tham số `skinName=../../Web.config` vào hàm xóa skin | Hệ thống báo lỗi tên không hợp lệ, không xóa file ngoài thư mục |
| **TEST-SEC-05** | Thử nén tệp `shell.cshtml` vào file ZIP upload Skin | Bộ lọc chặn lại và từ chối giải nén |
| **TEST-SEC-10** | Dùng script gửi 10 request sai mật khẩu liên tiếp | Từ request thứ 6 hệ thống chặn IP và trả về thông báo khóa tạm thời |
