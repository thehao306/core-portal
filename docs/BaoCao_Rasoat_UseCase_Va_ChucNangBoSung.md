# BÁO CÁO RÀ SOÁT USE CASE VÀ XÁC ĐỊNH CÁC CHỨC NĂNG CẦN BỔ SUNG TRÊN HỆ THỐNG CORE PORTAL WEBSITE

> **Tài liệu căn cứ:** `docs/USECASE CTTĐT.docx` (123 Use Cases)
> **Mã nguồn đối chiếu:** Solution `PortalT.sln` (`CenIT.CMS.Solution` — Kiến trúc DNN, 48 projects, 72 bảng CSDL)
> **Ngày thực hiện rà soát:** 22/10/2026
> **Trạng thái:** Hoàn thành rà soát toàn diện 100% (123/123 Use Cases)

---

## 1. TỔNG QUAN KẾT QUẢ RÀ SOÁT (EXECUTIVE SUMMARY)

Qua đối chiếu chi tiết giữa **123 Use Cases** trong tài liệu đặc tả nghiệp vụ `USECASE CTTĐT.docx` với toàn bộ cấu trúc mã nguồn C#, kiến trúc bộ Core DNN, hệ thống Controllers/Views và 72 bảng CSDL SQL Server hiện tại, kết quả phân loại đạt được như sau:

| STT | Phân Loại Trạng Thái | Số Lượng Use Case | Tỷ Lệ (%) | Đánh Giá Tình Trạng Kỹ Thuật |
|:---:|:---|:---:|:---:|:---|
| 1 | **Đã có sẵn trong Source** | **52** | **42.3%** | Đã triển khai đầy đủ C#, View, Proc SQL và vận hành ổn định trong Core DNN. |
| 2 | **Đã có nền tảng (Cần nâng cấp / Hoàn thiện)** | **16** | **13.0%** | Đã có bảng hoặc chức năng nền tảng cơ bản, cần bổ sung workflow, UI trực quan hoặc các logic con còn thiếu. |
| 3 | **Chưa có trong Source (Cần bổ sung mới)** | **55** | **44.7%** | Cần thiết kế CSDL mới, xây dựng Backend C#, tạo Control/View hiển thị và áp dụng kiểm thử ATTT theo đúng Quy trình 8 bước. |
| | **TỔNG CỘNG** | **123** | **100%** | | 

### Biểu đồ ma trận phân bổ theo 8 nhóm chức năng:

| Nhóm Chức Năng | Tổng Số UC | Đã Có Sẵn | Cần Nâng Cấp | Cần Bổ Sung Mới |
|:---|:---:|:---:|:---:|:---:|
| Nhóm chức năng quản trị trang thành phần | 3 | 3 | 0 | **0** |
| Nhóm chức năng quản trị, cấu hình | 6 | 3 | 2 | **1** |
| Nhóm chức năng hệ thống | 6 | 3 | 2 | **1** |
| Nhóm chức năng quản trị tin tức | 16 | 5 | 5 | **6** |
| Nhóm chức năng quản trị tiện ích | 14 | 5 | 1 | **8** |
| Nhóm chức năng quản trị lịch công tác | 4 | 2 | 1 | **1** |
| Nhóm chức năng quản trị chuyên ngành chính quyền | 8 | 0 | 0 | **8** |
| Nhóm chức năng quản trị văn bản | 11 | 4 | 1 | **6** |
| Nhóm chức năng cung cấp thông tin | 55 | 27 | 4 | **24** |

![Sơ đồ ma trận rà soát 123 Use Case](images/ma_tran_ra_soat_123_usecase.png)

---

## 2. BẢNG ĐỐI CHIẾU CHI TIẾT 123 USE CASE VỚI BỘ SOURCE HIỆN TẠI

### Nhóm chức năng quản trị trang thành phần (3 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 1** | Quản trị trang thành phần | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có Sys_Portals, Sys_PortalAliases, PortalPageController, cấu hình tên miền đa cổng. |
| **UC 2** | Tùy biến và cá nhân hóa | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có Visual Page Builder (P2), Skin Layouts, Containers, kéo thả sắp xếp modules. |
| **UC 3** | Phân quyền người sử dụng | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có RBAC 5 tầng (P1): Sys_PagePermissions, Sys_ControlPermissions, Sys_CategoryPermissions, Sys_Permissions. |

### Nhóm chức năng quản trị, cấu hình (6 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 4** | Quản trị danh sách người dùng | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có UserController, Sys_Users, Sys_UserRoles, phân trang, lọc tìm kiếm, đổi mật khẩu. |
| **UC 5** | Quản trị cấu hình thông tin website | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SysConfigController, Sys_Configs, cấu hình ngôn ngữ Sys_Language, mã tracking. |
| **UC 6** | Quản trị Eventlog - Nhật ký theo dõi sự kiện | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SysLogController, ModLogController, Sys_SecurityAuditLogs, Sys_UserLogs. |
| **UC 7** | Quản trị cấu hình biểu mẫu thông tin | Cán bộ quản trị hệ thống | ⚠️ Cần nâng cấp | Đã có TU_Module_HTML, GopYNhanh nhưng chưa có module Form Builder động cho phép quản trị tự kéo thả tạo form nhập liệu tùy ý. |
| **UC 8** | Thiết lập cấu hình tích hợp AI | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có bảng và controller cấu hình tham số API/Model AI (TTS, OCR bóc tách, LLM API keys). |
| **UC 9** | Thiết lập Crawl RSS Feed 2.0 | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có TB_QuanLyRSSController và RSS_Module nhưng chưa có luồng Crawl RSS tự động lập lịch định kỳ và workflow duyệt bài crawl. |

