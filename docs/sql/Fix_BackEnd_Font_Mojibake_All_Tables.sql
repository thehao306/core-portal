-- Script sửa lỗi mojibake tiếng Việt trong CSDL coreportal.cenit.vn
SET NOCOUNT ON;
GO
UPDATE dbo.Sys_Functions SET Description = N'Quản trị & Công khai Ngân sách Nhà nước' WHERE FunctionId = 89;
UPDATE dbo.Sys_Functions SET Description = N'Quản trị Bản đồ số Quy hoạch Đô thị GIS' WHERE FunctionId = 90;
UPDATE dbo.Sys_Functions SET Description = N'Cơ sở dữ liệu Doanh nghiệp Địa phương' WHERE FunctionId = 91;
UPDATE dbo.Sys_Functions SET Description = N'Quản lý Đề án / Dự án Đầu tư Công' WHERE FunctionId = 92;
UPDATE dbo.Sys_Functions SET Description = N'Cơ sở dữ liệu Đề tài Khoa học & Công nghệ' WHERE FunctionId = 93;
UPDATE dbo.Sys_Functions SET Description = N'Thủ tục Hành chính & DVC Trực tuyến' WHERE FunctionId = 94;
UPDATE dbo.Sys_Functions SET Description = N'Quản trị Ấn phẩm Công báo & Flipbook 3D' WHERE FunctionId = 95;
UPDATE dbo.Sys_Functions SET Description = N'Danh bạ điện tử & Sơ đồ tổ chức phân cấp' WHERE FunctionId = 96;
UPDATE dbo.Sys_Functions SET Description = N'Lịch tiếp công dân định kỳ của Lãnh đạo' WHERE FunctionId = 97;
UPDATE dbo.Sys_Functions SET Description = N'Lấy ý kiến Dự thảo Văn bản quy phạm pháp luật' WHERE FunctionId = 98;
UPDATE dbo.Sys_Functions SET Description = N'Đối thoại trực tuyến với Lãnh đạo' WHERE FunctionId = 99;
UPDATE dbo.Sys_Functions SET Description = N'Thư viện Audio / Podcast bản tin số' WHERE FunctionId = 100;
UPDATE dbo.Sys_Functions SET Description = N'Quản trị Dòng sự kiện nổi bật (Timeline Events)' WHERE FunctionId = 101;
UPDATE dbo.Sys_Functions SET Description = N'Dynamic Form Builder dựng biểu mẫu khảo sát' WHERE FunctionId = 102;
UPDATE dbo.Sys_Functions SET Description = N'Quản trị Khách hàng & Đối tác liên kết' WHERE FunctionId = 103;
UPDATE dbo.Sys_Functions SET Description = N'Nhắn tin SMS Brandname chỉ đạo điều hành' WHERE FunctionId = 104;
UPDATE dbo.Sys_Functions SET Description = N'Trung tâm Cấu hình Tham số AI & Trợ lý biên tập' WHERE FunctionId = 105;
UPDATE dbo.Sys_Functions SET Description = N'Trợ lý ảo AI Chatbot phục vụ công dân' WHERE FunctionId = 106;
UPDATE dbo.Sys_Functions SET Description = N'Mạng lưới Cổng thành viên Hub-and-Spoke' WHERE FunctionId = 107;
UPDATE dbo.Sys_Functions SET Description = N'Tạp chí điện tử Long-form Emagazine' WHERE FunctionId = 108;
UPDATE dbo.Sys_Functions SET Description = N'Quản lý & Duyệt chi Nhuận bút 3 cấp' WHERE FunctionId = 109;
UPDATE dbo.Sys_Functions SET Description = N'Tự động Thu thập Tin tức RSS Feed 2.0' WHERE FunctionId = 111;
