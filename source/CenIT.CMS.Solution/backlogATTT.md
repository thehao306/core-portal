# BACKLOG RÀ SOÁT & KIỂM ĐỊNH AN TOÀN THÔNG TIN (ATTT) CHO BỘ SOURCE CODE

> **Hệ thống/Dự án:** __________________________________________________  
> **Đơn vị thực hiện:** Đội ngũ Phát triển / Phòng Giải pháp  
> **Người rà soát (Auditor / Dev Lead):** _____________________________  
> **Ngày thực hiện:** ____ / ____ / 202...  
> **Tài liệu tham chiếu:** *Checklist Kiểm định Ứng dụng ATTT*  

---

## 📊 Bảng tổng kết tiến độ (Summary Dashboard)

| Tổng số tiêu chí | Đạt (Pass - [x]) | Chưa đạt / Cần fix (Fail) | Không áp dụng (N/A) | Tỷ lệ hoàn thành | Đánh giá chung |
| :---: | :---: | :---: | :---: | :---: | :---: |
| **38** | **0** | **0** | **0** | **0%** | ⏳ Chưa hoàn thành |

---

## 📋 Danh mục Checklist chi tiết theo Module / Hạng mục

### 1. Kiểm định Xác thực (Authentication)
*Mục tiêu: Đảm bảo cơ chế nhận thực người dùng an toàn, ngăn chặn tấn công giả mạo, dò mật khẩu (Brute-force) và bypass đăng nhập.*

- [ ] **SEC-AUTH-01:** Tài khoản và mật khẩu của người dùng/khách hàng phải được mã hóa truyền thông (HTTPS/TLS) trước khi gửi đến máy chủ.
  - **Phương thức rà soát/kiểm định:** Bắt gói tin (Wireshark / Proxyman / Fiddler / DevTools Network).
  - **Vị trí code cần soi:** Client API payload, SSL configuration, Login endpoints.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-02:** Đối với ứng dụng nội bộ VNPT, bắt buộc tích hợp qua hệ thống xác thực tập trung CAS (Central Authentication Service) / SSO.
  - **Phương thức rà soát/kiểm định:** Kiểm tra cấu hình và flow login CAS trong code.
  - **Vị trí code cần soi:** Authentication Middleware, CAS Client library / config.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-03:** Khi xử lý đăng nhập thất bại/lỗi, mặc định logic trả về `false` / từ chối truy cập (Fail-safe defaults).
  - **Phương thức rà soát/kiểm định:** Review source code xử lý logic `try-catch`, luồng `if/else` đăng nhập.
  - **Vị trí code cần soi:** Auth Controller/Service, hàm `ValidateUser()`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-04:** Thông tin xác thực (credential) phải được mã hóa và lưu trữ an toàn, không hardcode trong source code.
  - **Phương thức rà soát/kiểm định:** Quét source code tìm hardcoded password/key; review schema DB chứa user/pass.
  - **Vị trí code cần soi:** `appsettings.json`, `.env`, Repository/DAO.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-05:** Bắt buộc xác thực người dùng khi có yêu cầu truy cập vào tài nguyên bảo vệ.
  - **Phương thức rà soát/kiểm định:** Kiểm tra danh sách API endpoints/Routing có gắn filter `[Authorize]` / Middleware auth đầy đủ.
  - **Vị trí code cần soi:** Controller Routes, API Gateways, App Router.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-06:** Yêu cầu xác thực lại (Re-authentication) trước khi thực hiện các hành vi quan trọng (xuất báo cáo nhạy cảm, xóa dữ liệu hàng loạt, cấu hình hệ thống,...).
  - **Phương thức rà soát/kiểm định:** Review flow code các action nhạy cảm (yêu cầu nhập lại mật khẩu hoặc OTP).
  - **Vị trí code cần soi:** Critical action controllers/handlers.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-07:** Sử dụng xác thực đa nhân tố (MFA / 2FA: TOTP, OTP, Sinh trắc học) đối với các giao dịch hoặc tài khoản quản trị quan trọng.
  - **Phương thức rà soát/kiểm định:** Review module OTP/TOTP verify logic.
  - **Vị trí code cần soi:** 2FA Handler, Payment/Admin controllers.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-08:** Không cho phép xác thực chỉ dựa vào việc so khớp chuỗi URL hoặc tham số/giá trị bí mật gửi từ phía Client.
  - **Phương thức rà soát/kiểm định:** Rà soát code server-side validation; đảm bảo token được verify chữ ký/session ở server.
  - **Vị trí code cần soi:** Custom Auth Middleware, Token parsing.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-09:** Rà soát mã độc và kiểm tra tính an toàn của thư viện bên thứ ba khi sử dụng SDK/Identity Provider bên ngoài (Google, Facebook, Zalo, OpenID...).
  - **Phương thức rà soát/kiểm định:** Audit dependencies (npm audit, dotnet list package --vulnerable), kiểm tra nguồn gốc SDK.
  - **Vị trí code cần soi:** `package.json`, `.csproj`, thư mục `libs`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-10:** Cơ chế khóa tài khoản hoặc chặn IP tạm thời sau số lần đăng nhập sai liên tiếp (Rate Limiting / Account Lockout sau *x* phút khi sai *y* lần).
  - **Phương thức rà soát/kiểm định:** Review logic đếm số lần fail (`failed_attempts_count`), cơ chế lockout.
  - **Vị trí code cần soi:** Login Handler, Redis rate limiter, DB schema user table.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-11:** Cung cấp tính năng vô hiệu hóa (Inactive / Soft Delete) tài khoản thay vì xóa vĩnh viễn để bảo đảm toàn vẹn dữ liệu và dấu vết kiểm toán.
  - **Phương thức rà soát/kiểm định:** Kiểm tra trường `is_active` / `status` trong schema và logic delete user.
  - **Vị trí code cần soi:** User Management CRUD, DB migrations.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-AUTH-12:** Thời gian phản hồi cho các yêu cầu xác thực thành công và thất bại phải tương đương nhau (Ngăn chặn tấn công timing attack / enumeration).
  - **Phương thức rà soát/kiểm định:** Review thuật toán verify hash mật khẩu sử dụng constant-time comparison.
  - **Vị trí code cần soi:** Password Hash Verification method.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 2. Kiểm định Mật khẩu & Quản lý Thông tin xác thực (Password Policy)
