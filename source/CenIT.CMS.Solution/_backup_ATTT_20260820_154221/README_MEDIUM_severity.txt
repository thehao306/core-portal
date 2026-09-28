[ATTT] CAC LOI MUC TRUNG BINH

#22 debug=true -> false: DA LAM (Web.config). Khong lo thong tin chi tiet khi loi, bat lai timeout.

#20 Log lo du lieu nhay cam: DA LAM (mot phan):
    - ModLogHelper: them RedactSensitive() che token/password/otp/key/secret trong Query/URL/RawURL
      truoc khi ghi Sys_ModLog. Test regex: token=***REDACTED*** OK.
    - Thu muc Logs: da kiem tra -> truy cap web tra 404 (khong lo qua HTTP). Khong di chuyen (tranh rui ro doi SysLogController).

#23 Audit thieu: DA LAM (doi mat khau):
    - SP moi p_Sys_User_AuditAction ghi Sys_UserLogs (ActionType='CHANGE PASSWORD'), KHONG ghi hash/salt.
    - SysUserBiz.ChangePassword goi audit sau khi doi thanh cong -> khoi phuc audit trail (bi mat khi #6 chuyen sang UpdatePasswordHash).
    - Login/logout van audit qua SaveLogin (co san). Reset mat khau van audit qua p_Sys_User_ResetPassword (co san).
    - Test: ghi 1 dong audit OK, khong ghi hash.

#18 Huy phien server khi doi mat khau: BO (chu dau tu chap nhan rui ro).
    - Lam dung can security-stamp kiem tra DB moi request (danh doi hieu nang lon cho 1 Medium).
    - Exploit can cookie da bi danh cap - da giam nho HttpOnly/Secure (#12).

#19 Tai tao Session ID sau login: BO (gia tri thap).
    - Da co tai tao session ID o Login GET (mitigate co ban); auth dua vao Forms ticket (moi tao khi login).

#24 Ep HTTPS: N/A cho moi truong demo (chay HTTP).

#21 Token reset qua Query String: DA GIAM (o #2/#4 da bat buoc validate token 1-lan).

#17 CSRF (ValidateAntiForgeryToken): CHUA BAT - CAN TEST THU CONG.
    - Co che an toan: form da phat hanh @Html.AntiForgeryToken() + submit qua ajaxForm (serialize ca token).
    - NHUNG khong the verify qua script (captcha + cookieless + partial load) -> KHONG dam bao login khong bi khoa.
    - DE XUAT: bat [ValidateAntiForgeryToken] tren Login POST roi TEST DANG NHAP THU CONG qua trinh duyet.
      Neu dang nhap OK -> giu. Neu loi -> token chua duoc gui, can sua JS.
