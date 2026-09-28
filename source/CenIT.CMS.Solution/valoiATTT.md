# BẢNG VÁ LỖI ATTT — ÁP DỤNG CHO CÁC WEBSITE DÙNG CHUNG SOURCE

> **Mục đích:** Tài liệu tái sử dụng cho các website xây trên cùng nền tảng (`TSFramework.Core`, `TSFramework.App`, `CenIT.CMS.Module.BackEnd`, `CenIT.CMS.WebApp`, provider `CenIT.Providers.AppMembership`).
> Vì các site chia sẻ **cùng bộ source lõi + cùng bộ stored procedure**, các lỗi dưới đây thường **xuất hiện ở TẤT CẢ site**, và cách vá dưới đây **áp dụng chung được**.
>
> **Cách dùng:** Với mỗi site, rà theo cột "Vị trí trong source" → áp "Cách vá" → làm "Kiểm chứng". Cột "Mức" giúp ưu tiên.
>
> **Lưu ý chung trước khi vá:**
> - File source dùng **CRLF + UTF-8 BOM**, tiếng Việt trộn NFC/NFD → cẩn thận khi tìm/thay chuỗi.
> - Nhiều controller có **dead code trong `/* */`** cuối file — chỉ sửa phần code sống.
> - "Stored procedure" ánh xạ qua XML (`App_Data/Modules/Sys_StoredProcedures.xml` ở **cả** WebApp và Module.BackEnd) → SP thật `p_*` trong SQL Server. Thêm SP mới phải đăng ký **cả 2 file XML**.
> - Framework `ProcedureProvider.Execute()` đọc **RETURN value** của SP (KHÔNG đọc SELECT) → SP mới phải có `RETURN`.
> - **Sau mỗi vá: build lại + test regression + kiểm tra site còn sống.**

---

## 🔴 MỨC NGHIÊM TRỌNG

| # | Lỗi | Vị trí trong source (chung) | Cách vá | Kiểm chứng |
| :-- | :-- | :-- | :-- | :-- |
| N1 | **SysLog đọc/xóa file tùy ý không cần đăng nhập** | `Module.BackEnd/.../SysLogController.cs` — `[AllowAnonymous]` cấp class + `DownloadFile`/`DeleteFile`/`ViewErrFile` dùng `Path.Combine(logDir, fileName)` không sanitize | Bỏ `[AllowAnonymous]`; thêm helper `ResolveLogFile` (chuẩn hóa path, bắt tên file "trần", kiểm tra nằm trong thư mục log); `DeleteFile` không nhận `FullName` từ client | Chưa login → gọi `?fileName=../../Web.config` phải redirect `/Login` |
| N2 | **SetPassword chiếm quyền ẩn danh** | `WebApp/Controllers/AccountController.cs` — `[HttpPost][AllowAnonymous] SetPassword` đặt lại mật khẩu chỉ theo `model.UserName` từ client, không kiểm token | Bắt buộc validate token dùng-một-lần tại POST; lấy username từ token/cache (`GetEmailRegister`), KHÔNG tin form; vô hiệu token sau khi dùng | POST `/Account/SetPassword` với UserName=admin → hash DB **không đổi** |
| N3 | **GeneratorQRCode ẩn danh — ghi đè secret 2FA của bất kỳ ai** | `AccountController.GeneratorQRCode(id)` — `[AllowAnonymous]`, `GetByUserName(id)` + sinh `KeyQRcode` mới + `Save` | Bỏ `[AllowAnonymous]` → `[AllowAnyPermission]`; ràng buộc `id == User.UserName` | Ẩn danh gọi endpoint → `KeyQRcode` nạn nhân **không đổi** |
| N4 | **ResetPassword POST không kiểm token — leo thang đặc quyền** | `AccountController.ResetPassword(model)` POST `[AllowAnyPermission]` chỉ lấy `model.UserName` | Thêm helper `ResolveResetTarget`: có token → lấy user từ token; không token → chỉ chính chủ đang đăng nhập | User quyền thấp POST UserName=admin → hash **không đổi** |
| N5 | **Khóa riêng RSA hardcode trong source** | `TSFramework.Core/Members/Encode/RSAEncryptor.cs` — `PrivateKey`/`PublicKey` là hằng base64; padding PKCS#1 v1.5 | Sinh cặp khóa mới; đọc khóa từ `appSettings` (`RsaPublicKey`/`RsaPrivateKey`), thiếu config → throw; chuyển **OAEP** (`UseOaepPadding=true`); coi khóa cũ đã lộ | Round-trip encrypt/decrypt OAEP OK; grep source: 0 lần base64 khóa cũ |
| N6 | **Mật khẩu băm SHA-1 một vòng** | Băm nằm ở **2 nơi**: SP `p_Sys_User_Login`/`p_Sys_User_ChangePassword` (`HASHBYTES('SHA1', pwd+salt)`) **và** C# `UPasswordHash.GenerateCryptoPassword` | **Migrate dần** (không ép ai đổi mật khẩu): chuyển verify từ SQL lên C# (`UPasswordHash.VerifyPassword` hỗ trợ cả SHA-1 & PBKDF2), khi login đúng bằng SHA-1 → rehash sang PBKDF2 + lưu (SP mới `p_Sys_User_UpdatePasswordHash`). `GenerateCryptoPassword` đổi thành `CreateHash` (PBKDF2) → mọi luồng đặt/đổi/reset tự tạo hash mạnh | Login SHA-1 → hash DB tự thành `PBKDF2$...`; login lại đúng/sai đều xử lý đúng |
| N7 | **Bí mật hardcode** | `Web.config` (connection string password, `Persist Security Info=True`), `AppSettings.config` (SMTP `Email_UPass`, `AppPassword`), `TSFramework.App/OAuth/AudiencesStore.cs` (client secret = giá trị mẫu tutorial công khai) | **Đổi toàn bộ bí mật** (coi như đã lộ); `Persist Security Info=False`; OAuth secret đọc từ config với giá trị ngẫu nhiên mới; nên tách config ra ngoài source control (nếu không phải demo) | Grep source: không còn secret mẫu; token OAuth vẫn cấp bình thường |