*Mục tiêu: Đảm bảo độ phức tạp mật khẩu, bảo mật quy trình cấp lại mật khẩu và lưu trữ hash an toàn.*

- [ ] **SEC-PWD-01:** Ràng buộc chính sách độ phức tạp: tối thiểu 8 ký tự, bao gồm chữ hoa, chữ thường, chữ số và ký tự đặc biệt.
  - **Phương thức rà soát/kiểm định:** Rà soát Regex / Password Validation logic ở cả backend và frontend.
  - **Vị trí code cần soi:** User Register/Update DTO, Regex validation attributes.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-02:** Tính năng cảnh báo mật khẩu sắp hết hạn; hủy hiệu lực khi hết hạn; ngăn chặn đặt lại mật khẩu trùng với 2 lần gần nhất.
  - **Phương thức rà soát/kiểm định:** Kiểm tra bảng `PasswordHistory` và cron job/logic check expire date.
  - **Vị trí code cần soi:** Password History entity, Password Change service.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-03:** Bắt buộc người dùng phải đổi mật khẩu ở lần đăng nhập đầu tiên (đối với tài khoản mới tạo / reset bởi Admin).
  - **Phương thức rà soát/kiểm định:** Kiểm tra flag `is_first_login` / `require_password_change` và redirect middleware.
  - **Vị trí code cần soi:** Auth Middleware, Login Success Handler.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-04:** Chức năng đổi mật khẩu không được phép đặt mật khẩu mới giống mật khẩu hiện tại.
  - **Phương thức rà soát/kiểm định:** Review validation logic so khớp mật khẩu mới với hash cũ.
  - **Vị trí code cần soi:** `ChangePasswordService`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-05:** Có danh sách từ điển mật khẩu yếu (Blacklist common passwords: `123456`, `Admin@123`,...) và chặn không cho thiết lập.
  - **Phương thức rà soát/kiểm định:** Kiểm tra danh sách blacklist mật khẩu trong config/code.
  - **Vị trí code cần soi:** Password Validator Service / Helper.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-06:** Mật khẩu phải được băm với Salt ngẫu nhiên và thuật toán mạnh (BCrypt, PBKDF2, Argon2, SCrypt). Tuyệt đối không lưu plaintext hoặc MD5/SHA-1.
  - **Phương thức rà soát/kiểm định:** Kiểm tra hàm băm mật khẩu và cấu trúc dữ liệu cột password trong DB.
  - **Vị trí code cần soi:** `PasswordHasher`, DB User table definition.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-07:** Form đổi mật khẩu yêu cầu nhập đủ 3 trường: Mật khẩu hiện tại, Mật khẩu mới, Xác nhận mật khẩu mới.
  - **Phương thức rà soát/kiểm định:** Kiểm tra ViewModel/DTO và logic verify mật khẩu hiện tại trước khi update.
  - **Vị trí code cần soi:** `ChangePasswordRequest` model, Controller logic.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-08:** Reset mật khẩu qua email: Link/Token reset phải ngẫu nhiên, chỉ dùng 1 lần (single-use) và có thời gian hết hạn ngắn (TTL 15 - 30 phút).
  - **Phương thức rà soát/kiểm định:** Kiểm tra bảng token reset, thời hạn hết hạn `expire_at`, và cơ chế vô hiệu hóa token sau khi đổi.
  - **Vị trí code cần soi:** `ForgotPasswordService`, `ResetPasswordHandler`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-09:** Thông báo qua email/SMS đến người dùng ngay khi có bất kỳ yêu cầu reset mật khẩu hoặc đổi mật khẩu thành công.
  - **Phương thức rà soát/kiểm định:** Review notification trigger trong luồng password reset.
  - **Vị trí code cần soi:** Email Notification Service / Event dispatcher.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-10:** Nhắc nhở định kỳ thay đổi mật khẩu (theo chính sách an toàn 3 - 6 tháng).
  - **Phương thức rà soát/kiểm định:** Kiểm tra logic cảnh báo ngày hết hạn mật khẩu.
  - **Vị trí code cần soi:** Background worker / User check middleware.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-11:** Kiểm soát thời gian tối thiểu giữa các lần đổi mật khẩu (tránh đổi liên tục để quay lại mật khẩu cũ).
  - **Phương thức rà soát/kiểm định:** Kiểm tra validation `last_password_change_time`.
  - **Vị trí code cần soi:** `ChangePasswordValidator`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-12:** Vô hiệu hóa autofill/cache mật khẩu trên các form nhạy cảm (`autocomplete="off"` / `autocomplete="new-password"`).
  - **Phương thức rà soát/kiểm định:** Rà soát HTML/UI components các input type `password`.
  - **Vị trí code cần soi:** Frontend Login/Change Password views/templates.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-PWD-13:** Thông báo lỗi đăng nhập chung chung: *"Tài khoản hoặc mật khẩu không chính xác"*, không chỉ rõ là sai username hay sai password.
  - **Phương thức rà soát/kiểm định:** Kiểm tra message response khi login fail (chống user enumeration).
  - **Vị trí code cần soi:** `LoginController`, Exception messages.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 3. Quản lý Phiên làm việc (Session Management)
