[ATTT SEC-AUTH-04] OAuth client secret

PHAT HIEN QUAN TRONG:
  - AudiencesStore + AppJwtFormat (JWT ky bang audience secret) la DEAD CODE:
    KHONG noi nao set OAuthOptions.AccessTokenFormat = new AppJwtFormat(...).
  - Token /auth/token thuc te dung DEFAULT OWIN format (ma hoa bang machineKey/DPAPI),
    KHONG dung audience secret. => secret hardcode it nguy hiem hon bao cao ban dau.
  - client_id KHONG duoc kiem tra trong grant (ValidateClientAuthentication chi Validated()).

DA SUA (van hop ly du la dead code, de tranh gia tri mau lot vao neu sau nay kich hoat JWT):
  - AudiencesStore.cs: DefaultClientId/Secret doc tu appSettings (OAuthClientId/OAuthClientSecret);
    fallback = gia tri NGAU NHIEN moi (khong con la gia tri mau tutorial cong khai).
  - AppSettings.config: them OAuthClientId + OAuthClientSecret (gia tri ngau nhien moi).

TEST: /auth/token cap token binh thuong voi client moi (attt.test) -> khong pha luong OAuth.

VIEC CO GIA TRI THUC SU (da lam):
  - Web.config: Persist Security Info=True -> False (mat khau DB khong con doc duoc sau khi mo ket noi).