---

## 🟠 MỨC CAO

| # | Lỗi | Vị trí trong source (chung) | Cách vá | Kiểm chứng |
| :-- | :-- | :-- | :-- | :-- |
| C1 | **Fail-open phân quyền** khi action thiếu `[ActionType]` | `TSFramework.App/Attributes/CustomAuthenticateAttribute.cs` — `if (currentActionType != null)` → thiếu `[ActionType]` bỏ qua kiểm quyền | Đổi **fail-closed**: thiếu `[ActionType]` ⇒ AccessDenied. **Cảnh báo:** sau khi đổi, các action "chung" (Dashboard, Logout, GetStatictis...) sẽ bị chặn → phải gắn `[AllowAnyPermission]` cho chúng | Action có `[ActionType]` hoạt động; action thiếu → AccessDenied trừ khi `[AllowAnyPermission]` |
| C2 | **Mass-assignment ChangeProfile** (tự nâng quyền / tắt 2FA người khác) | `AccountController.ChangeProfile(model)` bind thẳng `UserId`/`RoleIDs`/`IsCheckOTP` | Lấy lại `UserId`/`UserName`/`RoleIDs` từ DB của chính user (khóa trường nguy hiểm). **LƯU Ý:** `IsCheckOTP` là cài đặt cá nhân → **giữ giá trị form** (đừng ghi đè, kẻo user không bật/tắt 2FA của mình được) | User thường POST RoleIDs admin → không nâng được quyền; vẫn bật/tắt 2FA của mình được |
| C3 | **IDOR dữ liệu cá nhân** (xem/sửa hồ sơ, mật khẩu người khác) | `AccountController` — `ChangeProfile(userName)` GET, `ChangePassword(userName)` GET/POST lấy theo `userName` từ URL | Bỏ qua `userName` client, dùng `User.UserName`. *(IDOR trên nội dung dùng chung như tin bài/văn bản → tùy quy tắc nghiệp vụ, có thể N/A)* | `?userName=admin` → chỉ thấy hồ sơ chính mình |
| C4 | **Mật khẩu plaintext lưu trong Session** (luồng OTP) | `AccountController` — `Session[...] = model.Password` rồi đọc lại để `Membership.ValidateUser` | Không lưu mật khẩu thô; lưu cờ "đã xác thực bước 1"; sau OTP đúng → phát cookie qua `AppMemberShipProvider.SignInByUserName(userName)` (không cần mật khẩu) | Grep controller: 0 chỗ `= model.Password` vào Session |
| C5 | **Cookie xác thực thiếu HttpOnly/Secure/SameSite** | `CenIT.Providers.AppMembership/AppMemberShipProvider.cs` — tạo `HttpCookie` không cờ | `HttpOnly=true`, `Secure=Request.IsSecureConnection`, `SameSite=Lax` (gắn qua header vì .NET 4.5.2 chưa có property `HttpCookie.SameSite`) | Bắt gói `Set-Cookie` có HttpOnly + SameSite=Lax |
| C6 | **Không có khóa tài khoản/rate-limit** | SP `p_Sys_User_SaveLogin` có logic khóa **bị comment**; `SysUserBiz.Login` không kiểm khóa | Bật đếm sai + khóa khi ≥5; SP mới `p_Sys_User_CheckLock` (tự mở sau 15 phút); guard trong `Login`/`LoginViaEmail`: `if (IsLocked) return null`. **BẪY:** chỉ đặt `LockedDate` mới khi VỪA khóa (IsLocked 0→1), đừng reset mỗi lần sai → kẻo tài khoản không bao giờ tự mở | Sai 5 lần → khóa; login đúng → mở; qua 15 phút → tự mở |
| C7 | **Upload: blacklist + không kiểm magic-byte, lưu web root** | Nhiều controller upload (`ImageManager`, `Banner`, `User`, `QLTBThongBao`, `VB_VanBan`...) dùng `model.UploadExtensions.Contains(ext)` (substring) | Thêm helper `AppController.IsSafeUpload(file, allowedExts)` (**protected**, không public kẻo MVC coi là action → 500): whitelist tách mảng + magic-byte + tên sạch. Thay các chỗ check yếu. No-execute thư mục upload → làm ở **IIS**, KHÔNG qua web.config con (dễ 500) | Upload webshell đổi tên `.jpg` → bị chặn (magic-byte không khớp) |
| C8 | **CORS/X-Frame-Options sai** | `WebApp/Web.config` — `X-Frame-Options: *` (không hợp lệ), `Allow-Origin: *` + `Allow-Credentials: true` | `X-Frame-Options: SAMEORIGIN`; bỏ `Access-Control-Allow-Credentials` | Header response: `X-Frame-Options: SAMEORIGIN`, không còn Allow-Credentials |
| C9 | **Thư viện lỗi thời có CVE** | `packages.config` các project — CKEditor 4.19, jQuery 1.x, Newtonsoft.Json 12.0.2, System.IdentityModel.Tokens.Jwt 6.25.1, .NET 4.5.2 EOL | Nâng version (CKEditor 4.22+, jQuery 3.6+, Newtonsoft 13, JWT 6.34+); chạy `dotnet list package --vulnerable`. **Rủi ro cao — cần test hồi quy UI** | Site + editor + JS hoạt động sau nâng cấp |

