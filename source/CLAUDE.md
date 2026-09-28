# CMS Tây Nha Trang — Hồ sơ bàn giao

Tài liệu cho AI agent tiếp nhận dự án. Ghi lại kiến trúc, quy trình vận hành, và
những cạm bẫy đã gặp thực tế — kèm nguyên nhân, để lần sau không mất công dò lại.

Cập nhật: 2026-08-27.

---

## 1. Dự án là gì

CMS tin tức/cổng thông tin cho Trung tâm Đổi mới sáng tạo tỉnh Khánh Hòa.

| | |
|---|---|
| Nền tảng | ASP.NET MVC 5, .NET Framework **4.5.2** |
| Solution | `CenIT.CMS.Solution/TayNhaTrang.sln` — 49 project |
| Web project | `CenIT.CMS.WebApp` (build thẳng vào `bin/`, không có `bin/Release`) |
| Thư mục gốc | `d:\DuAnVNPT\CMS_TayNhaTrang` |
| Source | `trunk/source/CenIT.CMS.Solution` |

### Kiến trúc

- `TSFramework.Core` / `TSFramework.App` / `TSFramework.Plugable` — framework nền
- `CenIT.CMS.Core` — model, entity dùng chung
- `CenIT.CMS.Module.BackEnd` — toàn bộ khu quản trị + cache layer
- `CenIT.CMS.Controls.*` — 36 control độc lập trong solution (Banner, TinTuc,
  Survey…), mỗi cái gồm 1 DLL + View trong `Areas/Controls/Views/<Tên>/` +
  CSS/JS trong `Contents/Controls/<Tên>/` + XML thủ tục trong `App_Data/Controls/`

  Trên đĩa có **37** thư mục `CenIT.CMS.Controls.*`, trong đó 4 thư mục
  **không** nằm trong `TayNhaTrang.sln` (`HienThiTinTucDangLuoiControl`,
  `LichCongTacViewFileControl`, `TinChungControl`, `TinTuc`) — chúng không được
  build. Đừng sửa code trong đó rồi chờ thấy thay đổi.
- `CenIT.CMS.WebApp` — website chạy thật

**Điều dễ sai nhất:** một control **không chỉ là DLL**. Deploy mỗi DLL mà quên
View/CSS thì giao diện vẫn chạy bản cũ mà không báo lỗi gì. Xem mục 6.

### Ánh xạ stored procedure

`App_Data/Modules/Sys_StoredProcedures.xml` ánh xạ tên logic → tên thủ tục thật:

```xml
<Procedure Name="Sys_User_Login" Value="p_Sys_User_Login" />
```

Ứng dụng đọc file này lúc chạy. Đây là lý do nó **phải lên FTP trước mọi DLL** —
binary mới gọi thủ tục vừa đổi tên sẽ chết cho tới khi bản đồ kịp lên.

---

## 2. Hạ tầng

### Web

| Môi trường | Host | Ghi chú |
|---|---|---|
| Production | `taynhatrang.cenit.vn` → 10.57.30.16 | FTP user `taynhatrang` |
| Demo | `taynhatrangdemo.cenit.vn` → **127.0.0.1** | IIS local, chạy thẳng từ `CenIT.CMS.WebApp/` |

Demo trỏ về máy dev qua file `hosts`. Sửa code + build là demo ăn ngay, không
cần deploy. **Đừng nhầm hai site này** khi chẩn đoán lỗi.

### Database

SQL Server **2012** tại `10.57.30.16`. Mỗi site một database, login bị khoá
trong đúng database của mình (`db_owner`, không sysadmin) — **không truy vấn
chéo database được**, và không dùng được BACKUP/RESTORE.

| Database | Login |
|---|---|
| `taynhatrang.cenit.vn` | `taynhatrang.cenit.vn` |
| `innokhanhhoa.cenit.vn` | `innokhanhhoa.cenit.vn` |

Collation cả hai: `SQL_Latin1_General_CP1_CI_AS`.

### SVN

`https://svn.cenit.vn/svn/project/TayNhaTrang`, working copy tại
`d:\DuAnVNPT\CMS_TayNhaTrang`.

Chứng chỉ **tự ký** → mọi lệnh svn phải có `--trust-server-cert-failures`.

---

## 3. Skill có sẵn

Đặt tại `~/.claude/skills/`. Đọc `SKILL.md` trong từng thư mục trước khi dùng.

### `deploy_taynhatrang`

Hai bước tách rời — build folder publish, xem lại, rồi mới đẩy.

