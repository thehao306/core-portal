[PERF] TOI UU HIEU NANG (mo hinh lazy-load control)

BOI CANH: website nhanh nho lazy-load cac control lan luot (AJAX RenderModule).
=> Toi uu dung: giam chi phi LAP LAI tren moi request/moi lan lazy-load.

DA LAM (tang toc SERVER-SIDE):
  AppController constructor chay tren MOI request (ke ca moi lan lazy-load 1 control).
  Truoc day no doc + deserialize XML tu dia MOI LAN:
    - ReadControlConfig: doc 37 file XML trong /Configs/Controls -> nay CACHE (HttpRuntime.Cache
      + CacheDependency thu muc -> tu lam moi khi admin sua file). Doc dia 1 lan duy nhat.
    - ReadHeadSlideShowConfig / ReadXmlConfig (template) -> qua helper LoadXmlCached<T> (cache theo file).
    - ReadBannerCssFileFromConfig -> cache ket qua theo file cau hinh.
  => Ket qua: trang chu tu ~30ms xuong ~15ms (curl time_total, warm). Moi lan lazy-load control
     cung khong con doc 37 XML + 3 XML config nua.

DA LAM (config, mot phan - phu thuoc IIS):
  - Web.config: clientCache tang 5 phut -> 7 ngay (CSS/JS/anh it doi, giam tai lai).
  - Web.config: them urlCompression (gzip) doStatic+doDynamic=true.

CHUA HOAT DONG (can cau hinh o IIS SERVER, khong sua duoc qua web.config):
  - NEN GZIP: server IIS nay CHUA cai module Static/Dynamic Content Compression.
    -> HTML 92KB van gui nguyen (nen duoc ~80% xuong ~18KB). CAN admin bat feature nay o IIS.
  - Trang tai 31 JS + 20 CSS = ~51 request tinh. Co the gop bundle (BundleConfig da co san)
    va minify (jquery.js dang ban dev 288KB) -> giam so request. Nen lam khi co the test UI ky.

KHONG DUNG DEN CACHE DB: cac SysXxxCache da dung HttpRuntime.Cache san (DB khong bi hit lai).
