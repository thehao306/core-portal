[ATTT] CAC LOI MUC CAO da xu ly

#8  Fail-open phan quyen -> fail-closed (CustomAuthenticateAttribute) [da lam khi fix nghiem trong]
#9  Mass-assignment ChangeProfile [da lam khi fix nghiem trong]
#12 Cookie thieu HttpOnly/Secure/SameSite:
    - AppMemberShipProvider.cs: HttpOnly=true, Secure=(request la HTTPS), SameSite=Lax (gan qua header vi 4.5.2 thieu property).
#13 Khong rate-limit/lockout -> BAT khoa tai khoan:
    - SP p_Sys_User_SaveLogin: tang bo dem khi sai, khoa khi >=5 lan.
    - SP moi p_Sys_User_CheckLock: kiem tra khoa + tu mo sau 15 phut.
    - SysUserBiz.Login/LoginViaEmail: chan neu IsLocked truoc khi verify.
    - Test: 9/9 PASS (4 lan chua khoa, lan 5 khoa, dang nhap dung reset, tu mo sau 15p).
#16 CORS/X-Frame-Options sai:
    - Web.config: X-Frame-Options "*" (khong hop le) -> SAMEORIGIN.
    - Bo Access-Control-Allow-Credentials=true (nguy hiem khi di kem Origin=*).

CON LAI (muc Cao, phuc tap/rui ro hon - can ban):
#10 IDOR: khong kiem tra quyen so huu ban ghi (rong khap he thong).
#14 Upload: blacklist thay whitelist, khong magic-byte (nhieu controller).
#15 Thu vien loi thoi co CVE (CKEditor/jQuery/Newtonsoft...) - can nang version, rui ro build.

--- Bo sung dot 2 ---
#11 Mat khau plaintext trong Session -> DA BO:
    - AccountController: khong luu model.Password vao Session nua; thay bang co "1" (da xac thuc buoc 1).
    - AppMemberShipProvider: tach IssueAuthCookie() dung chung; them SignInByUserName() phat hanh cookie
      sau khi OTP dung ma KHONG can mat khau tho.
    - Luong non-OTP van dung Membership.ValidateUser(userName, model.Password) — mat khau tu request hien tai, khong tu Session.
    - Verify: 0 cho luu model.Password vao Session (live code). Cookie OTP dung chung IssueAuthCookie voi luong non-OTP (da chung minh hoat dong).

--- Bo sung dot 3 ---
#14 Upload blacklist/khong magic-byte -> DA XU LY (mot phan):
    - AppController: them helper IsSafeUpload (protected) — whitelist extension tach mang +
      magic-byte khop noi dung + ten tep sach (chong webshell doi ten .jpg).
      LUU Y: de PROTECTED (khong public) vi MVC coi public method co out-param la action -> loi 500.
    - Thay 8 cho check yeu (UploadExtensions.Contains) o 5 controller:
      Banner, ImageManager(2), User(2), QLTBThongBao, VB_VanBan(2).
    - Test unit: 6/6 PASS (PNG/JPG/PDF that hop le; webshell PHP doi ten .png/.jpg BI CHAN).

    CHUA LAM (can lam o tang IIS, KHONG qua web.config file):
    - Chan thuc thi script trong thu muc upload (/Contents/imgs, /Contents/files).
      DA THU them web.config <handlers><clear/> nhung lam CA SITE 500 (cau hinh IIS nay khong chap nhan) -> DA GO.
      => Nen cau hinh o IIS Manager: thu muc upload dat "Handler Mappings" = chi StaticFile,
         hoac tot nhat luu file NGOAI web root / len Object Storage.
    - Con nhieu diem upload khac (Import*, Media, DSVH...) dung pattern _extensionRejects (blacklist);
      chua chuyen sang IsSafeUpload — co the lam tiep neu can.

--- Bo sung dot 4 ---
#10 IDOR -> XU LY THEO QUY TAC NGHIEP VU:
    QUY TAC (chu dau tu xac nhan): tin bai/van ban DUNG CHUNG - moi bien tap vien co quyen
    Edit deu sua duoc moi tin (theo chuc nang + quy trinh duyet). Bang News_News co san
    CreateID/DonVi/Writer nhung KHONG dung de phan tach -> sua/xoa tin bai KHONG phai IDOR (N/A).

    NHUNG IDOR tren DU LIEU CA NHAN thi VAN phai vá (khong ai duoc xem/sua ho so/2FA nguoi khac):
    - ChangeProfile GET: bo qua userName tu client -> chi xem ho so CHINH CHU (truoc do lo ho so + KeyQRcode/2FA nguoi khac).
    - ChangePassword GET: tuong tu -> chinh chu.
    - ChangePassword POST: model.UserName = User.UserName (defense-in-depth).
    (ChangeProfile POST, GeneratorQRCode, ResetPassword/SetPassword da vá o cac dot truoc.)

    KET LUAN: phan "IDOR noi dung dung chung" = N/A theo thiet ke; phan "IDOR du lieu ca nhan" da vá het.

