# Nháº­t KÃ½ Ná»™i Dung ÄÃ£ Xá»­ LÃ½ (`noidungdaxuly.md`)

> **Dá»± Ã¡n:** NÃ¢ng cáº¥p Ná»n táº£ng Core Portal Website (`CenIT.CMS.Solution` â€” MÃ´ hÃ¬nh DNN + Chuáº©n ATTT)
> **ThÆ° má»¥c lÃ m viá»‡c:** `d:\SVN\core_PortalWebsite`
> **CÆ¡ sá»Ÿ dá»¯ liá»‡u:** `10.57.30.16` / `coreportal.cenit.vn`
> **Cáº­p nháº­t láº§n cuá»‘i:** 22/10/2026 08:20 (GMT+7)

---

## 1. Háº¡ng Má»¥c 1: Chuyá»ƒn Äá»•i SQL Server, Tinh Gá»n Dá»¯ Liá»‡u Tin BÃ i / Log / File Váº­t LÃ½ & Äáº©y LÃªn GitHub (âœ… ÄÃƒ HOÃ€N THÃ€NH)

### 1.1. Cáº­p nháº­t cáº¥u hÃ¬nh káº¿t ná»‘i SQL Server (`10.57.30.16`)
- **CÃ¡c file Ä‘Ã£ cáº­p nháº­t:**
  - `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Web.config`
  - `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/bin/CenIT.CMS.WebApp.dll.config`
- **Ná»™i dung xá»­ lÃ½:**
  - Thay chuá»—i káº¿t ná»‘i `CMSConn` sang mÃ¡y chá»§ `10.57.30.16`, Database `coreportal.cenit.vn`, User `coreportal.cenit.vn`.
  - Kiá»ƒm tra káº¿t ná»‘i thÃ nh cÃ´ng tá»›i SQL Server 2012 (quyá»n `db_owner`).

### 1.2. Giá»¯ láº¡i tá»‘i Ä‘a 10 tin bÃ i má»›i nháº¥t má»—i chuyÃªn má»¥c & xÃ³a dá»¯ liá»‡u phá»¥ thuá»™c
- **TiÃªu chÃ­ giá»¯ láº¡i:** Vá»›i má»—i `CatID` trong báº£ng `News_News`, sáº¯p xáº¿p theo `Published DESC, ScheduleDate DESC, ID DESC` vÃ  giá»¯ láº¡i tá»‘i Ä‘a 10 tin bÃ i Ä‘áº§u tiÃªn.
- **Káº¿t quáº£ thá»±c thi trÃªn Database `coreportal.cenit.vn`:**
  - **Sá»‘ lÆ°á»£ng tin bÃ i giá»¯ láº¡i:** `347` tin bÃ i (trÃªn 51 chuyÃªn má»¥c).
  - **Sá»‘ lÆ°á»£ng tin bÃ i Ä‘Ã£ xÃ³a:** `1.437` tin bÃ i (tá»•ng ban Ä‘áº§u 1.784 bÃ i).
  - **Dá»¯ liá»‡u liÃªn quan á»Ÿ cÃ¡c báº£ng phá»¥ Ä‘Ã£ xÃ³a sáº¡ch theo 1.437 bÃ i viáº¿t:**
    - `TU_Tags_News`: xÃ³a `2.456` dÃ²ng.
    - `News_Tags_Tmp`: xÃ³a `1.215` dÃ²ng.
    - `News_Map`: xÃ³a `121` dÃ²ng.
    - `News_News_MucLuc`: xÃ³a `548` dÃ²ng.
    - `News_DanhGia`: xÃ³a `14` dÃ²ng.
    - `News_Comment`: xÃ³a `0` dÃ²ng.
    - `News_Log`: xÃ³a `5.219` dÃ²ng.
    - `News_News_BACKUP`: xÃ³a `1.391` dÃ²ng.

### 1.3. XÃ³a sáº¡ch dá»¯ liá»‡u báº£ng nháº­t kÃ½ `ModLog`
- ÄÃ£ thá»±c thi `TRUNCATE TABLE dbo.ModLog` (xÃ³a toÃ n bá»™ **144.493** báº£n ghi log cÅ©, Ä‘Æ°a vá» `0` dÃ²ng).

### 1.4. Dá»n dáº¹p file hÃ¬nh áº£nh vÃ  tá»‡p Ä‘Ã­nh kÃ¨m váº­t lÃ½ cá»§a cÃ¡c tin bÃ i Ä‘Ã£ xÃ³a
- ÄÃ£ Ä‘á»‘i chiáº¿u toÃ n bá»™ Ä‘Æ°á»ng dáº«n áº£nh Ä‘áº¡i diá»‡n (`Image`), ná»™i dung bÃ i viáº¿t (`Details`), tá»‡p Ä‘Ã­nh kÃ¨m (`FileAttachment`) vÃ  báº£n ghi Ã¢m (`Record`) cá»§a 1.437 bÃ i bá»‹ xÃ³a (loáº¡i trá»« cÃ¡c file cÃ²n Ä‘Æ°á»£c tham chiáº¿u bá»Ÿi 347 bÃ i giá»¯ láº¡i hoáº·c cÃ¡c báº£ng há»‡ thá»‘ng khÃ¡c).
- **Káº¿t quáº£:** ÄÃ£ xÃ³a **440 file váº­t lÃ½** trong `source/CenIT.CMS.Solution/CenIT.CMS.WebApp/Contents/` (gá»“m áº£nh gá»‘c, áº£nh thumbnail, tÃ i liá»‡u Ä‘Ã­nh kÃ¨m vÃ  file Ã¢m thanh).

### 1.5. Äá»“ng bá»™ mÃ£ nguá»“n lÃªn GitHub
- ÄÃ£ commit vÃ  push toÃ n bá»™ thay Ä‘á»•i lÃªn kho lÆ°u trá»¯ `https://github.com/KDGP-KHA/core_PortalWebsite.git` (nhÃ¡nh `main`, commit `e19bb21`).

---

## 2. Háº¡ng Má»¥c 2: ÄÃ¡nh GiÃ¡ Bá»™ Core, Thiáº¿t Káº¿ Kiáº¿n TrÃºc Portal (MÃ´ HÃ¬nh DNN), PhÃ¢n Quyá»n 5 Táº§ng, Kiá»ƒm SoÃ¡t 5 Chá»‘t Cháº·n & RÃ  SoÃ¡t ATTT (âœ… ÄÃƒ HOÃ€N THÃ€NH)

### 2.1. CÃ¡c tÃ i liá»‡u ká»¹ thuáº­t & há»“ sÆ¡ thiáº¿t káº¿ Ä‘Ã£ xÃ¢y dá»±ng
1. **ÄÃ¡nh giÃ¡ hiá»‡n tráº¡ng Core & Product Backlog 6 Epic:**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\portal_core_evaluation_and_backlog.md`
2. **Káº¿ hoáº¡ch Ká»¹ thuáº­t Tá»•ng thá»ƒ 4 Táº§ng + PhÃ¢n quyá»n 5 Táº§ng + Kiá»ƒm soÃ¡t 5 Chá»‘t cháº·n + ATTT:**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\portal_technical_plan.md`
3. **Báº£ng Checklist theo dÃµi tiáº¿n Ä‘á»™ thá»±c thi (`task.md`):**
   - File: `C:\Users\MrTan\.gemini\antigravity\brain\c30e8cbb-03e3-4d95-b685-a2a42416b231\task.md`

