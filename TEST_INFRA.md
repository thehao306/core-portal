# TEST INFRASTRUCTURE DOCUMENTATION (TEST_INFRA.md)

## 1. Overview & Architecture
This document specifies the automated End-to-End (E2E) testing infrastructure for the Core Portal Website (`core_PortalWebsite`). The test harness evaluates layout responsiveness, DOM element integrity, security route guards, and real-world multi-page flows across Desktop (1920x1080), Tablet (768x1024), and Mobile (375x812) viewports.

### Architectural Stack
- **Target Application**: ASP.NET MVC 5 on .NET Framework 4.8 running under IIS Express on `http://localhost:8088/`.
- **Database Backend**: SQL Server 2012+ (`10.57.30.16`, database `coreportal.cenit.vn`).
- **Headless Browser Engine**: Obscura v0.2.5 (Rust + V8 Chrome DevTools Protocol engine) running CDP service at `ws://127.0.0.1:9222/devtools/browser`.
- **Test Automation Runner**: Node.js v24+ Native WebSocket CDP Client (`scratch/e2e_tests/cdp_client.js`) and Master Runner (`scratch/run_e2e_obscura.js`).
- **Visual Evidence Engine**: Real-time base64 PNG screenshot capture into `docs/images/test_results/`.

```
+-------------------------------------------------------------------------------+
|                             OBSCURA CDP SERVER                                |
|                        (ws://127.0.0.1:9222/devtools/browser)                 |
+-------------------------------------------------------------------------------+
         ^                                                               |
         | CDP WebSocket Messages                                       | DOM & Screenshots
         v                                                               v
+--------------------------------------+            +---------------------------+
|        Node.js CDP Test Runner       |            |    Target Portal WebApp   |
|     (scratch/run_e2e_obscura.js)     | ---------> |  (http://localhost:8088/) |
+--------------------------------------+            +---------------------------+
         |                                                               
         +---> Tier 1: Feature Coverage (30 tests: 6 core modules x 5 tests)
         +---> Tier 2: Boundary & Corner Cases (6 tests: 1920px, 375px, 768px, 2x DPI)
         +---> Tier 3: Cross-Feature Combinations (4 tests: Nav+Table, Drawer+Btns)
         +---> Tier 4: Real-World Scenarios (3 flows: News, Document, Route Guard)
         |
         v
+-------------------------------------------------------------------------------+
| Artifacts: scratch/e2e_test_results.json | docs/test_report_e2e.md            |
| Screenshots: docs/images/test_results/<test_id>_<feature>_<device>.png        |
+-------------------------------------------------------------------------------+
```

---

## 2. The 4-Tier Test Case Design Methodology

The test suite contains **43 automated test cases** organized strictly according to the 4-Tier Test Case Design Methodology:

### Tier 1: Feature Coverage (30 Tests, 6 Features)
Covers the 6 core portal modules with >=5 distinct verification tests each:
1. **Homepage (`http://localhost:8088/`)**:
   - `T1.1.1`: GovHeader & National Emblem presence & accessibility.
   - `T1.1.2`: Multi-level navigation menu rendering & links.
   - `T1.1.3`: Portal layout container & responsive grid structure.
   - `T1.1.4`: News articles list / featured widgets presence.
   - `T1.1.5`: Portal footer structure, contact info & copyright.
2. **Login (`http://localhost:8088/Login`)**:
   - `T1.2.1`: Login container layout & card centering.
   - `T1.2.2`: Form fields presence (UserName, Password, AntiForgeryToken).
   - `T1.2.3`: Form validation triggers & client handling.
   - `T1.2.4`: Password masking & floating label adornments.
   - `T1.2.5`: Forgot password tab navigation & links.
3. **Admin Dashboard (`http://localhost:8088/BackEnd`)**:
   - `T1.3.1`: Route guard redirects unauthenticated access to Login (HTTP 302).
   - `T1.3.2`: ReturnUrl parameter preservation on guard interception.
   - `T1.3.3`: Login form renders admin auth context.
   - `T1.3.4`: Admin stylesheet layout contract verification.
   - `T1.3.5`: Admin shell container bounds & zero overflow.