```powershell
# B1: gom file thay đổi
New-PublishFolder.ps1 -DiffServer      # so hash với FTP — chính xác nhất
New-PublishFolder.ps1 -Full            # toàn bộ (dùng khi source mới dựng)
New-PublishFolder.ps1                  # theo mtime (nhanh, dễ sót)

# B2: đẩy
Deploy-TayNhaTrang.ps1 -WhatIf
Deploy-TayNhaTrang.ps1

# lùi lại
Restore-TayNhaTrang.ps1 -WhatIf
Restore-TayNhaTrang.ps1 -RemoveNewFiles
```

**Luôn ưu tiên `-DiffServer`.** Nó tải từng file từ FTP về so SHA256, bỏ qua
hoàn toàn mtime. Quét 4.094 file mất ~5 phút nhưng không bao giờ sót. Khi nó báo
`changed: 0` thì đó là bằng chứng server khớp source.

Mỗi lần deploy tự tải bản cũ về `deploy_backups/Backup_yyyymmdd` (và mirror lên
FTP) trước khi ghi đè. `_manifest.json` đánh dấu `WasPresent: false` cho file mới
— rollback sẽ **xoá** chúng chứ không phục hồi.

### `svn_taynhatrang`

```powershell
Svn-Commit.ps1                                    # dry-run
Svn-Commit.ps1 -Message "..." -Commit
Svn-AuditJunk.ps1                                 # rác đã lỡ commit
```

Lọc `.vs`, `bin`, `obj`, `packages`, `*.suo`, `*.user`, `*.pdb`, `publish_*`,
`Backup_*`… Giữ `.csproj`, `.sln`, `packages.config`, `Web.config`.

**Chưa chạy được:** máy có TortoiseSVN nhưng thiếu `svn.exe`. Cài qua
Control Panel → TortoiseSVN → Change → bật *command line client tools*.

---

## 4. Không bao giờ đẩy lên FTP

Đã bị chặn sẵn trong skill, ghi lại để hiểu **vì sao**:

| Đường dẫn | Lý do |
|---|---|
| `Contents/imgs`, `files`, `records`, `docs` | ~420 MB ảnh/file người dùng upload qua CMS. Bản local là ảnh chụp cũ. |
| `Portals/` | 14 MB ảnh, tương tự. |
| `Contents/Rss/`, `Contents/Sitemap/` | **Site tự sinh khi chạy.** Có lúc bản server mới hơn local 8 tháng — đẩy lên là mất sạch. |
| `Web.config` (gốc) | Connection string, machine key riêng của server. |
| `*.pdb`, `bin/*.xml` | Debug symbol / XML doc, runtime không đọc. |

**Ngược lại, `web.config` lồng trong `Views/` và `Areas/*/Views/` thì PHẢI giữ** —
ASP.NET MVC cần chúng để chặn truy cập trực tiếp `.cshtml`. Đừng nhầm với
`Web.config` gốc.

---

## 5. Cạm bẫy PowerShell (đã mất thời gian vì chúng)

Windows PowerShell **5.1**, không phải PS 7. Bốn lỗi dưới đây đều từng làm hỏng
script và mất công dò:

**1. stderr của native command → lỗi kết thúc chương trình.**
Với `$ErrorActionPreference = 'Stop'`, bất kỳ dòng stderr nào từ `curl.exe`/`svn.exe`
đều thành `NativeCommandError` — kể cả "file does not exist", vốn là câu trả lời
bình thường khi dò xem file có tồn tại không. `2>&1` và `2>$file` đều **không**
cứu được. Cách duy nhất hiệu quả: chạy qua `cmd.exe` để cmd nuốt stderr vào file
trước, rồi xét exit code.

```powershell
$cmdLine = '"' + $exe + '" ' + ($quoted -join ' ') + ' 2>"' + $errFile + '"'
$out = & $env:ComSpec /c $cmdLine
```

**2. `ConvertFrom-Json` gộp mảng thành 1 object.**
Mảng JSON gồm các object cùng cấu trúc có thể trả về **một** object với thuộc
tính là mảng song song (`RelPath = @(a,b,c)`) thay vì 3 object. Backup 3 file
lặng lẽ khôi phục thành 1. Cách chắc ăn: đọc theo cột rồi ghép lại thành dòng —
xử lý được cả hai dạng.

**3. Tên biến không phân biệt hoa thường.**
Tham số `-Full` (switch) và biến vòng lặp `$full` (string) là **cùng một biến**.
Lỗi hiện ra là `Cannot convert ... to SwitchParameter`.

