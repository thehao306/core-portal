# Architecture & Security Reconnaissance Profile — Core Portal Website (`PortalT.sln`)

## 1. Purpose and Runtime Shape

`PortalT.sln` (`D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution`) is an enterprise multi-portal government Content Management System built on ASP.NET MVC 5 (.NET Framework 4.6.1) and SQL Server (`coreportal.cenit.vn`), patterned after the DotNetNuke (DNN) dynamic page and module architecture. It consists of three primary assemblies:

- **`TSFramework.App` & `TSFramework.Core`**: Foundational framework layer providing multi-portal request context resolution (`PortalContext`, `PortalSettings`), custom principal/session state (`AppPrincipal`, `AppSession`), authentication filters (`AuthenticateAttribute`, `AjaxOnlyAttribute`), and ADO.NET/SQL data access helpers.
- **`CenIT.CMS.Module.BackEnd`**: Core CMS business logic, memory caching (`SysPageCache`, `SysPagePanelCache`, `SysPagePanelControlCache`, `SysUserCache`, `SysConfigCache`), and the generic DNN module base controller (`BaseControlController<TConfigModel>`).
- **`CenIT.CMS.WebApp`**: Public and administrative web application hosting the dynamic page engine (`PortalPageRoute`, `PortalPageController`), Visual Page Builder, authentication/account workflows (`AccountController`), and 23 self-contained plug-and-play Controls under `Areas/Controls/Controllers/`.

```mermaid
flowchart LR
    Client["Citizen / Editor Browser"] -->|HTTP/HTTPS + Host Header| IIS["IIS + PortalPageRoute"]
    Spoke["Spoke Member Portals"] -->|REST API Token| HubAPI["NetworkHubModuleController"]
    IIS --> PC["PortalContext.ResolveFromRequest<br/>(Sys_PortalAliases Cache)"]
    PC --> PPC["PortalPageController.Render<br/>(fn_Sys_HasPagePermission)"]
    PPC --> BCC["23 Unified Controls<br/>(BaseControlController&lt;T&gt;)"]
    BCC --> DB[("SQL Server<br/>coreportal.cenit.vn")]
    BCC --> Outbound["External RSS Feeds / AI Providers"]
```

## 2. Trust Boundaries

1. **Boundary 1 — Anonymous Internet Visitor to ASP.NET MVC Pipeline (`internet-to-iis-multiportal-resolver` & `anonymous-and-editor-to-page-engine`)**:
   - Untrusted HTTP headers (`Host`, `X-Forwarded-For`, `User-Agent`), route segments (`/{*url}`), query parameters (`skinLayout`, `viewTemplate`, `controlId`, `pageId`), and public POST forms (Citizen Feedback, Dynamic Survey Forms, Draft Legislation Comments, Poll Voting, AI Chatbot).
2. **Boundary 2 — Authenticated Editor / Portal Admin to Visual Page Builder & BackEnd (`editor-to-control-config-store`)**:
   - Authenticated users (`AppPrincipal`) invoking layout mutations (`ChangeSkinLayout`, `ChangeContainer`), module configuration persistence (`SaveConfig`), digital signatures (`DigitalSignatureModule/Sign`), royalty approvals (`RoyaltyAdminModule/Approve`), and editorial AI/OCR tools (`AIAdminModule`).
3. **Boundary 3 — Federated Spoke Portals to Central Hub API (`spoke-portal-to-central-hub-api`)**:
   - External member portals pushing synchronized news into the central hub via `/Controls/NetworkHubModule/PushNewsApi` authenticated by per-portal `ApiToken` and `PortalCode`.
4. **Boundary 4 — Application Server to Outbound External Services (`user-to-ai-and-rss-ingestion-services`)**:
   - Server-initiated `HttpWebRequest` calls in `RssCrawlerModuleController.CrawlNow` fetching XML RSS 2.0 feeds from external agencies, and AI provider integrations (`AIService`).

## 3. Entrypoints and Untrusted Inputs

