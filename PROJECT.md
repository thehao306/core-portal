# Project: Core Portal Website Layout Fixes & Message Keys Database Synchronization

## Architecture
- **Web Application Stack**: ASP.NET MVC 5 on .NET Framework 4.8, IIS Express (`http://localhost:8088`) and IIS (`http://portal.tdt.vn`), SQL Server 2012+ (`10.57.30.16`, database `coreportal.cenit.vn`).
- **FrontEnd Skin & Layout Engine**:
  - Master Skin: `Views/Skins/_Default/_Default.cshtml` inherits `Views/Shared/_Layout.cshtml`.
  - Layout Templates: `Views/Skins/_Default/Layouts/{HomeLayout, FullWidth, TwoColLeft, TwoColRight, ThreeCol}.cshtml`.
  - Partial Views: `_Header.cshtml`, `_Menu.cshtml`, `_Footer.cshtml`.
  - Centralized Stylesheet: `Views/Skins/_Default/portal-frontend-unified.css` (8 structured sections: Reset/Base -> GovHeader -> Banner/Header -> Menu -> Container & Grid -> Modules/Widgets -> Footer -> Responsive Media Queries). [COMPLETED & VERIFIED]
- **BackEnd Administration Engine**:
  - Layout Cascade: `_ViewStart.cshtml` -> `_PageContent.cshtml` -> `_Main.cshtml` -> `Views/Shared/_Layout.cshtml` & `_PageLayout.cshtml`.
  - Centralized Stylesheet: `Contents/Base/css/portal-backend-unified.css` (10 structured sections: Shell Normalization -> Header & Navbar -> Sidebar & Off-Canvas -> Breadcrumbs -> DataTables Responsive & Pagination -> Action Buttons & Toolbars -> Form Controls & Filters -> Cards & Dashboard -> Toaster & Modal Overlays -> Mobile 375x812 Media Queries).
- **Message System**:
  - Runtime API: `AppProcessor.Messagor.GetMessage(key)` backed by table `Sys_Messages` (Composite PK: `LangCode`, `LabelKey`).
  - Database Host: `10.57.30.16`, Database: `coreportal.cenit.vn`.
- **E2E Testing & Layout Verification**:
  - Engine: Headless Obscura v0.2.5 CDP Server (`ws://127.0.0.1:9222/devtools/browser`) interacting with `http://localhost:8088`.
  - Test Suite: 43/43 tests PASS across Tiers 1-4. `TEST_INFRA.md` & `TEST_READY.md` published.
  - Metrics: `brokenImages == 0`, `overflowElements == 0`, `horizontalScrollDetected == false` (`document.documentElement.scrollWidth <= window.innerWidth`).

## Feature Inventory
| # | Feature | Description | Milestone | Source |
|---|---------|-------------|-----------|--------|
| F1 | FrontEnd Unified CSS | Unify 7 scattered CSS files into single stylesheet `portal-frontend-unified.css` with 8 clear sections | M1 (DONE) | explorer_survey_1 |
| F2 | FrontEnd Skin References | Update `_Default.cshtml`, `_Header.cshtml`, `_Menu.cshtml`, `_Footer.cshtml` to load only unified CSS; preserve 5 skin layouts | M1 (DONE) | explorer_survey_1 |
| F3 | FrontEnd Overflow Remediation | Fix `calc(50% - 50vw)` scrollbar leak, `min-width: 18rem` submenus, image widths, box-shadow stripping, and mobile drawer | M1 (DONE) | explorer_survey_1 |
| F4 | BackEnd Unified CSS | Consolidate custom and override CSS into `Contents/Base/css/portal-backend-unified.css` with 10 sections | M2 (DONE) | explorer_survey_2 |
| F5 | BackEnd Layout References | Update `_Layout.cshtml`, `_PageLayout.cshtml` to load unified CSS; clean obsolete styles | M2 (DONE) | explorer_survey_2 |
| F6 | BackEnd Overflow & UX Fix | Fix `100vw` Windows scrollbar overflow, flex min-width, DataTables responsiveness, 410px pagination wrap, unhide mobile action buttons | M2 (DONE) | explorer_survey_2 |
| F7 | Message Keys Database Sync | Create idempotent SQL script for missing keys; execute on `coreportal.cenit.vn` (100% coverage vi-VN and en-US) | M3 (DONE) | explorer_survey_3 |
| F8 | Solution TargetFramework v4.8 | Retarget `.csproj` files to `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>` and verify Release build Exit Code 0 | M3 (DONE) | explorer_survey_3 |
| F9 | Obscura Automated Layout Tests | Run automated CDP script testing Desktop (1920x1080) and Mobile (375x812) on key pages; verify 0 overflow and capture screenshots | M4 (DONE) | explorer_survey_3 |
| F10 | Documentation & GitHub Sync | Export 300 DPI screenshots to `docs/images/`, write HDSD report in `docs/`, update `noidungdaxuly.md`, commit & git push | M5 (DONE) | AGENTS.md |

