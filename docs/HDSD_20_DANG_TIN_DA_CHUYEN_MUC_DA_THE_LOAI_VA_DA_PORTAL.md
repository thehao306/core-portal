# HDSD 20: HƯỚNG DẪN ĐĂNG BÀI VIẾT ĐA CHUYÊN MỤC, ĐA THỂ LOẠI VÀ XUẤT BẢN ĐA CỔNG (MULTI-PORTAL)

![Kiến trúc & Giao diện Đăng bài Đa Chuyên mục - Đa Thể loại - Đa Cổng](images/hdsd_20_multi_category_genre_portal_news.png)

---

## 1. Tổng quan tính năng

Trên hệ thống **Core Portal Website (`CenIT.CMS`)**, một bài viết (`News_News`) hiện hỗ trợ đầy đủ 3 cơ chế liên thông nhiều - nhiều (N-N):

1. **Đa Chuyên mục (`Multi-Category`)**:
   - Một bài viết có thể thuộc **1 hoặc nhiều Chuyên mục** cùng lúc (lưu trong bảng ánh xạ `dbo.News_News_Categories`).
   - Chuyên mục đầu tiên được chọn đóng vai trò **Chuyên mục chính (`CatID`)** để giữ nguyên cấu trúc đường dẫn SEO `/{culture}/tin-bai/{CatID}/{HeadlineKhongDau}-{ID}`.
   - Khi độc giả hoặc BBT lọc bài viết theo bất kỳ chuyên mục phụ nào đã gắn, bài viết đều xuất hiện đầy đủ.

2. **Đa Thể loại (`Multi-Genre`)**:
   - Một bài viết có thể mang **1 hoặc nhiều Thể loại tin bài** (ví dụ: vừa là *Tin tổng hợp*, vừa có *Ảnh thời sự* hoặc *Infographic*, lưu trong bảng ánh xạ `dbo.News_News_TheLoais`).
   - Thể loại đầu tiên được chọn đồng bộ vào cột `TheLoai_ID` để tính nhuận bút và tương thích ngược.

3. **Xuất bản liên thông Đa Cổng (`Multi-Portal Publishing`)**:
   - Một bài viết có thể xuất bản chỉ trên Portal hiện tại, chọn cụ thể một số Portal thành phần, hoặc phát hành lên toàn bộ các Portal trong hệ thống (lưu trong bảng ánh xạ `dbo.News_News_Portals`).

---

## 2. Chỗ nào để biết và cấu hình bài viết đăng cho nhiều Portal, nhiều Chuyên mục, nhiều Thể loại?

Hệ thống cung cấp **3 vị trí trực quan** trên giao diện Quản trị (`/BackEnd`) để Biên tập viên và Tổng biên tập nhận biết cũng như cấu hình:

### Vị trí 1: Trong Form Thêm mới / Chỉnh sửa Tin bài (`/BackEnd/DetailNews/{CatID}/{ID}`)
- **File giao diện**: `Areas/BackEnd/Views/DetailNews/_TinBai.cshtml`
- **Cách thao tác**:
  1. **Ô Chuyên mục (`Đa chuyên mục`)**: Sử dụng ô Select2 Multi-select `#SelectedCatIds` để chọn 1 hoặc nhiều chuyên mục xuất bản.
  2. **Ô Thể loại (`Đa thể loại`)**: Sử dụng ô Select2 Multi-select `#SelectedTheLoaiIds` để gắn 1 hoặc nhiều thể loại cho bài viết.
  3. **Khung "Xuất bản Đa Cổng (`Multi-Portal Publishing`)"**: Nằm ngay bên dưới mục *Tập tin đính kèm* trong tab *Thông tin cơ bản*. Tại đây, Biên tập viên chọn 1 trong 3 chế độ:
     - **Chỉ cổng hiện tại (`ScopeMode = 0`)**: Bài viết chỉ hiển thị trên Portal đang đăng nhập.
     - **Chọn cổng xuất bản (`ScopeMode = 1`)**: Tích chọn từng Portal muốn đăng (ví dụ: *Portal Tỉnh (#0)*, *Cổng Sở KH&CN (#1)*, *Cổng UBND Phường Trung Tâm (#2)*).
     - **Tất cả các cổng (`ScopeMode = 2`)**: Xuất bản đồng loạt lên mọi Portal đang hoạt động.
  4. Khi nhấn nút **Lưu bài viết (`#btnSaveNews`)**, hệ thống tự động lưu đồng thời cả Đa chuyên mục, Đa thể loại và Đa cổng qua Stored Procedure `dbo.p_News_SaveMultiMeta`. Ngoài ra, nếu đang sửa bài viết đã có `ID > 0`, người dùng có thể bấm nút **"Lưu cấu hình Đa Cổng"** ngay trên widget để cập nhật tức thì qua AJAX.

### Vị trí 2: Trên Bảng Danh sách Quản lý Tin bài (`/BackEnd/ManagerNews`)
- **File giao diện & Script**: `Areas/BackEnd/Views/ManagerNews/Index.cshtml` & `Areas/BackEnd/Views/ManagerNews/ManagerNews.js`
- **Cách nhận biết nhanh**:
  - **Cột `Chuyên mục & Thể loại`**: Hiển thị danh sách các nhãn màu xanh dương (`badge-info`) cho **tất cả các chuyên mục** mà bài viết thuộc về, kèm theo các nhãn màu xám (`badge-secondary`) cho **tất cả các thể loại** của bài viết.
  - **Cột `Portal xuất bản`**: Hiển thị ngay các nhãn màu xanh lá (`badge-success` có biểu tượng quả địa cầu `<i class="fa fa-globe"></i>`) liệt kê tên của **tất cả các Portal** mà bài viết đang được xuất bản (ví dụ: `Portal Tỉnh`, `Cổng Sở KH&CN`, `Cổng UBND Phường Trung Tâm`). Nhờ đó BBT nhìn vào bảng danh sách là biết ngay bài nào đăng ở những cổng nào.

### Vị trí 3: Trong Popup Xem Chi tiết & Duyệt Tin bài (`/BackEnd/ManagerNews/Detail/{ID}`)
- **File giao diện**: `Areas/BackEnd/Views/ManagerNews/_ThongTinCoBan.cshtml`
- **Cách nhận biết & điều chỉnh nhanh khi duyệt bài**:
  - Dòng **Chuyên mục (Đa chuyên mục)**: Hiển thị toàn bộ các badge chuyên mục của bài viết.
  - Dòng **Thể loại (Đa thể loại)**: Hiển thị toàn bộ các badge thể loại của bài viết.
  - Dòng **Portal xuất bản**: Hiển thị toàn bộ các badge Portal đang đăng bài viết.
  - **Khung Widget Xuất bản liên thông Đa Cổng tích hợp sẵn**: Ngay bên dưới phần thông tin chi tiết trong Popup Xem bài viết, Tổng biên tập có thể tích chọn thêm/bớt Portal và bấm nút **"Lưu cấu hình Đa Cổng"** ngay lập tức mà không cần rời khỏi màn hình duyệt bài.

---

## 3. Cấu trúc Cơ sở dữ liệu & Stored Procedures

File script SQL triển khai: `docs/sql/Update_MultiCategory_MultiGenre_MultiPortal_News.sql`

| Đối tượng CSDL | Vai trò kỹ thuật |
| :--- | :--- |
| `dbo.News_News_Categories` | Bảng ánh xạ N-N lưu `(NewsId, CatID, IsPrimary, DisplayOrder)` cho phép 1 bài viết thuộc nhiều chuyên mục. |
| `dbo.News_News_TheLoais` | Bảng ánh xạ N-N lưu `(NewsId, TheLoai_ID, IsPrimary, DisplayOrder)` cho phép 1 bài viết thuộc nhiều thể loại. |
| `dbo.News_News_Portals` | Bảng ánh xạ N-N lưu `(NewsId, PortalId, ApprovalStatus, TargetCatId, IsPrimaryPortal)` cho phép 1 bài viết đăng trên nhiều Portal. |
| `dbo.p_News_SaveMultiMeta` | Stored Procedure trung tâm đồng bộ tự động `@CatIdsCsv`, `@TheLoaiIdsCsv`, `@PortalIdsCsv` và `@ScopeMode` khi lưu bài viết. |
| `dbo.News_NewsByID` | Trả về chi tiết bài viết kèm các cột tổng hợp: `CatName` (tất cả chuyên mục), `CatIDsCsv`, `TheLoai_Name` (tất cả thể loại), `TheLoaiIDsCsv`, `PortalIDsCsv`, `PortalNames` (tất cả Portal). |
| `dbo.News_NewsByCat` | Truy vấn danh sách tin bài có hỗ trợ lọc theo chuyên mục phụ trong `dbo.News_News_Categories` và trả về đầy đủ `CatName`, `TheLoai_Name`, `PortalNames` cho bảng Quản lý tin bài. |

---

## 4. Kiểm thử Tự động & Nghiệm thu ATTT

Chạy script kiểm thử tự động:
```bash
python docs/scripts/verify_multi_cat_genre_portal_news.py
```
Kết quả đạt **12/12 PASS (100%)** bao gồm:
- Kiểm thử HTTP Endpoints (`/Login`, `/MultiPortalPublish/GetPortalsForContent`, `/MultiPortalPublish/Widget`).
- Kiểm thử bảo mật ATTT (chặn POST trái phép thiếu Anti-Forgery Token / chưa đăng nhập trên `/MultiPortalPublish/SaveContentPortals`, lọc Regex chống SQL Injection trên tham số `contentType`).
- Kiểm thử Stored Procedures SQL Server (`dbo.News_NewsByID`, `dbo.p_News_SaveMultiMeta`, và các bảng N-N `News_News_Categories`, `News_News_TheLoais`, `News_News_Portals`).
- Kiểm thử giao diện Responsive trên `_TinBai.cshtml`, `_ThongTinCoBan.cshtml`, `ManagerNews/Index.cshtml` và `ManagerNews.js`.