---

## 🟡 MỨC TRUNG BÌNH

| # | Lỗi | Vị trí trong source (chung) | Cách vá | Kiểm chứng |
| :-- | :-- | :-- | :-- | :-- |
| M1 | **CSRF chưa bật** | `AccountController` — `//[ValidateAntiForgeryToken]` bị comment trên Login + các POST | Bật `[ValidateAntiForgeryToken]` các POST **có** `@Html.AntiForgeryToken()` + submit qua `ajaxForm`/`Ajax.BeginForm` (serialize cả token → an toàn). **Phải test thủ công đăng nhập** vì captcha/AJAX khó test script | Đăng nhập/đổi mật khẩu/hồ sơ vẫn hoạt động qua trình duyệt |
| M2 | **Log lộ dữ liệu nhạy cảm** | `TSFramework.App/Extends/ModLogHelper.cs` — ghi Query/URL/RawURL/StackTrace nguyên | Thêm `RedactSensitive()` che `token/password/otp/key/secret` trong Query/URL trước khi ghi `ModLog` | Log request có `token=` → lưu thành `token=***REDACTED***` |
| M3 | **Audit thiếu** (không ghi đổi mật khẩu) | `SysUserBiz.ChangePassword` (sau khi chuyển sang rehash SP thì mất audit của SP cũ) | SP mới `p_Sys_User_AuditAction` ghi `Sys_UserLogs` (KHÔNG ghi hash/salt); gọi sau khi đổi mật khẩu thành công | Đổi mật khẩu → 1 dòng `CHANGE PASSWORD` trong `Sys_UserLogs`, không có hash |
| M4 | **`debug="true"` trong Web.config** | `WebApp/Web.config` + `Module.BackEnd/Web.config` | `debug="false"` | Trang lỗi không lộ chi tiết stack |
| M5 | **Token reset qua Query String** | `AccountController.ResetPassword` GET nhận token trên URL | Đã giảm nhờ N2/N4 (bắt validate token 1-lần); lý tưởng chuyển token sang POST body | — |
| M6 | **Hủy phiên khi đổi mật khẩu** (`ForceLogout` chỉ là SignalR client-side) | `NotificationProvider.ForceLogout` | Làm đúng cần **security-stamp** kiểm DB mỗi request (đánh đổi hiệu năng) — cân nhắc theo môi trường | — |

*(Ép HTTPS: N/A nếu site chạy HTTP; nếu HTTPS → bật rewrite HTTP→HTTPS + HSTS + `requireSSL="true"`.)*

---

## 🔵 MỨC THẤP