## Milestones
| # | Name | Scope | Dependencies | Status |
|---|------|-------|-------------|--------|
| M1 | FrontEnd CSS Unification & Layout Fix | Consolidate FrontEnd CSS into `portal-frontend-unified.css`, update skins, fix 1920 & 375 overflow | none | DONE |
| M2 | BackEnd CSS Unification & Layout Fix | Consolidate BackEnd CSS into `portal-backend-unified.css`, update admin layouts, fix 100vw & DataTables mobile | none | DONE |
| M3 | Message Keys CSDL Sync & Build v4.8 | Execute SQL script for vi-VN & en-US keys on `10.57.30.16`, retarget v4.8, verify Release build | none | DONE |
| M4 | Obscura E2E Browser Testing | Automated headless Obscura verification on 6 pages (Desktop & Mobile), zero overflow, screenshot capture | M1, M2 | DONE |
| M5 | Documentation, Acceptance & Git Sync | Output images to `docs/images/`, write report in `docs/`, update `noidungdaxuly.md`, git commit and push | M1, M2, M3, M4 | DONE |

## Interface Contracts
### FrontEnd Skin ↔ portal-frontend-unified.css
- Single stylesheet link tag in `<head>` of `Views/Skins/_Default/_Default.cshtml`:
  `<link rel="stylesheet" type="text/css" href="@Url.Content("~/Views/Skins/_Default/portal-frontend-unified.css")" />`
- No `<link rel="stylesheet">` tags inside body partials `_Header.cshtml`, `_Menu.cshtml`, `_Footer.cshtml`.
- Preservation of optional custom banner override `ViewData["BannerCssFile"]` if set.

### BackEnd Admin Layouts ↔ portal-backend-unified.css
- Single stylesheet link tag in `<head>` of `Views/Shared/_Layout.cshtml` after Ace Admin:
  `<link rel="stylesheet" type="text/css" href="@Url.Content("~/Contents/Base/css/portal-backend-unified.css")" />`
- Class `.table-actions` replaces `.text-nowrap.d-none.d-lg-inline` for action buttons, styled via flex-wrap on mobile.
- Container boundaries `.body-container`, `.main-container` clamped to `max-width: 100%` (not `100vw`).

### Application Runtime ↔ CSDL Sys_Messages
- Table `Sys_Messages`: Columns `LangCode` (varchar 10), `LabelKey` (varchar 150), `Message` (nvarchar max), `ModifyDate` (datetime).
- Composite PK: `(LangCode, LabelKey)`.
- Idempotent script format:
  `IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = @Lang AND LabelKey = @Key) INSERT INTO Sys_Messages...`

## Code Layout
- FrontEnd CSS: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/portal-frontend-unified.css`
- FrontEnd Skins: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Skins/_Default/`
- BackEnd CSS: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Contents/Base/css/portal-backend-unified.css`
- BackEnd Layouts: `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Views/Shared/` & `Views/Shared/BackEnd/`
- SQL Scripts: `docs/sql/Sys_Messages_Sync_All.sql`
- Documentation & Screenshots: `docs/`, `docs/images/`
- Project Tracking: `noidungdaxuly.md`
