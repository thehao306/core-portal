# HƯỚNG DẪN SỬ DỤNG - MẠNG LƯỚI ĐA CỔNG, KÝ SỐ TOKEN, TẠP CHÍ SỐ & NHUẬN BÚT (GIAI ĐOẠN 8 - F4)

Tài liệu hướng dẫn quản trị viên, ban biên tập, kế toán và độc giả khai thác 7 phân hệ mở rộng trên hệ thống **PortalT** (Core Portal Website): Tạp chí điện tử Long-form (Emagazine), Mạng lưới Cổng thành viên Hub-and-Spoke, Báo cáo Dashboard KPI, Quy trình duyệt chi Nhuận bút 3 cấp, Ký số điện tử USB Token/SmartCA, Tự động thu thập RSS Feed 2.0 và Sơ đồ Cổng trực quan (Visual Sitemap).

---

## 1. TỔNG QUAN CÁC PHÂN HỆ GIAI ĐOẠN 8 (EPIC 10)

1. **Tạp chí Điện tử Đa Phương Tiện (`EmagazineModule` - E10-01)**: Giao diện Long-form visual storytelling với hình ảnh tràn viền chất lượng cao, hiệu ứng cuộn thị sai (Parallax), typography báo chí chuẩn mực, trình phát âm thanh nền và chia sẻ nhanh.
2. **Mạng Lưới Đa Cổng Hub-and-Spoke (`NetworkHubModule` - E10-02)**: Kết nối liên thông Cổng chính (PortalT) với mạng lưới các Cổng thành viên (Sở/Ban/Ngành, Quận/Huyện/Thị xã) thông qua REST API bảo mật Token. Hỗ trợ chế độ đẩy tin tự động (PUSH) và kéo tin định kỳ (PULL).
3. **Dashboard Báo Cáo Toàn Mạng Lưới (`NetworkHubModule` - E10-03)**: Bảng điều khiển KPI trực quan hóa số lượng cổng kết nối, tổng số tin bài, lượng khách hàng tháng, tỷ lệ duyệt tin và bảng xếp hạng Top các đơn vị hoạt động tích cực nhất.
4. **Quản Lý & Duyệt Chi Nhuận Bút 3 Cấp (`RoyaltyAdminModule` - E10-04)**: Chuẩn hóa quy trình: Biên tập viên đề xuất -> Trưởng ban biên tập phê duyệt định ngạch (Hệ số K x Mức cơ sở) -> Kế toán lập bảng kê thanh toán và xuất tệp CSV/Excel.
5. **Tích Hợp Ký Số Điện Tử (`DigitalSignatureModule` - E10-05)**: Xác thực tính toàn vẹn và pháp lý của tin bài, văn bản trước khi bấm xuất bản. Hỗ trợ cả USB Token vật lý (Browser PKI) và SmartCA từ xa (Cloud PKI) kèm cơ chế băm an toàn SHA-256.
6. **Tự Động Thu Thập Tin Bài RSS 2.0 (`RssCrawlerModule` - E10-06)**: Tự động crawl tin bài từ các cơ quan báo chí chính thống (Cổng Thông Tin Chính Phủ, Thông Tấn Xã Việt Nam, Báo Nhân Dân) vào hàng đợi kiểm duyệt an toàn.
7. **Sơ Đồ Cổng Trực Quan Tương Tác (`NetworkHubModule` - E10-07)**: Visual Sitemap phân cấp 4 nhánh: Chuyên ngành NĐ 42, Hệ sinh thái AI & Tiện ích công dân, Cổng Sở/Ngành và Cổng Quận/Huyện.

---

## 2. HƯỚNG DẪN DÀNH CHO QUẢN TRỊ VIÊN MẠNG LƯỚI & BAN BIÊN TẬP

### 2.1. Quản lý Mạng lưới Cổng thành viên Hub-and-Spoke (E10-02, E10-03)
1. Truy cập: `/Controls/NetworkHubModule?viewTemplate=_NetworkPortalList`.
2. Danh sách các Cổng thành viên hiển thị kèm: Tên cổng, Mã phân loại (Sở ngành / Quận huyện), Địa chỉ Endpoint API, Token xác thực và Trạng thái kết nối.
3. **Thao tác Đồng bộ kéo tin (PULL)**: Nhấn nút **"Đồng bộ tin bài"** tại dòng của từng Cổng thành viên. Hệ thống tự động gọi API, tải các tin bài mới nhất về và cập nhật nhật ký lưu vết trong `Network_SyncLogs`.
4. Xem báo cáo Dashboard KPI: Nhấn liên kết **"Quay lại Dashboard"** (`/Controls/NetworkHubModule?viewTemplate=_NetworkDashboard`) để theo dõi các chỉ số KPI mạng lưới.

### 2.2. Quy trình Duyệt chi Nhuận bút 3 cấp (E10-04)
1. Truy cập: `/Controls/RoyaltyAdminModule`.
2. Bảng điều khiển hiển thị 3 thẻ tài chính:
   - **Chờ Trưởng Ban Duyệt (Cấp 2)**
   - **Đã Duyệt - Chờ Kế Toán Chi (Cấp 3)**
   - **Đã Hoàn Tất Chi Trả**