| # | Lỗi | Vị trí trong source (chung) | Cách vá | Kiểm chứng |
| :-- | :-- | :-- | :-- | :-- |
| L1 | **AESEncryptor salt hardcode + IV suy từ password** | `TSFramework.Core/Members/Encode/AESEncryptor.cs` — `saltBytes = {1..8}`, IV dẫn xuất deterministic | Salt ngẫu nhiên mỗi lần (prepend vào ciphertext); nâng PBKDF2 1000→100000 vòng | 2 lần mã hóa cùng plaintext ra ciphertext khác nhau |
| L2 | **EStringCipher iterations thấp** | `TSFramework.Core/Utils/EStringCipher.cs` — `DERIVATION_ITERATIONS = 1000` | Nâng lên 100000 (giữ AES-128 để tương thích; token cũ ngắn hạn nên chấp nhận không giải được) | Round-trip vẫn OK |
| L3 | **Pbkdf2Crypto.Compare bug `Math.Min`** | `TSFramework.Core/Utils/Crypto/PBKDF2Crypto.cs` — `"abc"=="abcdef"` trả true | Bắt buộc bằng độ dài + constant-time trên toàn chuỗi | `Compare("abc","abcdef")` → false |
| L4 | **Thiếu `<machineKey>`** | `WebApp/Web.config` | Thêm machineKey cố định (validation SHA1, decryption AES). **Lưu ý:** đổi machineKey làm session hiện tại hết hiệu lực | Ticket ổn định qua recycle/web-farm |
| L5 | **Issuer JWT là URL mẫu tutorial** | `AppSettings.config` — `Issuer=jwtauthzsrv.azurewebsites.net` | Đổi thành định danh thật của site | — |
| L6 | **Không có vòng đời mật khẩu** (lịch sử/hết hạn/ép đổi lần đầu) | Toàn bộ luồng User | Cần thêm bảng `PasswordHistory` + cột `PasswordChangedAt` + logic — **thay đổi lớn, làm riêng** | — |
| L7 | **Không xác thực lại trước thao tác nhạy cảm** | `SysConfig`/`SysTool`/`Role`/`Job` controllers | Thêm bước nhập lại mật khẩu/OTP trước action nhạy cảm — **thay đổi UX, làm riêng** | — |

---

## ⚡ TỐI ƯU HIỆU NĂNG (áp dụng chung)

| Hạng mục | Vị trí | Cách làm |
| :-- | :-- | :-- |
| Cache XML config đọc mỗi request | `AppController` constructor — `ReadControlConfig` (đọc ~37 XML), `ReadXmlConfig`, `ReadHeadSlideShowConfig`, `ReadBannerCssFileFromConfig` | Cache kết quả vào `HttpRuntime.Cache` + `CacheDependency` (tự làm mới khi file đổi). Chạy mọi request kể cả lazy-load control |
| Cache tài nguyên tĩnh | `Web.config` `<clientCache>` | Tăng `cacheControlMaxAge` (vd 7 ngày) cho CSS/JS/ảnh |
| Nén gzip | Server IIS | Cài feature **Static/Dynamic Content Compression** ở IIS (không làm được qua web.config nếu module chưa cài) |
| Bundle/minify | `BundleConfig` | Gộp + minify JS/CSS để giảm số request (test UI kỹ) |

---

## 📋 QUY TRÌNH ÁP DỤNG CHO 1 SITE MỚI (dùng chung source)

1. **Xác định site có dùng chung source lõi không** (`TSFramework.*`, `CenIT.CMS.*`) → nếu có, hầu hết lỗi trên đều áp dụng.
2. **Vá theo mức độ** (Nghiêm trọng → Cao → Trung bình → Thấp). Các mục ở `TSFramework.Core`/`TSFramework.App` là **dùng chung** → vá 1 lần, mọi site cùng source hưởng.
3. **Các SP dùng chung** (`p_Sys_User_*`) → vá trên DB của từng site; SP mới đăng ký XML mapping ở cả 2 project.
4. **Sau mỗi mục: build (từng project theo thứ tự phụ thuộc, truyền `-p:SolutionDir`) + test regression + kiểm site HTTP 200.**
5. **Đổi bí mật thật** của site đó (connection string, SMTP, RSA, OAuth) — mỗi site có bí mật riêng.
6. **Deploy**: đẩy config/SP-mapping **trước**, DLL **sau cùng** (để DLL mới không gọi SP chưa đăng ký).
7. **Test thủ công qua trình duyệt** các luồng có captcha/AJAX/2FA (không script được).

---

*Tài liệu tổng hợp từ đợt rà soát ATTT site InNoKhanhHoa (checklist `backlogATTT.md`), tái sử dụng cho các site cùng nền tảng. Cập nhật: 20/08/2026.*
