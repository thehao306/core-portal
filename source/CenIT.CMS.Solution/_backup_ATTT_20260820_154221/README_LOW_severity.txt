[ATTT] CAC LOI MUC THAP

#25 Diem yeu ma hoa: DA LAM (test 7/7 PASS):
    a) AESEncryptor (dead code): bo salt hardcode {1..8} -> salt NGAU NHIEN moi lan, prepend vao ciphertext;
       nang PBKDF2 1000 -> 100000 vong. Khong con deterministic.
    b) EStringCipher (dung cho token reset): nang DERIVATION_ITERATIONS 1000 -> 100000.
       (Giu KEYSIZE=128 de tuong thich AES; token cu ma hoa 1000 vong se khong giai duoc - ngan han, chap nhan.)
    c) Pbkdf2Crypto.Compare: sua bug Math.Min ("abc"=="abcdef" -> true). Nay bat buoc bang do dai + constant-time.

#28 Cac diem cau hinh nho: DA LAM (mot phan):
    - machineKey: THEM khoa co dinh (validation SHA1, decryption AES) -> ticket + ViewState on dinh qua recycle/web-farm.
      LUU Y: doi machineKey lam session hien tai het hieu luc (user dang nhap lai) - binh thuong.
    - Issuer: doi tu URL mau tutorial 'jwtauthzsrv.azurewebsites.net' -> 'innokhanhhoa.cenit.vn'.
    - AppCheckOTPAuth=false: KHONG doi (quyet dinh nghiep vu - bat 2FA hay khong do chu dau tu).
    - UserCanEditPage (danh sach user hardcode): KHONG doi (nghiep vu - nen chuyen sang he thong vai tro sau).

#26 Chinh sach vong doi mat khau (lich su, het han, ep doi lan dau): CHUA LAM.
    - Can them bang PasswordHistory + cot PasswordChangedAt + logic. Thay doi lon, nen lam rieng co ke hoach.

#27 Xac thuc lai truoc thao tac nhay cam (xoa hang loat, cau hinh...): CHUA LAM.
    - Can them buoc nhap lai mat khau/OTP truoc action nhay cam. Thay doi UX, nen lam rieng.