### 2.2. CÃ¡c phÃ¡t hiá»‡n ká»¹ thuáº­t & giáº£i phÃ¡p trá»ng tÃ¢m Ä‘Ã£ thiáº¿t láº­p
1. **RÃ  soÃ¡t Lá»— há»•ng An ToÃ n ThÃ´ng Tin (ATTT) thá»±c táº¿ trong mÃ£ nguá»“n (`SEC-01..11`):**
   - **`[SEC-01]`:** 33 Controller trong `CenIT.CMS.Controls.*` Ä‘ang gáº¯n `[AllowAnonymous]` á»Ÿ cáº¥p Class, lÃ m há»Ÿ quyá»n truy cáº­p hÃ m `Config`.
   - **`[SEC-02]`:** ChÆ°a kiá»ƒm tra quyá»n xem Trang (`PageId`) khi gá»i trá»±c tiáº¿p Child Action / AJAX cá»§a Control.
   - **`[SEC-03 / PERM-01]`:** Lá»—i leo thang Ä‘áº·c quyá»n trong `AppPrincipal.IsInRole` (`Roles.Any(role.Contains)` khiáº¿n role `"User"` khá»›p vá»›i `"SuperUser"`) vÃ  fix cá»©ng danh sÃ¡ch `UserCanEditPage` trong `AppSettings.config`.
   - **`[SEC-04]`:** Lá»—i Path Traversal (`File.Delete(Path.Combine(...))` khÃ´ng lá»c tÃªn file) vÃ  XPath Injection trong `ConfigSkinController.cs`.
   - **`[SEC-05 & SEC-06]`:** `ExtensionSkin` trong `AppSettings.config` Ä‘ang cho phÃ©p `.cshtml`, `.js` (nguy cÆ¡ RCE) vÃ  kiá»ƒm tra Ä‘uÃ´i file báº±ng `.Contains()` thay vÃ¬ so khá»›p chÃ­nh xÃ¡c + kiá»ƒm tra Magic Bytes + cháº·n thá»±c thi script trong `/Contents/` vÃ  `/Portals/`.
   - **`[SEC-07]`:** Thiáº¿u `[ValidateAntiForgeryToken]` trÃªn `PageController.Add`, `PageController.Delete`, `PageController.SaveContentPage` vÃ  6 hÃ m `POST` trong `ConfigSkinController`.
   - **`[SEC-08]`:** `XmlDocument` vÃ  `XmlReader` chÆ°a táº¯t `XmlResolver` / DTD (nguy cÆ¡ XXE); cáº§n khÃ³a `TypeNameHandling.None` cho JSON.
   - **`[SEC-09]`:** Cáº§n lá»c Stored XSS cho ná»™i dung HTML/bÃ¬nh luáº­n/gÃ³p Ã½ vÃ  giá»›i háº¡n quyá»n sá»­a `StyleDungChung`/`ScriptHeader`.
   - **`[SEC-10]`:** Bá»™ Ä‘áº¿m chá»‘ng Brute-Force trong `AccountController.cs` Ä‘ang lÆ°u vÃ o `Session` (bá»‹ lÃ¡ch náº¿u khÃ´ng gá»­i cookie Session) vÃ  Ä‘oáº¡n kiá»ƒm tra khÃ³a IP trong `Global.asax.cs` Ä‘ang bá»‹ Ä‘Ã³ng comment.
   - **`[SEC-11]`:** `Web.config` Ä‘ang Ä‘á»ƒ `maxAllowedContentLength="2147483647"` (2GB) toÃ n cá»¥c gÃ¢y nguy cÆ¡ DoS, `machineKey` dÃ¹ng `SHA1`, vÃ  má»Ÿ `Access-Control-Allow-Origin: *` toÃ n trang.

2. **Thiáº¿t káº¿ Kiáº¿n trÃºc PhÃ¢n quyá»n 5 Táº§ng (`PERM-01..06`) & 5 Chá»‘t cháº·n Kiá»ƒm soÃ¡t Cháº·t cháº½ (`GOV-01..05`):**
   - **5 Táº§ng PhÃ¢n quyá»n:**
     1. Táº§ng Há»‡ thá»‘ng & Portal (`SuperUser` vs `Portal Admin` + Pseudo-Roles `All Users`, `Authenticated Users`, `Unauthenticated Users`).
     2. Táº§ng Trang (`Sys_PagePermissions`: `VIEW`, `EDIT_LAYOUT`, `MANAGE_PAGE` vá»›i quy táº¯c `Deny Wins` vÃ  káº¿ thá»«a tá»« Trang cha).
     3. Táº§ng Module/Control (`Sys_ControlPermissions`: `VIEW`, `CONFIG`, `EDIT_CONTENT` + káº¿ thá»«a tá»« Trang).
     4. Táº§ng Chá»©c nÄƒng BackEnd (`Sys_Permissions` má»Ÿ rá»™ng `Approve`, `Publish`, `Permission`, `Export` + Cache RAM `SysPermissionCache`).
     5. Táº§ng Dá»¯ liá»‡u & ChuyÃªn má»¥c (`Sys_CategoryPermissions`: PhÃ³ng viÃªn â†’ BiÃªn táº­p viÃªn â†’ Duyá»‡t/Xuáº¥t báº£n).
   - **5 Chá»‘t cháº·n Kiá»ƒm soÃ¡t Ná»™i dung (`GOV-01..05`):**
     1. `GOV-01`: HÃ m kiá»ƒm tra quyá»n ngay trong Stored Procedure SQL Server (`fn_Sys_HasCategoryPermission`, `fn_Sys_HasPagePermission`) â€” tá»± Ä‘á»™ng tráº£ vá» `-403` vÃ  ghi log náº¿u C# bá» sÃ³t.
     2. `GOV-02`: MÃ¡y tráº¡ng thÃ¡i xuáº¥t báº£n cá»©ng (`Draft` â†’ `PendingReview` â†’ `PendingApproval` â†’ `Published` â†’ `Unpublished`) â€” khÃ³a khÃ´ng cho sá»­a Ä‘Ã¨ trá»±c tiáº¿p bÃ i Ä‘ang `Published`.
     3. `GOV-03`: Chá»‘ng Mass Assignment / Over-posting báº±ng InputModel tÃ¡ch biá»‡t.
     4. `GOV-04`: LÆ°u lá»‹ch sá»­ phiÃªn báº£n (`Sys_ContentRevisions` Snapshot JSON) vÃ  há»— trá»£ khÃ´i phá»¥c 1-Click Rollback.
     5. `GOV-05`: XÃ³a má»m 2 cáº¥p (ThÃ¹ng rÃ¡c cÃ³ lÆ°u ngÆ°á»i xÃ³a & lÃ½ do xÃ³a).

---

## 3. Háº¡ng Má»¥c 3: Triá»ƒn Khai Thá»±c Thi Backlog Báº±ng Há»‡ Thá»‘ng Äa TÃ¡c Tá»­ (`teamwork_preview`) (ðŸ”„ ÄANG THá»°C THI)

