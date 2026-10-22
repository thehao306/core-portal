---
name: portal-feature-lifecycle
description: Quy trình 8 bước bắt buộc khi triển khai tính năng Core Portal, gồm làm rõ yêu cầu, code, test UI PC/Mobile, Unit Test/SQL, kiểm thử ATTT, sửa lỗi, sinh ảnh/HDSD và cập nhật tiến độ.
---

# Quy Trình Triển Khai Tính Năng Chuẩn 8 Bước (Portal Feature Lifecycle)

Mỗi khi người dùng yêu cầu triển khai một chức năng mới, nâng cấp module hoặc sửa lỗi bảo mật, AI bắt buộc phải tuân thủ và hoàn thành tuần tự 8 bước sau:

## 1. Bước 1: Làm Rõ Yêu Cầu & Tháo Gỡ Phân Vân
- Rà soát các khía cạnh: Thiết kế Database, tham số đầu vào, quyền truy cập, các trường hợp ngoại lệ (Edge Cases).
- Nêu rõ các câu hỏi hoặc điểm còn phân vân với người dùng trước khi tiến hành viết code.

## 2. Bước 2: Triển Khai Code & SQL
- Viết mã nguồn C# tuân thủ mô hình DNN + Clean Code.
- Tối ưu Stored Procedure, Index, ràng buộc toàn vẹn SQL Server.
- Tuân thủ nguyên tắc không hardcode cấu hình, phân tách Model rõ ràng.

## 3. Bước 3: Kiểm Thử Giao Diện Đa Thiết Bị (PC & Mobile)
- Kiểm tra hiển thị và thao tác trên độ phân giải Desktop (>= 1200px).
- Kiểm tra tính tương thích, responsive trên độ phân giải Mobile (<= 768px, 375px - 414px): menu, bảng biểu, thanh công cụ kéo thả, font chữ, khoảng cách nút bấm.

## 4. Bước 4: Kiểm Thử Logic & Cơ Sở Dữ Liệu
- Chạy Unit Test kiểm thử các hàm xử lý logic lõi, tính toán, định dạng dữ liệu.
- Kiểm thử các câu lệnh và thủ tục SQL: Chạy thử với dữ liệu mẫu, kiểm tra thời gian thực thi và tính toàn vẹn dữ liệu.

## 5. Bước 5: Kiểm Thử An Toàn Thông Tin (ATTT)
- Rà soát chống IDOR (kiểm tra quyền PageId, ControlId).
- Kiểm tra token chống CSRF trên toàn bộ form POST.
- Kiểm tra chống Stored XSS trên các trường nhập liệu văn bản/HTML.
- Kiểm tra chống SQL Injection trên các tham số động.
- Kiểm tra kiểm soát phân quyền (Authorization) và chống leo thang đặc quyền.

## 6. Bước 6: Vòng Lặp Sửa Lỗi (Fix Loop)
- Nếu phát hiện bất kỳ lỗi nào ở Bước 3, 4, 5: Ngay lập tức khoanh vùng nguyên nhân, chỉnh sửa mã nguồn và chạy lại toàn bộ quy trình kiểm thử cho đến khi Pass 100%.

## 7. Bước 7: Sinh Hình Ảnh Trực Quan & Viết HDSD
- Sử dụng công cụ đồ họa sinh sơ đồ luồng nghiệp vụ, sơ đồ kiến trúc hoặc ảnh chụp giao diện độ phân giải cao (300 DPI) lưu vào `docs/images/`.
- Biên soạn tài liệu Hướng Dẫn Sử Dụng (HDSD) chi tiết dạng markdown lưu vào `docs/HDSD_*.md` có nhúng đầy đủ hình ảnh.

## 8. Bước 8: Cập Nhật Nhật Ký Tiến Độ
- Cập nhật kết quả nghiệm thu, danh sách file thay đổi và trạng thái vào [noidungdaxuly.md](file:///D:/MyProject/core_PortalWebsite/noidungdaxuly.md).