### Nhóm chức năng hệ thống (6 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 10** | Quản trị danh sách module | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có ModulesController, Sys_Modules, đăng ký và quản trị tham số các module. |
| **UC 11** | Quản trị khung giao diện | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có AppPanelController, AppLayoutController, ConfigSkinController, quản lý Panel/Layout/Theme. |
| **UC 12** | Tùy chỉnh mẫu giao diện | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có ConfigSkinController hỗ trợ sửa file CSS theme trực tuyến, upload asset. |
| **UC 13** | Quản trị danh mục dùng chung | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có danh mục chuyên mục/văn bản nhưng chưa có module Danh mục dùng chung tập trung và API đồng bộ danh mục. |
| **UC 14** | Quản trị đặc tả dữ liệu | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có các trường SEO (MetaTitle, MetaKeywords, MetaDescription) trong Sys_Pages/News_News nhưng chưa có giao diện quản trị đặc tả dữ liệu có cấu trúc Schema.org/OpenGraph riêng biệt. |
| **UC 15** | Quản trị phòng ban, đơn vị | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ quản trị danh mục Phòng ban, đơn vị trực thuộc cổng (Hiện mới có LCT_LanhDao phục vụ lịch công tác). |

### Nhóm chức năng quản trị tin tức (16 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 16** | Quản trị chuyên mục tin | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có TB_QuanLyChuyenMucController, News_Category, phân cấp cha-con đa tầng. |
| **UC 17** | Quản trị banner/footer | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có BannerController, TU_Banner, quản lý Banner đầu trang, Banner chân trang Footer. |
| **UC 18** | Quản trị thông tin phản hồi bài viết | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có News_Comment, duyệt hoặc xóa bình luận phản hồi bài viết. |
| **UC 19** | Quản trị tin tức | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có ManagerNewsController, News_News, Duyệt bài, Xuất bản. Tuy nhiên thiếu: Ký số Token, Tích hợp AI tạo audio đọc bài viết, và lịch sử xem diff phiên bản. |
| **UC 20** | Quản trị mẫu bài viết tạp chí | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị mẫu bài viết tạp chí (Magazine / E-Magazine templates). |
| **UC 21** | Quản trị bài viết dạng tạp chí | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị bài viết dạng tạp chí (Long-form / Mega-story content editor). |
| **UC 22** | Quản trị tin, bài theo quy trình | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có phân quyền chuyên mục 3 vai trò và 5 chốt chặn máy trạng thái P1, nhưng chưa có giao diện trực quan kéo thả người dùng vào từng bước quy trình. |
| **UC 23** | Quản trị tin từ cổng thành viên | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có cơ chế nạp/chia sẻ và tự động kéo tin bài từ các cổng thành viên về cổng chính. |
| **UC 24** | Báo cáo tin bài | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có ExportNewsController xuất Excel, nhưng chưa có màn hình Báo cáo tin bài trực quan và xuất PDF. |
| **UC 25** | Thống kê bài viết cổng thành viên | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có màn hình Báo cáo thống kê tình trạng nhập tin bài của toàn bộ mạng lưới cổng thành viên. |
| **UC 26** | Quản trị liên hệ | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có ContactController, MessageController, xem/xóa thư liên hệ và gửi mail phản hồi. |
| **UC 27** | Quản trị liên kết website | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có ManagerMenuLinkController, TU_Menu_Link, quản lý danh sách liên kết website. |
| **UC 28** | Quản trị mức định khoán | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có bảng và controller Quản trị mức định khoán tính nhuận bút. |
| **UC 29** | Quản trị danh mục loại bài viết | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có TheLoaiTinBaiController, TU_TheLoaiTinBai nhưng chưa có thiết lập hệ số tính điểm/nhuận bút. |
| **UC 30** | Quản trị danh mục loại hình ảnh | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có danh mục loại hình ảnh (ảnh chụp, ảnh minh họa, phóng sự ảnh) gắn với bảng tính nhuận bút. |
| **UC 31** | Bảng tổng hợp nhuận bút | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có TK_NhuanButController nhưng mới có tính năng thống kê cơ bản, chưa có quy trình gửi duyệt nhuận bút, phê duyệt nhiều cấp và trích xuất phiếu chi. |