| Subsystem | Primary Entrypoints | Untrusted Inputs |
| :--- | :--- | :--- |
| **Multi-Portal & Routing** | [`PortalContext.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Portal/PortalContext.cs), [`PortalPageRoute.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Routing/PortalPageRoute.cs), [`PortalPageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/PortalPageController.cs) | `Request.Url.Authority` / `Host`, URL path segments, `pageId`, `pageKey`, `skinLayout`, `containerSrc`. |
| **Authentication & Account** | [`AccountController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs), [`AuthenticateAttribute.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Attributes/AuthenticateAttribute.cs) | `LoginModel`, `ResetPasswordModel`, one-time registration/reset tokens, OTP codes, `returnUrl`. |
| **Citizen Interaction Modules** | [`FeedbackModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/FeedbackModuleController.cs), [`DynamicFormModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DynamicFormModuleController.cs), [`DraftDocumentModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DraftDocumentModuleController.cs) | Citizen form fields (`FormCollection`), `HttpPostedFileBase` attachments, `captchaCode`, comment bodies. |
| **Hub-and-Spoke, PKI & Royalty** | [`NetworkHubModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/NetworkHubModuleController.cs), [`DigitalSignatureModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DigitalSignatureModuleController.cs), [`RoyaltyAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RoyaltyAdminModuleController.cs) | `apiToken`, `portalCode`, `SignActionRequest`, `recordId`, `actionType`. |
| **AI & RSS Ingestion** | [`AIAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/AIAdminModuleController.cs), [`AIChatbotModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/AIChatbotModuleController.cs), [`RssCrawlerModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RssCrawlerModuleController.cs) | `AITextAnalysisRequest`, `fileName`, `snippet`, `feedId`, `messageText`, `sessionGuid`. |

## 4. Privileged Sinks and Sensitive Operations

- **Dynamic Razor View Resolution**: `PortalPageController.Render` and all 23 Controls resolve `.cshtml` paths dynamically from `skinLayout` or `viewTemplate` (mitigated by static `AllowedSkinLayouts` and `AllowedTemplates` `HashSet<string>` allowlists).
- **JSON Configuration Deserialization**: `BaseControlController<TConfigModel>.LoadConfig` deserializes per-instance JSON from `Sys_ControlConfigs` (mitigated via `TypeNameHandling = TypeNameHandling.None`).
- **Database & Stored Procedure Execution**: Parameterized `SqlCommand` calls across `PagePermissionService`, `CitizenService`, `GovSpecializedService`, `AIService`, and `NetworkService`.
- **Outbound HTTP & XML Parsing**: `RssCrawlerModuleController.CrawlNow` fetches external RSS feeds via `HttpWebRequest` and parses XML via `XmlDocument` with `XmlResolver = null` (XXE disabled).
- **File Uploads & Downloads**: `FeedbackModuleController.Submit` saves citizen attachments into `~/Uploads/Feedback/` with extension and 5 MB size checks; `RoyaltyAdminModuleController.ExportCsv` generates accounting CSV files; `HomeController.urlShortcutToDesktop` streams `.url` shortcut files.

## 5. Data Isolation and Access Control Model

- **Multi-Portal Tenant Isolation (`PortalId`)**: `PortalContext.ResolveFromRequest` maps the request's `Host`/`Authority` against `Sys_PortalAliases` (cached in `HttpRuntime.Cache`) to establish `PortalContext.Current.PortalId`. Content tables (`Sys_Pages`, `News_News`, `News_News_Portals`, `Gov_*`, `Citizen_*`) partition data by `PortalId` or explicit multi-portal scope (`PortalScopeMode`: `CurrentPortal`, `SelectedPortals`, `AllPortals`).
- **5-Layer RBAC with Deny-Wins (`fn_Sys_HasPagePermission` & `fn_Sys_HasCategoryPermission`)**: Page viewing (`VIEW`) and layout editing (`EDIT`) permissions are evaluated in SQL via `dbo.fn_Sys_HasPagePermission(@PageId, @UserId, @PermissionKey)` where explicit `AllowAccess = 0` overrides any role-level grant.

## 6. High-Attention Audit Focus & Companion Selection

- **Selected Companions**:
  - `ATTACK-CLASSES.md`: Baseline review of injection, broken access control, and cryptographic weaknesses.
  - `WEB-PROTOCOL-AND-AUTH.md`: Host header handling, CSRF protection (`[ValidateAntiForgeryToken]`), session fixation, and API token verification in `NetworkHubModuleController`, `DigitalSignatureModuleController`, and `AccountController`.
  - `DATA-ISOLATION-AND-LIFECYCLE.md`: Per-portal data isolation, per-page ACL enforcement (`PagePermissionService`), and PII protection in `RoyaltyAdminModuleController`.
  - `CLIENT-SIDE.md`: Stored/Reflected XSS and CSV formula injection in `RoyaltyAdminModuleController.ExportCsv`.
  - `AI-AND-LLM.md`: Access control and secret masking in `AIAdminModuleController`, `AIChatbotModuleController`, and `AIService`.
  - `RESOURCE-EXHAUSTION-AND-AVAILABILITY.md`: Fail-open CAPTCHA checks, regex timeouts (`ReDoS`) in `DynamicFormModuleController`, and outbound request timeouts/SSRF controls in `RssCrawlerModuleController`.
