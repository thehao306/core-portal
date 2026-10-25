# Candidates Needing Deployment Validation & Refuted Hypotheses (`NEEDS-VALIDATION.md`)

---

## Part 1: Candidates Requiring Deployment/Infrastructure Validation (`needs_validation`)

### 1. Reliance on `Request.Url.Authority` / `Host` for Outbound Email Links and Redirects When IIS Binding Is Wildcard
- **Fingerprint:** `CenIT.CMS.WebApp/Controllers/RedirectController.cs:DomainName:host-header-trust`
- **Locations:**
  - [`RedirectController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/RedirectController.cs#L24-L35)
  - [`AccountController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs#L480-L490)
- **Claimed Root Cause:** `AccountController` (password reset and activation emails), `HomeController` (newsletter emails), and `RedirectController.DomainName` construct absolute URLs from `Request.Url.Host` or `Request.Url.Authority`. While `PortalContext.ResolveFromRequest` validates incoming hosts against `Sys_PortalAliases`, whether an arbitrary `Host` header can reach `AccountController.ForgotPassword` depends on IIS site host bindings and upstream reverse proxy (Nginx/Cloudflare) configuration.
- **Validation Plan:**
  - **Local:** Review [`setup_iis_portal.ps1`](file:///D:/MyProject/core_PortalWebsite/docs/scripts/setup_iis_portal.ps1) and ensure all production domains are registered in `Sys_PortalAliases`.
  - **Deployment:** Issue `curl -i -H "Host: untrusted.example.com" https://<portal-ip>/Account/ForgotPassword` against staging/production IIS to verify that IIS or the reverse proxy rejects unrecognized `Host` headers with HTTP `400`/`404`.

### 2. Potential Shared Chatbot `SessionGuid` Across Concurrent Anonymous Users Due to 5-Second `OutputCache`
- **Fingerprint:** `CenIT.CMS.WebApp/Areas/Controls/Controllers/AIChatbotModuleController.cs:Index:outputcache-shared-session-guid`
- **Location:** [`AIChatbotModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/AIChatbotModuleController.cs#L25-L43)
- **Claimed Root Cause:** `AIChatbotModuleController.Index` applies `[OutputCache(Duration = 5, VaryByParam = "*")]` while assigning `SessionGuid = Guid.NewGuid()` in the server-side ViewModel.
- **Validation Plan:**
  - **Local:** Inspect `Areas/Controls/Views/AIChatbotModule/Index.cshtml` to verify whether `SessionGuid` is overridden or persisted in `sessionStorage` on the client.
  - **Deployment:** Send two concurrent anonymous GET requests within 5 seconds to a page rendering `AIChatbotModule` on the target IIS server and verify whether identical `SessionGuid` values are emitted.

---

## Part 2: Refuted Hypotheses (`rejected`)

### 1. Unsafe `TypeNameHandling` in `BaseControlController` JSON Config Deserialization
- **Fingerprint:** `CenIT.CMS.Module.BackEnd/Cores/Apps/BaseControlController.cs:LoadConfig:json-deserialization-typenamehandling`
- **Location:** [`BaseControlController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Cores/Apps/BaseControlController.cs#L35-L48)
- **Refutation Reason:** Directly refuted by source code at lines 39–43: `BaseControlController.LoadConfig` explicitly configures `new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, NullValueHandling = NullValueHandling.Ignore }`.

### 2. Path Traversal / Arbitrary Razor View Execution via `skinLayout` Query Parameter in `PortalPageController.Render`
- **Fingerprint:** `CenIT.CMS.WebApp/Controllers/PortalPageController.cs:Render:skinlayout-path-traversal`
- **Location:** [`PortalPageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/PortalPageController.cs#L154-L171)
- **Refutation Reason:** Directly refuted by source code at lines 31–34 and 160–163: `AllowedSkinLayouts` restricts `layoutName` to a static 5-item allowlist (`HomeLayout`, `TwoColRight`, `TwoColLeft`, `ThreeCol`, `FullWidth`) before resolving `~/Views/Skins/_Default/Layouts/{layoutName}.cshtml`.
