# Cloudflare Security Audit Report — Core Portal Website (`PortalT.sln`)

> **Run ID:** `portal-security-audit-20261025`  
> **Audit Date:** 2026-10-25  
> **Target Codebase:** `D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution` (`PortalT.sln`)  
> **Methodology:** `cloudflare/security-audit-skill` (6-Phase Pipeline: Reconnaissance → Coverage Ledger → Coverage-Led Hunting → Adversarial Verification → Source Code Remediation → Schema Validation)  
> **Automated Validator Status:**  
> - `validate-coverage-ledger.cjs`: **PASS (`12 coverage units valid`, Exit Code 0)**  
> - `validate-findings.cjs`: **PASS (`11 findings valid`, Exit Code 0)**  

---

## 1. Executive Summary

A comprehensive, source-grounded security audit of the **Core Portal Website (`PortalT.sln`)** was conducted using the 6-phase **`cloudflare/security-audit-skill`** workflow across `TSFramework.App`, `CenIT.CMS.Module.BackEnd`, and `CenIT.CMS.WebApp` (including the Multi-Portal Engine, Dynamic Page Builder, Authentication/Account pipeline, and all 23 Unified Controls).

### Strong Existing Security Foundations Verified in Source
- **Safe JSON Deserialization (`BaseControlController.cs`)**: Explicitly enforces `TypeNameHandling = TypeNameHandling.None`, neutralizing polymorphic .NET deserialization gadget chains.
- **Strict View & Layout Allowlists**: `PortalPageController` (`AllowedSkinLayouts`, `AllowedContainers`) and all 23 Controls (`AllowedTemplates` `HashSet<string>`) strictly whitelist Razor view names, preventing Local File Inclusion (LFI) and Path Traversal.
- **Parameterized SQL & Stored Procedures**: Data access across `PagePermissionService`, `CitizenService`, `GovSpecializedService`, `AIService`, and `NetworkService` consistently uses `SqlParameter` with explicit `SqlDbType`.
- **XXE Prevention in RSS Crawler**: `RssCrawlerModuleController` disables external entity resolution (`xmlDoc.XmlResolver = null`).
- **Authentication Hardening (`AccountController.cs`)**: Enforces session fixation rotation, account lockout after failed attempts (`Sys_LoginAttempts`), password complexity + blacklist checks, and one-time password reset token binding.

### Vulnerabilities Identified & Remediated (`7 Confirmed`, `2 Needs Validation`, `2 Rejected`)

During Phase 3 (Hunting) and Phase 4 (Adversarial Verification), **7 confirmed vulnerabilities** (3 High, 4 Medium) were proven in source code and **100% remediated** in Phase 5 across 10 controller files:

| Severity | Confirmed Count | Remediated in Source | Needs Validation | Rejected (Refuted) |
| :---: | :---: | :---: | :---: | :---: |
| **Critical** | 0 | 0 | 0 | 0 |
| **High** | **3** | **3 (100%)** | 0 | 0 |
| **Medium** | **4** | **4 (100%)** | 1 | 0 |
| **Low / Info** | 0 | 0 | 1 | 2 |
| **Total** | **7** | **7 (100%)** | **2** | **2** |

---

## 2. Summary of Confirmed & Remediated Findings