### Nhóm chức năng quản trị tiện ích (14 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 32** | Quản trị danh sách hình ảnh | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có ImageManagerController, MediaAlbumController, Media_Picture, phân album ảnh. |
| **UC 33** | Quản trị danh sách video/youtube | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có ManagerVideoController, Media_Video, hỗ trợ upload MP4 và mã nhúng Youtube. |
| **UC 34** | Quản trị danh sách audio | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị thư viện Audio (file âm thanh podcast, bản tin phát thanh số). |
| **UC 35** | Quản trị bình chọn | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có SurveysController, SurveyOptions, tạo cuộc bình chọn, câu hỏi, đáp án. |
| **UC 36** | Quản trị quảng cáo | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có BannerController (loại Banner/Quảng cáo), vị trí và liên kết quảng cáo. |
| **UC 37** | Quản trị khảo sát, thu thập ý kiến | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có bảng Surveys, SurveyResults nhưng chưa có phân loại tài khoản/loại đơn vị tham gia khảo sát và xuất báo cáo kết quả tổng hợp. |
| **UC 38** | Quản trị hỏi đáp | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có QuestionsController, QuestionCateController, QA_Questions, phân câu hỏi, trả lời và xuất bản hỏi đáp. |
| **UC 39** | Quản trị danh bạ điện tử (Sơ đồ tổ chức) | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị Danh bạ điện tử (Cây sơ đồ tổ chức, chức vụ, cán bộ, thông tin liên lạc, chia sẻ dữ liệu nhân sự). |
| **UC 40** | Quản trị liên kết khách hàng, đối tác | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị đối tác, khách hàng (Logo, hồ sơ năng lực, chứng nhận). |
| **UC 41** | Nhắn tin SMS (Tích hợp SMS Brandname) | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Tích hợp SMS Brandname (Gửi tin nhắn biến động, danh bạ phòng ban, lịch sử SMS). |
| **UC 42** | Quản trị chủ đề thông tin đối thoại | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị chủ đề thông tin đối thoại trực tuyến. |
| **UC 43** | Quản trị thông tin khách mời đối thoại | Actions/Requirements: | ❌ Cần bổ sung mới | Chưa có Quản trị thông tin khách mời giao lưu đối thoại. |
| **UC 44** | Quản trị câu hỏi đối thoại | Actions/Requirements: | ❌ Cần bổ sung mới | Chưa có Quản trị câu hỏi đối thoại của người dân và biên tập nội dung trả lời đối thoại. |
| **UC 45** | Quản trị sự kiện nổi bật | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị phân hệ Dòng sự kiện nổi bật (Event Timeline gom nhóm bài viết theo sự kiện). |

### Nhóm chức năng quản trị lịch công tác (4 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 46** | Quản trị lịch công tác tuần | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có LCT_QuanLyLichController, phân loại lịch tuần, hiển thị theo tuần. |
| **UC 47** | Quản trị lịch công tác phòng | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có LCT_QuanLyLich nhưng chưa tách riêng luồng lịch công tác phòng ban độc lập. |
| **UC 48** | Quản trị lịch công tác lãnh đạo | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có LCT_QuanLyLanhDaoController và LCT_QuanLyLich, phân lịch lãnh đạo đơn vị. |
| **UC 49** | Quản trị lịch tiếp công dân | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ chuyên biệt Quản trị Lịch tiếp công dân (quy định cán bộ tiếp, phòng tiếp, nội dung vụ việc tiếp dân). |

### Nhóm chức năng quản trị chuyên ngành chính quyền (8 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 50** | Quản trị danh mục Công khai ngân sách | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị danh mục Công khai ngân sách (loại dự toán, quyết toán, tình hình giải ngân theo quy định Bộ Tài chính). |
| **UC 51** | Quản trị Công khai ngân sách | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị hồ sơ Công khai ngân sách (đính kèm biểu mẫu XML/Excel, số liệu thu chi ngân sách). |
| **UC 52** | Quản trị thông tin quy hoạch | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị thông tin quy hoạch (Bản đồ số hóa, tệp bản vẽ CAD/GIS, đồ án quy hoạch xây dựng, đất đai). |
| **UC 53** | Quản trị thông tin doanh nghiệp | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị thông tin doanh nghiệp (Mã số thuế, đại diện pháp luật, địa bàn, import Excel). |
| **UC 54** | Quản trị thông tin đề án, dự án | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị thông tin đề án, dự án đầu tư (Tổng mức đầu tư, tiến độ, nguồn vốn, chủ đầu tư, import Excel). |
| **UC 55** | Quản trị thông tin đề tài khoa học công nghệ | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị đề tài nghiên cứu khoa học công nghệ (Chủ nhiệm đề tài, kết quả nghiệm thu, ứng dụng thực tế). |
| **UC 56** | Quản trị lĩnh vực khoa học công nghệ | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị lĩnh vực khoa học công nghệ. |
| **UC 57** | Quản trị loại đề tài khoa học công nghệ | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị phân loại đề tài khoa học công nghệ. |

### Nhóm chức năng quản trị văn bản (11 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 58** | Quản trị danh sách hướng dẫn thủ tục hành chính | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Quản trị hướng dẫn thủ tục hành chính (TTHC) công và các bước thực hiện. |
| **UC 59** | Quản trị cơ quan dịch vụ công | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị danh mục Cơ quan thực hiện dịch vụ công. |
| **UC 60** | Quản trị lĩnh vực dịch vụ công | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị Lĩnh vực dịch vụ công. |
| **UC 61** | Quản trị danh sách văn bản chỉ đạo/văn bản quy phạm | Quản trị đơn vị, Cán bộ chuyên viên | ⚠️ Cần nâng cấp | Đã có VB_VanBanController, VB_VanBans, đính kèm file, tra cứu. Nhưng chưa có AI bóc tách tự động file PDF văn bản. |
| **UC 62** | Quản trị lớp văn bản chỉ đạo/văn bản quy phạm | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có VB_ChuyenMucController, VB_TheLoais phân loại lớp văn bản chỉ đạo/quy phạm. |
| **UC 63** | Quản trị cơ quan ban hành văn bản chỉ đạo/văn bản quy phạm | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có VB_NoiBanHanhController, VB_NoiBanHanh, quản lý cơ quan ban hành. |
| **UC 64** | Quản trị loại văn bản chỉ đạo/văn bản quy phạm | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có VB_LoaiVanBanController, VB_LoaiVanBans, quản lý loại văn bản (Quyết định, Chỉ thị, Thông tư,...). |
| **UC 65** | Quản trị lĩnh vực văn bản chỉ đạo/văn bản quy phạm | Quản trị đơn vị, Cán bộ chuyên viên | ✅ Đã có | Đã có VB_LinhVucController, VB_VanBan_LinhVuc, quản lý lĩnh vực văn bản. |
| **UC 66** | Lấy ý kiến dự thảo văn bản (văn bản dự thảo) | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có phân hệ Lấy ý kiến dự thảo văn bản (Dự thảo luật/nghị quyết, thời hạn lấy ý kiến, form lấy ý kiến theo từng điều khoản, tích hợp AI OCR PDF và đọc dự thảo). |
| **UC 67** | Quản trị danh sách văn bản công báo | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị danh sách văn bản Công báo. |
| **UC 68** | Quản trị số công báo | Quản trị đơn vị, Cán bộ chuyên viên | ❌ Cần bổ sung mới | Chưa có Quản trị số Công báo và công cụ biên tập/tạo mục lục/xem trước toàn bộ cuốn công báo bằng AI. |

