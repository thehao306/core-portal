# BÁO CÁO RÀ SOÁT AN TOÀN THÔNG TIN — CMS InNoKhanhHoa

| Mục | Nội dung |
| :--- | :--- |
| **Hệ thống** | CMS InNoKhanhHoa v2 (`CenIT.CMS.Solution`) |
| **Công nghệ** | ASP.NET MVC 5 / .NET Framework 4.5.2 |
| **Quy mô** | 66 controller BackEnd, 520 action |
| **Tài liệu tham chiếu** | `backlogATTT.md` — Checklist Kiểm định Ứng dụng ATTT (38 tiêu chí) |
| **Phương pháp** | Rà soát tĩnh mã nguồn (Bước 2 trong quy trình) |
| **Ngày thực hiện** | 20/08/2026 |

---

## KẾT LUẬN: KHÔNG ĐẠT — KHÔNG KHUYẾN NGHỊ TRIỂN KHAI PRODUCTION

Phát hiện **7 lỗ hổng nghiêm trọng**, trong đó **3 lỗ hổng cho phép chiếm quyền quản trị mà không cần đăng nhập**. Cần vá nhóm P0 và đổi toàn bộ bí mật đã lộ trước khi vận hành.

### Bảng tổng kết

| Mức độ | Số lượng |
| :--- | :---: |
| 🔴 Nghiêm trọng | **7** |
| 🟠 Cao | **9** |
| 🟡 Trung bình | **8** |
| 🔵 Thấp | **4** |
| 🟢 Đạt | **8** |

**Phạm vi:** Rà soát tĩnh mã nguồn. Chưa thực hiện Bước 1 (SAST tự động) và Bước 3 (kiểm thử động). Các tiêu chí phụ thuộc hạ tầng (TLS thực tế, NTP, quyền thư mục IIS, quyền user DB) chỉ đánh giá được phần cấu hình trong source. Nhóm `SEC-MOB-01→03` đánh giá **N/A** (không có mã nguồn di động trong solution).

---

# 🔴 MỨC NGHIÊM TRỌNG

## 1. Đọc & xóa file tùy ý trên máy chủ, không cần đăng nhập

**Vị trí:** `CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/SysLogController.cs:17`

Toàn bộ controller quản trị log được gắn `[AllowAnonymous]` ở **cấp class**. Theo logic `CustomAuthenticateAttribute.cs:19`, cờ này khiến filter **thoát ngay lập tức — bỏ qua cả xác thực lẫn phân quyền** cho mọi action bên trong (các `[ActionType]` có mặt nhưng không bao giờ được xét).

```csharp
[AllowAnonymous]
public class SysLogController : AppController

// DownloadFile — fileName KHÔNG được làm sạch:
var fullPathFile = Path.Combine(
    HostingEnvironment.MapPath("/" + ConfigurationManager.AppSettings["LogPath"]), fileName);
var bytes = System.IO.File.ReadAllBytes(fullPathFile);
return File(bytes, "text/plain", fileName);

// DeleteFile — FullName lấy thẳng từ POST body:
if (System.IO.File.Exists(fi.FullName)) { System.IO.File.Delete(fi.FullName); }
```