*Mục tiêu: Đảm bảo vòng đời của Session / Token chặt chẽ, phòng chống đánh cắp phiên (Session Hijacking / Fixation).*

- [ ] **SEC-SESS-01:** Session ID / JWT Token phải được khởi tạo duy nhất và an toàn từ phía máy chủ (Server-side).
  - **Phương thức rà soát/kiểm định:** Bắt gói tin, review thuật toán sinh session/token.
  - **Vị trí code cần soi:** Session Provider, JWT Generation service.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-02:** Session ID / Token có độ dài đủ lớn (entropy cao, tối thiểu 128-bit), ngẫu nhiên và duy nhất cho mỗi phiên.
  - **Phương thức rà soát/kiểm định:** Kiểm tra bộ sinh số ngẫu nhiên an toàn mã hóa (CSPRNG như `RNGCryptoServiceProvider`, `crypto.randomBytes`).
  - **Vị trí code cần soi:** Token Generator helper.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-03:** Tái tạo Session ID mới sau khi xác thực thành công (Chống tấn công Session Fixation).
  - **Phương thức rà soát/kiểm định:** Bắt gói tin trước và sau login xem Session ID có đổi mới không.
  - **Vị trí code cần soi:** Post-login handler, session regeneration code.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-04:** Hủy toàn bộ các phiên làm việc hiện có khi người dùng thay đổi mật khẩu thành công.
  - **Phương thức rà soát/kiểm định:** Kiểm tra cơ chế revoke refresh tokens / xóa session trên Redis hoặc DB.
  - **Vị trí code cần soi:** `ChangePasswordService`, Session Revocation Handler.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-05:** Cấu hình thời gian Session Timeout (hết hạn phiên) khi người dùng không thao tác sau một khoảng thời gian nhất định (Inactivity timeout: 15-30 phút).
  - **Phương thức rà soát/kiểm định:** Kiểm tra config thời gian timeout của cookie/session/token.
  - **Vị trí code cần soi:** Web server config, Session Options, JWT expire options.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-06:** Nút "Đăng xuất" phải hiển thị trực quan ở mọi giao diện yêu cầu xác thực.
  - **Phương thức rà soát/kiểm định:** Kiểm tra layout chung (Header / Navigation bar).
  - **Vị trí code cần soi:** Layout/Navbar components.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-07:** Chức năng đăng xuất phải hủy hoàn toàn phiên ở phía Server (Xóa cookie, blacklist/revoke JWT/Session ID), không chỉ xóa ở client storage.
  - **Phương thức rà soát/kiểm định:** Thử tái sử dụng token cũ sau khi logout.
  - **Vị trí code cần soi:** `LogoutController`, Token Blacklist middleware.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-08:** Cookie chứa Session/Auth Token phải được thiết lập các cờ bảo mật: `HttpOnly` (chống XSS đánh cắp cookie), `Secure` (chỉ gửi qua HTTPS), và `SameSite=Lax/Strict` (chống CSRF).
  - **Phương thức rà soát/kiểm định:** Bắt gói tin kiểm tra Response Header `Set-Cookie`.
  - **Vị trí code cần soi:** Cookie Configuration, Cookie Options builder.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-SESS-09:** Không truyền Session ID trên URL (Query String), chỉ truyền qua HTTP Header hoặc Cookie an toàn.
  - **Phương thức rà soát/kiểm định:** Quét toàn bộ URL endpoints và API calls.
  - **Vị trí code cần soi:** API Client interceptors, Routing setup.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 4. Kiểm soát Truy cập & Phân quyền (Access Control & Authorization)