### Nhóm chức năng cung cấp thông tin (55 Use Cases)

| UC | Tên Use Case | Tác Nhân | Trạng Thái | Hiện Trạng Source & Đánh Giá Đối Soát |
|:---:|:---|:---|:---:|:---|
| **UC 69** | Module hiển thị: Tin mới/Tin nổi bật | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có TinNoiBat, TinTuc, NewByCatControl, hiển thị tin mới, cấu hình số lượng, CSS. |
| **UC 70** | Module hiển thị: Banner | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có BannerControl, BannerSlideControl, cấu hình vị trí, CSS. |
| **UC 71** | Module hiển thị: Footer | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có _Footer.cshtml và BannerControl loại footer. |
| **UC 72** | Module hiển thị: Điều khiển đa năng | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có HTMLControl (TU_Module_HTML), cho phép biên tập rich text tự do. |
| **UC 73** | Module hiển thị: Menu dọc | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có VerticalMenuControl, hiển thị menu chuyên mục dạng cây. |
| **UC 74** | Module hiển thị: Slider tin tức | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SildeControl, CatAutoSlideControl, NewByCatSlideControl hiển thị tin tức dạng slider. |
| **UC 75** | Module hiển thị: Phân cấp chuyên mục | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có CategoryController, HienThiTinTucDangLuoiControl phân cấp chuyên mục. |
| **UC 76** | Module hiển thị: Chi tiết bài viết | Cán bộ quản trị hệ thống | ⚠️ Cần nâng cấp | Đã có ArticleController/Details, tăng giảm font chữ, chia sẻ mạng xã hội. Thiếu nút nghe đọc audio tích hợp AI Text-to-Speech. |
| **UC 77** | Module hiển thị: Tin liên quan | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có NewByCatControl, TinChungControl, tin bài cùng chuyên mục/liên quan. |
| **UC 78** | Module hiển thị: Tin dạng tab | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có TinTongHop, TinTongHopV2 hiển thị tin theo các Tab chuyên mục. |
| **UC 79** | Module hiển thị: Tin phản hồi | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có GopYNhanh và module bình luận bài viết. |
| **UC 80** | Module hiển thị: Danh sách tin theo menu | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có NewByOneCatControl, NewByOneCatListControl hiển thị tin theo menu. |
| **UC 81** | Module hiển thị: Menu ngang | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có _Header.cshtml, MenuLienKet hiển thị menu ngang đa cấp. |
| **UC 82** | Module hiển thị: Bình chọn | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SurveyControl hiển thị bình chọn và xem kết quả. |
| **UC 83** | Module hiển thị: Quảng cáo | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có BannerControl, BannerCarouselControl hiển thị quảng cáo. |
| **UC 84** | Module hiển thị: Khảo sát, thu thập ý kiến | Cán bộ quản trị hệ thống | ⚠️ Cần nâng cấp | Đã có SurveyControl nhưng chưa có luồng yêu cầu đăng nhập và phân loại đơn vị khi tham gia khảo sát. |
| **UC 85** | Module hiển thị: Slider hình ảnh | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có BannerAutoSlideControl, VideoByAlbumControl hiển thị ảnh/slider ảnh. |
| **UC 86** | Module hiển thị: Hộp tìm kiếm đơn giản | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SearchArticleController hộp tìm kiếm đơn giản trên header. |
| **UC 87** | Module hiển thị: Thư viện ảnh | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có AlbumController hiển thị thư viện ảnh theo chuyên mục. |
| **UC 88** | Module hiển thị: Danh sách liên kết website | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có MenuLienKet, ManagerMenuLinkController hiển thị danh sách liên kết web. |
| **UC 89** | Module hiển thị: Tìm kiếm nâng cao | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có SearchArticleController tìm kiếm theo chuyên mục, tiêu đề, ngày đăng. |
| **UC 90** | Module hiển thị: Liên hệ | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có ContactController gửi form liên hệ trực tuyến. |
| **UC 91** | Module hiển thị: Hỏi đáp | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có FAQController hiển thị danh sách câu hỏi và câu trả lời. |
| **UC 92** | Module hiển thị: Công khai ngân sách | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Công khai ngân sách cho người dân tra cứu, xem biểu mẫu và xuất XML chuẩn BTC. |
| **UC 93** | Module hiển thị: Thống kê truy cập | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có VisitorControl, LuotTruyCapControl hiển thị thống kê truy cập hôm nay, tuần, tháng, tổng số. |
| **UC 94** | Module hiển thị: Danh sách cổng thành viên | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách các Cổng thành viên (danh bạ portal con dạng lưới/khối). |
| **UC 95** | Module hiển thị: Hiển thị danh sách văn bản lấy ý kiến | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách Văn bản Lấy ý kiến nhân dân và form góp ý trực tuyến từng điều khoản. |
| **UC 96** | Module hiển thị: Hiển thị danh sách công báo | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách ấn phẩm Công báo điện tử (đọc trực tuyến cuốn công báo). |
| **UC 97** | Module hiển thị: Danh sách thư viện video/video Youtube | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có VideosController, VideoByAlbumControl hiển thị danh sách video/Youtube. |
| **UC 98** | Module hiển thị: Màn hình video | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có màn hình xem chi tiết Video phát qua trình phát HTML5 / iframe Youtube. |
| **UC 99** | Module hiển thị: Danh sách thư viện audio | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách thư viện Audio / Podcast phát thanh. |
| **UC 100** | Module hiển thị: Danh sách tin từ cổng thành viên | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách tin tự động tổng hợp từ các cổng thành viên. |
| **UC 101** | Module hiển thị: Danh sách thủ tục hành chính | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách Thủ tục hành chính và dịch vụ công trực tuyến. |
| **UC 102** | Module hiển thị: Đăng nhập | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có AccountController/Login, đăng nhập xác thực tài khoản có chống brute-force. |
| **UC 103** | Module hiển thị: Biểu mẫu thông tin | Cán bộ quản trị hệ thống | ⚠️ Cần nâng cấp | Đã có HTMLControl, nhưng chưa có module nạp và hiển thị động các form biểu mẫu tùy biến. |
| **UC 104** | Module hiển thị: Danh bạ điện tử (Sơ đồ tổ chức) | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh bạ điện tử / Sơ đồ tổ chức phân cấp. |
| **UC 105** | Module hiển thị: Danh sách liên kết khách hàng, đối tác | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Khách hàng, đối tác. |
| **UC 106** | Module hiển thị: Danh sách sự kiện nổi bật | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách Sự kiện nổi bật (Timeline sự kiện). |
| **UC 107** | Module hiển thị: Lịch công tác | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có LichCongTacController, LichCongTacViewFileControl xem lịch công tác tuần. |
| **UC 108** | Module hiển thị: Lịch tiếp công dân | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Lịch tiếp công dân định kỳ. |
| **UC 109** | Module hiển thị: Thông tin quy hoạch | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Thông tin quy hoạch (bản đồ, bản vẽ phân khu, quyết định quy hoạch). |
| **UC 110** | Module hiển thị: Danh sách doanh nghiệp | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách doanh nghiệp địa phương. |
| **UC 111** | Module hiển thị: Danh sách đề án, dự án | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách Đề án, dự án đầu tư. |
| **UC 112** | Module hiển thị: Sơ đồ cổng/Rss | Cán bộ quản trị hệ thống | ⚠️ Cần nâng cấp | Đã có RSSController và XML Sitemap, nhưng chưa có trang hiển thị giao diện Sơ đồ cổng trực quan (HTML Tree). |
| **UC 113** | Module hiển thị: Danh sách chủ đề đối thoại | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Danh sách chủ đề đối thoại trực tuyến. |
| **UC 114** | Module hiển thị: Thông tin đối thoại | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module hiển thị Thông tin buổi đối thoại trực tuyến và form gửi câu hỏi. |
| **UC 115** | Module hiển thị: Danh sách văn bản chỉ đạo/văn bản quy phạm | Cán bộ quản trị hệ thống | ✅ Đã có | Đã có VanBanController, VanBanNewControl, VanBanTabControl, VanBanTraCuuControl xem và tìm kiếm văn bản. |
| **UC 116** | Thiết lập cấu hình thông minh hoá | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Module Thiết lập cấu hình thông minh hoá (Cấu hình Model AI, Endpoint, API Key, Ngưỡng độ tin cậy). |
| **UC 117** | Chuyển văn bản thành giọng đọc hỗ trợ tạo audio giọng đọc bài viết, tin tức | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Chuyển văn bản thành giọng đọc (AI TTS) hỗ trợ tạo audio giọng đọc tin bài và tự động gắn vào bài viết. |
| **UC 118** | Chuyển đổi dữ liệu từ file ghi âm audio sang nội dung chi tiết bài viết, tin tức | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Chuyển audio file ghi âm sang văn bản chi tiết tin bài (AI STT). |
| **UC 119** | Kiểm tra chính tả bài viết, tin tức | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Kiểm tra chính tả & ngữ pháp bài viết bằng AI. |
| **UC 120** | Kiểm tra nội dung nhạy cảm, tiêu cực | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Rà soát nội dung nhạy cảm, tiêu cực bằng AI và cảnh báo biên tập viên. |
| **UC 121** | Gợi ý từ khóa và thẻ (tag) khi thiết lập đặc tả dữ liệu bài viết, tin tức | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Gợi ý từ khóa và thẻ (tag) tự động bằng AI khi xuất bản tin tức. |
| **UC 122** | Tóm tắt/tóm lược nội dung chi tiết bài viết, tin tức | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Tóm tắt/tóm lược nội dung bài viết tự động bằng AI. |
| **UC 123** | Kết nối hiển thị Trợ lý ảo (Chatbox) | Cán bộ quản trị hệ thống | ❌ Cần bổ sung mới | Chưa có Chức năng Trợ lý ảo (Chatbox AI) hỗ trợ tiếp nhận văn bản và giọng nói trả lời công dân. |