--- Fix bo sung: Logout bi fail-closed ---
Action Logout (AccountController) chi co [HttpGet], thieu [ActionType] -> bi #8 fail-closed chan
("khong co quyen truy cap"). Da them [AllowAnyPermission] (dang xuat cho moi user da dang nhap).
Da quet lai TOAN BO controller ke thua AppController: KHONG con action nao khac bi fail-closed
(ControlController co [AllowAnyPermission] cap class san).

--- FIX 2 BUG phat sinh khi test ---
BUG A (#13 lockout): p_Sys_User_SaveLogin reset LockedDate=GETDATE() moi lan sai KE CA khi da khoa
  -> tai khoan khong bao gio tu mo (cu thu la dem lai 15 phut). FIX: chi dat LockedDate khi VUA khoa
  (IsLocked hien tai=0 -> 1). Da khoa roi thi giu nguyen. Test: PASS.

BUG B (#9 ChangeProfile): fix chong mass-assignment da ghi de model.IsCheckOTP = selfUser.IsCheckOTP
  -> user KHONG the tu bat/tat 2FA cua chinh minh (gia tri form bi bo qua). FIX: IsCheckOTP la cai dat
  bao mat CA NHAN cua user -> GIU gia tri tu form. Van khoa UserId/RoleIDs (thu that su nguy hiem).

--- FIX BUG: "Tao ma moi" (GeneratorQRCode) loi 500 ---
NGUYEN NHAN (bug GOC cua code, khong phai fix bao mat): dong 658 image.Save vao
/Contents/imgs/avatars/{UserId}/qrcode.png nhung thu muc {UserId} chua ton tai (user chua co avatar)
-> System.Drawing.Image.Save nem exception -> 500. (attt.test1 UserId=68, folder /avatars/68 chua co).
FIX: Tao thu muc (Directory.CreateDirectory) truoc khi image.Save neu chua ton tai.
Luu y: #3 (rang buoc id==User.UserName) VAN giu - khong lien quan loi nay.

--- FIX BUG: Bat 2FA (IsCheckOTP) khong luu duoc (bug GOC, khong phai fix bao mat) ---
NGUYEN NHAN: trong _ProfileView.cshtml:
  - IsCheckOTP render bang @Html.HiddenFor (hidden, gia tri co dinh luc render).
  - O tich "Nhan ma OTP" thuc ra la CheckBoxFor(IsFirstLogin) id=myCheck, chi dieu khien an/hien vung QR.
  - KHONG co JS nao dong bo hidden IsCheckOTP theo checkbox -> submit luon gui IsCheckOTP=False cu.
  => Bat 2FA khong bao gio luu; mo lai form dau tich khong giu (vi checkbox lay tu IsFirstLogin).
FIX (chi sua VIEW, khong doi code C#/SP):
  - _Profile.cshtml: them beforeSubmit trong ajaxForm -> dong bo hidden IsCheckOTP theo #myCheck truoc khi gui.
  - _ProfileView.cshtml: document.ready dat checkbox #myCheck theo IsCheckOTP da luu -> mo lai form giu dau tich.
LUU Y: fix #9 (giu model.IsCheckOTP tu form thay vi ghi de) da dung; day la lop bug thu 2 o tang VIEW.

--- FIX BUG 2FA (nguyen nhan THAT, qua debug log) ---
Debug cho thay: Form gui IsCheckOTP=False DU o tich (myCheck/IsFirstLogin=true). Nguyen nhan:
o tich bind vao IsFirstLogin (khong phai IsCheckOTP); IsCheckOTP la HiddenFor gia tri co dinh;
JS beforeSubmit khong dong bo kip (ajaxForm da serialize).
FIX DUT DIEM (chi VIEW):
  - _ProfileView.cshtml: doi @Html.CheckBoxFor(IsFirstLogin) -> CheckBoxFor(IsCheckOTP) (bind truc tiep),
    bo HiddenFor(IsCheckOTP), them HiddenFor(IsFirstLogin) de giu gia tri.
  - MVC tu bind checkbox -> model.IsCheckOTP va tu tich khi mo lai form (render theo model).
  - Da go JS beforeSubmit/otpSaved (khong con can) va debug log.