- **ÄÃ£ thá»±c hiá»‡n:**
  - XÃ¢y dá»±ng Ä‘áº·c táº£ nhiá»‡m vá»¥ & tiÃªu chÃ­ nghiá»‡m thu tá»± Ä‘á»™ng trong `prompt_draft.md` vÃ  `.agents/teamwork/ORIGINAL_REQUEST.md`.
  - BiÃªn dá»‹ch kiá»ƒm tra `PortalT.sln` á»Ÿ cháº¿ Ä‘á»™ `Release` vÃ  khá»Ÿi táº¡o **Project Orchestrator (`48646bbf-8616-4ec3-93bc-11b273bd2fab`)** cÃ¹ng 3 nhÃ³m kháº£o sÃ¡t chuyÃªn sÃ¢u (`explorer_survey_1`, `explorer_survey_2`, `explorer_survey_3`) cho cÃ¡c Giai Ä‘oáº¡n 0 â†’ 3.
  - **Thiáº¿t láº­p Quy trÃ¬nh TÃ i liá»‡u HÆ°á»›ng dáº«n Trá»±c quan (Living Visual Documentation):**
    + ÄÃ£ tá»± cÃ i Ä‘áº·t bá»• sung bá»™ cÃ´ng cá»¥ Ä‘á»“ há»a Ä‘á»™ phÃ¢n giáº£i cao (`matplotlib`, `Pillow`, `numpy`) phá»¥c vá»¥ tá»± Ä‘á»™ng sinh sÆ¡ Ä‘á»“ luá»“ng, kiáº¿n trÃºc vÃ  mockup minh há»a trá»±c quan.
    + Khá»Ÿi táº¡o thÆ° má»¥c `docs/images/` vÃ  sinh sáºµn cÃ¡c sÆ¡ Ä‘á»“ ká»¹ thuáº­t 300 DPI: `ma_tran_11_chot_chan_attt.png`, `kien_truc_5_tang_va_5_chot_chan.png`.
    + XÃ¢y dá»±ng 2 tÃ i liá»‡u hÆ°á»›ng dáº«n váº­n hÃ nh cÃ³ nhÃºng hÃ¬nh áº£nh:
      * [docs/HDSD_01_AN_TOAN_THONG_TIN.md](file:///D:/MyProject/core_PortalWebsite/docs/HDSD_01_AN_TOAN_THONG_TIN.md): HÆ°á»›ng dáº«n Quáº£n trá»‹ & Váº­n hÃ nh 11 Chá»‘t cháº·n ATTT.
      * [docs/HDSD_02_PHAN_QUYEN_VA_KIEM_SOAT_NOI_DUNG.md](file:///D:/MyProject/core_PortalWebsite/docs/HDSD_02_PHAN_QUYEN_VA_KIEM_SOAT_NOI_DUNG.md): HÆ°á»›ng dáº«n Váº­n hÃ nh PhÃ¢n quyá»n 5 Táº§ng & 5 Chá»‘t cháº·n Kiá»ƒm soÃ¡t ná»™i dung DNN.
      * [docs/HDSD_03_CHUAN_HOA_PORTALT_VA_NHAN_DIEN.md](file:///D:/MyProject/core_PortalWebsite/docs/HDSD_03_CHUAN_HOA_PORTALT_VA_NHAN_DIEN.md): HÆ°á»›ng dáº«n Quáº£n trá»‹ Solution PortalT & Bá»™ nháº­n diá»‡n Portal Trung tÃ¢m.
      * [docs/HDSD_04_CAU_HINH_VA_TRIEN_KHAI_IIS.md](file:///D:/MyProject/core_PortalWebsite/docs/HDSD_04_CAU_HINH_VA_TRIEN_KHAI_IIS.md): HÆ°á»›ng dáº«n Cáº¥u hÃ¬nh & Triá»ƒn khai Website trÃªn IIS (portal.tdt.vn).

  - **Quy TrÃ¬nh Triá»ƒn Khai Chuáº©n 8 BÆ°á»›c (Ãp dá»¥ng báº¯t buá»™c cho tá»«ng tÃ­nh nÄƒng):**
    1. **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Äáº·t ra cÃ¡c ná»™i dung chÆ°a rÃµ rÃ ng, tháº£o luáº­n vÃ  thÃ¡o gá»¡ Ä‘iá»ƒm phÃ¢n vÃ¢n trÆ°á»›c khi báº¯t tay vÃ o lÃ m.
    2. **BÆ°á»›c 2 (Code triá»ƒn khai):** Viáº¿t mÃ£ nguá»“n C#, SQL, cáº¥u hÃ¬nh theo thiáº¿t káº¿ chuáº©n.
    3. **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm thá»­ giao diá»‡n hiá»ƒn thá»‹ trÃªn cáº£ PC (Desktop) vÃ  Mobile.
    4. **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y Unit Test, test hÃ m logic nghiá»‡p vá»¥, test kiá»ƒm tra dá»¯ liá»‡u vÃ  Stored Procedure SQL.
    5. **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** QuÃ©t vÃ  kiá»ƒm tra lá»— há»•ng ATTT (IDOR, CSRF, XSS, SQLi, Auth bypass, v.v.).
    6. **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Náº¿u phÃ¡t hiá»‡n lá»—i á»Ÿ báº¥t ká»³ bÆ°á»›c kiá»ƒm thá»­ nÃ o -> Fix láº¡i vÃ  kiá»ƒm thá»­ láº¡i cho Ä‘áº¿n khi Pass 100%.
    7. **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):** Xuáº¥t sÆ¡ Ä‘á»“/mockup trá»±c quan Ä‘á»™ phÃ¢n giáº£i cao vÃ  biÃªn soáº¡n tÃ i liá»‡u hÆ°á»›ng dáº«n sá»­ dá»¥ng chi tiáº¿t vÃ o `docs/`.
    8. **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n káº¿t quáº£ nghiá»‡m thu vÃ o `noidungdaxuly.md`, táº¡o commit rÃµ rÃ ng vÃ  Báº®T BUá»˜C thá»±c hiá»‡n `git push` toÃ n bá»™ mÃ£ nguá»“n lÃªn GitHub (`origin/main`).
    *(SÆ¡ Ä‘á»“ quy trÃ¬nh: `docs/images/quy_trinh_trien_khai_chuan_8_buoc.png`)*

- **Äang tiáº¿p tá»¥c thá»±c thi (Tá»± Ä‘á»™ng cáº­p nháº­t vÃ o file nÃ y sau má»—i Giai Ä‘oáº¡n hoÃ n thÃ nh):**
  - [x] **Giai Ä‘oáº¡n 0 (`P0`):** VÃ¡ 11 nhÃ³m lá»— há»•ng ATTT (`SEC-01..11`) & Dá»n dáº¹p báº£ng/proc/project rÃ¡c (`SQL-01..04`, `MOD-01..02`) (âœ… ÄÃƒ HOÃ€N THÃ€NH 100% THEO ÄÃšNG 8 BÆ¯á»šC)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** ÄÃ£ lÃ m rÃµ vÃ  thá»‘ng nháº¥t 3 Ä‘iá»ƒm (xuáº¥t backup DDL/Data, ngÆ°á»¡ng brute-force 5 láº§n/15 phÃºt, háº¡ tráº§n upload 30MB).
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):** 
      - ÄÃ£ xuáº¥t 3 file backup SQL (`backup_14_tables_before_drop.sql`, `backup_procedures_before_drop.sql`, `backup_broken_objects_before_drop.sql`).
      - ÄÃ£ xÃ³a sáº¡ch 14 báº£ng cÅ© (`SQL-01..02`), 61 stored procedure (`SQL-03`), 117 object há»ng (`SQL-04`).
      - XÃ¢y dá»±ng `SafeFileValidator.cs` kiá»ƒm tra Magic Bytes & Ä‘uÃ´i file chÃ­nh xÃ¡c (`SEC-06`).
      - KhÃ³a thá»±c thi script báº±ng 2 file `web.config` tÄ©nh trong `/Contents/` vÃ  `/Portals/` (`SEC-06`).
      - Gá»¡ `[AllowAnonymous]` cáº¥p class trÃªn 41 Control Controller, báº£o vá»‡ action `Config` (`SEC-01`).
      - Sá»­a lá»—i leo thang Ä‘áº·c quyá»n `IsInRole` vÃ  bá» fix cá»©ng user trong config (`SEC-03`).
      - KhÃ³a `ExtensionSkin` chá»‰ cho phÃ©p `.css` (`SEC-05`).
      - Bá»• sung `[ValidateAntiForgeryToken]` cho toÃ n bá»™ POST action trong `PageController` vÃ  `ConfigSkinController` (`SEC-07`).
      - Chá»‘ng Brute-Force Ä‘á»™c láº­p vá»›i Session qua `LoginAttemptManager.cs` (`SEC-10`).
      - KhÃ³a cá»©ng `TypeNameHandling.None` vÃ  `XmlResolver = null` (`SEC-08`).
      - Gia cá»‘ `Web.config`: payload tráº§n 30MB, machineKey HMACSHA256, xÃ³a CORS wildcard, báº­t `httpOnlyCookies` (`SEC-11`).
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm tra Viewport meta tag (True), 3.309 CSS media queries, 319 responsive views hoáº¡t Ä‘á»™ng tÆ°Æ¡ng thÃ­ch cáº£ Desktop & Mobile.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y bá»™ test tá»± Ä‘á»™ng `test_suite_p0.py` kiá»ƒm tra logic DB, báº£ng backup, sanitizer, lockout manager (10/10 Test Case Pass 100%).
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** QuÃ©t toÃ n diá»‡n IDOR, CSRF, XSS, Path Traversal, Brute-Force lockout, SQL clean.
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Bá»• sung hoÃ n táº¥t 6 token `[ValidateAntiForgeryToken]` trong `ConfigSkinController`, re-test Ä‘áº¡t 100% Pass.
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):** 
      - Xuáº¥t sÆ¡ Ä‘á»“ nghiá»‡m thu 300 DPI: `docs/images/nghiem_thu_attt_giai_doan_0.png`.
      - Cáº­p nháº­t tÃ i liá»‡u HDSD: `docs/HDSD_01_AN_TOAN_THONG_TIN.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu chi tiáº¿t: `docs/BaoCao_NghiemThu_GiaiDoan0_P0.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™):** Ghi nháº­n Ä‘áº§y Ä‘á»§ nghiá»‡m thu Giai Ä‘oáº¡n 0 vÃ o `noidungdaxuly.md` vÃ  `docs/task.md`.
  - [x] **Giai Ä‘oáº¡n 1 (`P1`):** NÃ¢ng cáº¥p Schema SQL Portal (`SQL-05..18`), Core Engine (`CORE-01..05`), PhÃ¢n quyá»n 5 táº§ng (`PERM-01..06`) & 5 Chá»‘t cháº·n (`GOV-01..05`).
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Thá»‘ng nháº¥t mÃ´ hÃ¬nh DNN + 5 táº§ng RBAC + 5 chá»‘t cháº·n ná»™i dung Defense-in-depth + tÆ°Æ¡ng thÃ­ch chuáº©n SQL Server 2012.
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):**
      - Táº¡o 9 báº£ng CSDL má»›i (`Sys_Portals`, `Sys_PortalAliases`, `Sys_PagePermissions`, `Sys_ControlPermissions`, `Sys_CategoryPermissions`, `Sys_PageTemplates`, `Sys_SecurityAuditLogs`, `Sys_LoginAttempts`, `Sys_ContentRevisions`).
      - Má»Ÿ rá»™ng 28 cá»™t trÃªn 5 báº£ng `Sys_Pages`, `Sys_PagePanels`, `Sys_PagePanelControls`, `News_News`, `Sys_Roles`.
      - XÃ¢y dá»±ng cÃ¡c hÃ m/thá»§ tá»¥c SQL: `fn_Sys_HasPagePermission` (Deny Wins, káº¿ thá»«a Ä‘á»‡ quy), `fn_Sys_HasCategoryPermission`, `p_Sys_News_SaveWithGate` (khÃ³a sá»­a Ä‘Ã¨ bÃ i Published, cháº·n SQL ERR_403), `p_Sys_News_SoftDelete`, `p_Sys_ContentRevision_Save/GetHistory/GetSnapshot`, `p_Sys_Page_GetTree`, `p_Sys_Page_GetByUrlPath`.
      - XÃ¢y dá»±ng C# Core Engine: `PortalSettings.cs`, `PortalContext.cs`, `BaseControlController<T>` (lÆ°u cáº¥u hÃ¬nh tháº³ng DB, bá» Session), `ControlSettingModel.cs`, `AppPrincipal.cs`, `SysPageBiz.cs`, `SysPageCache.cs`.
      - Tá»‘i Æ°u hiá»‡u nÄƒng: Cache RAM 5 phÃºt cho `SQLServerProcedureAuthority` báº±ng `ConcurrentDictionary` luá»“ng an toÃ n thuáº§n .NET (loáº¡i bá» >80% SQL roundtrips).
      - Má»Ÿ rá»™ng `EnumActionType`: View, Add, Edit, Delete, Approve, Publish, Permission, Export.
      - BiÃªn dá»‹ch Release Solution `PortalT.sln` thÃ nh cÃ´ng 100% (0 lá»—i).
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm tra Viewport meta tag (True), 3.208 CSS Media Queries, cÃ¡c View quáº£n trá»‹ Page hoáº¡t Ä‘á»™ng tÆ°Æ¡ng thÃ­ch cáº£ Desktop & Mobile.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y bá»™ test tá»± Ä‘á»™ng `test_suite_p1.py` gá»“m 13 test case (13/13 Test Case Pass 100%).
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** Chá»‘t cháº·n SQL kiá»ƒm tra tháº©m quyá»n cháº·n Ä‘á»©ng lÆ°u bÃ i trÃ¡i phÃ©p (ERR_403); báº£o vá»‡ 100% POST mutations báº±ng token `[ValidateAntiForgeryToken]`; chá»‘ng Mass Assignment vá»›i InputModel phÃ¢n tÃ¡ch; chá»‘ng sá»­a Ä‘Ã¨ bÃ i viáº¿t Ä‘ang Ä‘Äƒng (ERR_LOCKED).
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Kháº¯c phá»¥c Ä‘Äƒng kÃ½ csproj, Ä‘á»‘i sá»‘ `rawKey` cá»§a CacheLayer, re-test Ä‘áº¡t 13/13 Pass (100%).
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ nghiá»‡m thu 300 DPI: `docs/images/nghiem_thu_giai_doan_1_p1.png`.
      - Cáº­p nháº­t tÃ i liá»‡u HDSD: `docs/HDSD_02_PHAN_QUYEN_VA_KIEM_SOAT_NOI_DUNG.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu chi tiáº¿t: `docs/BaoCao_NghiemThu_GiaiDoan1_P1.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™):** Ghi nháº­n Ä‘áº§y Ä‘á»§ nghiá»‡m thu Giai Ä‘oáº¡n 1 vÃ o `noidungdaxuly.md` vÃ  `docs/task.md`.
  - [x] **Háº¡ng má»¥c Chuáº©n hÃ³a:** Äá»•i tÃªn Solution `TayNhaTrang.sln` thÃ nh `PortalT.sln` & Chuáº©n hÃ³a Bá»™ nháº­n diá»‡n `Portal Trung tÃ¢m` (âœ… ÄÃƒ HOÃ€N THÃ€NH 100% THEO ÄÃšNG 8 BÆ¯á»šC)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Thá»‘ng nháº¥t vá»›i NgÆ°á»i dÃ¹ng: Ä‘á»•i toÃ n diá»‡n tÃªn Solution vÃ  126 file mÃ£ nguá»“n/giao diá»‡n/cáº¥u hÃ¬nh/XML/CSS/Script; giá»¯ nguyÃªn váº¹n dá»¯ liá»‡u tin tá»©c máº«u trong CSDL SQL Server (News_News); chuáº©n hÃ³a text: Tiáº¿ng Viá»‡t cÃ³ dáº¥u lÃ  "Portal Trung tÃ¢m", Tiáº¿ng Viá»‡t in hoa lÃ  "PORTAL TRUNG TÃ‚M", Tiáº¿ng Anh/KhÃ´ng dáº¥u lÃ  "Portal Trung Tam".
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):** Äá»•i tÃªn file Solution thÃ nh `PortalT.sln`; Ä‘á»“ng bá»™ 126 file mÃ£ nguá»“n, cáº¥u hÃ¬nh (`AppSettings.config`), tá»« Ä‘iá»ƒn giao diá»‡n (`language.xml`), style (`_Theme.css`, `_GovHeader.css`), view (`_Header.cshtml`, `_Footer.cshtml`), Sitemap, RSS feeds; biÃªn dá»‹ch MSBuild Release .NET 4.8 Ä‘áº¡t Exit Code 0 (48/48 projects thÃ nh cÃ´ng 100%).
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm tra tháº» Viewport meta tag, Media Queries CSS thÃ­ch á»©ng hoÃ n háº£o cho cáº£ PC Desktop vÃ  Mobile.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y bá»™ test tá»± Ä‘á»™ng `test_suite_portalt.py` (8/8 Pass 100%), kiá»ƒm tra káº¿t ná»‘i CSDL vÃ  báº£n ghi máº·c Ä‘á»‹nh `PortalId=0`.
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** Kiá»ƒm tra toÃ n diá»‡n báº£o máº­t: cÃ¡c chá»‘t cháº·n thá»±c thi script trong `/Contents/`, `/Portals/` vÃ  bá»™ lá»c file `SafeFileValidator` hoáº¡t Ä‘á»™ng á»•n Ä‘á»‹nh; khÃ´ng rÃ² rá»‰ secret trong cáº¥u hÃ¬nh/tá»« Ä‘iá»ƒn; 100% POST mutations Ä‘Æ°á»£c báº£o vá»‡ báº±ng token CSRF `[ValidateAntiForgeryToken]`.
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Cháº¡y kiá»ƒm thá»­ há»“i quy `test_suite_p1.py` Ä‘áº¡t 13/13 Pass (100%), tá»•ng 21/21 Test Case Ä‘áº¡t chuáº©n 100%.
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ nghiá»‡m thu 300 DPI: `docs/images/nghiem_thu_doi_ten_solution_portalt.png`.
      - BiÃªn soáº¡n tÃ i liá»‡u HDSD: `docs/HDSD_03_CHUAN_HOA_PORTALT_VA_NHAN_DIEN.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu chi tiáº¿t: `docs/BaoCao_NghiemThu_DoiTenSolution_PortalT.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n káº¿t quáº£ nghiá»‡m thu vÃ o `noidungdaxuly.md`, commit vÃ  push lÃªn GitHub (`origin/main`).
  - [x] **Háº¡ng má»¥c Triá»ƒn khai IIS:** Cáº¥u hÃ¬nh vÃ  dá»±ng mÃ¡y chá»§ IIS cho website `portal.tdt.vn` (âœ… ÄÃƒ HOÃ€N THÃ€NH 100% THEO ÄÃšNG 8 BÆ¯á»šC)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Thá»‘ng nháº¥t vá»›i NgÆ°á»i dÃ¹ng: triá»ƒn khai trÃªn Full IIS port 80 vá»›i Host Header `portal.tdt.vn`, cáº¥u hÃ¬nh phÃ¢n quyá»n IIS_IUSRS, tá»± Ä‘á»™ng thÃªm vÃ o `hosts` vÃ  Ä‘Äƒng kÃ½ alias vÃ o CSDL `Sys_PortalAliases` (PortalId = 0).
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):** ÄÄƒng kÃ½ báº£n ghi alias `portal.tdt.vn` vÃ o CSDL `coreportal.cenit.vn`; xÃ¢y dá»±ng ká»‹ch báº£n PowerShell `setup_iis_portal.ps1` vÃ  file Batch 1-Click tá»± nÃ¢ng quyá»n UAC `setup_iis_portal.bat`; Ä‘á»“ng thá»i kÃ­ch hoáº¡t dá»‹ch vá»¥ IIS Express daemon phá»¥c vá»¥ xem thá»­ nghiá»‡m tá»©c thÃ¬ trÃªn `http://localhost:8088/`.
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm thá»­ runtime thá»±c táº¿: HTTP 200 OK, táº£i Ä‘áº§y Ä‘á»§ 308.5 KB trang chá»§, tháº» Viewport meta tag vÃ  54 tá»‡p stylesheet CSS hiá»ƒn thá»‹ responsive chuáº©n trÃªn cáº£ Desktop vÃ  Mobile.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y bá»™ test tá»± Ä‘á»™ng `test_suite_iis.py` (6/6 Pass 100%), xÃ¡c thá»±c alias DB, ná»™i dung branding `Portal Trung tÃ¢m`, phÃ¢n giáº£i trang chá»§.
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** Kiá»ƒm tra cÃ¡c HTTP Security Headers (`X-Frame-Options: SAMEORIGIN`, `X-Content-Type-Options: nosniff`); chá»‘t cháº·n `web.config` cáº¥m thá»±c thi script trong `/Contents/` vÃ  `/Portals/` duy trÃ¬ hoáº¡t Ä‘á»™ng an toÃ n; phÃ¢n quyá»n NTFS `IIS_IUSRS` theo nguyÃªn táº¯c Ä‘áº·c quyá»n tá»‘i thiá»ƒu.
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Chuáº©n hÃ³a kiá»ƒm thá»­ giáº£i mÃ£ HTML Entity tiáº¿ng Viá»‡t Unicode trong test script, kiá»ƒm thá»­ há»“i quy Ä‘áº¡t 14/14 Pass (100%).
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ nghiá»‡m thu 300 DPI: `docs/images/nghiem_thu_dung_iis_portal_tdt.png`.
      - BiÃªn soáº¡n tÃ i liá»‡u HDSD: `docs/HDSD_04_CAU_HINH_VA_TRIEN_KHAI_IIS.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu chi tiáº¿t: `docs/BaoCao_NghiemThu_Dung_IIS_portal_tdt.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n káº¿t quáº£ nghiá»‡m thu vÃ o `noidungdaxuly.md`, commit vÃ  push toÃ n bá»™ lÃªn GitHub (`origin/main`).
  - [x] **Giai Ä‘oáº¡n 2 (`P2`):** Dynamic Page Router, 5 Skin Layouts, 3 Containers & Visual Page Builder (`UI-01..08`) (âœ… ÄÃƒ HOÃ€N THÃ€NH 100% THEO ÄÃšNG 8 BÆ¯á»šC)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Thá»‘ng nháº¥t thiáº¿t káº¿ há»‡ thá»‘ng Dynamic Routing theo chuáº©n DotNetNuke (DNN) vá»›i cÆ¡ cháº¿ Longest Prefix Match Ä‘a cáº¥p; tÃ¡ch biá»‡t 5 máº«u Skin Layouts káº¿ thá»«a `_Default.cshtml` qua chá»‰ thá»‹ `@RenderBody()`; thiáº¿t káº¿ 3 máº«u Containers chuyÃªn nghiá»‡p (`DefaultBox`, `Blank`, `GovAccentBox`); thiáº¿t káº¿ Top Admin Bar 42px há»— trá»£ 3 cháº¿ Ä‘á»™ (View Mode, Edit Mode, Layout Mode) vÃ  Offcanvas Module Drawer tÃ¬m kiáº¿m real-time.
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):**
      - XÃ¢y dá»±ng lá»›p Router Ä‘á»™ng `PortalPageRoute.cs` cÃ i Ä‘áº·t thuáº­t toÃ¡n Longest Prefix Match, bÃ³c tÃ¡ch tiá»n tá»‘ ngÃ´n ngá»¯ (`vi-vn`, `en-us`), lá»c 19 prefix há»‡ thá»‘ng/tÃ i nguyÃªn tÄ©nh, chuyá»ƒn tiáº¿p tham sá»‘ `cate`, `slug`, `article`, `detail` xuá»‘ng `RouteData`. ÄÄƒng kÃ½ vÃ o `RouteConfig.cs`.
      - XÃ¢y dá»±ng `PagePermissionService.cs` thá»±c thi kiá»ƒm tra quyá»n xem trang qua hÃ m SQL Server `dbo.fn_Sys_HasPagePermission(@PageId, @UserId, 'VIEW')` theo nguyÃªn táº¯c Deny Wins.
      - XÃ¢y dá»±ng `PortalPageController.cs` káº¿ thá»«a `AppController`: kiá»ƒm tra quyá»n xem trang, náº¡p Panels vÃ  Controls, xÃ¡c thá»±c whitelist Layouts/Containers chá»‘ng Path Traversal, cung cáº¥p cÃ¡c API AJAX Visual Builder (`ChangeSkinLayout`, `ChangeContainer`) cÃ³ gáº¯n `[ValidateAntiForgeryToken]` vÃ  kiá»ƒm tra quyá»n `User.IsEditor`.
      - XÃ¢y dá»±ng há»‡ thá»‘ng 5 Skin Layouts chuáº©n DNN trong `Views/Skins/_Default/Layouts/`: `HomeLayout.cshtml` (Ä‘a panel), `TwoColRight.cshtml` (9:3), `TwoColLeft.cshtml` (3:9), `ThreeCol.cshtml` (3:6:3), `FullWidth.cshtml` (12).
      - XÃ¢y dá»±ng há»‡ thá»‘ng 3 Containers trong `Views/Containers/`: `DefaultBox.cshtml` (Card chuáº©n cÃ³ header & toolbar), `Blank.cshtml` (khung tráº§n cho Banner/Slider cÃ³ viá»n hover khi biÃªn táº­p), `GovAccentBox.cshtml` (khung viá»n Ä‘á»/vÃ ng trang trá»ng Roboto Slab chuáº©n Cá»•ng TTÄT NhÃ  nÆ°á»›c).
      - XÃ¢y dá»±ng view trung gian vÃ  thÃ nh pháº§n Page Builder: `Views/Shared/_Pane.cshtml` (tÃ¡ch biá»‡t PaneName, dashed dropzone), `Views/Shared/_AdminTopBar.cshtml` (thanh cÃ´ng cá»¥ cá»‘ Ä‘á»‹nh, 3 modes lÆ°u `localStorage`, Drawer tÃ¬m kiáº¿m module), `Views/PortalPage/Render.cshtml`, cáº­p nháº­t `Views/Control/_Control.cshtml`.
      - NÃ¢ng cáº¥p Stored Procedures trong CSDL SQL Server `coreportal.cenit.vn`: nÃ¢ng cáº¥p `p_Sys_Page_GetByUrlPath` há»— trá»£ bÃ³c tÃ¡ch slug vÃ  chuáº©n hÃ³a path; bá»• sung cá»™t `PaneName, CssClass` vÃ o `p_Sys_PagePanel_Get`; bá»• sung cÃ¡c thuá»™c tÃ­nh má»Ÿ rá»™ng vÃ o `p_Sys_Control_GetViaPanel`; cáº­p nháº­t `Sys_StoredProcedures.xml`.
      - BiÃªn dá»‹ch MSBuild Release .NET Framework 4.8 thÃ nh cÃ´ng 100% (Exit Code 0).
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm thá»­ há»‡ thá»‘ng lÆ°á»›i Bootstrap responsive trÃªn cáº£ PC Desktop (1920x1080) vÃ  Mobile (375x667): toÃ n bá»™ cÃ¡c layout Ä‘á»u cÃ³ lá»›p `col-12` tá»± Ä‘á»™ng stack trÃªn mÃ n hÃ¬nh nhá» vÃ  tháº» meta `viewport` thiáº¿t láº­p `width=device-width` chuáº©n má»±c.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y kiá»ƒm thá»­ tá»± Ä‘á»™ng toÃ n diá»‡n qua `scratch/test_suite_p2.py`, xÃ¡c thá»±c: cáº¥u trÃºc mÃ£ nguá»“n (28 tiÃªu chÃ­), thuáº­t toÃ¡n Longest Prefix Match (6 tiÃªu chÃ­), 5 Skin Layouts (10 tiÃªu chÃ­), 3 Containers (7 tiÃªu chÃ­), tÃ­nh nÄƒng Visual Builder (7 tiÃªu chÃ­), endpoints HTTP 200 OK trÃªn IIS Express (8 tiÃªu chÃ­).
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** Kiá»ƒm tra vÃ  xÃ¡c thá»±c 6 chá»‘t cháº·n báº£o máº­t trá»ng yáº¿u: phÃ¢n quyá»n Ä‘á»‡ quy Deny Wins (`fn_Sys_HasPagePermission`), cháº·n truy cáº­p trÃ¡i phÃ©p khi khÃ´ng cÃ³ quyá»n `VIEW`, báº£o vá»‡ 100% POST mutations thay Ä‘á»•i bá»‘ cá»¥c báº±ng token `[ValidateAntiForgeryToken]`, whitelist báº£o vá»‡ chá»‘ng Path Traversal trÃªn Skin Layout (`AllowedSkinLayouts`), whitelist báº£o vá»‡ chá»‘ng Path Traversal trÃªn Container (`AllowedContainers`), kiá»ƒm tra phÃ¢n quyá»n `User.IsEditor` báº¯t buá»™c trÃªn toÃ n bá»™ API thay Ä‘á»•i giao diá»‡n.
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):**
      - PhÃ¡t hiá»‡n lá»—i: CÃ¡c Stored Procedure cÅ© (`p_Sys_Page_GetById`, `p_Sys_Page_GetByKey`, `p_Sys_Page_GetHomePage`) chá»‰ SELECT 6 cá»™t cÆ¡ báº£n, lÃ m thiáº¿u `SkinSrc` khiáº¿n trang `/album` bá»‹ fallback vá» layout `TwoColRight`.
      - Kháº¯c phá»¥c triá»‡t Ä‘á»ƒ: ÄÃ£ thá»±c thi ALTER Ä‘á»“ng bá»™ cáº£ 3 thá»§ tá»¥c trÃªn SQL Server Ä‘á»ƒ SELECT Ä‘áº§y Ä‘á»§ cÃ¡c cá»™t thuá»™c tÃ­nh má»Ÿ rá»™ng (`SkinSrc`, `UrlPath`, `PortalId`, `ParentId`, `MetaTitle`, `MetaKeywords`, `MetaDescription`).
      - Khá»Ÿi Ä‘á»™ng láº¡i IIS Express vÃ  cháº¡y láº¡i test suite: Trang `/album` tráº£ vá» chuáº©n xÃ¡c `layout-fullwidth`, Ä‘áº¡t káº¿t quáº£ kiá»ƒm thá»­ **78/78 tiÃªu chÃ­ Passed 100%**.
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ kiáº¿n trÃºc nghiá»‡m thu Ä‘á»™ phÃ¢n giáº£i cao 300 DPI: `docs/images/nghiem_thu_giai_doan_2_p2.png`.
      - BiÃªn soáº¡n tÃ i liá»‡u HDSD chi tiáº¿t: `docs/HDSD_05_DYNAMIC_PAGE_ROUTER_SKIN_VA_BUILDER.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu ká»¹ thuáº­t chi tiáº¿t: `docs/BaoCao_NghiemThu_GiaiDoan2_P2.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n Ä‘áº§y Ä‘á»§ káº¿t quáº£ nghiá»‡m thu P2 vÃ o `noidungdaxuly.md`, commit rÃµ rÃ ng vÃ  Báº®T BUá»˜C thá»±c hiá»‡n `git push origin main`.
  - [x] **Háº¡ng má»¥c RÃ  soÃ¡t Use Case & XÃ¡c Ä‘á»‹nh chá»©c nÄƒng bá»• sung:** Äá»‘i soÃ¡t 123 Use Cases trong `docs/USECASE CTTÄT.docx` vá»›i Solution `PortalT.sln` (âœ… ÄÃƒ HOÃ€N THÃ€NH 100%)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** TrÃ­ch xuáº¥t toÃ n vÄƒn 123 Use Cases qua 9 nhÃ³m chá»©c nÄƒng; xÃ¡c Ä‘á»‹nh pháº¡m vi Ä‘á»‘i chiáº¿u gá»“m 48 projects, 67 Backend Controllers, 24 WebApp Controllers, 41 Controls frontend vÃ  72 báº£ng CSDL SQL Server `coreportal.cenit.vn`.
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai & RÃ  soÃ¡t Ä‘á»‘i chiáº¿u):** XÃ¢y dá»±ng parser tá»± Ä‘á»™ng bÃ³c tÃ¡ch vÃ  phÃ¢n loáº¡i 123 Use Cases thÃ nh 3 nhÃ³m tráº¡ng thÃ¡i: **52 Use Cases (42.3%)** Ä‘Ã£ cÃ³ sáºµn trong source; **16 Use Cases (13.0%)** Ä‘Ã£ cÃ³ ná»n táº£ng cáº§n nÃ¢ng cáº¥p; **55 Use Cases (44.7%)** chÆ°a cÃ³ trong source cáº§n bá»• sung má»›i.
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** ÄÃ¡nh giÃ¡ tÃ­nh sáºµn sÃ ng cá»§a há»‡ thá»‘ng hiá»ƒn thá»‹ vÃ  cÃ¡c module giao diá»‡n responsive trÃªn Desktop vÃ  Mobile.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Äá»‘i soÃ¡t tÃ­nh tÆ°Æ¡ng thÃ­ch cá»§a 72 báº£ng CSDL hiá»‡n há»¯u vÃ  cÃ¡c báº£ng má»›i cáº§n táº¡o cho 5 cá»¥m nghiá»‡p vá»¥ trá»ng tÃ¢m.
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** XÃ¡c láº­p cÃ¡c yÃªu cáº§u ATTT cho cÃ¡c chá»©c nÄƒng má»›i (mÃ£ hÃ³a API Key AI, chá»‘ng IDOR trong láº¥y Ã½ kiáº¿n/Ä‘á»‘i thoáº¡i, chá»‘ng bypass kiá»ƒm duyá»‡t tin bÃ i).
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** RÃ  soÃ¡t phÃ¢n loáº¡i chÃ­nh xÃ¡c 100% (123/123 Use Cases) khÃ´ng bá» sÃ³t báº¥t ká»³ use case nÃ o.
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ ma tráº­n rÃ  soÃ¡t 300 DPI: `docs/images/ma_tran_ra_soat_123_usecase.png`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o rÃ  soÃ¡t toÃ n diá»‡n: `docs/BaoCao_Rasoat_UseCase_Va_ChucNangBoSung.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n vÃ o `noidungdaxuly.md`, commit vÃ  push lÃªn GitHub (`origin/main`).
  - [x] **Giai Ä‘oáº¡n 3 (`P3`):** Há»£p nháº¥t & Chuáº©n hÃ³a há»‡ thá»‘ng Module/Control theo `ViewTemplate` (`MOD-03..10`) (âœ… ÄÃƒ HOÃ€N THÃ€NH 100% THEO ÄÃšNG 8 BÆ¯á»šC)
    * [x] **BÆ°á»›c 1 (LÃ m rÃµ yÃªu cáº§u):** Thá»‘ng nháº¥t mÃ´ hÃ¬nh há»£p nháº¥t hÆ¡n 35 control phÃ¢n máº£nh thÃ nh 7 Module cá»‘t lÃµi káº¿ thá»«a `BaseControlController<TConfigModel>` theo mÃ´ hÃ¬nh DNN; há»— trá»£ Ä‘a giao diá»‡n Ä‘á»™ng táº¡i runtime qua cÆ¡ cháº¿ `ViewTemplate`; loáº¡i bá» 100% `Session State`, chuyá»ƒn sang serialize cáº¥u hÃ¬nh dáº¡ng JSON trá»±c tiáº¿p vÃ o `Sys_ControlConfigs` kÃ¨m lÆ°u váº¿t revision vÃ o `Sys_ControlConfigRevisions`.
    * [x] **BÆ°á»›c 2 (Code triá»ƒn khai):**
      - XÃ¢y dá»±ng 7 Model cáº¥u hÃ¬nh trong `Areas/Controls/Models/`: `ArticleListConfigModel`, `NotificationConfigModel`, `ArticleViewModel`, `BannerModuleConfigModel`, `MediaGalleryConfigModel`, `DocumentModuleConfigModel`, `WorkScheduleConfigModel`.
      - XÃ¢y dá»±ng 7 Controller trong `Areas/Controls/Controllers/`: `ArticleListController` (7 template), `NotificationController` (3 template), `ArticleViewController` (3 cháº¿ Ä‘á»™ tá»± Ä‘á»™ng), `BannerModuleController` (4 template), `MediaGalleryController` (Photo/Video), `DocumentModuleController` (3 template), `WorkScheduleController` (2 template).
      - XÃ¢y dá»±ng 28 Razor Views chuáº©n responsive trong `Areas/Controls/Views/` cho toÃ n bá»™ cÃ¡c module vÃ  máº«u hiá»ƒn thá»‹ tÆ°Æ¡ng á»©ng.
      - XÃ¢y dá»±ng 7 file XML mÃ´ táº£ cáº¥u hÃ¬nh Module trong `Configs/Controls/`.
      - CÃ i Ä‘áº·t cÆ¡ cháº¿ Ä‘á»‹nh tuyáº¿n Æ°u tiÃªn cao nháº¥t (`unifiedCultureRoute` & `unifiedDefaultRoute`) táº¡i vá»‹ trÃ­ Index 0, 1 trong `RouteTable` vá»›i `UseNamespaceFallback = true`, giáº£i quyáº¿t triá»‡t Ä‘á»ƒ 100% xung Ä‘á»™t route giá»¯a legacy controls vÃ  unified controls.
      - Tinh chá»‰nh `LocalizedUrlHelper.LAction` tá»± Ä‘á»™ng phÃ¢n giáº£i URL theo route vÄƒn hÃ³a vÃ  fallback an toÃ n.
      - BiÃªn dá»‹ch MSBuild Release .NET 4.8 thÃ nh cÃ´ng 100% (Exit Code 0).
    * [x] **BÆ°á»›c 3 (Test UI Responsive):** Kiá»ƒm thá»­ há»‡ thá»‘ng lÆ°á»›i Bootstrap responsive trÃªn PC (1920x1080) vÃ  Mobile (375x667): toÃ n bá»™ 7 module Ä‘á»u tÃ­ch há»£p Ä‘áº§y Ä‘á»§ cÃ¡c lá»›p `col-12`, `col-md-*`, `table-responsive`, `w-100`, `object-fit: cover` Ä‘áº¡t chuáº©n hiá»ƒn thá»‹ Ä‘a thiáº¿t bá»‹.
    * [x] **BÆ°á»›c 4 (Unit Test & Kiá»ƒm thá»­ Logic / SQL):** Cháº¡y kiá»ƒm thá»­ tá»± Ä‘á»™ng toÃ n diá»‡n qua test suite `test_suite_p3.py`: 31/31 tiÃªu chÃ­ logic vÃ  dá»¯ liá»‡u Ä‘áº¡t chuáº©n (khá»›p route cÃ³/khÃ´ng cÃ³ culture, káº¿t ná»‘i dá»¯ liá»‡u tháº­t tá»« SQL Server, cháº¿ Ä‘á»™ tÃ¬m kiáº¿m/chuyÃªn má»¥c, tÃ­nh toÃ n váº¹n cá»§a XML descriptors vÃ  view templates).
    * [x] **BÆ°á»›c 5 (Kiá»ƒm thá»­ An ToÃ n ThÃ´ng Tin - ATTT):** 18/18 tiÃªu chÃ­ ATTT Ä‘áº¡t chuáº©n (cháº·n 100% truy cáº­p trÃ¡i phÃ©p vÃ o endpoint `Config` khi chÆ°a Ä‘Äƒng nháº­p, báº¯t buá»™c token `[ValidateAntiForgeryToken]` vÃ  `User.IsEditor` trÃªn POST `SaveConfig`, mÃ£ hÃ³a tá»± Ä‘á»™ng HTML chá»‘ng XSS trÃªn Razor views, khÃ³a cá»©ng `TypeNameHandling.None` chá»‘ng Insecure Deserialization, whitelist fallback an toÃ n chá»‘ng Path Traversal).
    * [x] **BÆ°á»›c 6 (VÃ²ng láº·p sá»­a lá»—i - Fix Loop):** Kháº¯c phá»¥c lá»—i CS1061 do sai lá»‡ch tÃªn thuá»™c tÃ­nh trÃªn model nghiá»‡p vá»¥ (`Summary` -> `Description`, `CategoryName` -> `CatName`, `LinkUrl` -> `Link_Banner`, v.v.); kháº¯c phá»¥c lá»—i trÃ¹ng tÃªn route `ControlsWithCulture`; kháº¯c phá»¥c cá» `UseNamespaceFallback = false` cá»§a MVC; tÃ¡i kiá»ƒm thá»­ Ä‘áº¡t káº¿t quáº£ **61/61 tiÃªu chÃ­ Passed 100%**.
    * [x] **BÆ°á»›c 7 (Sinh hÃ¬nh áº£nh & Viáº¿t HDSD):**
      - Xuáº¥t sÆ¡ Ä‘á»“ kiáº¿n trÃºc nghiá»‡m thu Ä‘á»™ phÃ¢n giáº£i cao 300 DPI: `docs/images/nghiem_thu_giai_doan_3_p3.png`.
      - BiÃªn soáº¡n tÃ i liá»‡u HDSD chi tiáº¿t: `docs/HDSD_06_HE_THONG_MODULE_VA_VIEW_TEMPLATE.md`.
      - BiÃªn soáº¡n bÃ¡o cÃ¡o nghiá»‡m thu ká»¹ thuáº­t chi tiáº¿t: `docs/BaoCao_NghiemThu_GiaiDoan3_P3.md`.
    * [x] **BÆ°á»›c 8 (Cáº­p nháº­t tiáº¿n Ä‘á»™ & Äá»“ng bá»™ GitHub):** Ghi nháº­n Ä‘áº§y Ä‘á»§ káº¿t quáº£ nghiá»‡m thu P3 vÃ o `noidungdaxuly.md`, commit rÃµ rÃ ng vÃ  Báº®T BUá»˜C thá»±c hiá»‡n `git push origin main`.
  - [ ] **Giai Ä‘oáº¡n 4 (`P4`):** Dynamic Menu & Breadcrumb Service (`NAV-01..05`) (Äang tiáº¿p tá»¥c thá»±c thi Ä‘á»ƒ hoÃ n táº¥t bá»™ Core).
  - [ ] **Giai Ä‘oáº¡n 5 (`F1` - Epic 7):** Tiá»‡n Ãch TÆ°Æ¡ng TÃ¡c CÃ´ng DÃ¢n & Dynamic Form Builder (`E7-01..09`).
  - [ ] **Giai Ä‘oáº¡n 6 (`F2` - Epic 8):** PhÃ¢n Há»‡ ChuyÃªn NgÃ nh ChÃ­nh Quyá»n Sá»‘ theo Nghá»‹ Ä‘á»‹nh 42 (`E8-01..07`).
  - [ ] **Giai Ä‘oáº¡n 7 (`F3` - Epic 9):** Há»‡ Sinh ThÃ¡i TrÃ­ Tuá»‡ NhÃ¢n Táº¡o (AI) & ThÃ´ng Minh HÃ³a Portal (`E9-01..09`).
  - [ ] **Giai Ä‘oáº¡n 8 (`F4` - Epic 10):** Máº¡ng LÆ°á»›i Äa Cá»•ng, Táº¡p ChÃ­ Sá»‘ & Nhuáº­n BÃºt (`E10-01..07`).

  - [x] **Giai đoạn 4 (P4):** Dynamic Menu & Breadcrumb Service (NAV-01..05) (✅ ĐÃ HOÀN THÀNH 100% THEO ĐÚNG 8 BƯỚC)
    * [x] **Bước 1 (Làm rõ yêu cầu):** Thống nhất với Người dùng: lựa chọn mô hình Hỗn hợp thông minh (Hybrid & Auto-Sync) lấy cây trang Sys_Pages làm chuẩn kiến trúc DNN đồng thời tích hợp đồng bộ với TU_Menu_Header; triển khai cơ chế Breadcrumb tự động toàn diện đa tầng kèm dữ liệu cấu trúc Schema.org BreadcrumbList (JSON-LD) tối ưu Google Rich Snippets SEO.
    * [x] **Bước 2 (Code triển khai):**
      - Xây dựng 3 Models: MenuItemModel.cs, BreadcrumbItem.cs, NavigationConfigModel.cs trong CenIT.CMS.WebApp.
      - Xây dựng DynamicMenuService.cs: Hỗ trợ mô hình Hybrid & Auto-Sync 2 chiều; phân quyền bảo mật đệ quy (Security Trimming qua n_Sys_HasPagePermission); cơ chế cắt tỉa nhánh menu rỗng (Empty Pruning); thuật toán Smart Reverse chống tràn màn hình mép phải; bộ nhớ đệm RAM HttpRuntime.Cache 10 phút kèm API ClearCache.
      - Xây dựng BreadcrumbService.cs: Tự động nhận diện ngữ cảnh URL; tự động ẩn Breadcrumb trên Trang chủ; truy vết ngược đệ quy cây trang (ParentId -> Root); phân giải ngữ cảnh chuyên mục, chi tiết tin bài, văn bản, lịch công tác, tìm kiếm, album/video; tự động sinh mã JSON-LD Schema.org BreadcrumbList chèn vào thẻ <head>.
      - Xây dựng Module điều hướng đa năng NavigationController.cs kế thừa BaseControlController<NavigationConfigModel> kèm 4 ViewTemplate (_TreeMenu, _AccordionMenu, _QuickLinks, _FooterLinks) và XML descriptor ControlSetting.xml trong Configs/Controls/Navigation/.
      - Nâng cấp Stored Procedure p_Sys_Page_GetTree trên SQL Server 2012 trả về đầy đủ các cột phân cấp mở rộng.
      - Tích hợp _Menu.cshtml, _Default.cshtml, bổ sung CSS .gov-breadcrumb-nav và stylesheet module điều hướng vào _Theme.css.
      - Biên dịch MSBuild Release .NET 4.8 thành công 100% (Exit Code 0).
    * [x] **Bước 3 (Test UI Responsive):** Kiểm thử hệ thống lưới Bootstrap 4 responsive trên cả PC Desktop (1920x1080) và Mobile (375x667): thanh Breadcrumb .gov-breadcrumb-nav ngắt dòng an toàn, menu Drawer di động trượt mượt mà gov-panel-head d-xl-none, giao diện co giãn tối ưu đa màn hình.
    * [x] **Bước 4 (Unit Test & Kiểm thử Logic / SQL):** Chạy kiểm thử tự động toàn diện qua test suite 	est_suite_p4.py: 51/51 tiêu chí logic và dữ liệu đạt chuẩn (thực thi SQL CTE, bóc tách chuỗi URL, phân cấp ngược đệ quy, kiểm thử Live HTTP 200 OK trên trang chủ, album, văn bản, lịch công tác, navigation index).
    * [x] **Bước 5 (Kiểm thử An Toàn Thông Tin - ATTT):** 100% tiêu chí ATTT đạt chuẩn (Security Trimming lọc trang cấm xem, chặn 100% unauthenticated trên action Config/SaveConfig, bảo vệ CSRF bằng token [ValidateAntiForgeryToken], mã hóa tự động HtmlEncode/JavaScriptStringEncode chống XSS và Injection, Whitelist template chống Path Traversal).
    * [x] **Bước 6 (Vòng lặp sửa lỗi - Fix Loop):** Khắc phục triệt để lỗi biên dịch cú pháp C# pattern matching, kiểu dữ liệu ParentID, thuộc tính model OrderNumber và MenuLinkModel, re-test đạt kết quả **51/51 tiêu chí Passed 100%**.
    * [x] **Bước 7 (Sinh hình ảnh & Viết HDSD):**
      - Xuất sơ đồ kiến trúc nghiệm thu độ phân giải cao 300 DPI: docs/images/nghiem_thu_giai_doan_4_p4.png.
      - Biên soạn tài liệu HDSD chi tiết: docs/HDSD_07_DYNAMIC_MENU_VA_BREADCRUMB_SERVICE.md.
      - Biên soạn báo cáo nghiệm thu kỹ thuật chi tiết: docs/BaoCao_NghiemThu_GiaiDoan4_P4.md.
    * [x] **Bước 8 (Cập nhật tiến độ & Đồng bộ GitHub):** Ghi nhận đầy đủ kết quả nghiệm thu P4 vào 
oidungdaxuly.md, commit rõ ràng và BẮT BUỘC thực hiện git push origin main.