---

## 3. DANH MỤC CÁC CHỨC NĂNG CẦN THỰC HIỆN BỔ SUNG (THEO CỤM NGHIỆP VỤ)

Các chức năng cần bổ sung mới (**55 Use Cases**) và các chức năng cần nâng cấp (**16 Use Cases**) được tổng hợp thành **5 Cụm Nghiệp Vụ Trọng Tâm** sau đây:

### CỤM 1: TRÍ TUỆ NHÂN TẠO (AI) & THÔNG MINH HÓA NỘI DUNG (8 UC MỚI + 3 UC TÍCH HỢP)
> **Mục tiêu:** Ứng dụng AI/GenAI để tối ưu hóa quy trình biên tập tin bài, phục vụ bạn đọc đa phương tiện và hỗ trợ tự động hóa nghiệp vụ hành chính.

1. **Cấu hình tích hợp AI đa mô hình (`UC 8, UC 116`):**
   - Màn hình quản trị tham số API, Endpoint, Model Name (Gemini / OpenAI / FPT AI / Vbee / Viettel AI), Token Key, ngưỡng tin cậy.
   - Cơ chế mã hóa an toàn API Key trong CSDL.
2. **Chuyển văn bản thành giọng đọc tự động (`UC 19.8, UC 66.6, UC 76.7, UC 95.8, UC 117` - Text-to-Speech):**
   - Tự động sinh file audio MP3 đọc bài viết tin tức và dự thảo văn bản với tùy chọn nhiều giọng đọc Bắc/Trung/Nam, Nam/Nữ.
   - Player phát audio tích hợp sẵn trên giao diện chi tiết tin tức (`UC 76`) và văn bản (`UC 95`).
