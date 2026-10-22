# TÀI LIỆU HƯỚNG DẪN SỬ DỤNG VÀ PHÁT TRIỂN HỆ THỐNG MODULE & VIEW TEMPLATE (GIAI ĐOẠN 3 - P3)

> **Dự án:** Nâng cấp Nền tảng Core Portal Website (`CenIT.CMS.Solution` — DotNetNuke Pattern)  
> **Phiên bản:** 2.0 (Phase 3 - Module & ViewTemplate System)  
> **Mã tài liệu:** `HDSD-06-P3`  
> **Ngày ban hành:** 22/10/2026  

---

## 1. TỔNG QUAN KIẾN TRÚC MODULE & VIEW TEMPLATE THEO MÔ HÌNH DNN

Trong kiến trúc Portal truyền thống (trước nâng cấp), mỗi kiểu hiển thị tin bài hoặc banner được viết thành một Control/Module riêng rẽ độc lập (ví dụ: `TinNoiBatControl`, `TinXemNhieuControl`, `NewByCatControl`, `BannerAutoSlideControl`, `BannerCarouselControl`...). Hậu quả là:
- Sinh ra hơn 35 control phân mảnh, trùng lặp code nghiệp vụ, khó bảo trì.
- Mỗi control lưu cấu hình tạm bợ qua ASP.NET Session (`Session["..."]`), khiến trang web bị lỗi khi triển khai cụm cân bằng tải (Web Farm / Cluster) hoặc khi Session hết hạn.
- Xung đột đường dẫn định tuyến (Routing Conflict) giữa các `ControlsAreaRegistration`.

**Giải pháp chuẩn hóa trong Giai đoạn 3 (P3):**
Toàn bộ hệ thống được hợp nhất thành **7 Module nghiệp vụ cốt lõi** kế thừa `BaseControlController<TConfigModel>`, hỗ trợ chuyển đổi linh hoạt qua cơ chế **`ViewTemplate`**:

```
                                  [ Sys_Pages / Dynamic Page Router ]
                                                   │
                                        [_Pane.cshtml / Containers]
                                                   │
                 ┌─────────────────────────────────┴─────────────────────────────────┐
                 │                                                                   │
       [BaseControlController<T>]                                             [ViewTemplate System]
     - LoadConfig: Deserialize JSON                                      - Switch layout tại runtime
     - SaveControlConfig: JSON + Revision                                - 100% tái sử dụng business logic
     - TypeNameHandling.None (SEC-08)                                    - Tránh duplicate module code
                 │                                                                   │
  ┌──────────────┼──────────────┬──────────────┬──────────────┬──────────────┬───────┴──────┐
  │              │              │              │              │              │              │
ArticleList  Notification  ArticleView   BannerModule   MediaGallery  DocumentModule  WorkSchedule
(7 Templates) (3 Templates) (3 Auto Modes) (4 Templates) (2 Templates) (3 Templates) (2 Templates)
```

---

## 2. DANH MỤC 7 MODULE CỐT LÕI VÀ BẢNG MẪU HIỂN THỊ (VIEW TEMPLATE)

### 2.1. Module `ArticleList` (`ArticleListControl`) - Tin tức & Bài viết
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.ArticleListController`
- **Model cấu hình:** `ArticleListConfigModel` (chứa `Title`, `CategoryIds`, `PageSize`, `ViewTemplate`, `OrderBy`, `ShowDate`, `ShowSummary`, `ShowThumb`)
- **Danh sách 7 ViewTemplate hỗ trợ:**
  1. `FeaturedLeftListRight`: 1 tin tiêu điểm nổi bật cột trái (ảnh lớn + tóm tắt), cột phải là danh sách tin cuộn.
  2. `FeaturedTopListBottom`: 1 tin tiêu điểm trên cùng, phía dưới chia 2-3 cột tin bài kèm ảnh nhỏ.
  3. `GridCards`: Lưới thẻ tin dạng Card hiện đại (2-3 cột responsive), phù hợp các trang chuyên đề.
  4. `HorizontalSlide`: Thanh trượt tin tức ngang (OwlCarousel / Swiper style) cho khối tin ảnh.
  5. `MultiCatTabs`: Tab đa chuyên mục chuyển tab động không tải lại trang.
  6. `MarqueeTicker`: Dải tin tức chữ chạy dạng Breaking News ở đầu trang.
  7. `SimpleList`: Danh sách tiêu đề tinh gọn dạng bullet points, phù hợp cột phụ (Sidebar).

### 2.2. Module `Notification` (`NotificationControl`) - Thông báo chỉ đạo
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.NotificationController`
- **Model cấu hình:** `NotificationConfigModel`
- **Danh sách 3 ViewTemplate hỗ trợ:**
  1. `StandardList`: Danh sách thông báo dạng timeline, icon chuông đỏ, có ngày ban hành nổi bật.
  2. `AutoSlide`: Khối thông báo tự động trượt dọc (Vertical ticker).
  3. `MarqueeTicker`: Dải thông báo khẩn cấp chạy ngang toàn màn hình.

