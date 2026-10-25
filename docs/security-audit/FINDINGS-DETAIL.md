# Detailed Technical Findings & Remediations (`FINDINGS-DETAIL.md`)

This document provides the complete source-to-sink traces, proof-of-concept triggers, and applied source-code remediations for all **7 confirmed findings** in [`findings.json`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/findings.json).

---

## 1. [HIGH] Authentication Bypass via Logical OR (`||`) in `NetworkHubModuleController.PushNewsApi` and Public Exposure of Member Portal `ApiToken`s

- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/NetworkHubModuleController.cs:PushNewsApi:auth-bypass-logical-or`
- **Verdict:** `confirmed` (Remediated)
- **Affected File:** [`NetworkHubModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/NetworkHubModuleController.cs#L51-L118)

### Root Cause & Trace
1. **Entrypoint:** `NetworkHubModuleController.PushNewsApi(string apiToken, string portalCode, string title, string content, string category)` is decorated with `[HttpPost]` and `[AllowAnonymous]`.
2. **Propagation:** When verifying the caller against registered member portals (`_networkService.GetNetworkPortals(null)`), the loop previously checked:
   ```csharp
   if (p.ApiToken == apiToken || p.PortalCode.Equals(portalCode, StringComparison.OrdinalIgnoreCase))
   ```
   Because `||` (logical OR) was used instead of `&&` (logical AND), any non-empty `apiToken` (e.g., `"invalid"`) combined with a valid `portalCode` (such as `"SO_TTTT"` or `"UBND_TP"`, which are publicly displayed on the Hub dashboard) bypassed token verification. Furthermore, `NetworkHubModuleController.Index` passed `vm.AllPortals` (containing raw `ApiToken` strings loaded by `NetworkService.GetNetworkPortals`) to anonymous views.
3. **Sink:** `_networkService.LogSync(matchedPortal.PortalNodeId, "PUSH_TO_HUB", ...)` recorded unauthorized cross-portal synchronization entries attributed to the spoofed member portal.

### Applied Remediation
- Replaced `||` with strict `&&` requiring a non-empty `p.ApiToken`, exact ordinal equality with `apiToken`, and case-insensitive equality on `portalCode`.
- Stripped `p.ApiToken = null` from `vm.AllPortals` in `Index` whenever `!(User?.IsEditor ?? false)`.
- Added `[ValidateAntiForgeryToken]` and `!(User?.IsEditor ?? false)` checks to `SyncNews`, `Config`, and `SaveConfig`, and replaced raw `ex.ToString()`/`ex.Message` responses with generic messages.

---

## 2. [HIGH] Unauthenticated Digital Signature Creation and Stack Trace Disclosure in `DigitalSignatureModuleController`

- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/DigitalSignatureModuleController.cs:Sign:anonymous-signature-forgery`
- **Verdict:** `confirmed` (Remediated)
- **Affected File:** [`DigitalSignatureModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DigitalSignatureModuleController.cs#L18-L68)

### Root Cause & Trace
1. **Entrypoint:** `DigitalSignatureModuleController.Sign(SignActionRequest request)` was marked `[HttpPost]` and `[AllowAnonymous]` without `[ValidateAntiForgeryToken]`.
2. **Propagation:** `Sign` only checked `if (request == null || string.IsNullOrWhiteSpace(request.TargetTitle))` without verifying `User.Identity.IsAuthenticated` or `User.IsEditor`.
3. **Sink:** `_networkService.SaveDigitalSignature(request)` executed `dbo.p_Network_Signature_Save`, allowing any unauthenticated caller to forge or overwrite digital signature metadata (`SignerName`, `CertificateSerial`, `CertificateIssuer`, `SignatureHash`) for any article or document.

### Applied Remediation
- Removed `[AllowAnonymous]` from `Sign`, added `[ValidateAntiForgeryToken]`, and enforced `if (!User.Identity.IsAuthenticated || !(User?.IsEditor ?? false))`.
- Replaced raw exception disclosures (`"DEBUG ERROR: " + ex.ToString()` and `ex.Message`) in `Index` and `Sign` with safe generic error messages.

---

## 3. [HIGH] Unauthenticated Access to Author Bank Account PII, Unauthenticated Royalty Approval Fallback, and CSV Formula Injection in `RoyaltyAdminModuleController`

- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/RoyaltyAdminModuleController.cs:Index:anonymous-royalty-pii-disclosure`
- **Verdict:** `confirmed` (Remediated)
- **Affected File:** [`RoyaltyAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RoyaltyAdminModuleController.cs#L19-L147)