3. **Chuyển đổi file ghi âm thành văn bản (`UC 118` - Speech-to-Text):**
   - Cho phép phóng viên/biên tập viên upload file ghi âm (MP3/WAV/M4A), AI tự động nhận dạng và điền nội dung bóc băng vào khung soạn thảo tin tức.
4. **Kiểm tra chính tả & ngữ pháp tiếng Việt tự động (`UC 119` - Spell & Grammar Check):**
   - Nút kiểm tra chính tả trên CKEditor/TinyMCE, gạch chân từ sai, hiển thị gợi ý sửa 1-click.
5. **Rà soát nội dung nhạy cảm, tiêu cực (`UC 120` - Content Moderation):**
   - Quét từ khóa vi phạm thuần phong mỹ tục, an ninh chính trị trước khi gửi duyệt; hiển thị giải thích lý do cảnh báo cho biên tập viên.
6. **Gợi ý tự động Từ khóa và Thẻ (Tag) (`UC 121` - Auto Tagging):**
   - Phân tích ngữ nghĩa bài viết để gợi ý danh sách Tags và Keywords chuẩn SEO cho biên tập viên lựa chọn.
7. **Tóm tắt nội dung bài viết tự động (`UC 122` - Auto Summarization):**
   - Trích xuất tự động Sapo / Tóm tắt bài viết ngắn gọn (2-3 câu) từ bài viết dài.
8. **Bóc tách thông tin file PDF văn bản & Công báo (`UC 61.4, UC 68.4` - Document Intelligence):**
   - OCR file scan / PDF văn bản chỉ đạo điều hành, tự động nhận diện và trích xuất: Số/Ký hiệu, Ngày ban hành, Cơ quan ban hành, Trích yếu, Người ký và tự động điền vào Form nhập văn bản.
9. **Trợ lý ảo AI (Chatbox thông minh) (`UC 123`):**
   - Widget Chatbot ở góc phải cổng, hỗ trợ tiếp nhận câu hỏi bằng chữ viết hoặc giọng nói, truy vấn tri thức toàn portal để trả lời công dân 24/7.

### CỤM 2: PHÂN HỆ CHUYÊN NGÀNH CHÍNH QUYỀN ĐIỆN TỬ (8 UC BACKEND + 7 UC FRONTEND)
> **Mục tiêu:** Cung cấp đầy đủ các chuyên mục bắt buộc của Cổng thông tin điện tử cơ quan nhà nước theo Nghị định 42/2022/NĐ-CP.

1. **Quản trị & Module Hiển thị Công khai Ngân sách (`UC 50, UC 51, UC 92`):**
   - Danh mục dự toán, quyết toán, tình hình giải ngân ngân sách nhà nước.
   - Biểu mẫu số liệu thu - chi ngân sách theo quy định Bộ Tài chính, hỗ trợ xuất file XML chuẩn và tệp đính kèm.
2. **Quản trị & Module Hiển thị Thông tin Quy hoạch (`UC 52, UC 109`):**
   - Quản trị đồ án quy hoạch tổng thể, quy hoạch chi tiết, phân khu.
   - Tích hợp xem trực quan bản đồ quy hoạch số hóa (GIS/WebMap), tải tệp bản vẽ CAD/PDF.
3. **Quản trị & Module Hiển thị Thông tin Doanh nghiệp (`UC 53, UC 110`):**
   - Cơ sở dữ liệu doanh nghiệp trên địa bàn (Mã số thuế, người đại diện, ngành nghề, địa chỉ, tình trạng hoạt động).
   - Tính năng Import hàng loạt danh sách doanh nghiệp từ file Excel, tra cứu đa tiêu chí cho công dân/doanh nghiệp.
4. **Quản trị & Module Hiển thị Thông tin Đề án, Dự án Đầu tư (`UC 54, UC 111`):**
   - Danh mục đề án, dự án đầu tư công, chủ đầu tư, tổng mức đầu tư, tiến độ giải ngân, thời gian khởi công/hoàn thành.
   - Import danh mục dự án từ Excel và hiển thị trực quan tiến độ dự án.
5. **Quản trị Đề tài Khoa học Công nghệ (`UC 55, UC 56, UC 57`):**
   - Quản trị đề tài nghiên cứu KH&CN, lĩnh vực, loại đề tài, chủ nhiệm đề tài, kết quả nghiệm thu và báo cáo ứng dụng.