*Mục tiêu: Đảm bảo nguyên tắc đặc quyền tối thiểu (Least Privilege), ngăn ngừa lỗi phân quyền ngang (IDOR / BOLA) và phân quyền dọc.*

- [ ] **SEC-ACL-01:** Phân quyền theo vai trò (RBAC) hoặc thuộc tính (ABAC): Đảm bảo kiểm tra quyền ở từng API backend, không chỉ ẩn nút ở frontend.
  - **Phương thức rà soát/kiểm định:** Kiểm tra mã nguồn API có validate `User.IsInRole()` hoặc permission policy trên từng controller/action.
  - **Vị trí code cần soi:** API Controllers, Permission Middleware / Attributes.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-02:** Vô hiệu hóa chức năng Directory Browsing (duyệt thư mục) trên Web Server (IIS, Nginx, Apache).
  - **Phương thức rà soát/kiểm định:** Kiểm tra file `web.config` (`<directoryBrowse enabled="false" />`) hoặc file cấu hình Nginx/Docker.
  - **Vị trí code cần soi:** `web.config`, `nginx.conf`, `Dockerfile`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-03:** Khu vực quản trị (Admin portal / Management APIs) chỉ cho phép tài khoản có đặc quyền truy cập; ngăn chặn truy cập trực tiếp bằng URL.
  - **Phương thức rà soát/kiểm định:** Test truy cập URL admin bằng user thường.
  - **Vị trí code cần soi:** Admin route protection, Route Guards.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-04:** Bắt buộc xác thực lại nếu phiên làm việc được duy trì liên tục trong thời gian dài (Re-authenticate long-lived sessions).
  - **Phương thức rà soát/kiểm định:** Review cơ chế Refresh Token rotation và Max Session Lifetime.
  - **Vị trí code cần soi:** Token Refresh logic.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-05:** Tuyệt đối không sử dụng Header `Referer` hoặc `Origin` làm tiêu chí duy nhất để xác thực hoặc phân quyền nghiệp vụ.
  - **Phương thức rà soát/kiểm định:** Review code phân quyền xem có phụ thuộc `Request.Headers["Referer"]` không.
  - **Vị trí code cần soi:** Custom authorization attributes.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-06:** Giới hạn tần suất gọi request/giao dịch (Rate Limiting / Throttling) cho từng user/IP trong một khoảng thời gian nhất định.
  - **Phương thức rà soát/kiểm định:** Kiểm tra middleware rate limiting (như `AspNetCoreRateLimit`, Redis rate limiter, API Gateway throttle).
  - **Vị trí code cần soi:** Middleware pipeline, Rate limit configuration.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-ACL-07:** Ghi vết kiểm toán (Audit Trail) đầy đủ mọi truy cập tài nguyên nhạy cảm và mọi thao tác dữ liệu (Ai - Làm gì - Khi nào - Kết quả).
  - **Phương thức rà soát/kiểm định:** Kiểm tra action filter ghi audit log vào DB/Elasticsearch.
  - **Vị trí code cần soi:** `AuditLogAttribute`, DbContext `SaveChanges` interceptor.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 5. Mã hóa & Quản lý Khóa (Cryptography)