| # | Fingerprint | Severity | Vulnerability Title | Remediation Status |
| :---: | :--- | :---: | :--- | :---: |
| **1** | `CenIT.CMS.WebApp/Areas/Controls/Controllers/NetworkHubModuleController.cs:PushNewsApi:auth-bypass-logical-or` | **HIGH** | Authentication Bypass via Logical OR (`\|\|`) in `PushNewsApi` and Public Exposure of Member Portal `ApiToken`s | **FIXED** ([`NetworkHubModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/NetworkHubModuleController.cs)) |
| **2** | `CenIT.CMS.WebApp/Areas/Controls/Controllers/DigitalSignatureModuleController.cs:Sign:anonymous-signature-forgery` | **HIGH** | Unauthenticated Digital Signature Creation and Stack Trace Disclosure in `DigitalSignatureModuleController` | **FIXED** ([`DigitalSignatureModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DigitalSignatureModuleController.cs)) |
| **3** | `CenIT.CMS.WebApp/Areas/Controls/Controllers/RoyaltyAdminModuleController.cs:Index:anonymous-royalty-pii-disclosure` | **HIGH** | Unauthenticated Access to Author Bank Account PII, Unauthenticated Royalty Approval Fallback (`TruongBanBienTap`), and CSV Formula Injection | **FIXED** ([`RoyaltyAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RoyaltyAdminModuleController.cs)) |
| **4** | `CenIT.CMS.WebApp/Areas/Controls/Controllers/AIAdminModuleController.cs:AnalyzeText:unprotected-admin-ai-and-crawler-actions` | **MEDIUM** | Missing Editor Authorization, CSRF Protection, and External URI Validation in `AIAdminModule` and `RssCrawlerModule` | **FIXED** ([`AIAdminModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/AIAdminModuleController.cs), [`RssCrawlerModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/RssCrawlerModuleController.cs)) |
| **5** | `CenIT.CMS.WebApp/Areas/Controls/Controllers/DynamicFormModuleController.cs:Submit:fail-open-captcha-bypass` | **MEDIUM** | Fail-Open CAPTCHA Validation, Token Reuse, and Unbounded Regex Evaluation in Citizen Form & Draft Comment Controllers | **FIXED** ([`DynamicFormModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DynamicFormModuleController.cs), [`DraftDocumentModuleController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Areas/Controls/Controllers/DraftDocumentModuleController.cs)) |
| **6** | `CenIT.CMS.WebApp/Controllers/AccountController.cs:GenerateOTP:weak-prng-and-activemail-csrf` | **MEDIUM** | Predictable `System.Random` Instantiation in Loop for OTP Generation and Missing Anti-Forgery Validation on `ActiveMail` POST | **FIXED** ([`AccountController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs)) |
| **7** | `CenIT.CMS.WebApp/Controllers/PortalPageController.cs:ChangeSkinLayout:missing-page-acl-and-exception-leak` | **MEDIUM** | Missing Per-Page `EDIT` Permission Check in Visual Page Builder Endpoints and Shared Disk File Creation in `HomeController.urlShortcutToDesktop` | **FIXED** ([`PortalPageController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/PortalPageController.cs), [`HomeController.cs`](file:///D:/MyProject/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/HomeController.cs)) |

---

## 3. Coverage Ledger Summary (`12 Canonical Units`)

All 12 audit units in [`coverage-ledger.json`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/coverage-ledger.json) were audited to completion (`9 candidate`, `3 covered`, `0 planned`, `0 in_progress`):

| Subsystem | Surface | Status | Findings Linked |
| :--- | :--- | :---: | :--- |
| `ai-editorial-assistant-and-rss-crawler` | `AIAdminModuleController`, `AIChatbotModuleController`, `RssCrawlerModuleController` | `candidate` | 1 Confirmed, 1 Needs Validation |
| `citizen-feedback-faq-poll-and-search` | `FeedbackModuleController`, `FaqModuleController`, `PollModuleController`, `SearchModuleController` | `covered` | 0 (Clean) |
| `citizen-surveys-and-draft-legislation-comments` | `DynamicFormModuleController`, `DraftDocumentModuleController` | `candidate` | 1 Confirmed |
| `core-content-and-media-modules` | `ArticleList`, `ArticleView`, `CategoryMenu`, `Document`, `Notification`, `Banner`, `MediaGallery`, `WorkSchedule` | `covered` | 0 (Clean) |
| `decree-42-specialized-government-modules` | `Budget`, `PlanningMap`, `OpenData`, `OrgStructure` | `covered` | 0 (Clean; sanitized residual debug message) |
| `dnn-control-engine` | `BaseControlController`, `ControlController` | `candidate` | 1 Rejected |
| `hub-and-spoke-federation` | `NetworkHubModuleController`, `NetworkService` | `candidate` | 1 Confirmed |
| `identity-authentication-and-session` | `AccountController`, `AuthenticateAttribute`, `AppSession` | `candidate` | 1 Confirmed |
| `multi-portal-domain-resolution` | `PortalContext`, `PortalSettings`, `RedirectController` | `candidate` | 1 Needs Validation |
| `pki-digital-signature-verification` | `DigitalSignatureModuleController` | `candidate` | 1 Confirmed |
| `royalty-approval-and-csv-export` | `RoyaltyAdminModuleController` | `candidate` | 1 Confirmed |
| `visual-page-builder-and-routing` | `PortalPageController`, `PortalPageRoute`, `PagePermissionService`, `HomeController` | `candidate` | 1 Confirmed, 1 Rejected |

---

## 4. Companion Artifacts in This Audit Package

- [`run-metadata.json`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/run-metadata.json): Audit execution metadata, loaded companions, and summary counts.
- [`architecture.md`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/architecture.md): Trust boundaries, entrypoints, privileged sinks, and multi-portal isolation model.
- [`coverage-ledger.json`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/coverage-ledger.json): Canonical RFC 3986 coverage ledger validated by `validate-coverage-ledger.cjs`.
- [`findings.json`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/findings.json): Machine-validated findings (`confirmed`, `needs_validation`, `rejected`) conforming to `report-schema.json`.
- [`FINDINGS-DETAIL.md`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/FINDINGS-DETAIL.md): Full technical writeups, source traces, reproduction steps, and code diffs for all 7 confirmed findings.
- [`NEEDS-VALIDATION.md`](file:///D:/MyProject/core_PortalWebsite/docs/security-audit/NEEDS-VALIDATION.md): Deployment-dependent candidates and refuted hypotheses.