6. **Quản trị & Module Hiển thị Hướng dẫn Thủ tục Hành chính (TTHC) & Dịch vụ công (`UC 58, UC 59, UC 60, UC 101`):**
   - Quản trị cơ quan, lĩnh vực thực hiện TTHC công; hướng dẫn trình tự thực hiện, thành phần hồ sơ, lệ phí, biểu mẫu đính kèm.
   - Liên kết tích hợp cổng Dịch vụ công Quốc gia / Cổng DVC cấp tỉnh.
7. **Quản trị & Module Hiển thị Công báo Điện tử (`UC 67, UC 68, UC 96`):**
   - Quản trị số Công báo theo năm, mục lục công báo, danh sách văn bản công báo.
   - Trình đọc cuốn công báo điện tử lật trang (Flipbook PDF Viewer) cho bạn đọc.

### CỤM 3: TIỆN ÍCH QUẢN TRỊ & TƯƠNG TÁC CÔNG DÂN (8 UC BACKEND + 8 UC FRONTEND)
> **Mục tiêu:** Nâng cao năng lực tương tác hai chiều giữa chính quyền và người dân/doanh nghiệp.

1. **Quản trị & Module Hiển thị Danh bạ điện tử / Sơ đồ tổ chức (`UC 39, UC 104, UC 15`):**
   - Quản trị cây phòng ban, đơn vị trực thuộc cổng; danh sách cán bộ, chức vụ, số máy nội bộ, email công vụ, phân công nhiệm vụ.
   - Sơ đồ tổ chức trực quan (Org Chart) và cơ chế chia sẻ danh bạ giữa các cổng thành phần.
2. **Quản trị & Module Hiển thị Đối thoại trực tuyến (`UC 42, UC 43, UC 44, UC 113, UC 114`):**
   - Quản trị chủ đề buổi đối thoại, thông tin khách mời (lãnh đạo/chuyên gia).
   - Tiếp nhận câu hỏi trực tuyến của người dân theo chủ đề, biên tập câu trả lời và xuất bản nội dung sau phiên giao lưu đối thoại.
3. **Nhắn tin SMS Brandname (`UC 41`):**
   - Tích hợp cổng SMS Brandname (Viettel / VNPT / Mobifone) phục vụ thông báo chỉ đạo điều hành khẩn cấp tới cán bộ đơn vị.
4. **Quản trị & Module Hiển thị Sự kiện Nổi bật (`UC 45, UC 106`):**
   - Gom nhóm các tin bài theo dòng sự kiện / chuyên đề lớn (Event Timeline), hiển thị dạng dòng thời gian trực quan.
5. **Quản trị & Module Hiển thị Thư viện Audio / Podcast (`UC 34, UC 99`):**
   - Phân hệ quản trị file âm thanh, bản tin phát thanh số địa phương, danh sách phát audio trên cổng.
6. **Quản trị & Module Hiển thị Lịch tiếp công dân (`UC 49, UC 108`):**
   - Lịch tiếp công dân định kỳ của Lãnh đạo, cán bộ tiếp dân, phòng tiếp, xem theo tháng/năm theo luật Tiếp công dân.
7. **Lấy ý kiến Dự thảo Văn bản (`UC 66, UC 95`):**
   - Đăng tải toàn văn dự thảo nghị quyết/quyết định có quy định thời hạn góp ý.
   - Form cho phép người dân góp ý chung hoặc góp ý chi tiết vào từng điều khoản của dự thảo.
8. **Quản trị Khách hàng, Đối tác (`UC 40, UC 105`):**
   - Danh sách logo liên kết đối tác, cơ quan hợp tác, nhà tài trợ.

### CỤM 4: BIÊN TẬP TIN BÀI NÂNG CAO, BÁO CÁO & ĐA CỔNG THÀNH VIÊN (7 UC MỚI + 4 UC NÂNG CẤP)
> **Mục tiêu:** Mở rộng trải nghiệm báo chí hiện đại và liên thông mạng lưới Cổng thông tin điện tử thành viên.

1. **Quản trị Bài viết dạng Tạp chí điện tử (`UC 20, UC 21` - Emagazine / Long-form):**
   - Quản trị mẫu giao diện tạp chí chuyên nghiệp; trình biên soạn bài viết tràn viền (Parallax, Visual Storytelling).
2. **Liên thông & Tự động tổng hợp tin từ Cổng thành viên (`UC 23, UC 94, UC 100`):**
   - Thiết lập cây liên thông các portal con (quận huyện, sở ban ngành); cơ chế tự động kéo tin hoặc chọn lọc tin từ portal con về portal mẹ.
3. **Báo cáo Thống kê Mạng lưới Cổng thành viên (`UC 24, UC 25`):**
   - Dashboard thống kê tần suất đăng bài, tình hình cập nhật thông tin của các đơn vị thành viên, trích xuất báo cáo Excel/PDF.
4. **Định ngạch Nhuận bút & Phê duyệt Nhuận bút nhiều cấp (`UC 28, UC 29, UC 30, UC 31`):**
   - Thiết lập bảng mức định khoán nhuận bút theo loại bài viết, thể loại ảnh chụp/minh họa.
   - Quy trình gửi duyệt nhuận bút, duyệt cấp phòng, duyệt lãnh đạo và xuất phiếu chi tài chính.
5. **Tích hợp Ký số Điện tử Token (`UC 19.7`):**
   - Ký số số hóa bài viết và văn bản quy phạm trước khi xuất bản bằng USB Token / Chữ ký số Ban Cơ yếu Chính phủ / SmartCA.