*Mục tiêu: Đảm bảo dữ liệu nhạy cảm được bảo vệ an toàn bằng các thuật toán mã hóa hiện đại, không sử dụng giải thuật đã lỗi thời.*

- [ ] **SEC-CRYP-01:** Tất cả thủ tục mã hóa/giải mã phải được thực hiện tập trung tại phía máy chủ (Server-side), không lộ key ở Client.
  - **Phương thức rà soát/kiểm định:** Kiểm tra vị trí đặt logic mã hóa và lưu trữ Secret Key.
  - **Vị trí code cần soi:** Crypto Services, Key Vault integrations.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-CRYP-02:** Module mã hóa phải hoạt động theo nguyên tắc *Fail Securely* (khi xảy ra lỗi, mặc định từ chối xử lý và không nhả dữ liệu thô).
  - **Phương thức rà soát/kiểm định:** Review khối `catch` trong hàm giải mã, đảm bảo ném lỗi an toàn.
  - **Vị trí code cần soi:** Crypto helper classes.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-CRYP-03:** Sử dụng thuật toán mã hóa đối xứng/bất đối xứng mạnh và chuẩn hóa (AES-256-GCM/CBC, RSA ≥ 2048-bit/4096-bit). **Cấm sử dụng DES, 3DES cũ, RC4, RC5**.
  - **Phương thức rà soát/kiểm định:** Tìm kiếm các class mã hóa trong code (`DES`, `RC4CryptoServiceProvider`,...).
  - **Vị trí code cần soi:** Toàn bộ source code liên quan đến Encryption.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-CRYP-04:** Sử dụng hàm băm mạnh (SHA-256, SHA-384, SHA-512). **Cấm tuyệt đối MD4, MD5, SHA-0, SHA-1**.
  - **Phương thức rà soát/kiểm định:** Quét từ khóa `MD5CryptoServiceProvider`, `SHA1`, `md5(` trong source code.
  - **Vị trí code cần soi:** Checksum calculations, Hashing helpers.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-CRYP-05:** Dữ liệu nhạy cảm (PII, thẻ, mật khẩu, token) phải được mã hóa cả khi truyền tải (*Data in Transit - HTTPS/TLS 1.2+*) lẫn khi lưu trữ (*Data at Rest*).
  - **Phương thức rà soát/kiểm định:** Review cấu hình TLS và các trường dữ liệu mã hóa trong DB.
  - **Vị trí code cần soi:** Kestrel / Web server config, Database column encryption.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 6. Kiểm soát Lỗi & Ghi nhật ký (Logging & Error Handling)
*Mục tiêu: Đảm bảo log phục vụ điều tra sự cố nhưng không làm lộ lọt bí mật hệ thống hoặc thông tin cá nhân.*

- [ ] **SEC-LOG-01:** Log, URL, Response body và giao diện hiển thị lỗi tuyệt đối không chứa dữ liệu nhạy cảm (Session ID, API Key, Token, Password, Connection String, Chi tiết Stack Trace, Phiên bản phần mềm).
  - **Phương thức rà soát/kiểm định:** Kiểm tra cơ chế Exception Filter toàn cục (Global Exception Handler) và nội dung file log.
  - **Vị trí code cần soi:** `CustomExceptionMiddleware`, Serilog/NLog configurations.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-LOG-02:** Đồng bộ thời gian hệ thống máy chủ chính xác (Sử dụng giao thức NTP) để log có timestamp chuẩn xác khi trace log.
  - **Phương thức rà soát/kiểm định:** Kiểm tra cấu hình múi giờ (UTC / GMT+7) và dịch vụ NTP server.
  - **Vị trí code cần soi:** App startup time zone config, Server OS NTP settings.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 7. Bảo vệ Dữ liệu & Quyền riêng tư (Data Protection & Privacy)