**Khai thác:** `Path.Combine` với tham số chứa `..\` hoặc đường dẫn tuyệt đối sẽ thoát khỏi thư mục log. Kẻ tấn công ẩn danh có thể tải về `Web.config` (chứa mật khẩu CSDL), file `.dll`, mã nguồn — và **xóa file tùy ý** qua `DeleteFile` (bao gồm xóa log để phi tang).

**Khắc phục:** Bỏ `[AllowAnonymous]`; validate `fileName` bằng whitelist regex và kiểm tra đường dẫn kết quả vẫn nằm trong thư mục log (`Path.GetFullPath().StartsWith(logDir)`); `DeleteFile` chỉ nhận tên file, không nhận full path.

**Vi phạm:** `SEC-AUTH-05`, `SEC-ACL-01`, `SEC-ACL-03`, `SEC-FILE-02`

---

## 2. Chiếm quyền tài khoản ẩn danh qua `SetPassword`

**Vị trí:** `CenIT.CMS.WebApp/Controllers/AccountController.cs:987–1032`

POST `SetPassword` gắn `[AllowAnonymous]` và đặt lại mật khẩu **chỉ dựa trên `model.UserName` gửi từ client**. Logic kiểm tra token đã bị comment toàn bộ ở action GET (dòng 971–982); action POST **không kiểm tra token, không kiểm tra mật khẩu hiện tại, không kiểm tra session**.

```csharp
[HttpPost]
[AllowAnonymous]
public ActionResult SetPassword(ResetPasswordModel model, string returnUrl = "")
{
    ...
    var userId = _userCache.ResetPassword(
        model.UserName,      // ← lấy thẳng từ request body, không xác minh
        passwordHash, salt, "Thiết lập mật khẩu mới", model.UserName);
```

**Khai thác:** Một request POST tới `/Account/SetPassword` với `UserName=<tài khoản admin>` và mật khẩu mới hợp lệ → chiếm quyền quản trị. Không cần đăng nhập, không cần email, không cần token.

**Khắc phục:** Validate token dùng-một-lần tại POST; lấy username từ token/cache `GetEmailRegister` thay vì nhận từ client; vô hiệu token ngay sau khi đổi.

**Vi phạm:** `SEC-AUTH-08`, `SEC-PWD-08`, `SEC-AUTH-03`

---

## 3. Bỏ qua 2FA: sinh lại khóa TOTP của bất kỳ ai, không cần đăng nhập

**Vị trí:** `CenIT.CMS.WebApp/Controllers/AccountController.cs:577–630`

```csharp
[HttpGet]
[AllowAnonymous]
[AjaxOnly]
public ActionResult GeneratorQRCode(string id, string returnUrl = "")
{
    var currentUser = _userCache.GetByUserName(id);   // id do client cung cấp
    ...
    currentUser.KeyQRcode = EString.RandomStringNumber(16);   // sinh secret mới
    ...
    _userCache.Save(new SysUserModel { ... KeyQRcode = ... }, ...);  // GHI ĐÈ vào DB
```

**Khai thác:** Kẻ tấn công ẩn danh gọi endpoint với username của quản trị viên → nhận về mã QR/manual key mới, đồng thời **secret TOTP cũ của nạn nhân bị ghi đè trong CSDL**. Kết hợp với lỗi #2 (đặt lại mật khẩu) thì vượt qua trọn vẹn cả hai yếu tố xác thực. Ảnh QR còn được ghi ra thư mục avatar công khai.

**Khắc phục:** Yêu cầu xác thực và ràng buộc `id == User.Identity.Name`; chỉ ghi secret mới sau khi người dùng xác nhận thành công một mã OTP.

**Vi phạm:** `SEC-AUTH-05`, `SEC-AUTH-07`, `SEC-AUTH-08`

---

## 4. `ResetPassword` POST không kiểm tra token — leo thang đặc quyền

**Vị trí:** `CenIT.CMS.WebApp/Controllers/AccountController.cs:776–836`

Action GET validate token đúng cách (giải mã + kiểm tra hạn, dòng 756–767), nhưng POST **không nhận và không kiểm tra token**, chỉ lấy `model.UserName`. Gắn `[AllowAnyPermission]` — chỉ cần một tài khoản đăng nhập bất kỳ.

```csharp
[HttpPost]
[AllowAnyPermission]
public ActionResult ResetPassword(ResetPasswordModel model)
{
    ...
    var idUser = _userCache.ResetPassword(model.UserName, passwordHash, salt, ...);
    // không có tham số token, không đối chiếu model.UserName với người đang đăng nhập
```

**Khắc phục:** Thêm token vào `ResetPasswordModel` và validate lại tại POST; hoặc ràng buộc `model.UserName == User.Identity.Name`.

**Vi phạm:** `SEC-ACL-01`, `SEC-AUTH-08`, `SEC-PWD-08`

---

## 5. Khóa riêng RSA 2048-bit nằm plaintext trong mã nguồn

**Vị trí:** `TSFramework.Core/Members/Encode/RSAEncryptor.cs:15–16`

Hằng số `PrivateKey` là chuỗi base64 mà khi giải mã chứa **đầy đủ tham số khóa riêng**. Đã xác minh bằng cách decode: có mặt các thẻ `<D>` (số mũ bí mật), `<P>`, `<Q>`, `<DP>`, `<DQ>`, `<InverseQ>`.

Bất kỳ ai đọc được source (lập trình viên cũ, nhà thầu, rò rỉ repo) đều giải mã được mọi dữ liệu từng mã hóa bằng lớp này và giả mạo chữ ký. Ngoài ra dòng 9 đặt `_optimalAsymmetricEncryptionPadding = false` → dùng padding **PKCS#1 v1.5** thay vì OAEP, dễ bị tấn công padding oracle kiểu Bleichenbacher.

**Khắc phục:** Sinh cặp khóa mới, lưu trong Windows Certificate Store / Key Vault; coi khóa hiện tại là đã lộ hoàn toàn. Chuyển sang OAEP.

**Vi phạm:** `SEC-AUTH-04`, `SEC-CRYP-01`, `SEC-CRYP-03`

---

## 6. Mật khẩu băm bằng SHA-1 một vòng; PBKDF2 có sẵn nhưng không dùng

**Vị trí:** `TSFramework.Core/Utils/EPasswordHash.cs:21–31`

```csharp
public static string GenerateCryptoPassword(string password, string salt)
{
    var algorithm = new SHA1CryptoServiceProvider(); //or use SHA256.Create();
    var hashData = algorithm.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
```

Đây là hàm được gọi trên **mọi** đường ghi mật khẩu (tạo user, đổi, reset, set). Lớp `Pbkdf2Crypto` cấu hình đúng chuẩn (100.000 vòng, salt 32 byte) **tồn tại nhưng là dead code** — hàm bọc `GenerateHashPassword()` không được gọi ở đâu.

Checklist **cấm tuyệt đối SHA-1**. SHA-1 một vòng cho phép dò hàng tỷ phép thử/giây trên GPU; salt chỉ chống rainbow table chứ không làm chậm dò từng tài khoản. Bổ sung: `EString.cs:334` có hàm `EncodePassword()` dùng SHA-1 **không salt**.

**Khắc phục:** Chuyển sang `Pbkdf2Crypto` (đã có sẵn) hoặc BCrypt/Argon2, migrate dần khi user đăng nhập thành công.

**Vi phạm:** `SEC-PWD-06`, `SEC-CRYP-04`

---

## 7. Nhiều bí mật production hardcode trong source control

| Bí mật | Vị trí | Giá trị |
| :--- | :--- | :--- |
| Mật khẩu CSDL | `Web.config:12` | `fG2@dD3D1` (9 ký tự) + IP nội bộ `10.57.30.16` |
| Mật khẩu SMTP Gmail | `AppSettings.config:48` | `uhhsdjiivhzfdoah` (Google App Password) |
| Passphrase mã hóa ứng dụng | `AppSettings.config:33` | `6NP9R$0@jwE01dW5` |
| OAuth client secret | `TSFramework.App/OAuth/AudiencesStore.cs:10–11` | Giá trị mẫu công khai từ tutorial JWT |
| Khóa riêng RSA | `RSAEncryptor.cs:15` | Xem mục #5 |

`AudiencesStore` dùng client secret là giá trị mẫu **được công bố công khai trên Internet** — bất kỳ ai cũng có thể tự phát hành token JWT hợp lệ cho audience này. `Persist Security Info=True` trong connection string khiến mật khẩu vẫn đọc được sau khi mở kết nối.

*Điểm tích cực:* tài khoản CSDL là user riêng theo ứng dụng, **không phải `sa`** — đạt phần đầu `SEC-DB-02`.

**Khắc phục:** **Đổi toàn bộ các bí mật trên ngay** (coi như đã lộ vĩnh viễn vì nằm trong lịch sử source). Chuyển sang `configSource` ngoài repo + `aspnet_regiis -pe` hoặc biến môi trường.

**Vi phạm:** `SEC-AUTH-04`, `SEC-DB-02`

---

# 🟠 MỨC CAO

## 8. Phân quyền *fail-open* khi action thiếu `[ActionType]`

**Vị trí:** `TSFramework.App/Attributes/CustomAuthenticateAttribute.cs:49`

```csharp
var currentActionType = actionTypes.Length > 0 ? actionTypes[0] as ActionTypeAttribute : null;
if (currentActionType != null)     // ← thiếu [ActionType] ⇒ BỎ QUA toàn bộ kiểm tra quyền
{ ... AppProcessor.Author.IsAllow(...) ... }
```

Action không có `[ActionType]` chỉ cần **đăng nhập** là truy cập được, bất kể vai trò. Đáng chú ý: hàm dựng menu `AuthorityExtensions.cs:53` lại *fail-closed* cho cùng trường hợp (`return false`) — nghĩa là **giao diện ẩn link mà server vẫn phục vụ**, đúng kiểu lỗi "chỉ ẩn nút ở frontend" mà `SEC-ACL-01` cảnh báo.

Thực tế 4/520 action thiếu `[ActionType]`:
- `HomeController.Index`
- `HomeController.GetStatictis` (thống kê nhuận bút, tin bài)
- `LCT_QuanLyLichController.ChangeTime`
- `TK_NhuanButController.ExportDataExcel` (xuất Excel nhuận bút — dữ liệu tài chính)

**Khắc phục:** Đổi thành fail-closed: thiếu `[ActionType]` ⇒ từ chối. Bổ sung attribute cho 4 action trên.

---

## 9. Mass-assignment: tự nâng quyền qua `ChangeProfile`

**Vị trí:** `CenIT.CMS.WebApp/Controllers/AccountController.cs:476–513`

```csharp
[HttpPost]
[AllowAnyPermission]
public ActionResult ChangeProfile(SysUserModel model)
{
    ...
    userId = _userCache.Save(new SysUserModel {
        UserId   = model.UserId,      // ← chọn tài khoản bất kỳ
        RoleIDs  = model.RoleIDs,     // ← tự gán vai trò
        IsCheckOTP = model.IsCheckOTP,// ← tự tắt 2FA
        IsActive = true, ... }, User.UserName);
```

Action chỉ yêu cầu đăng nhập (`[AllowAnyPermission]` = bỏ qua kiểm tra quyền). Người dùng quyền thấp POST kèm `RoleIDs` của nhóm quản trị → tự nâng quyền; hoặc đặt `UserId` của người khác để sửa hồ sơ và tắt 2FA tài khoản đó.

**Khắc phục:** Dùng ViewModel riêng chỉ chứa trường người dùng được sửa (FullName, Email, Avatar); lấy `UserId` từ `User.Identity`; tách việc gán vai trò sang controller quản trị có `[ActionType]`.

**Vi phạm:** `SEC-ACL-01`

---

## 10. Không có kiểm tra quyền sở hữu bản ghi (IDOR) trên toàn hệ thống

Quét toàn bộ controller không tìm thấy bất kỳ phép đối chiếu nào giữa bản ghi và người gọi (`CreatedBy == User.UserName`, `UserId ==`...). Quyền chỉ ở mức **controller + loại thao tác**: SP `Sys_Permission_IsAllow(userName, area, controller, actionType)` — ai có quyền `Edit` trên `ManagerNewsController` thì sửa/xóa được **mọi** tin bài của mọi tác giả.

Ví dụ đại diện:
- `ManagerNewsController.cs:1179` — `Delete(model)` xóa theo id từ POST
- `VB_VanBanController.cs:292` — `DownloadFileUpload(int id)` trả về bất kỳ văn bản nào theo id

**Khắc phục:** Bổ sung kiểm tra chủ sở hữu/đơn vị ở tầng Biz cho các nghiệp vụ cần phân tách dữ liệu (tin bài theo tác giả, văn bản theo đơn vị).

**Vi phạm:** `SEC-ACL-01`

---

## 11. Mật khẩu người dùng lưu plaintext trong Session

**Vị trí:** `AccountController.cs:148, 179, 218–220`

```csharp
Session[$"{SESSION_VARIABLE_NAME}-{md5UserName}-{model.UserName}"] = model.Password;
...
var password = Session[$"..."] as string;
Membership.ValidateUser(model.UserName, password);
```

Trong luồng OTP, mật khẩu thô được giữ trong Session. Nếu chuyển sang StateServer/SQL session, mật khẩu bị serialize ra ngoài tiến trình; memory dump cũng chứa mật khẩu.

**Khắc phục:** Sau bước 1, phát hành token trung gian ngắn hạn thay vì giữ mật khẩu.

**Vi phạm:** `SEC-AUTH-04`, `SEC-CRYP-05`

---

## 12. Cookie xác thực thiếu `HttpOnly`, `Secure`, `SameSite`; cho phép ID phiên trên URL

**Vị trí:** `CenIT.Providers.AppMembership/AppMemberShipProvider.cs:104–114` · `Web.config:34`

```csharp
var faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket);
HttpContext.Current.Response.Cookies.Add(faCookie);
// thiếu: faCookie.HttpOnly = true; .Secure = true; .SameSite = Lax
```

Không có mục `<httpCookies>` hay `<sessionState>` trong bất kỳ file config nào. Thẻ `<forms>` đặt `requireSSL="false"` và `cookieless="UseDeviceProfile"` — cấu hình cuối cho phép ASP.NET **nhúng ID phiên vào URL** với một số user-agent, vi phạm trực tiếp `SEC-SESS-09`.

**Khắc phục:** Đặt `HttpOnly`/`Secure` khi tạo cookie; thêm `<httpCookies httpOnlyCookies="true" requireSSL="true"/>`; đổi `cookieless="UseCookies"`, `requireSSL="true"`.

**Vi phạm:** `SEC-SESS-08`, `SEC-SESS-09`

---

## 13. Không có khóa tài khoản / rate limiting — toàn bộ code đã bị comment

**Vị trí:** `Global.asax.cs:51–63` · `AccountController.cs:96–109`

Cơ chế khóa theo IP **đã được viết nhưng comment toàn bộ** trong `Application_BeginRequest`. `SysIpRequestCache` chỉ có hàm đọc `GetByIp`, **không có hàm ghi** — cờ `IsLock` không bao giờ được đặt. Bộ đếm đăng nhập sai cũng là dead code:

```csharp
var iRequestCount = 0;   // được tính nhưng không dùng ở đâu
//if (iRequestCount >= 3) model.NeedCaptcha = true;   // đã comment
```

Bộ đếm nằm trong Session, mà `Login` GET lại gọi `Session.Clear()` mỗi lần tải trang → tự reset. `AppMemberShipProvider.UnlockUser()` ném `NotImplementedException`. Không có rate limit trên `ConfirmOTP`, `ReSendOTP`, `ResetPassword`.

*Giảm nhẹ:* Captcha bắt buộc trên mọi lần login — chống dò tự động cơ bản, nhưng không thay thế khóa tài khoản.

**Khắc phục:** Thêm `FailedAttempts` + `LockoutUntil` vào bảng user; kích hoạt lại logic khóa IP.

**Vi phạm:** `SEC-AUTH-10`, `SEC-ACL-06`

---

## 14. Upload: blacklist thay vì whitelist, không kiểm tra magic bytes, lưu trong Web Root

**Vị trí:** `ImageManagerController.cs:120,163–169,279–282` · `ImportVanBanController.cs:64` · và ~15 controller khác

- **Blacklist** ở các luồng import (`_extensionRejects.Contains(ext) == false`) — luôn thiếu sót; `.ashx`, `.asmx`, `.config`, `.svc` vắng mặt ở phần lớn controller.
- So khớp bằng `.Contains()` trên chuỗi ghép thay vì tách mảng → dễ khớp nhầm chuỗi con.
- Chỉ kiểm tra phần mở rộng, **không đọc magic bytes/MIME**; tên file gốc được giữ lại; file lưu **trong Web Root** (`/Contents/imgs/…`) và **không có `web.config` chặn thực thi** trong thư mục upload.

*Giảm nhẹ:* luồng import ZIP kiểm tra từng entry bên trong và có `ValidSensitiveCharacters` chống path traversal; upload yêu cầu đã xác thực.

**Khắc phục:** Whitelist tách mảng (`.Split(',').Contains(ext)`); kiểm tra magic bytes; đổi tên file thành GUID; thêm `web.config` với `<handlers><clear/></handlers>` trong thư mục upload.

**Vi phạm:** `SEC-FILE-01`, `SEC-FILE-02`

---

## 15. Thư viện lỗi thời & nền tảng hết hỗ trợ

| Thành phần | Phiên bản | Vấn đề |
| :--- | :--- | :--- |
| .NET Framework | 4.5.2 | **Hết hỗ trợ từ 4/2022** — không còn bản vá bảo mật |
| CKEditor 4 | 4.19.0 | CVE-2023-28439 (XSS); CKEditor 4 EOL từ 6/2023 |
| CKFinder | 2.x (© 2015) | EOL ~10 năm; lịch sử lỗi upload tùy ý / path traversal |
| jQuery | 1.10.2 / 1.11.3 | CVE-2020-11022/11023, CVE-2019-11358 (XSS, prototype pollution) |
| System.IdentityModel.Tokens.Jwt | 6.25.1 | CVE-2024-21319 (DoS) |
| Newtonsoft.Json | 12.0.2 | CVE-2024-21907 (DoS khi parse JSON lồng sâu) |
| RazorEngine | 3.10.0 | Biên dịch template lúc chạy — rủi ro RCE nếu nội dung CMS lọt vào |
| SignalR | 2.4.3 | Cũ hơn bản vá 2.4.4/2.4.5 |

**Khắc phục:** Nâng .NET lên phiên bản còn hỗ trợ; nâng CKEditor lên 4.22+/CKEditor 5, thay CKFinder; hợp nhất jQuery về 3.6+; nâng các gói có CVE. Chạy `dotnet list package --vulnerable` định kỳ.

**Vi phạm:** `SEC-AUTH-09`

---

## 16. CORS mở toàn bộ kèm credentials; `X-Frame-Options` không hợp lệ

**Vị trí:** `CenIT.CMS.WebApp/Web.config:50–54`

```xml
<add name="X-Frame-Options" value="*"/>
<add name="Access-Control-Allow-Origin" value="*"/>
<add name="Access-Control-Allow-Credentials" value="true"/>
```

`X-Frame-Options: *` là giá trị **không hợp lệ** (chỉ chấp nhận `DENY`/`SAMEORIGIN`) — trình duyệt bỏ qua, chống clickjacking chỉ còn dựa vào CSP `frame-ancestors`. Tổ hợp `Allow-Origin: *` + `Allow-Credentials: true` bị trình duyệt từ chối, nhưng cho thấy chủ đích cấu hình sai — nếu sau này chuyển sang phản chiếu Origin động sẽ thành lỗ hổng đọc dữ liệu xuyên miền.

---

# 🟡 MỨC TRUNG BÌNH

## 17. CSRF không được bảo vệ trên toàn bộ khu vực quản trị

**Vị trí:** `AccountController.cs:86, 1154`

`//[ValidateAntiForgeryToken]` bị comment trên cả 2 bản `POST Login`. Quét toàn solution: **không có action nào** trong `CenIT.CMS.Module.BackEnd` và `CenIT.CMS.WebApp` gắn `[ValidateAntiForgeryToken]` — chỉ các project widget `CenIT.CMS.Controls.*` có. Toàn bộ CRUD quản trị bị phơi nhiễm CSRF. Ngoài ra `Logout` là GET không token → logout CSRF.

*Lưu ý:* View có phát hành `@Html.AntiForgeryToken()`, nhưng phía server không kiểm tra nên vô tác dụng.

---

## 18. Đổi mật khẩu không hủy phiên phía server

**Vị trí:** `AccountController.cs:727, 819` · `TSFramework.Core/Providers/NotificationProvider.cs:168`

```csharp
public void ForceLogout(string userName)
{
    Task.Run(() => _notifyHub.Clients.User(userName).OnForceLogout(userName));
}
```

Chỉ là **thông báo SignalR xuống trình duyệt**, hoàn toàn phía client và best-effort. Ticket Forms Authentication vẫn hiệu lực đến hết 30 phút; kẻ tấn công giữ cookie `.ASPXAUTH` chỉ cần không chạy JS là giữ được phiên.

**Khắc phục:** Thêm `SecurityStamp`/`PasswordChangedAt` vào user, nhúng vào ticket và đối chiếu mỗi request.

**Vi phạm:** `SEC-SESS-04`, `SEC-SESS-07`

---

## 19. Tái tạo Session ID đặt sai vị trí (chống Session Fixation chưa hiệu quả)

**Vị trí:** `AccountController.cs:56–67`

Code tái tạo Session ID (`SessionIDManager.RemoveSessionID`/`CreateSessionID`) nằm trong action **GET Login** — tức *trước* khi người dùng nhập thông tin. Các đường đăng nhập thành công (`POST Login`:138, `VerifyAuth`:225, `ConfirmOTP`) **không** tái tạo. Kẻ tấn công cố định Session ID trước khi nạn nhân mở form vẫn giữ được ID đó xuyên qua quá trình xác thực.

**Vi phạm:** `SEC-SESS-03`

---

## 20. Ghi log lộ dữ liệu nhạy cảm và đặt trong Web Root

**Vị trí:** `TSFramework.App/Extends/ModLogHelper.cs:67,83–85` · `TSFramework.Core/Members/Log/LogWriter.cs:132–137`

```csharp
if (logtext == "") logtext = "exc: " + context.Error.StackTrace;
model.Query  = context.Request.Url.Query.ToLower();
model.URL    = context.Request.Url.AbsoluteUri.ToLower();
```

Stack trace đầy đủ + **toàn bộ query string** được ghi vào bảng `Sys_ModLog`. Vì token reset mật khẩu truyền qua query string (mục 21), một request lỗi sẽ **ghi token còn hiệu lực vào bảng log**.

File log ghi tại `~/Logs/yyyyMMdd_LogsFile.log` — **bên trong Web Root**, không có luật `<location path="Logs">` chặn truy cập, và `.log` không nằm trong danh sách phần mở rộng bị chặn.

**Khắc phục:** Chuyển thư mục log ra ngoài Web Root; lọc query string trước khi ghi.

**Vi phạm:** `SEC-LOG-01`

---

## 21. Token reset mật khẩu truyền qua Query String, không thể thu hồi

**Vị trí:** `AccountController.cs:733–735, 757, 884–885`

Token nằm trên URL → rò rỉ qua `Referer`, lịch sử trình duyệt, log IIS và bảng `Sys_ModLog`. Token tự mã hóa hạn dùng bên trong, **không có kho token phía server** nên **không thể thu hồi** và không đảm bảo dùng-một-lần. Passphrase giải mã là chính hash mật khẩu SHA-1 của user.

Lỗi phụ tại dòng 761: `long.Parse(arrTokens.Length > 0 ? arrTokens[1] : "0")` — kiểm tra `Length > 0` nhưng lại truy cập chỉ số `[1]` → `IndexOutOfRangeException` với token một đoạn.

**Vi phạm:** `SEC-DATA-03`, `SEC-PWD-08`

---

## 22. `debug="true"` và `requestValidationMode="2.0"`

**Vị trí:** `Web.config:22, 24` · `CenIT.CMS.Module.BackEnd/Web.config:15`

`debug="true"` ở cả 2 project: lộ thông tin chi tiết khi lỗi, vô hiệu timeout request, giảm hiệu năng; kèm file `.pdb` trong `bin/` khiến stack trace lộ đường dẫn source.

`requestValidationMode="2.0"` chỉ áp validation cho trang `.aspx`, **bỏ qua request MVC** — hạ mức chống XSS mặc định của framework. Cần rà riêng các điểm `Html.Raw` trên nội dung do người dùng nhập.

**Vi phạm:** `SEC-LOG-01`, `SEC-DATA-01`

---

## 23. Ghi vết kiểm toán thiếu nhiều yếu tố bắt buộc

Có cơ chế (`ModLogHelper` → SP `sys_ModLog_Save`) nhưng chưa đủ theo `SEC-ACL-07` (Ai – Làm gì – Khi nào – **Kết quả**):

- Ghi tại `OnAuthorization` → chỉ ghi **ý định, không ghi kết quả**; thao tác thất bại/rollback được ghi giống hệt thành công.
- **Không ghi thao tác View** — mọi truy cập đọc dữ liệu nhạy cảm không để lại dấu vết.
- **Không ghi đăng xuất, đổi mật khẩu, reset mật khẩu.** Đăng nhập ghi riêng qua `Sys_User_SaveLogin`.
- Chỉ lưu query string, **không lưu giá trị cũ/mới** của bản ghi bị sửa.
- Log **xóa được từ giao diện** (`ModLogController.ClearModLog`) — không đảm bảo toàn vẹn (append-only/WORM).

---

## 24. Không ép HTTPS; thiếu `Cache-Control: no-store`

Luật rewrite HTTP→HTTPS **đã viết nhưng comment toàn bộ** (`Web.config:88–98`); không có `[RequireHttps]`, không HSTS, `Host_Protocol="http://"`. → `SEC-AUTH-01`, `SEC-CRYP-05`

Quét toàn bộ không thấy chỉ thị chống cache nào; ngược lại có `clientCache maxAge=5 phút` toàn cục và 25 chỗ `[OutputCache(Duration=60)]`. Các trang đăng nhập/OTP/quản trị **không** có `[OutputCache(NoStore=true)]` → có thể bị lưu trong cache trình duyệt và proxy trung gian. → `SEC-DATA-02`

---

# 🔵 MỨC THẤP

## 25. Điểm yếu mã hóa còn lại

- `AESEncryptor.cs:25,34–36`: salt hardcode `{1,2,…,8}` và **IV suy ra từ chính password** → cùng plaintext luôn cho cùng ciphertext, mất tính an toàn ngữ nghĩa của CBC.
- `EStringCipher.cs:13,16`: khóa 128-bit, chỉ 1000 vòng PBKDF2 (thiết kế salt/IV ngẫu nhiên thì đúng chuẩn — nên nâng lên AES-256 và ≥100k vòng).
- `PBKDF2Crypto.cs:170–182`: hàm `Compare` tự nhận constant-time nhưng dùng `Math.Min` → hai chuỗi khác độ dài cùng tiền tố bị coi là bằng nhau. Hiện không nằm trên luồng đăng nhập chính nên tác động thấp. → `SEC-AUTH-12`

---

## 26. Không có chính sách vòng đời mật khẩu

Không tìm thấy bảng `PasswordHistory`, kiểm tra trùng 2 mật khẩu gần nhất, ngày hết hạn, cảnh báo sắp hết hạn, hay thời gian tối thiểu giữa 2 lần đổi. Cờ `IsFirstLogin` có tồn tại nhưng dùng cho luồng đăng ký 2FA, không ép đổi mật khẩu.

**Vi phạm:** `SEC-PWD-02`, `SEC-PWD-03`, `SEC-PWD-10`, `SEC-PWD-11`

---

## 27. Không xác thực lại trước hành vi quan trọng

Xóa hàng loạt, cấu hình hệ thống (`SysConfigController`, `SysToolController`, `JobController`), phân quyền (`RoleController`) chỉ dựa vào phiên hiện có. `slidingExpiration="true"` cho phép gia hạn phiên vô hạn, không có tuổi thọ tối đa.

**Vi phạm:** `SEC-AUTH-06`, `SEC-ACL-04`

---

## 28. Các điểm cấu hình khác

- Không khai báo `<machineKey>` — trên web farm hoặc sau recycle app pool, ticket xác thực mất hiệu lực bất thường.
- `AppSettings.config:86`: danh sách người dùng đặc quyền `UserCanEditPage` hardcode trong config thay vì dùng hệ thống vai trò.
- `AppSettings.config:18`: `Issuer` JWT vẫn là URL mẫu `jwtauthzsrv.azurewebsites.net`.
- `AppCheckOTPAuth = false` — 2FA đang **tắt toàn hệ thống** theo cấu hình.
- Chưa thấy `autocomplete="new-password"` trên ô mật khẩu (`SEC-PWD-12`); chưa xác nhận mã hóa Data-at-Rest ở tầng SQL Server.
- Không tích hợp CAS/SSO tập trung VNPT — bắt buộc nếu là ứng dụng nội bộ (`SEC-AUTH-02`), N/A nếu là cổng thông tin công cộng; **cần chủ đầu tư xác nhận**.

---

# 🟢 CÁC TIÊU CHÍ ĐẠT — GHI NHẬN

- **`SEC-DB-01` — Chống SQL Injection tốt.** Không tìm thấy `SqlCommand` nối chuỗi, `ExecuteSqlRaw`, hay `String.Format` dựng SQL ở bất kỳ đâu. Mọi truy cập dữ liệu đi qua stored procedure tham số hóa.
- **`SEC-AUTH-05` — Xác thực áp dụng mặc định.** `BaseController` gắn `[CustomAuthenticate]`; 66/66 controller BackEnd kế thừa qua `AppController`. *Ngoại lệ cần vá:* `SysLogController` (mục #1) và `RenderController` kế thừa `Controller` thuần.
- **`SEC-ACL-01`** — Phân quyền phía server phủ **517/520** action qua `[ActionType]` + `Sys_Permission_IsAllow` — kiểm tra ở backend, không chỉ ẩn nút (dù còn lỗi fail-open ở mục #8 và thiếu kiểm tra sở hữu ở mục #10).
- **`SEC-PWD-01` — Chính sách độ phức tạp đạt chuẩn:** regex yêu cầu ≥8 ký tự, 2 chữ số, chữ hoa, chữ thường, ký tự đặc biệt — áp dụng ở cả 3 luồng đổi/reset/set.
- **`SEC-PWD-05`** — Có danh sách mật khẩu yếu (`Configs/BlacklistPassword/Blacklist.txt`) và được kiểm tra thực tế qua `PasswordInBlacklist()`.
- **`SEC-PWD-07`, `SEC-PWD-04`** — Form đổi mật khẩu đủ 3 trường, có `CustomCompare`; SP `Sys_User_ChangePassword` xác minh mật khẩu hiện tại (trả về `-2` nếu sai).
- **`SEC-PWD-13`** — Thông báo lỗi đăng nhập chung chung, không phân biệt sai user hay sai mật khẩu → chống user enumeration.
- **`SEC-DATA-04` — Không lưu bí mật ở client storage.** Mọi `localStorage.setItem` chỉ lưu trạng thái giao diện (layout dashboard, banner welcome) hoặc là code thư viện — không có token, JWT, mật khẩu nào.
- **`SEC-LOG-01`** (phần hiển thị) — Có global exception handler `BaseHttpApplication.Application_Error` gọi `Server.ClearError()` và chuyển hướng trang lỗi — **stack trace không hiển thị cho người dùng**.
- **`SEC-CRYP-03`** — Không có DES/3DES/RC4/ECB ở bất kỳ đâu. `EStringCipher` dùng AES-CBC/PKCS7 với salt và IV **ngẫu nhiên mỗi lần** — thiết kế đúng.
- **`SEC-CRYP-04`** — MD5 (`EHashMD5`) chỉ dùng làm **khóa cache**, không phục vụ bảo mật — chấp nhận được (nên đổi sang SHA-256 để không bị công cụ kiểm định gắn cờ).
- **`SEC-ACL-02`** — Directory browsing không bật; có `BlockViewHandler` chặn truy cập `.cshtml`; đã gỡ `TRACEVerbHandler`/`OPTIONSVerbHandler`; `enableVersionHeader="false"`.
- **`SEC-AUTH-11`** — Có vô hiệu hóa tài khoản (`IsActive`) thay vì xóa cứng; luồng reset kiểm tra `IsActive`.
- **`SEC-SESS-06/07`** — Logout hủy phiên phía server đầy đủ trong provider (`Session.Clear/Abandon` + `FormsAuthentication.SignOut`).

---

# THỨ TỰ KHẮC PHỤC ĐỀ XUẤT

| Ưu tiên | Hạng mục | Mã tiêu chí | Ước lượng |
| :---: | :--- | :--- | :---: |
| **P0** | Bỏ `[AllowAnonymous]` trên `SysLogController` + làm sạch `fileName`/`FullName` | SEC-AUTH-05, SEC-ACL-03 | 0,5 ngày |
| **P0** | Vá `SetPassword`, `ResetPassword` POST, `GeneratorQRCode` (bắt buộc token + xác thực) | SEC-AUTH-07/08, SEC-PWD-08 | 1–2 ngày |
| **P0** | **Đổi toàn bộ bí mật đã lộ:** mật khẩu DB, SMTP, AppPassword, OAuth secret, sinh lại khóa RSA | SEC-AUTH-04, SEC-DB-02 | 0,5 ngày |
| **P0** | Ràng buộc `ChangeProfile` theo `User.Identity`; bỏ bind `UserId`/`RoleIDs` | SEC-ACL-01 | 0,5 ngày |
| **P1** | Sửa fail-open trong `CustomAuthenticateAttribute` + bổ sung `[ActionType]` cho 4 action | SEC-ACL-01 | 0,5 ngày |
| **P1** | Chuyển hash mật khẩu SHA-1 → PBKDF2 (migrate khi đăng nhập) | SEC-PWD-06, SEC-CRYP-04 | 2–3 ngày |
| **P1** | Cờ cookie HttpOnly/Secure/SameSite; ép HTTPS; bỏ `cookieless`; `debug="false"` | SEC-SESS-08/09, SEC-AUTH-01 | 0,5 ngày |
| **P1** | Bật lại `[ValidateAntiForgeryToken]` toàn bộ action POST | SEC-SESS-08 | 1 ngày |
| **P1** | Khóa tài khoản + rate limit IP (kích hoạt code đã có sẵn) | SEC-AUTH-10, SEC-ACL-06 | 1–2 ngày |
| **P1** | Bỏ lưu mật khẩu plaintext trong Session | SEC-AUTH-04 | 1 ngày |
| **P2** | Whitelist upload + magic bytes + chặn thực thi thư mục upload | SEC-FILE-01/02 | 2 ngày |
| **P2** | Hủy phiên thật sự khi đổi mật khẩu (SecurityStamp); tái tạo Session ID sau login | SEC-SESS-03/04/07 | 2 ngày |
| **P2** | Nâng cấp CKEditor/CKFinder/jQuery và các gói có CVE | SEC-AUTH-09 | 3–5 ngày |
| **P2** | Chuyển log ra ngoài Web Root; lọc query string trước khi ghi log | SEC-LOG-01 | 1 ngày |
| **P3** | Lịch sử mật khẩu, hạn dùng, ép đổi lần đầu, xác thực lại thao tác nhạy cảm | SEC-PWD-02/03/10/11, SEC-AUTH-06 | 3–5 ngày |
| **P3** | Bổ sung audit ghi kết quả + thao tác View + giá trị cũ/mới; log append-only | SEC-ACL-07 | 2–3 ngày |

---

# CẦN BỔ SUNG ĐỂ HOÀN TẤT KIỂM ĐỊNH

1. Chạy SAST — SonarQube/Semgrep và `dotnet list package --vulnerable`.
2. Kiểm thử động bắt gói tin xác minh TLS, cờ cookie, header thực tế, và **xác nhận khả năng khai thác path traversal ở mục #1**.
3. Xác minh hạ tầng: quyền user DB trên SQL Server, quyền no-execute thư mục upload, đồng bộ NTP (`SEC-LOG-02`), mã hóa Data-at-Rest.
4. Rà soát riêng XSS tại các điểm `Html.Raw` do `requestValidationMode="2.0"`.
5. Chủ đầu tư xác nhận yêu cầu CAS/SSO (`SEC-AUTH-02`).

---

*Báo cáo lập ngày 20/08/2026 — Rà soát tĩnh mã nguồn theo checklist `backlogATTT.md`.*