### 2.3. Module `ArticleView` (`ArticleViewControl`) - Xem chi tiết & Điều hướng nội dung
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.ArticleViewController`
- **Model hiển thị:** `ArticleViewModel`
- **Cơ chế tự động phát hiện 3 chế độ (Smart Mode Detection):**
  1. **Detail Mode:** Khi URL có `slug` hoặc `id` tin bài -> Hiển thị chi tiết nội dung, ngày đăng, tác giả/nguồn, tóm tắt và danh sách tin bài liên quan cùng chuyên mục.
  2. **Category Mode:** Khi URL có tham số `cate` -> Hiển thị tiêu đề chuyên mục và danh sách tin bài phân trang của chuyên mục đó.
  3. **Search Mode:** Khi URL có `q` hoặc `keyword` -> Hiển thị kết quả tra cứu bài viết theo từ khóa và thẻ tag.

### 2.4. Module `BannerModule` (`BannerModuleControl`) - Banner & Liên kết ngoài
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.BannerModuleController`
- **Model cấu hình:** `BannerModuleConfigModel`
- **Danh sách 4 ViewTemplate hỗ trợ:**
  1. `Single`: Banner đơn tĩnh (Static Hero Image).
  2. `AutoSlide`: Banner trượt tự động chuyển cảnh Fade/Slide mượt mà.
  3. `Carousel`: Băng chuyền logo các cơ quan ban ngành đối tác.
  4. `TableGrid`: Lưới ma trận banner dạng 2 cột / 3 cột.

### 2.5. Module `MediaGallery` (`MediaGalleryControl`) - Thư viện Media
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.MediaGalleryController`
- **Model cấu hình:** `MediaGalleryConfigModel`
- **Danh sách 2 ViewTemplate hỗ trợ:**
  1. `PhotoGrid`: Lưới album hình ảnh đa phương tiện, hiệu ứng zoom lightbox.
  2. `VideoPlayer`: Khối video tiêu điểm phát trực tiếp kèm danh sách phát bên cạnh.

### 2.6. Module `DocumentModule` (`DocumentModuleControl`) - Văn bản chỉ đạo điều hành
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.DocumentModuleController`
- **Model cấu hình:** `DocumentModuleConfigModel`
- **Danh sách 3 ViewTemplate hỗ trợ:**
  1. `NewestList`: Bảng danh sách văn bản mới ban hành gồm Số ký hiệu, Ngày phát hành, Trích yếu và nút Tải về.
  2. `TabsByOrg`: Phân loại văn bản theo từng tab cơ quan / loại văn bản.
  3. `SearchFilter`: Khối tra cứu nhanh văn bản gồm ô nhập từ khóa, lọc theo loại văn bản và nút tìm kiếm.

### 2.7. Module `WorkSchedule` (`WorkScheduleControl`) - Lịch công tác lãnh đạo
- **Controller:** `CenIT.CMS.WebApp.Areas.Controls.Controllers.WorkScheduleController`
- **Model cấu hình:** `WorkScheduleConfigModel`
- **Danh sách 2 ViewTemplate hỗ trợ:**
  1. `TodayWidget`: Widget hiển thị tóm tắt lịch công tác tuần hiện tại trên trang chủ, kèm nút xem/tải file lịch chi tiết.
  2. `WeeklyTable`: Bảng tra cứu lịch công tác các tuần trong năm có phân trang và tải tệp đính kèm.

---