3. **Bước 1 (Đề xuất)**: Phóng viên/Biên tập viên gửi bài viết kèm thể loại (Tin vắn, Bài phóng sự, Emagazine, Video clip, Chuyên san KHCN) và số tài khoản ngân hàng.
4. **Bước 2 (Trưởng ban duyệt)**: Trưởng ban biên tập chọn bài viết ở trạng thái *"Chờ Trưởng Ban"*, xem xét nội dung và nhấn nút **"Duyệt"** (Áp dụng Hệ số K và chuyển sang trạng thái *"Chờ Kế Toán"*).
5. **Bước 3 (Kế toán chi trả)**: Kế toán đối chiếu bảng kê, nhấn **"Chi trả"** để đánh dấu hoàn tất thanh toán, hoặc nhấn nút **"Xuất bảng kê thanh toán (CSV)"** ở góc phải trên để tải tệp bảng kê chi trả gửi ngân hàng.

### 2.3. Ký số Điện tử xác thực trước khi Xuất bản (E10-05)
1. Mở widget ký số tại trang duyệt bài: `/Controls/DigitalSignatureModule`.
2. Lựa chọn phương thức ký:
   - **USB Token (Hardware PKI)**: Cắm USB Token vào máy tính, hệ thống tự động kết nối qua trình điều khiển chứng thư số.
   - **SmartCA (Cloud PKI)**: Ký số từ xa thông qua ứng dụng xác thực trên điện thoại thông minh.
3. Kiểm tra thông tin người ký, cơ quan, chức vụ và nội dung cần ký.
4. Nhấn nút **"Ký số ngay"**:
   - Hệ thống tính mã băm an toàn SHA-256 trên toàn văn nội dung.
   - Tạo chữ ký số chuẩn PKCS#7 / CMS và gắn huy hiệu xác thực màu xanh trên bài viết.
5. Kiểm tra toàn vẹn: Gọi API `/Controls/DigitalSignatureModule/Verify?targetType=ARTICLE&targetId=1` để kiểm chứng chữ ký số còn nguyên vẹn hay không.

### 2.4. Thu thập và Phê duyệt tin RSS Crawler 2.0 (E10-06)
1. Truy cập: `/Controls/RssCrawlerModule`.
2. Danh sách nguồn RSS được thiết lập sẵn (Cổng Chính Phủ, TTXVN, Báo Nhân Dân).
3. Nhấn nút **"Crawl ngay"** tại nguồn mong muốn: Hệ thống tự động phân tích XML RSS 2.0 và lưu các tin bài mới vào bảng hàng đợi kiểm duyệt `Crawler_Items`.
4. Duyệt tin bài:
   - Nhấn biểu tượng **Dấu tích xanh (Duyệt)** để chuyển tin bài vào kho tin xuất bản chính thức.
   - Nhấn biểu tượng **Thùng rác đỏ (Từ chối)** để loại bỏ tin không phù hợp.

---

## 3. HƯỚNG DẪN DÀNH CHO ĐỘC GIẢ & CÔNG DÂN

### 3.1. Trải nghiệm Tạp chí điện tử Long-form (Emagazine - E10-01)
1. Truy cập chuyên trang Tạp chí số: `/Controls/EmagazineModule`.
2. Độc giả xem danh mục các ấn phẩm nổi bật được thiết kế dạng lưới thẻ thị giác sinh động.
3. Nhấn vào bất kỳ bài viết nào để mở giao diện đọc toàn màn hình:
   - Hình ảnh Banner Hero Parallax ấn tượng cuộn theo chiều dọc màn hình.
   - Cỡ chữ lớn, đoạn trích dẫn nổi bật (Pull-quote), chia cột tạp chí hiện đại.
   - Thanh điều hướng thông minh cho phép chia sẻ nhanh liên kết hoặc in tác phẩm.

### 3.2. Khai thác Sơ đồ Cổng Trực quan (Visual Sitemap - E10-07)
1. Truy cập Sơ đồ Cổng: `/Controls/NetworkHubModule?viewTemplate=_VisualSitemap`.
2. Màn hình hiển thị cấu trúc cây tổ chức thông tin toàn diện của chính quyền địa phương:
   - **Khối Trung Tâm**: Cổng Thông Tin Điện Tử Dùng Chung (PortalT).
   - **Nhánh 1**: 7 Phân hệ Chuyên ngành Chính quyền số theo Nghị định 42.
   - **Nhánh 2**: Hệ sinh thái AI (Chatbot RAG, TTS giọng đọc) và Tiện ích tương tác công dân.
   - **Nhánh 3**: Mạng lưới liên kết các Cổng Sở, Ban, Ngành tỉnh.
   - **Nhánh 4**: Mạng lưới liên kết các Cổng Quận, Huyện, Thị xã.
3. Nhấp trực tiếp vào từng mục để chuyển hướng ngay tới chuyên trang cần tra cứu mà không mất thời gian tìm kiếm.

---

## 4. AN TOÀN THÔNG TIN & BẢO MẬT HỆ THỐNG (ATTT)
- **Token-based API Security**: Các yêu cầu đẩy tin (PUSH) từ Cổng thành viên bắt buộc phải có `apiToken` hợp lệ, ngăn ngừa tuyệt đối tin rác và giả mạo nguồn gốc.
- **XXE Shield trên Crawler**: Trình bóc tách XML RSS được cấu hình `XmlResolver = null`, ngăn chặn triệt để lỗ hổng XML External Entity (XXE).
- **Mã hóa băm SHA-256**: Mọi thao tác ký số đều được băm trước khi ký, đảm bảo phát hiện ngay lập tức nếu nội dung văn bản bị sửa đổi dù chỉ 1 ký tự sau khi ký.
- **Phân quyền chặt chẽ trên action Config**: Toàn bộ thao tác cấu hình đều yêu cầu đăng nhập quản trị và kiểm tra `[ValidateAntiForgeryToken]` chống tấn công CSRF.