4. **ManagerNews (`http://localhost:8088/BackEnd/ManagerNews`)**:
   - `T1.4.1`: Route guard protection on `/BackEnd/ManagerNews`.
   - `T1.4.2`: DataTables & grid container structure contract.
   - `T1.4.3`: Action buttons & form toolbar architecture.
   - `T1.4.4`: Category filter & search query parameter integrity.
   - `T1.4.5`: News article lifecycle workflow state definitions.
5. **VB_VanBan (`http://localhost:8088/BackEnd/VB_VanBan`)**:
   - `T1.5.1`: Route guard protection on `/BackEnd/VB_VanBan`.
   - `T1.5.2`: Public document center view rendering (`_DraftList`).
   - `T1.5.3`: Document table structure & column layout.
   - `T1.5.4`: Document filter controls & search fields.
   - `T1.5.5`: Document detail & feedback view contract (`_DraftDetail`).
6. **TB_QuanLyChuyenMuc (`http://localhost:8088/BackEnd/TB_QuanLyChuyenMuc`)**:
   - `T1.6.1`: Route guard protection on `/BackEnd/TB_QuanLyChuyenMuc`.
   - `T1.6.2`: Category hierarchy taxonomy route integrity.
   - `T1.6.3`: Category modal / action toolbar layout bounds.
   - `T1.6.4`: Display order & sorting control specifications.
   - `T1.6.5`: Active status toggle & responsive containment.

### Tier 2: Boundary & Corner Cases (6 Tests)
- `T2.1`: Desktop 1920x1080 layout integrity & zero overflow (`horizontalScrollDetected == false`).
- `T2.2`: Mobile 375x812 viewport strict overflow prevention (`scrollWidth <= 375px`).
- `T2.3`: Tablet 768x1024 portrait breakpoint adaptability.
- `T2.4`: High-DPI 2x Retina extreme scaling (`deviceScaleFactor = 2.0`).
- `T2.5`: Deep navigation menu dropdowns stay within viewport bounds.
- `T2.6`: Long table content DataTables contained in responsive scrollbox (`.table-responsive`).

### Tier 3: Cross-Feature Combinations (4 Tests)
- `T3.1`: Navigation + DataTables: Multi-page flow maintains layout bounds.
- `T3.2`: Mobile Drawer + Action Buttons: Hamburger toggle & stacked controls.
- `T3.3`: Form + Validation: Inline error presentation preserves card alignment.
- `T3.4`: Search Filter + Results Grid: Filter controls inside responsive envelope.

### Tier 4: Real-World Application Scenarios (3 Flows)
- `T4.1`: Public Portal News Browsing Flow (Home -> Category -> Detail -> Breadcrumbs).
- `T4.2`: Public Document Search & Feedback Inspection Flow.
- `T4.3`: Admin Access Control & Multi-Module Route Guard Flow across 4 admin endpoints.

---

## 3. Mandatory Layout Verification Contracts
For every test executed, the test runner evaluates and asserts:
1. **Zero Horizontal Overflow**:
   `horizontalScrollDetected == false` (`document.documentElement.scrollWidth <= window.innerWidth`).
2. **Zero Broken Images**:
   `brokenImages == 0` (every `<img>` tag has `.complete == true` and `.naturalWidth > 0`).
3. **Core Elements Presence**:
   - FrontEnd: GovHeader, Emblem/Title, Navigation Menu, Container, Footer.
   - BackEnd / Login: Form, Username, Password, AntiForgeryToken, ReturnUrl context.
4. **Visual Evidence**:
   Every key test captures a full viewport PNG into `docs/images/test_results/`.

---

## 4. How to Run the Test Suite

### Prerequisites
- Node.js v20+ (with native `fetch` and `WebSocket`).
- Obscura CDP Server running on port 9222:
  `D:\MyProject\core_PortalWebsite\scratch\obscura_bin\obscura.exe --allow-private-network serve -p 9222`
- IIS Express running on port 8088 serving the portal web application:
  `http://localhost:8088/`

### Execution Command
```powershell
node D:\MyProject\core_PortalWebsite\scratch\run_e2e_obscura.js
```

### Execution Outputs
- **Console**: Live progress bar, timing per test, summary table.
- **Machine-readable Results**: `scratch/e2e_test_results.json`.
- **Human-readable Report**: `docs/test_report_e2e.md`.
- **Screenshot Catalog**: `docs/images/test_results/`.