## 3. CƠ CHẾ SERIALIZE CẤU HÌNH TRỰC TIẾP (NO-SESSION JSON CONFIG)

Mỗi module kế thừa `BaseControlController<TConfigModel>` để giao tiếp với CSDL mà không phụ thuộc vào `Session`:
```csharp
// Đọc cấu hình từ Cache / Database:
TConfigModel config = LoadConfig(controlId);

// Lưu cấu hình trực tiếp dạng JSON và tạo Snapshot Revision phục vụ Audit:
bool success = SaveControlConfig(controlId, model, User.Identity.Name, out errorMessage);
```
- Dữ liệu cấu hình được lưu vào cột `ConfigControl` (NVARCHAR(MAX)) trong bảng `Sys_ControlConfigs`.
- Đồng thời ghi nhận một bản ghi sao lưu vào `Sys_ControlConfigRevisions` (Lịch sử chỉnh sửa, phục vụ Rollback nếu cần).
- Sử dụng cấu hình `TypeNameHandling.None` để ngăn ngừa triệt để lỗ hổng JSON Insecure Deserialization (ATTT SEC-08).

---

## 4. GIẢI PHÁP ĐỊNH TUYẾN ƯU TIÊN CAO NHẤT (HIGH-PRIORITY UNIFIED CONTROLS ROUTE)

Nhằm ngăn chặn xung đột giữa các `ControlsAreaRegistration` của các control cũ và hệ thống module mới, `RouteConfig.cs` chèn định tuyến thống nhất lên **vị trí đầu tiên (Index 0, 1)** trong `RouteTable.Routes`:

```csharp
var unifiedCultureRoute = new Route(
    "{culture}/Controls/{controller}/{action}/{id}",
    new RouteValueDictionary(new { action = "Index", id = UrlParameter.Optional }),
    new RouteValueDictionary(new { culture = @"vi-vn|en-us" }),
    new RouteValueDictionary(),
    new MvcRouteHandler()
);
unifiedCultureRoute.DataTokens = new RouteValueDictionary();
unifiedCultureRoute.DataTokens["area"] = "Controls";
unifiedCultureRoute.DataTokens["Namespaces"] = new[] { 
    "CenIT.CMS.WebApp.Areas.Controls.Controllers", 
    "CenIT.CMS.Controls.Controllers" 
};
unifiedCultureRoute.DataTokens["UseNamespaceFallback"] = true;

routes.Insert(0, unifiedCultureRoute);
```

Hệ thống tự động kích hoạt `UseNamespaceFallback = true`, cho phép ASP.NET MVC ưu tiên tìm Controller trong `CenIT.CMS.WebApp.Areas.Controls.Controllers`, sau đó mới fallback về các assembly legacy, đảm bảo tính tương thích ngược 100%.

---

## 5. CHUẨN AN TOÀN THÔNG TIN (ATTT) CHO HỆ THỐNG MODULE

1. **Kiểm soát truy cập (Authentication & Authorization):**
   - Mọi action `Index` (hiển thị giao diện công khai) đều được đánh dấu `[AllowAnonymous]` để người dân truy cập nhanh chóng không bị chặn.
   - Mọi action `Config` (mở modal cấu hình) và `SaveConfig` (lưu thiết lập) bắt buộc có quyền `User.IsEditor`, `[ActionType(Type = EnumActionType.Edit)]` và `[AjaxOnly]`.
2. **Chống giả mạo yêu cầu (Anti-CSRF):**
   - Tất cả Form cấu hình đều chứa `@Html.AntiForgeryToken()`.
   - Action `SaveConfig` bắt buộc có attribute `[ValidateAntiForgeryToken]`.
3. **Chống tấn công chèn mã (Anti-XSS):**
   - Razor view tự động mã hóa HTML cho tất cả các trường dữ liệu người dùng (`@item.Headline`, `@doc.TieuDe`, `@item.Description`).
   - Chỉ dùng `@Html.Raw` đối với trường nội dung bài viết đã qua bộ lọc kiểm duyệt của CMS (`@Html.Raw(article.Content)`).
4. **Chống Path Traversal (LFI):**
   - Thuật toán resolve view template chỉ chấp nhận các tên mẫu nằm trong danh sách định trước hoặc fallback an toàn về mẫu mặc định.