### CỤM 5: NÂNG CẤP HỆ THỐNG CÔNG CỤ NỀN TẢNG (5 UC NÂNG CẤP)
1. **Cấu hình Biểu mẫu Thông tin Động (`UC 7, UC 103` - Form Builder):**
   - Cho phép quản trị viên tự thiết kế các form khảo sát/thu thập thông tin tùy biến trường dữ liệu (Text, Dropdown, Checkbox, File) mà không cần can thiệp code C#.
2. **Crawl RSS Feed 2.0 Tự Động (`UC 9`):**
   - Nâng cấp bộ nạp tin RSS tự động chạy ngầm theo lịch định kỳ (Daily Cron/Windows Service), lưu tin vào hàng đợi và có màn hình duyệt tin trước khi đăng.
3. **Đặc tả Dữ liệu Cấu trúc & SEO nâng cao (`UC 14`):**
   - Quản trị cấu hình thẻ Meta, Schema.org (Article, GovernmentOrganization, BreadcrumbList), OpenGraph cho toàn trang.
4. **Giao diện Phân quyền Quy trình Trực quan (`UC 22`):**
   - UI dạng thẻ kéo-thả (Kanban) phân bổ người dùng vào các bước: Soạn thảo -> Biên tập -> Thẩm định -> Duyệt -> Xuất bản.
5. **Sơ đồ Cổng Trực quan (`UC 112`):**
   - Hiển thị cây chuyên mục toàn portal dạng sơ đồ đồ họa tương tác cho khách truy cập.

---

## 4. ĐỀ XUẤT LỘ TRÌNH TRIỂN KHAI BỔ SUNG (THEO GIAI ĐOẠN & 8 BƯỚC BẮT BUỘC)

Để đảm bảo tuân thủ nghiêm ngặt **Quy trình 8 bước bắt buộc** và giữ vững **kiến trúc DNN + chuẩn ATTT**, đề xuất lộ trình triển khai các chức năng bổ sung thành 4 Giai đoạn tiếp theo như sau:

```mermaid
graph TD
  A[Hiện tại: Đã xong P0, P1, P2] --> B[Giai đoạn 3: Chuẩn hóa ViewTemplate & Module Tiện ích]
  B --> C[Giai đoạn 4: Chuyên ngành Chính quyền số & Dịch vụ công]
  C --> D[Giai đoạn 5: Tích hợp Trí tuệ Nhân tạo AI & Smart Portal]
  D --> E[Giai đoạn 6: Đa Cổng Thành Viên, Nhuận Bút & Tạp Chí Số]
```

| Giai Đoạn | Trọng Tâm Triển Khai | Các Use Case Bao Gồm | Kết Quả Đầu Ra |
|:---|:---|:---|:---|
| **P3 (Giai đoạn 3)** | **Tiện ích Tương tác & Chuẩn hóa Module** | UC 34, 39, 40, 41, 42..45, 49, 66, 95, 99, 104, 105, 106, 108, 113, 114, 7, 103 | Hoàn thiện phân hệ Danh bạ, Lịch tiếp dân, Lấy ý kiến dự thảo, Đối thoại, Audio, Form Builder động. |
| **P4 (Giai đoạn 4)** | **Chuyên Ngành Chính Quyền Số** | UC 50..57, 58..60, 67, 68, 92, 96, 101, 109, 110, 111 | Hoàn thiện phân hệ Công khai ngân sách, Bản đồ quy hoạch, Doanh nghiệp, Đề án dự án, Đề tài KHCN, TTHC, Công báo điện tử. |
| **P5 (Giai đoạn 5)** | **Tích Hợp Trí Tuệ Nhân Tạo (AI)** | UC 8, 116, 117..122, 123, 61.4, 68.4 | Hoàn thiện hệ sinh thái AI: Text-to-Speech đọc báo, Speech-to-Text bóc băng, SpellCheck, Content Moderation, Auto Tag, Bóc tách PDF văn bản, Chatbot Trợ lý ảo. |
| **P6 (Giai đoạn 6)** | **Mạng Lưới Đa Cổng, Tạp Chí & Nhuận Bút** | UC 19.7, 20, 21, 23, 24, 25, 28..31, 94, 100 | Hoàn thiện phân hệ E-Magazine, Ký số Token, Liên thông kéo tin tự động mạng lưới cổng thành viên, Báo cáo tiến độ và Tính nhuận bút đa cấp. |

---

## 5. KẾT LUẬN & KIẾN NGHỊ THỐNG NHẤT

1. **Về tính sẵn sàng của hệ thống hiện tại:**
   - Nền tảng Core Portal đã hoàn thành vững chắc các phần cốt lõi: An toàn thông tin 11 chốt chặn (P0), Kiến trúc CSDL & Phân quyền 5 tầng RBAC DNN (P1), Dynamic Page Router & Visual Page Builder (P2).
   - Đã có **52/123 Use Cases** vận hành hoàn chỉnh; **16/123 Use Cases** đã có sẵn nền tảng và sẵn sàng nâng cấp.
2. **Về 55 chức năng cần bổ sung mới:**
   - Tập trung chủ yếu ở **Chuyên ngành chính quyền số** (Nghị định 42), **Trí tuệ nhân tạo (AI)** và **Tiện ích tương tác công dân**.
   - Đề xuất Người dùng thống nhất bảng phân loại này và ưu tiên triển khai theo thứ tự lộ trình từ **Giai đoạn 3 (P3)** trở đi, đảm bảo mỗi chức năng đều qua kiểm thử Responsive, Unit Test, quét lỗ hổng ATTT và tài liệu HDSD trực quan 300 DPI.