**4. `$entries = @($entries)` với `List[object]`** → `Argument types do not match`.
Dùng biến khác: `$entries = $rows.ToArray()`.

Thêm: `Substring($Source.Length)` cắt sai khi `$Source` là đường dẫn 8.3
(`HAUTM-~1`) vì `Get-ChildItem` trả về đường dẫn đầy đủ. Luôn chuẩn hoá qua
`[System.IO.DirectoryInfo]::FullName` trước.

### Cạm bẫy công cụ khác

- **BCP với tên database có dấu chấm:** `bcp "db.dbo.tbl"` không parse được khi
  db tên `taynhatrang.cenit.vn`. Dùng `-d` tách riêng: `bcp "dbo.tbl" -d "db.name"`.
- **curl FTP với tên file có dấu cách:** URL hỏng → `curl: (3)`. Phải
  percent-encode **từng đoạn** (giữ nguyên `/`).
- **SMO `Scripter.Script()` không xuất được data** — phải dùng `EnumScript()`.
- **Bash heredoc trong repo này nuốt `\` của Python** — viết file `.py` riêng
  rồi chạy, đừng dùng `python - <<'EOF'` với chuỗi có backslash.

---

## 6. Bài học vận hành

### Deploy DLL mà quên View là lỗi thầm lặng

Từng deploy DLL `TinTucControl` đúng (hash khớp) nhưng giao diện vẫn bản cũ, vì
`Index.cshtml`, `_ConfigBody.cshtml`, `minify-TinTuc.css` chưa lên. **Không có
lỗi nào báo** — chỉ là hiển thị sai.

Nguyên nhân sâu xa: lần đó lọc thay đổi bằng cách so hash **chỉ trong `bin/*.dll`**.
Đó chính là lý do `-DiffServer` ra đời — nó quét toàn bộ cây, không giới hạn
thư mục nào.

### mtime của thư mục không đáng tin

Checkout lại source làm mọi thư mục mang ngày hôm nay, trong khi file bên trong
giữ ngày cũ. Lấy mốc từ mtime thư mục publish sẽ **bỏ sót** file sửa giữa hai
mốc. `New-PublishFolder.ps1` vì vậy lấy mốc từ **file mới nhất bên trong** folder
publish trước đó.

### Kiểm tra file config trước khi đẩy

`AppSettings.config` và `language.xml` có thể chứa cấu hình riêng của server.
Trước khi deploy, luôn `diff` với bản trên FTP. Lần 27/08 cả hai chỉ **thêm 4
dòng mới** (giới hạn tệp đính kèm + nhãn đa ngôn ngữ) nên an toàn — nhưng phải
xem mới biết.

### Xác minh bằng nội dung, không bằng HTTP 200

Trang trả 200 vẫn có thể sai. Nên kiểm:
- kích thước trang so với production
- `grep` lỗi .NET: `Server Error`, `Runtime Error`, `Nullable`, `Có lỗi xảy ra`
- dấu hiệu tính năng cụ thể (vd `input type="file"` cho form đính kèm)
- log ứng dụng: `Logs/yyyy-MM-dd_LogsFile.log` trên FTP

---

## 7. Vấn đề đã biết, **chưa** xử lý

### a) Cấu hình Debug của solution hỏng

Trong `TayNhaTrang.sln`, cấu hình Debug chỉ có **2/46** project mang dòng
`Debug|Any CPU.Build.0`; 44 project còn lại chỉ có `ActiveCfg` nên **bị bỏ qua
khi build Debug**. Release thì đủ 46/46.

Hậu quả: build Debug tuôn ra **5.664 lỗi CS0246 giả** ("không tìm thấy
TSFramework"), che mất lỗi thật.

→ **Luôn build `-p:Configuration=Release`.** Muốn sửa gốc thì bổ sung 44 dòng
`Build.0` cho Debug, nhưng đó là file dùng chung cả team nên cần hỏi trước.

### b) `/rss` lỗi 500 trên site demo

```
Access to the path 'cai-cach-hanh-chinh.xml' is denied.
   at RSSController.Index() ... line 46
```

`RSSController` xoá rồi tạo lại file trong `Contents/Rss/`, nhưng ACL thư mục
thiếu `IIS_IUSRS` (chỉ có `BUILTIN\Users`). Lỗi **môi trường, không phải code** —
production vẫn chạy tốt. Sửa: cấp quyền Modify cho `IIS_IUSRS`.

### c) `Execution of the child request failed` trên production

94 lần trong log ngày 26/08, tại
`Views/Shared/_Main.cshtml:67` → `Html.RenderAction("Controls", "Control")`.

Dòng này nằm trong `if (isAuthenticated)` nên **chỉ ảnh hưởng người đã đăng
nhập**. Đã kiểm chứng: gọi trang ẩn danh không sinh thêm lỗi. Có từ trước, chưa
truy nguyên nhân gốc.

### d) 111 object hỏng sẵn trong database

`innokhanhhoa.cenit.vn` có 111 stored procedure/function tham chiếu bảng đã bị
xoá. SQL Server cho tạo procedure như vậy (deferred name resolution) nhưng
**inline table-valued function thì không** — nên khi copy database, 3 object sau
không tạo được:

- `vUnit` (view) → thiếu `dbo.Unit`
- `GetUsersByPropertyName` (function) → thiếu `dbo.vw_Profile`
- `p_Sys_JobRunTime_Save` (proc) → thiếu cột `Sys_Jobs.LastRunDate`

Đã kiểm chứng: **chúng cũng lỗi trên chính database nguồn**. Là code chết còn
sót metadata, không phải lỗi copy.

---

## 8. Việc đã làm trong session này

**Copy database** `innokhanhhoa.cenit.vn` → `taynhatrang.cenit.vn` (cùng server).
Vì login bị khoá trong từng database, phải trung chuyển qua máy local: SMO script
schema/programmability, BCP native format cho data. Kết quả 74/74 bảng,
124.200/124.200 dòng, checksum khớp trên mọi bảng đã kiểm.

**Sửa lỗi build HtmlSanitizer.** `packages.config` khai `HtmlSanitizer 4.0.217`,
package có sẵn trên đĩa, nhưng `.csproj` **thiếu `<Reference>`** → `using Ganss.XSS;`
không resolve được. Thêm 2 reference (`HtmlSanitizer` + `AngleSharp`) vào
`CenIT.CMS.WebApp.csproj`. Không sửa dòng code C# nào.

**Sửa lỗi 500 trang chủ.** `BannerController.Index()` gọi `.Value` trên `int?`
mà không kiểm tra null ở nhánh `else`:

```csharp
// TRƯỚC — đổ khi control chưa cấu hình
: currentConfigBanner.BannerId.Value;
// SAU — biến đích vốn là int?, dòng dưới đã có ?? 0
: currentConfigBanner.BannerId;
```

Ba control tương tự (`SildeControl`, `SurveyControl`, `ThongBaoControl`) đã kiểm
tra null đúng, chỉ `BannerControl` thiếu.

**Viết 2 skill** `deploy_taynhatrang` và `svn_taynhatrang`.

**Deploy nhiều đợt**, lần cuối 27/08: 49 file (41 DLL + tính năng đính kèm tệp
cho form Liên hệ). Xác minh `-DiffServer`: 4.094/4.094 khớp.

---

## 9. Quy trình chuẩn cho lần sau

```powershell
# 1. Build (LUÔN Release — xem mục 7a)
$msb = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
& $msb 'd:\DuAnVNPT\CMS_TayNhaTrang\trunk\source\CenIT.CMS.Solution\TayNhaTrang.sln' `
       /t:Build /p:Configuration=Release /v:minimal /nologo

# 2. Gom file thay đổi so với server
New-PublishFolder.ps1 -DiffServer

# 3. Xem lại danh sách, diff file config nếu có

# 4. Đẩy
Deploy-TayNhaTrang.ps1 -WhatIf
Deploy-TayNhaTrang.ps1

# 5. Xác minh — phải ra "changed: 0"
New-PublishFolder.ps1 -DiffServer
```

Rồi kiểm tra site bằng nội dung thật (mục 6), và đọc
`ftp://10.57.30.16/Logs/yyyy-MM-dd_LogsFile.log`.

---

## 10. Thông tin kết nối

Nằm sẵn trong tham số mặc định của các script tại `~/.claude/skills/*/scripts/`.
**Đây là hạ tầng nội bộ; không đưa ra ngoài, không commit vào repo công khai.**

| Dịch vụ | Host | User |
|---|---|---|
| FTP | 10.57.30.16 | `taynhatrang` |
| SQL Server | 10.57.30.16 | `taynhatrang.cenit.vn` |
| SVN | svn.cenit.vn | (thông tin đăng nhập của bạn) |