*Mục tiêu: Ngăn chặn rò rỉ dữ liệu cá nhân (PII), thông tin nhạy cảm qua Browser Cache, URL hoặc Client Storage.*

- [ ] **SEC-DATA-01:** Lập danh mục dữ liệu nhạy cảm của hệ thống (CCCD, SĐT, Email, Dữ liệu tài chính/thanh toán...) và áp dụng chính sách bảo vệ/che dấu (Masking).
  - **Phương thức rà soát/kiểm định:** Review các DTO trả về API xem có trường hợp nào serialize thừa thông tin nhạy cảm không.
  - **Vị trí code cần soi:** Response DTOs, ViewModel mappings.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-DATA-02:** Cấu hình `Cache-Control: no-store, no-cache` và `Pragma: no-cache` cho tất cả các trang/API chứa dữ liệu nhạy cảm để trình duyệt không lưu cache cục bộ.
  - **Phương thức rà soát/kiểm định:** Kiểm tra Header trong Response của các endpoint nhạy cảm.
  - **Vị trí code cần soi:** Header Policy Middleware, Controller attributes `[ResponseCache(NoStore = true)]`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-DATA-03:** Tuyệt đối không truyền dữ liệu nhạy cảm (token, mật khẩu, mã OTP, CCCD) qua tham số URL (Query String/Path). Bắt buộc truyền qua HTTP Request Body (POST/PUT) hoặc Header.
  - **Phương thức rà soát/kiểm định:** Bắt gói tin, review lại toàn bộ API Router.
  - **Vị trí code cần soi:** API definition, Frontend HTTP service calls.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-DATA-04:** Không lưu trữ thông tin nhạy cảm hoặc khóa bảo mật trong kho lưu trữ không an toàn ở Client (`localStorage`, `sessionStorage`, Unencrypted SQLite).
  - **Phương thức rà soát/kiểm định:** Quét mã nguồn Frontend / Mobile app tìm các lệnh ghi `localStorage.setItem`, `AsyncStorage`.
  - **Vị trí code cần soi:** Frontend Auth stores, Mobile Local DB helpers.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 8. Quản lý Tập tin & Tài nguyên tải lên (File Upload Security)
*Mục tiêu: Phòng chống tải lên tệp tin độc hại (Webshell, Malware, Unrestricted File Upload).*

- [ ] **SEC-FILE-01:** Kiểm soát chặt chẽ danh sách định dạng tệp tin cho phép tải lên (Whitelist extension: ví dụ `.pdf`, `.docx`, `.xlsx`, `.png`, `.jpg`).
  - **Phương thức rà soát/kiểm định:** Kiểm tra logic validate extension và MIME type / Magic Bytes ở backend (không chỉ tin tưởng extension từ client gửi lên).
  - **Vị trí code cần soi:** `FileUploadHandler`, File Validator Helper.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-FILE-02:** Đổi tên file ngẫu nhiên (UUID/GUID) khi lưu trữ; lưu file bên ngoài thư mục Web Root hoặc lưu trên Object Storage (MinIO, S3); phân quyền cấm thực thi (No-Execute) trên thư mục upload.
  - **Phương thức rà soát/kiểm định:** Review đường dẫn lưu trữ file và logic sinh tên file.
  - **Vị trí code cần soi:** `FileStorageService`, Web server upload directory permissions.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-FILE-03:** Chỉ cho phép người dùng đã xác thực và có quyền được upload tập tin; giới hạn dung lượng tối đa (Max File Size).
  - **Phương thức rà soát/kiểm định:** Kiểm tra xác thực trên Upload Controller và giới hạn `MaxRequestBodySize`.
  - **Vị trí code cần soi:** `UploadFileController`, Multipart body config.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 9. An toàn Cơ sở dữ liệu (Database Security)
