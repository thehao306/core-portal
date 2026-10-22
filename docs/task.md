# Checklist Tiáº¿n Äá»™ XÃ¢y Dá»±ng Core Portal & Äáº£m Báº£o ATTT

## ðŸ”´ Giai Ä‘oáº¡n 0: VÃ¡ lá»—i ATTT kháº©n cáº¥p & Dá»n dáº¹p Core (`P0`)
- [x] **[SEC-01]** Gá»¡ `[AllowAnonymous]` á»Ÿ cáº¥p Class trÃªn cÃ¡c Control (`CenIT.CMS.Controls.*`), báº¯t buá»™c kiá»ƒm tra quyá»n sá»­a trÃªn hÃ m `Config` (GET/POST).
- [x] **[SEC-02]** Cháº·n lá»—i IDOR / Bypass quyá»n Trang khi gá»i trá»±c tiáº¿p Child Action / AJAX cá»§a Control.
- [x] **[SEC-03 / PERM-01]** VÃ¡ lá»—i leo thang Ä‘áº·c quyá»n `Roles.Any(role.Contains)` vÃ  bá» fix cá»©ng `UserCanEditPage` trong [`AppPrincipal.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/TSFramework.App/Principals/AppPrincipal.cs#L34-L46) & [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L86).
- [x] **[SEC-04]** VÃ¡ lá»—i Path Traversal & XPath Injection gÃ¢y xÃ³a file tÃ¹y Ã½ trong [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs).
- [x] **[SEC-05]** XÃ³a `.cshtml`, `.js` khá»i `ExtensionSkin` trong [`AppSettings.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Configs/AppSettings.config#L73) (chá»‘ng RCE qua upload giao diá»‡n).
- [x] **[SEC-06]** XÃ¢y dá»±ng `SafeFileValidator` (kiá»ƒm tra Ä‘uÃ´i chÃ­nh xÃ¡c + Magic Bytes + khÃ³a thá»±c thi script báº±ng `web.config` trong `/Contents/` vÃ  `/Portals/`).
- [x] **[SEC-07]** Bá»• sung `[ValidateAntiForgeryToken]` cho cÃ¡c hÃ m POST Ä‘ang thiáº¿u trong [`PageController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/PageController.cs) vÃ  [`ConfigSkinController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.Module.BackEnd/Areas/BackEnd/Controllers/ConfigSkinController.cs).
- [x] **[SEC-08]** VÃ¡ lá»—i XXE (`XmlResolver = null`, `DtdProcessing.Prohibit`) vÃ  cá»‘ Ä‘á»‹nh `TypeNameHandling.None` cho JSON Deserialization.
- [x] **[SEC-09]** TÃ­ch há»£p bá»™ lá»c chá»‘ng Stored XSS cho ná»™i dung HTML, bÃ¬nh luáº­n, gÃ³p Ã½ vÃ  khÃ³a báº£o máº­t `StyleDungChung`/`ScriptHeader`.
- [x] **[SEC-10]** Chá»‘ng Brute-Force Login qua Cache/DB theo `(IPAddress, UserName)` trong [`AccountController.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Controllers/AccountController.cs) vÃ  báº­t láº¡i khÃ³a IP trong [`Global.asax.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Global.asax.cs).
- [x] **[SEC-11]** Gia cá»‘ [`Web.config`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config): háº¡ `maxAllowedContentLength` máº·c Ä‘á»‹nh chá»‘ng DoS, nÃ¢ng `machineKey` lÃªn `HMACSHA256`, bá» `Access-Control-Allow-Origin: *`, báº­t `httpOnlyCookies="true"`.
- [x] **[SQL-01..04]** XÃ³a 10 báº£ng `DSVH_*`/`INNO_*`, 4 báº£ng Backup, 36 thá»§ tá»¥c dá»± Ã¡n cÅ© vÃ  111 object rÃ¡c bá»‹ gÃ£y trong SQL Server.
- [x] **[MOD-01..02]** XÃ³a 4 thÆ° má»¥c Control cháº¿t (ngoÃ i `.sln`) vÃ  tÃ¡ch bá» cÃ¡c Control/Controller `DiSanVanHoa`, `TinTaiChinh`, `DangKyThamQuan`, `DangKyDuAn`.

## ðŸŸ  Giai Ä‘oáº¡n 1: NÃ¢ng cáº¥p SQL Portal & Core Engine (`P1`)
- [x] **[SQL-05..10]** Táº¡o cÃ¡c báº£ng má»›i: `Sys_Portals`, `Sys_PortalAliases`, `Sys_PagePermissions`, `Sys_ControlPermissions`, `Sys_PageTemplates`, `Sys_SecurityAuditLogs`, `Sys_LoginAttempts`.
- [x] **[SQL-11..14]** `ALTER TABLE` má»Ÿ rá»™ng cá»™t cho `Sys_Pages` (cÃ¢y trang, URL Ä‘á»™ng, Skin, SEO), `Sys_PagePanels` (`PaneName`), `Sys_PagePanelControls` (`ControlTitle`, `ContainerSrc`, `ViewTemplate`, `DisplayOnAllPages`) vÃ  thÃªm `PortalId` cho cÃ¡c báº£ng nghiá»‡p vá»¥.
- [x] **[SQL-15..18]** Cáº­p nháº­t Table Type `Controls`, cÃ¡c thá»§ tá»¥c `p_Sys_Page_*`, `p_Sys_ControlConfig_Save` vÃ  rÃ  soÃ¡t chá»‘ng SQL Injection báº­c 2 á»Ÿ cÃ¡c proc tÃ¬m kiáº¿m/sáº¯p xáº¿p.
- [x] **[CORE-01..03]** Má»Ÿ rá»™ng `ControlSettingModel`, xÃ¢y dá»±ng `PortalContext` vÃ  lá»›p cÆ¡ sá»Ÿ `BaseControlController<T>` (lÆ°u cáº¥u hÃ¬nh tháº³ng xuá»‘ng DB, bá» lÆ°u táº¡m trong `Session`).
- [x] **[CORE-04..05]** NÃ¢ng cáº¥p `AppController` vÃ  `PageController` (Quáº£n lÃ½ trang dáº¡ng cÃ¢y TreeView, phÃ¢n quyá»n trang/module, nhÃ¢n báº£n trang tá»« Template).
- [x] **[PERM-02..06]** XÃ¢y dá»±ng kiáº¿n trÃºc **PhÃ¢n quyá»n 5 táº§ng chuáº©n DNN**:
  - Táº§ng 1: TÃ¡ch `SuperUser (Host)` vs `Portal Admin` + há»— trá»£ Pseudo-Roles (`All Users`, `Authenticated Users`, `Unauthenticated Users`).
  - Táº§ng 2: Ma tráº­n quyá»n cáº¥p Trang (`Sys_PagePermissions`: `VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` vá»›i quy táº¯c `Deny Wins` + káº¿ thá»«a tá»« Trang cha).
  - Táº§ng 3: Ma tráº­n quyá»n cáº¥p Module/Control (`Sys_ControlPermissions`: `VIEW`, `CONFIG`, `EDIT_CONTENT` + káº¿ thá»«a tá»« Trang).
  - Táº§ng 4: Má»Ÿ rá»™ng `EnumActionType` (`Approve`, `Publish`, `Permission`, `Export`) vÃ  Cache RAM cho `SQLServerProcedureAuthority` (bá» gá»i SQL trÃªn má»—i request).
  - Táº§ng 5: PhÃ¢n quyá»n Ä‘áº¿n tá»«ng ChuyÃªn má»¥c & Quy trÃ¬nh biÃªn táº­p (`Sys_CategoryPermissions`: PhÃ³ng viÃªn â†’ BiÃªn táº­p viÃªn â†’ Duyá»‡t/Xuáº¥t báº£n).
- [x] **[GOV-01..05]** Thiáº¿t láº­p **5 Chá»‘t Cháº·n Kiá»ƒm SoÃ¡t Ná»™i Dung Cháº·t Cháº½ (Defense-in-Depth Governance)**:
  - **`[GOV-01]` Chá»‘t cháº·n á»Ÿ táº§ng SQL Server:** HÃ m `fn_Sys_HasCategoryPermission` & `fn_Sys_HasPagePermission` kiá»ƒm tra quyá»n ngay trong Stored Procedure (náº¿u code C# quÃªn kiá»ƒm tra, SQL váº«n cháº·n Ä‘á»©ng vÃ  tráº£ lá»—i `-403`).
  - **`[GOV-02]` MÃ¡y tráº¡ng thÃ¡i xuáº¥t báº£n cá»©ng (Workflow State Machine):** KhoÃ¡ cá»©ng bÃ i Ä‘Ã£ `Published` (khÃ´ng cho phÃ©p sá»­a Ä‘Ã¨ trá»±c tiáº¿p lÃªn bÃ i Ä‘ang Ä‘Äƒng; muá»‘n sá»­a pháº£i qua Báº£n sá»­a Ä‘á»•i chá» duyá»‡t láº¡i hoáº·c Háº¡ bÃ i trÆ°á»›c).
  - **`[GOV-03]` Chá»‘ng Mass Assignment / Over-Posting:** TÃ¡ch báº¡ch InputModel giá»¯a ngÆ°á»i soáº¡n bÃ i vÃ  ngÆ°á»i duyá»‡t bÃ i.
  - **`[GOV-04]` Lá»‹ch sá»­ phiÃªn báº£n & KhÃ´i phá»¥c 1-Click (`Sys_ContentRevisions`):** Tá»± Ä‘á»™ng lÆ°u Snapshot trÆ°á»›c/sau má»—i láº§n sá»­a Tin bÃ i, VÄƒn báº£n, HTML, Bá»‘ cá»¥c trang kÃ¨m mÃ n hÃ¬nh so sÃ¡nh Diff vÃ  nÃºt Rollback.
  - **`[GOV-05]` ThÃ¹ng rÃ¡c 2 cáº¥p (Soft-Delete & Trash Bin):** BiÃªn táº­p viÃªn chá»‰ Ä‘Æ°á»£c xÃ³a má»m vÃ o ThÃ¹ng rÃ¡c (kÃ¨m lÃ½ do); chá»‰ Admin má»›i Ä‘Æ°á»£c khÃ´i phá»¥c hoáº·c xÃ³a vÄ©nh viá»…n.

## ðŸŸ¡ Giai Ä‘oáº¡n 2: Dynamic Page Router, Skin/Container & Visual Page Builder (`P2`)
- [x] **[UI-01..03]** XÃ¢y dá»±ng `PortalPageRoute` & `PortalPageController` thay tháº¿ ~500 dÃ²ng route cá»©ng trong [`RouteConfig.cs`](file:///d:/SVN/core_PortalWebsite/source/CenIT.CMS.Solution/CenIT.CMS.WebApp/App_Start/RouteConfig.cs) vÃ  bá» `DefaultPanels` fix cá»©ng.
- [x] **[UI-04..06]** Bá» `_PageLayout.cshtml` cá»©ng; táº¡o 5 Layout chuáº©n (`HomeLayout`, `TwoColRight`, `TwoColLeft`, `ThreeCol`, `FullWidth`) vÃ  3 Container (`DefaultBox`, `Blank`, `GovAccentBox`).
- [x] **[UI-07..08]** NÃ¢ng cáº¥p thanh cÃ´ng cá»¥ kÃ©o tháº£ trá»±c quan thÃ nh Top Admin Bar + Offcanvas Drawer vá»›i 3 cháº¿ Ä‘á»™: *View Mode*, *Edit Mode*, *Layout Mode*.

## ðŸŸ¢ Giai Ä‘oáº¡n 3: Há»£p nháº¥t & Chuáº©n hÃ³a há»‡ thá»‘ng Module / Control (`P3`) - (âœ… ÄÃƒ HOÃ€N THÃ€NH 100%)
- [x] **[MOD-03]** Há»£p nháº¥t 13 Control tin tá»©c thÃ nh **`ArticleListControl`** (7 `ViewTemplate`: `FeaturedLeftListRight`, `FeaturedTopListBottom`, `GridCards`, `HorizontalSlide`, `MultiCatTabs`, `MarqueeTicker`, `SimpleList`).
- [x] **[MOD-04]** Há»£p nháº¥t 3 Control thÃ´ng bÃ¡o thÃ nh **`NotificationControl`** (3 `ViewTemplate`: `StandardList`, `AutoSlide`, `MarqueeTicker`).
- [x] **[MOD-05]** XÃ¢y dá»±ng **`ArticleViewControl`** (Tá»± Ä‘á»™ng nháº­n diá»‡n 3 cháº¿ Ä‘á»™: `Detail`, `Category`, `Search`).
- [x] **[MOD-06]** Há»£p nháº¥t 5 Control Banner/Slide thÃ nh **`BannerModuleControl`** (4 `ViewTemplate`: `Single`, `AutoSlide`, `Carousel`, `TableGrid`).
- [x] **[MOD-07]** XÃ¢y dá»±ng **`MediaGalleryControl`** (ThÆ° viá»‡n áº¢nh `PhotoGrid` & Video `VideoPlayer`).
- [x] **[MOD-08]** Há»£p nháº¥t 5 Control VÄƒn báº£n thÃ nh **`DocumentModuleControl`** (3 `ViewTemplate`: `NewestList`, `TabsByOrg`, `SearchFilter`).
- [x] **[MOD-09]** ÄÃ³ng gÃ³i **`WorkScheduleControl`** (Lá»‹ch cÃ´ng tÃ¡c lÃ£nh Ä‘áº¡o: `TodayWidget` & `WeeklyTable`).
- [ ] **[MOD-10]** Chuáº©n hÃ³a nhÃ³m Control Tiá»‡n Ã­ch & TÆ°Æ¡ng tÃ¡c (`HTMLControl`, `NavigationControl`, `VisitorStatsControl`, `SurveyControl`, `Contact/FAQ`).

## ðŸ”µ Giai Ä‘oáº¡n 4: Dynamic Menu & Breadcrumb Service (`P4`)
- [ ] **[NAV-01..03]** XÃ¢y dá»±ng `DynamicMenuService` (Äa cáº¥p, Ä‘a vá»‹ trÃ­, tá»± Ä‘á»™ng Ä‘á»“ng bá»™ theo cÃ¢y `Sys_Pages` vÃ  phÃ¢n quyá»n hiá»ƒn thá»‹).
- [ ] **[NAV-04..05]** XÃ¢y dá»±ng `BreadcrumbService` & Cáº¥u trÃºc SEO Schema.org BreadcrumbList.

---

# ðŸš€ PHáº¦N 2: CÃC CHá»¨C NÄ‚NG NGHIá»†P Vá»¤ Bá»” SUNG (THá»°C HIá»†N SAU KHI XONG CORE)

## ðŸŸ£ Giai Ä‘oáº¡n 5: Tiá»‡n Ãch TÆ°Æ¡ng TÃ¡c CÃ´ng DÃ¢n & Dynamic Form Builder (`F1`)
- [ ] **[E7-01]** Quáº£n trá»‹ & Module Hiá»ƒn thá»‹ Danh báº¡ Ä‘iá»‡n tá»­ / SÆ¡ Ä‘á»“ tá»• chá»©c phÃ¢n cáº¥p (`UC 15, UC 39, UC 104`).
- [ ] **[E7-02]** Quáº£n trá»‹ & Module Hiá»ƒn thá»‹ Lá»‹ch tiáº¿p cÃ´ng dÃ¢n Ä‘á»‹nh ká»³ cá»§a LÃ£nh Ä‘áº¡o (`UC 49, UC 108`).
- [ ] **[E7-03]** PhÃ¢n há»‡ Láº¥y Ã½ kiáº¿n Dá»± tháº£o VÄƒn báº£n quy pháº¡m & tiáº¿p nháº­n gÃ³p Ã½ tá»«ng Ä‘iá»u khoáº£n (`UC 66, UC 95`).
- [ ] **[E7-04]** PhÃ¢n há»‡ Äá»‘i thoáº¡i trá»±c tuyáº¿n vá»›i LÃ£nh Ä‘áº¡o & KhÃ¡ch má»i giao lÆ°u (`UC 42, UC 43, UC 44, UC 113, UC 114`).
- [ ] **[E7-05]** Quáº£n trá»‹ & TrÃ¬nh phÃ¡t ThÆ° viá»‡n Audio / Podcast báº£n tin sá»‘ Ä‘á»‹a phÆ°Æ¡ng (`UC 34, UC 99`).
- [ ] **[E7-06]** Quáº£n trá»‹ DÃ²ng sá»± kiá»‡n ná»•i báº­t (Timeline Events gom nhÃ³m bÃ i viáº¿t) (`UC 45, UC 106`).
- [ ] **[E7-07]** TÃ­ch há»£p Nháº¯n tin SMS Brandname chá»‰ Ä‘áº¡o Ä‘iá»u hÃ nh kháº©n cáº¥p (`UC 41`).
- [ ] **[E7-08]** NÃ¢ng cáº¥p Dynamic Form Builder táº¡o biá»ƒu máº«u kháº£o sÃ¡t tÃ¹y biáº¿n trÆ°á»ng dá»¯ liá»‡u (`UC 7, UC 103`).
- [ ] **[E7-09]** Quáº£n trá»‹ KhÃ¡ch hÃ ng, Äá»‘i tÃ¡c liÃªn káº¿t vÃ  máº¡ng lÆ°á»›i Ä‘Æ¡n vá»‹ (`UC 40, UC 105`).

## ðŸŸ¤ Giai Ä‘oáº¡n 6: PhÃ¢n Há»‡ ChuyÃªn NgÃ nh ChÃ­nh Quyá»n Sá»‘ (Nghá»‹ Äá»‹nh 42) (`F2`)
- [ ] **[E8-01]** Quáº£n trá»‹ & Module Hiá»ƒn thá»‹ CÃ´ng khai NgÃ¢n sÃ¡ch nhÃ  nÆ°á»›c (chuáº©n Bá»™ TÃ i chÃ­nh, xuáº¥t XML) (`UC 50, UC 51, UC 92`).
- [ ] **[E8-02]** Quáº£n trá»‹ & Tra cá»©u Báº£n Ä‘á»“ quy hoáº¡ch sá»‘ hÃ³a (GIS/WebMap, tá»‡p báº£n váº½ CAD/PDF) (`UC 52, UC 109`).
- [ ] **[E8-03]** CSDL Doanh nghiá»‡p Ä‘á»‹a phÆ°Æ¡ng & Import danh má»¥c tá»« Excel (`UC 53, UC 110`).
- [ ] **[E8-04]** Quáº£n lÃ½ Äá» Ã¡n, Dá»± Ã¡n Äáº§u tÆ° cÃ´ng, tiáº¿n Ä‘á»™ giáº£i ngÃ¢n & Import Excel (`UC 54, UC 111`).
- [ ] **[E8-05]** Quáº£n lÃ½ Äá» tÃ i Khoa há»c CÃ´ng nghá»‡ & á»¨ng dá»¥ng thá»±c táº¿ (`UC 55, UC 56, UC 57`).
- [ ] **[E8-06]** CSDL HÆ°á»›ng dáº«n Thá»§ tá»¥c hÃ nh chÃ­nh & Dá»‹ch vá»¥ cÃ´ng trá»±c tuyáº¿n (`UC 58, UC 59, UC 60, UC 101`).
- [ ] **[E8-07]** Quáº£n trá»‹ áº¤n pháº©m CÃ´ng bÃ¡o & TrÃ¬nh Ä‘á»c láº­t trang Flipbook PDF Viewer (`UC 67, UC 68, UC 96`).

## âšª Giai Ä‘oáº¡n 7: Há»‡ Sinh ThÃ¡i TrÃ­ Tuá»‡ NhÃ¢n Táº¡o (AI) & ThÃ´ng Minh HÃ³a Portal (`F3`)
- [ ] **[E9-01]** Trung tÃ¢m Cáº¥u hÃ¬nh Tham sá»‘ AI Ä‘a ná»n táº£ng (Gemini / OpenAI / FPT AI / Vbee) (`UC 8, UC 116`).
- [ ] **[E9-02]** Chuyá»ƒn vÄƒn báº£n thÃ nh giá»ng Ä‘á»c tá»± Ä‘á»™ng (Text-to-Speech) tin bÃ i & vÄƒn báº£n (`UC 19.8, UC 66.6, UC 76.7, UC 95.8, UC 117`).
- [ ] **[E9-03]** Chuyá»ƒn file ghi Ã¢m thÃ nh vÄƒn báº£n bÃ i viáº¿t (Speech-to-Text) (`UC 118`).
- [ ] **[E9-04]** Kiá»ƒm tra chÃ­nh táº£ & ngá»¯ phÃ¡p tiáº¿ng Viá»‡t tá»± Ä‘á»™ng trÃªn trÃ¬nh soáº¡n tháº£o (`UC 119`).
- [ ] **[E9-05]** RÃ  soÃ¡t & Cáº£nh bÃ¡o ná»™i dung nháº¡y cáº£m, tiÃªu cá»±c vi pháº¡m chÃ­nh sÃ¡ch (`UC 120`).
- [ ] **[E9-06]** Tá»± Ä‘á»™ng Gá»£i Ã½ Tá»« khÃ³a vÃ  Tháº» Tag chuáº©n SEO (Auto Tagging) (`UC 121`).
- [ ] **[E9-07]** Tá»± Ä‘á»™ng TÃ³m táº¯t ná»™i dung bÃ i viáº¿t (Auto Summarization táº¡o Sapo) (`UC 122`).
- [ ] **[E9-08]** BÃ³c tÃ¡ch dá»¯ liá»‡u PDF vÄƒn báº£n & CÃ´ng bÃ¡o tá»± Ä‘á»™ng (OCR Doc Intelligence) (`UC 61.4, UC 68.4`).
- [ ] **[E9-09]** Trá»£ lÃ½ áº£o AI (Chatbot thÃ´ng minh) tiáº¿p nháº­n vÄƒn báº£n & giá»ng nÃ³i tráº£ lá»i cÃ´ng dÃ¢n (`UC 123`).

## ðŸŸ¡ Giai Ä‘oáº¡n 8: Máº¡ng LÆ°á»›i Cá»•ng ThÃ nh ViÃªn, KÃ½ Sá»‘ Token, Táº¡p ChÃ­ Sá»‘ & Nhuáº­n BÃºt (`F4`)
- [ ] **[E10-01]** Quáº£n trá»‹ BÃ i viáº¿t dáº¡ng Táº¡p chÃ­ Ä‘iá»‡n tá»­ (Emagazine / Long-form visual storytelling) (`UC 20, UC 21`).
- [ ] **[E10-02]** Tá»± Ä‘á»™ng tá»•ng há»£p & Äá»“ng bá»™ tin bÃ i tá»« máº¡ng lÆ°á»›i Cá»•ng thÃ nh viÃªn (`UC 23, UC 94, UC 100`).
- [ ] **[E10-03]** Dashboard BÃ¡o cÃ¡o thá»‘ng kÃª toÃ n máº¡ng lÆ°á»›i cá»•ng thÃ nh viÃªn (`UC 24, UC 25`).
- [ ] **[E10-04]** Quáº£n lÃ½ Äá»‹nh ngáº¡ch & Quy trÃ¬nh Duyá»‡t chi Nhuáº­n bÃºt nhiá»u cáº¥p (`UC 28, UC 29, UC 30, UC 31`).
- [ ] **[E10-05]** TÃ­ch há»£p KÃ½ sá»‘ Äiá»‡n tá»­ USB Token / SmartCA xÃ¡c thá»±c trÆ°á»›c xuáº¥t báº£n (`UC 19.7`).
- [ ] **[E10-06]** Tá»± Ä‘á»™ng Crawl RSS Feed 2.0 theo lá»‹ch ngáº§m Ä‘á»‹nh ká»³ hÃ ng ngÃ y (`UC 9`).
- [ ] **[E10-07]** SÆ¡ Ä‘á»“ Cá»•ng Trá»±c quan tÆ°Æ¡ng tÃ¡c Ä‘a cáº¥p cho khÃ¡ch truy cáº­p (`UC 112`).