### Root Cause & Trace
1. **Entrypoint:** `Index` (`[AllowAnonymous]`), `Approve` (`[HttpPost]`), and `ExportCsv` (`[HttpGet]`) in `RoyaltyAdminModuleController`.
2. **Propagation:** None of the three actions verified `User.Identity.IsAuthenticated` or `User.IsEditor`. In `Approve`, unauthenticated requests were assigned a hardcoded fallback actor:
   ```csharp
   string actor = User != null && User.Identity.IsAuthenticated ? User.Identity.Name : "TruongBanBienTap";
   ```
   In `ExportCsv`, fields (`ArticleTitle`, `AuthorName`, `AuthorBankAccount`, `AuthorBankName`) were written directly into CSV cells without neutralizing spreadsheet formula prefixes (`=`, `+`, `-`, `@`).
3. **Sink:** `_networkService.GetRoyaltyList` exposed author banking PII to anonymous callers, `_networkService.ApproveRoyalty` transitioned royalty payment states for unauthenticated callers, and `ExportCsv` produced formula-injectable CSV files.

### Applied Remediation
- Removed `[AllowAnonymous]` from `Index` and enforced `User.Identity.IsAuthenticated && (User?.IsEditor ?? false)` across `Index`, `Approve`, and `ExportCsv`.
- Added `[ValidateAntiForgeryToken]` to `Approve` and removed the `"TruongBanBienTap"` fallback.
- Added `SanitizeCsvCell` to prefix any cell beginning with `=`, `+`, `-`, or `@` with a leading single quote (`'`) while escaping double quotes.

---

## 4. [MEDIUM] Missing Editor Authorization, CSRF Protection, and External URI Validation in `AIAdminModule` and `RssCrawlerModule`

- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/AIAdminModuleController.cs:AnalyzeText:unprotected-admin-ai-and-crawler-actions`
- **Verdict:** `confirmed` (Remediated)
- **Affected Files:**
  - [`AIAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/AIAdminModuleController.cs)
  - [`RssCrawlerModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RssCrawlerModuleController.cs)

### Root Cause & Trace
1. **Entrypoint:** `AIAdminModuleController.Index`, `AnalyzeText`, and `ExtractPdf`, and `RssCrawlerModuleController.CrawlNow` and `ApproveItem`.
2. **Propagation:** `AIAdminModuleController` allowed anonymous access to editorial AI tools (`_ContentAssistant`, `_ProviderSettings`, `_OcrExtractor`, `AnalyzeText`, `ExtractPdf`) without `[ValidateAntiForgeryToken]` or `User.IsEditor`. `RssCrawlerModuleController.CrawlNow` and `ApproveItem` lacked `[ValidateAntiForgeryToken]`, checked only `User.Identity.IsAuthenticated`, and passed `targetFeed.FeedUrl` directly to `WebRequest.Create`.
3. **Sink:** `_aiService.AnalyzeText`, `_aiService.ExtractPdfDocumentMetadata`, and `HttpWebRequest.GetResponse()`.

### Applied Remediation
- Restricted `AIAdminModuleController.Index` (for all templates except the public `_TtsPlayerWidget`), `AnalyzeText`, and `ExtractPdf` to authenticated editors (`User?.IsEditor ?? false`) and added `[ValidateAntiForgeryToken]`.
- Added `[ValidateAntiForgeryToken]` and `User?.IsEditor ?? false` enforcement to `RssCrawlerModuleController.CrawlNow` and `ApproveItem`.
- Added `IsSafeExternalUri` and `IsPrivateOrLoopbackIp` in `RssCrawlerModuleController.CrawlNow` (enforcing `http`/`https`, `AllowAutoRedirect = false`, and blocking `localhost`, `.local`, `.internal`, loopback `127.0.0.0/8`, RFC1918 private ranges, and link-local `169.254.0.0/16`).

---

## 5. [MEDIUM] Fail-Open CAPTCHA Validation, Token Reuse, and Unbounded Regex Evaluation in Citizen Form & Draft Comment Controllers

- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/DynamicFormModuleController.cs:Submit:fail-open-captcha-bypass`
- **Verdict:** `confirmed` (Remediated)
- **Affected Files:**
  - [`DynamicFormModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DynamicFormModuleController.cs#L60-L103)
  - [`DraftDocumentModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DraftDocumentModuleController.cs#L80-L88)

### Root Cause & Trace
1. **Entrypoint:** `DynamicFormModuleController.Submit` and `DraftDocumentModuleController.SubmitComment`.
2. **Propagation:** Both actions checked:
   ```csharp
   string sessionCaptcha = Session["CaptchaCode"] as string;
   if (!string.IsNullOrEmpty(sessionCaptcha) && !string.Equals(sessionCaptcha, captchaCode, StringComparison.OrdinalIgnoreCase))
   ```
   When `Session["CaptchaCode"]` was `null` (because the client never requested a CAPTCHA challenge) or when a single solved CAPTCHA was replayed across thousands of requests (because `Session["CaptchaCode"]` was never cleared), the check passed. Additionally, `DynamicFormModuleController.Submit` called `Regex.IsMatch(rawVal, field.ValidationRegex)` without a timeout.
3. **Sink:** `CitizenService.SubmitFormValues` and `CitizenService.SubmitDraftComment`.

### Applied Remediation
- Replaced the fail-open check in both controllers with fail-closed validation (`string.IsNullOrWhiteSpace(sessionCaptcha) || string.IsNullOrWhiteSpace(captchaCode) || !string.Equals(...)`) and immediately invalidated `Session.Remove("CaptchaCode")` after reading.
- Added a 250ms timeout (`TimeSpan.FromMilliseconds(250)`) with `RegexMatchTimeoutException` handling to `Regex.IsMatch` in `DynamicFormModuleController.Submit`.
- Added `User.IsEditor` authorization checks to `Config` actions in both controllers.

---

## 6. [MEDIUM] Predictable `System.Random` Instantiation in Loop for OTP Generation and Missing Anti-Forgery Validation on `ActiveMail` POST

- **Fingerprint:** `CenIT.CMS.WebApp/Controllers/AccountController.cs:GenerateOTP:weak-prng-and-activemail-csrf`
- **Verdict:** `confirmed` (Remediated)
- **Affected File:** [`AccountController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs#L1011-L1228)

### Root Cause & Trace
1. **Entrypoint:** `AccountController.GenerateOTP(int otpDigit = 6)` and `[HttpPost] AccountController.ActiveMail(ResetPasswordModel model)`.
2. **Propagation:** `GenerateOTP` called `new Random().Next(0, len)` inside a `do-while` loop. In .NET Framework, `new Random()` seeds from `Environment.TickCount`, making the OTP sequence predictable from the server clock and causing repeated draws within the same millisecond tick. Meanwhile, `[HttpPost] ActiveMail` was `[AllowAnonymous]` without `[ValidateAntiForgeryToken]`.
3. **Sink:** OTP return value and `_userCache.SaveEmailRegister(model.EmailConfirmPassword, mailNewUser.Key)`.

### Applied Remediation
- Replaced `new Random()` in `AccountController.GenerateOTP` with `System.Security.Cryptography.RNGCryptoServiceProvider`.
- Added `[ValidateAntiForgeryToken]` to `[HttpPost] AccountController.ActiveMail`.

---

## 7. [MEDIUM] Missing Per-Page `EDIT` Permission Check in Visual Page Builder Endpoints and Shared Disk File Creation in `HomeController.urlShortcutToDesktop`

- **Fingerprint:** `CenIT.CMS.WebApp/Controllers/PortalPageController.cs:ChangeSkinLayout:missing-page-acl-and-exception-leak`
- **Verdict:** `confirmed` (Remediated)
- **Affected Files:**
  - [`PortalPageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/PortalPageController.cs#L190-L264)
  - [`HomeController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/HomeController.cs#L165-L360)

### Root Cause & Trace
1. **Entrypoint:** `PortalPageController.ChangeSkinLayout`, `PortalPageController.ChangeContainer`, `HomeController.Add`, `HomeController.Delete`, and `HomeController.urlShortcutToDesktop`.
2. **Propagation:** `ChangeSkinLayout` and `ChangeContainer` checked `!(User?.IsEditor ?? false)` globally without calling `PagePermissionService.HasPermission(pageId, userId, "EDIT")`, allowing an editor denied access to a specific page in `Sys_PagePermissions` to modify its layout/container. Meanwhile, `HomeController.urlShortcutToDesktop` deleted and recreated a shared physical `.url` file inside `_albumFolderPath` on disk on every anonymous GET request, and `HomeController.Add`/`Delete` lacked `[ValidateAntiForgeryToken]`.
3. **Sink:** `UPDATE Sys_Pages` / `UPDATE Sys_PagePanelControls` and `FileStream` disk writes in `_albumFolderPath`.

### Applied Remediation
- Enforced `PagePermissionService.HasPermission(pageId, userId, "EDIT")` in both `ChangeSkinLayout` and `ChangeContainer` and sanitized error messages.
- Added `[ValidateAntiForgeryToken]` to `HomeController.Add` and `HomeController.Delete`.
- Refactored `HomeController.urlShortcutToDesktop` to sanitize the hostname and stream the `[InternetShortcut]` bytes directly from memory without touching the filesystem.