*Mục tiêu: Phòng chống tấn công SQL Injection và tuân thủ nguyên tắc đặc quyền tối thiểu cho DB User.*

- [ ] **SEC-DB-01:** Sử dụng Parameterized Queries, Prepared Statements hoặc ORM (Entity Framework, Dapper, Hibernate). Tuyệt đối cấm nối chuỗi câu lệnh SQL thô (`String.Format`, `+`).
  - **Phương thức rà soát/kiểm định:** Quét mã nguồn backend tìm kiếm các đoạn `ExecuteSqlRaw`, `FromSqlRaw`, `SqlCommand` có cộng chuỗi.
  - **Vị trí code cần soi:** Data Access Layer (DAL), Repositories, Stored Procedure execution.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-DB-02:** Tạo User DB riêng biệt với quyền hạn tối thiểu cho ứng dụng (chỉ cấp `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên schema cụ thể). **Cấm tuyệt đối dùng user `sa`, `root`, `postgres` siêu quản trị trong chuỗi kết nối của ứng dụng**.
  - **Phương thức rà soát/kiểm định:** Kiểm tra Connection String và quyền của user DB tương ứng.
  - **Vị trí code cần soi:** `ConnectionStrings` in config files / Environment variables.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

### 10. An ninh Ứng dụng Di động (Mobile Security - nếu có)
*Mục tiêu: Đảm bảo an toàn khi ứng dụng chạy trên môi trường di động (Android / iOS).*

- [ ] **SEC-MOB-01:** Mọi dữ liệu truyền nhận giữa Mobile App và Server phải được mã hóa qua HTTPS/TLS, kích hoạt tính năng SSL Pinning cho các API cốt lõi.
  - **Phương thức rà soát/kiểm định:** Dựng proxy/giả lập, bắt gói tin bằng Wireshark/Burp Suite để xác thực SSL Pinning.
  - **Vị trí code cần soi:** Network Security Config, HTTP Client SSL pinning configuration.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-MOB-02:** Ứng dụng không lưu trữ dữ liệu nhạy cảm trên bộ nhớ ngoài (SD Card / External Storage) hoặc thư mục chia sẻ chung mà không có cơ chế mã hóa (Sử dụng EncryptedSharedPreferences / iOS Keychain).
  - **Phương thức rà soát/kiểm định:** Review mã nguồn lưu trữ dữ liệu cục bộ; kiểm tra file hệ thống ứng dụng sau khi cài đặt.
  - **Vị trí code cần soi:** Mobile Storage helper, SharedPreferences/Keychain wrapper.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

- [ ] **SEC-MOB-03:** Chỉ yêu cầu các quyền (Permissions) thực sự cần thiết trong file Manifest / Info.plist; kiểm tra cơ chế runtime permission.
  - **Phương thức rà soát/kiểm định:** Rà soát `AndroidManifest.xml` và `Info.plist`.
  - **Vị trí code cần soi:** `AndroidManifest.xml`, `Info.plist`.
  - **Kết quả:** `[ ] Đạt` `[ ] Chưa đạt` `[ ] N/A` | **Ghi chú:** 

---

## 🛠 Hướng dẫn & Quy trình Thực hiện Rà soát Code

1. **Bước 1 (Static Code Analysis):** Chạy các công cụ quét mã nguồn tĩnh (SonarQube, Semgrep, Snyk, Dependency-Check) để phát hiện lỗ hổng tự động.
2. **Bước 2 (Manual Code Review):** Dựa vào checklist ở trên, đối chiếu từng file code, controller, service, middleware và DB schema.
3. **Bước 3 (Dynamic / Gray-box Testing):** Sử dụng các công cụ proxy (Postman, Burp Suite, Wireshark, DevTools) để kiểm tra luồng truyền tin thực tế.
4. **Bước 4 (Log Issues & Fix):** Tạo issue/ticket trên Jira/GitLab tương ứng với các tiêu chí đánh dấu `Chưa đạt` và gắn mã tiêu chí (ví dụ: `SEC-DB-01`).
5. **Bước 5 (Re-test & Sign-off):** Rà soát lại sau khi fix code và ký biên bản nghiệm thu ATTT trước khi triển khai Production.

---
*Tài liệu được sinh tự động từ file 2025_Checklist_Kiểm_Định_Ứng_dụng.xlsx phục vụ rà soát mã nguồn.*
