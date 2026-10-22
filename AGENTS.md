# BỘ QUY TẮC BẮT BUỘC KHI TRIỂN KHAI TÍNH NĂNG (CORE PORTAL WEBSITE)

Khi triển khai bất kỳ tính năng, module, hoặc bản vá kỹ thuật nào, AI BẮT BUỘC phải tuân thủ nghiêm ngặt Quy Trình 8 Bước sau:

1. **Bước 1 (Làm rõ yêu cầu):** Nêu rõ các điểm còn phân vân hoặc chưa rõ ràng để trao đổi và thống nhất với người dùng trước khi code.
2. **Bước 2 (Code triển khai):** Viết mã nguồn C#, SQL, markup theo đúng kiến trúc DNN và chuẩn bảo mật ATTT.
3. **Bước 3 (Test UI Responsive):** Kiểm thử giao diện hiển thị trên cả PC (Desktop) và Mobile.
4. **Bước 4 (Unit Test & Kiểm thử Logic / SQL):** Chạy Unit Test, test hàm logic nghiệp vụ, test truy vấn & Stored Procedure SQL.
5. **Bước 5 (Kiểm thử An Toàn Thông Tin - ATTT):** Quét và kiểm tra lỗ hổng ATTT (IDOR, CSRF, XSS, SQLi, Auth bypass, v.v.).
6. **Bước 6 (Vòng lặp sửa lỗi - Fix Loop):** Nếu phát hiện lỗi ở bất kỳ bước kiểm thử nào -> Bắt buộc Fix và Re-test đến khi Pass 100%.
7. **Bước 7 (Sinh hình ảnh & Viết HDSD):** Xuất sơ đồ/mockup trực quan độ phân giải cao (300 DPI) vào `docs/images/` và biên soạn tài liệu HDSD chi tiết vào `docs/`.
8. **Bước 8 (Cập nhật tiến độ & Đồng bộ GitHub):** Ghi nhận kết quả nghiệm thu vào `noidungdaxuly.md`, tạo commit rõ ràng và BẮT BUỘC thực hiện `git push` toàn bộ mã nguồn lên GitHub (`origin/main`).
