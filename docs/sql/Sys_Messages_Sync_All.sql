-- ==========================================================================================
-- SCRIPT: Sys_Messages_Sync_All.sql
-- MỤC ĐÍCH: Đồng bộ hóa toàn bộ chuỗi thông báo (Message Keys) cho Core Portal Website
-- CƠ SỞ DỮ LIỆU: coreportal.cenit.vn (SQL Server 10.57.30.16)
-- BẢNG DỮ LIỆU: Sys_Messages (Composite PK: LangCode, LabelKey)
-- TÍNH NĂNG ĐỒNG BỘ: Idempotent (Chạy nhiều lần không gây trùng lặp, bảo toàn dữ liệu hiện có)
-- SỐ LƯỢNG KEY XỬ LÝ: 704 Unique Keys (Bao gồm 100% keys quét từ mã nguồn C# / Razor Views)
-- NGÔN NGỮ HỖ TRỢ: vi-VN (Tiếng Việt) và en-US (Tiếng Anh)
-- THỜI ĐIỂM TẠO: 2026-10-23
-- ==========================================================================================

SET NOCOUNT ON;
GO

-- ==========================================================================================
-- PHẦN 1: ĐỒNG BỘ THÔNG BÁO TIẾNG VIỆT (LangCode = 'vi-VN')
-- ==========================================================================================

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Account_Info')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Account_Info', N'Thông tin tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ActionTypeAdd')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ActionTypeAdd', N'Thêm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ActionTypeDelete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ActionTypeDelete', N'Xoá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ActionTypeEdit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ActionTypeEdit', N'Chỉnh sửa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ActionTypeView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ActionTypeView', N'Xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Add_User_To_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Add_User_To_Role', N'Tài khoản vào nhóm quyền {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_Code', N'Mã thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_Name', N'Tên thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_Name2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_Name2', N'Tên thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_Status', N'Trạng thái', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_Title', N'Thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_URL')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_URL', N'Hình thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Label_View')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Label_View', N'Số lượt xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Album_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Album_Title', N'Thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Amount')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Amount', N'Số lượng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Answer_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Answer_Contents', N'Nội dung phản hồi:', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Answer_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Answer_Title', N'Phản hồi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppConfig_Label_KeyName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppConfig_Label_KeyName', N'Khoá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppConfig_Label_Value')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppConfig_Label_Value', N'Giá trị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppConfig_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppConfig_Title', N'Cấu hình hệ thống', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_ChiuTrachNhiem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_ChiuTrachNhiem', N'Ông Nguyễn Chí Dũng - Phó Chủ tịch UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_ChuQuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_ChuQuan', N'UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_DiaChi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_DiaChi', N'Số 480 Lương Định Của, Phường Tây Nha Trang, Tỉnh Khánh Hòa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_DienThoai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_DienThoai', N'02583.892.377', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_Email', N'ubndtaynhatrang@khanhhoa.gov.vn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_Fax')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_Fax', N'(0258)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_GiayPhep')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_GiayPhep', N'01/GP-STTTT cấp ngày 03/01/2024', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_LienHe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_LienHe', N'Email: ubndtaynhatrang@khanhhoa.gov.vn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppFooter_Nguon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppFooter_Nguon', N'© Bản quyền thuộc UBND Phường Tây Nha Trang Tỉnh Khánh Hòa. Vui lòng trích dẫn nguồn "Trang Thông Tin Điện Tử Phường Tây Nha Trang".', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_Active', N'Kích hoạt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_LayoutName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_LayoutName', N'Tên layout', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_LayoutView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_LayoutView', N'View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_Note', N'Ghi chú', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_NumberCol')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_NumberCol', N'Số cột', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_NumberContentPanel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_NumberContentPanel', N'Số lượng panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Label_ZipFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Label_ZipFile', N'Tệp zip', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppLayout_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppLayout_Title', N'Layout', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_AssemblyName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_AssemblyName', N'Tên thư viện (Assembly)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_Description', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_MainController')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_MainController', N'MainController', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_ModuleFolder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_ModuleFolder', N'Thư mục module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_ModuleName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_ModuleName', N'Tên module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_ModuleView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_ModuleView', N'View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_Note', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_PermissionUsers')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_PermissionUsers', N'Người dùng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppModule_Label_ZipFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppModule_Label_ZipFile', N'Tệp zip', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'AppPanel_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'AppPanel_Title', N'Panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'App_Owner_DisplayName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'App_Owner_DisplayName', N'UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'App_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'App_Title', N'UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Auth_Response_Incorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Auth_Response_Incorrect', N'Tài khoản hoặc mật khẩu không đúng', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_AccessDenied')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_AccessDenied', N'Truy cập bị từ chối', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_AuthenticationRequired')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_AuthenticationRequired', N'Yêu cầu đăng nhập hệ thống', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_AuthenticationTokenExpired')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_AuthenticationTokenExpired', N'Mã phiên xác thực đã hết hạn. Vui lòng đăng nhập lại.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Confirm_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Confirm_Password', N'Nhập lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Current_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Current_Password', N'Mật khẩu hiện tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_IDCardNo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_IDCardNo', N'CCCD', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_IncorrectOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_IncorrectOTP', N'Mã OTP không chính xác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Login')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Login', N'Đăng nhập', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_LoginFail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_LoginFail', N'Đăng nhập lỗi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_LoginIncorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_LoginIncorrect', N'Tài khoản hoặc mật khẩu không đúng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_LoginSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_LoginSuccess', N'Đăng nhập thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_New_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_New_Password', N'Mật khẩu mới', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Passcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Passcode', N'Mã xác thực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Password', N'Mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Profile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Profile', N'Thông tin cá nhân', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_RecoverPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_RecoverPassword', N'Khôi phục mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_RememberMe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_RememberMe', N'Ghi nhớ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_RequireEmailForRecover')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_RequireEmailForRecover', N'Nhập địa chỉ email của bạn và chúng tôi sẽ gửi cho bạn hướng dẫn:', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_RequireEmailForVerify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_RequireEmailForVerify', N'Chương trình sẽ gửi mã xác minh đến email của bạn, hãy nhập mã xác minh.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_Reset_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_Reset_Password', N'Đặt lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_TimeoutOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_TimeoutOTP', N'Hết hạn nhập mã xác thực OTP', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_UserName', N'Tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_UserNotExist')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_UserNotExist', N'Tài khoản không tồn tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_UserOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_UserOTP', N'OTP', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Authorize_VerifyEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Authorize_VerifyEmail', N'Xác thực qua email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'BannerTable_BannerTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'BannerTable_BannerTitle', N'Tiêu đề Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'BannerTable_TagName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'BannerTable_TagName', N'Nhóm Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Banner')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Banner', N'Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Banner_en')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Banner_en', N'Banner (dùng Tiếng Anh)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Image', N'Hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_Description', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_Link', N'Link Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_Show')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_Show', N'Sử dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_TagName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_TagName', N'Nhóm Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_Type', N'Loại Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Label_URL')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Label_URL', N'Hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_RefUrl')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_RefUrl', N'Ref Url', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Banner_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Banner_Title', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'BinhLuan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'BinhLuan_Title', N'Bình luận', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Active', N'Kích hoạt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Add', N'Thêm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Approve', N'Đồng bộ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Back')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Back', N'Trở lại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Cancel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Cancel', N'Thoát', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_ChangePassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_ChangePassword', N'Đổi mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Clear')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Clear', N'Xóa tất cả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Close')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Close', N'Đóng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Confirm', N'Xác nhận', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_ConfirmRegister')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_ConfirmRegister', N'Xác nhận mật khẩu', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Copy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Copy', N'Sao chép', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Delete', N'Xoá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Disable')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Disable', N'Disable', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Download')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Download', N'Tải xuống', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Enable')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Enable', N'Enable', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Export')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Export', N'Export', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_ExportExcel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_ExportExcel', N'Xuất dữ liệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Forward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Forward', N'Chuyển', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Generate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Generate', N'Tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Import')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Import', N'Import', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Login')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Login', N'Đăng nhập', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Logout')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Logout', N'Đăng xuất', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_No')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_No', N'Không', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Preview')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Preview', N'Xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Print')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Print', N'In', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Profile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Profile', N'Thông tin cá nhân', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Register', N'Đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Reset')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Reset', N'Reset', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Save')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Save', N'Lưu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Search')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Search', N'Tìm kiếm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Send')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Send', N'Gửi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_SendCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_SendCode', N'Gửi mã', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Send_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Send_Question', N'Gửi câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Upload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Upload', N'Tải lên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Button_Yes')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Button_Yes', N'Có', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CapDiTich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CapDiTich_Title', N'Cấp di tích', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CatAutoSlide_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CatAutoSlide_DisplayNumber', N'Số tin hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Cate_ProcedureType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Cate_ProcedureType', N'Lĩnh vực xử phạt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Cate_TitleType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Cate_TitleType', N'Chức danh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Cate_TrainingForm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Cate_TrainingForm', N'Hình thức đào tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Cate_TrainingType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Cate_TrainingType', N'Hệ đào tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Cate_UnionType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Cate_UnionType', N'Tổ chức chính quyền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Category_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Category_Code', N'Mã danh mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Category_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Category_Name', N'Tên danh mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Category_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Category_Title', N'Danh mục chung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Category_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Category_Type', N'Loại danh mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CauHinhDangKy_NgayDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CauHinhDangKy_NgayDangKy_Label', N'Ngày đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CauHinhDangKy_SoLuong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CauHinhDangKy_SoLuong_Label', N'Số lượng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CauHinhDangKy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CauHinhDangKy_Title', N'Cấu hình số lượng đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CauHinhRSS_ChonChuyenMuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CauHinhRSS_ChonChuyenMuc', N'Chọn chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'CauHinhRSS_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'CauHinhRSS_Title', N'Cấu hình RSS', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ChuyenMuc_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ChuyenMuc_Label_Name', N'Tên chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ChuyenMuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ChuyenMuc_Title', N'Chuyên mục văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Code_Verify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Code_Verify', N'Mã xác thực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Column_Action')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Column_Action', N'Thao tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Column_No')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Column_No', N'STT', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Combobox_Select')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Combobox_Select', N'Chọn giá trị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Combobox_Select_DiemThamQuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Combobox_Select_DiemThamQuan', N'Chọn di tích văn hóa lịch sử, danh lam thắng cảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Combobox_Select_User')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Combobox_Select_User', N'Chọn người dùng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AccessDenied')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AccessDenied', N'Rất tiếc! Bạn không có quyền', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AccessDenied_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AccessDenied_Message', N'Bạn không có quyền truy cập chức năng này. Vui lòng liên hệ quản trị viên.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Add', N'Thêm mới dữ liệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AddError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AddError', N'Thêm mới {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AddInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AddInfo', N'Thêm mới dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AddSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AddSuccess', N'Thêm mới {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_AddWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_AddWarning', N'Cảnh báo khi thêm mới dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Approve', N'Phê duyệt dữ liệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ApproveError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ApproveError', N'Duyệt {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ApproveInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ApproveInfo', N'Thông tin phê duyệt dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ApproveSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ApproveSuccess', N'Duyệt {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ApproveWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ApproveWarning', N'Cảnh báo khi phê duyệt dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ConfirmError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ConfirmError', N'Phê duyệt {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ConfirmMessage', N'Bạn muốn {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_ConfirmSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_ConfirmSuccess', N'Phê duyệt {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Confirm_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Confirm_Active', N'Bạn muốn kích hoạt {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Confirm_Del_PanelModule')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Confirm_Del_PanelModule', N'Bạn muốn xoá module [{0}] khỏi panel?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DataExisted')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DataExisted', N'Dữ liệu {0} đã tồn tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DataLimit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DataLimit', N'Số lượng {0} vượt quá số lượng cho phép trong ngày', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DataNotExist')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DataNotExist', N'Dữ liệu {0} không tồn tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Delete', N'Xóa dữ liệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DeleteError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DeleteError', N'Xóa {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DeleteInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DeleteInfo', N'Thông tin xóa dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DeleteSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DeleteSuccess', N'Xóa {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_DeleteWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_DeleteWarning', N'Cảnh báo khi xóa dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Error')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Error', N'Có lỗi xảy ra', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Error_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Error_Message', N'Hệ thống bị sự cố. Chúng tôi sẽ cập nhật sớm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_FileNotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_FileNotFound', N'Tệp tin không tồn tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_FormatNotCorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_FormatNotCorrect', N'Định dạng không đúng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Lock')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Lock', N'Địa chỉ IP [{0}] của bạn đã bị khoá do đăng nhập sai nhiều lần. Vui lòng liên hệ quản trị viên để mở khoá.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_MessageCompareNotMatch')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_MessageCompareNotMatch', N'{0} và {1} không khớp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_MessageConfirm_ChangeStatus')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_MessageConfirm_ChangeStatus', N'Bạn muốn cập nhật trạng thái {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_Choose')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_Choose', N'Chọn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_ChooseAFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_ChooseAFile', N'Chọn văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_ChooseAImage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_ChooseAImage', N'Chọn 1 ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_ChooseAReport')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_ChooseAReport', N'Chọn báo cáo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_Generate_Failure')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_Generate_Failure', N'Tạo {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_Generate_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_Generate_Success', N'Tạo {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Message_Summary')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Message_Summary', N'Summary', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_NonFormat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_NonFormat', N'{0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_NonFormatError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_NonFormatError', N'{0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_NonFormatSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_NonFormatSuccess', N'{0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_NotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_NotFound', N'Không tìm thấy', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_NotFound_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_NotFound_Message', N'Chức năng bạn yêu cầu không tồn tại. Vui lòng kiểm tra lại.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_RequiredMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_RequiredMessage', N'Dữ liệu [{0}] bắt buộc nhập', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_TypeNotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_TypeNotFound', N'Loại {0} không tìm thấy trong hệ thống', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_Update')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_Update', N'Cập nhật dữ liệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_UpdateError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_UpdateError', N'Cập nhật {0} thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_UpdateInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_UpdateInfo', N'Thông tin cập nhật dữ liệu: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_UpdateSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_UpdateSuccess', N'Cập nhật {0} thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Common_UpdateWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Common_UpdateWarning', N'Cảnh báo khi cập nhật dữ liệu: {0}', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Condition_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Condition_Title', N'Điều kiện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ConfigSkin_Color')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ConfigSkin_Color', N'Màu sắc chính', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ConfigSkin_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ConfigSkin_Title', N'Cấu hình Template', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_Content')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_Content', N'Nội dung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_Name', N'Tên người gửi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_PageTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_PageTitle', N'Liên hệ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_Phone', N'Số điện thoại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Contact_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Contact_Title', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Control_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Control_Title', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Control_Title_EN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Control_Title_EN', N'Tiêu đề tiếng anh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Control_Title_VN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Control_Title_VN', N'Tiêu đề tiếng việt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Create_new_qrcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Create_new_qrcode', N'Tạo mã mới', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_Email_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_Email_Label', N'Email người đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_NgayHen_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_NgayHen_Label', N'Ngày hẹn làm việc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_PageTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_PageTitle', N'Đăng ký dự án', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_SoDienThoai_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_SoDienThoai_Label', N'Số điện thoại người đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_TenDuAn_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_TenDuAn_Label', N'Tên dự án đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_TenNguoiDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_TenNguoiDangKy_Label', N'Họ và tên người đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyDuAn_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyDuAn_Title', N'Đăng ký dự án', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_DangKyThuyetMinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_DangKyThuyetMinh_Label', N'Đăng ký thuyết minh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_DiaDiemThamQuan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_DiaDiemThamQuan_Label', N'Địa điểm tham quan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_NgayDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_NgayDangKy_Label', N'Ngày đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_SdtNguoiLienHe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_SdtNguoiLienHe_Label', N'Sđt Người liên hệ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_SoDienThoai_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_SoDienThoai_Label', N'Số điện thoại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_SoLuong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_SoLuong_Label', N'Số lượng HS/SV', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_Status_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_Status_Label', N'Trạng thái', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_TenNguoiLienHe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_TenNguoiLienHe_Label', N'Người liên hệ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_TenTruong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_TenTruong_Label', N'Tên trường', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_ThoiGian_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_ThoiGian_Label', N'Thời gian', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_ThongTinChiTiet_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_ThongTinChiTiet_Label', N'Thông tin chi tiết', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_ThongTinCoBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_ThongTinCoBan_Label', N'Thông tin liên hệ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_Title', N'Đăng ký tham quan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_TuKhoa_Label', N'Từ khóa tìm kiếm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DangKyThamQuan_UrlCongVan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DangKyThamQuan_UrlCongVan_Label', N'File công văn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Deactive_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Deactive_ConfirmMessage', N'Bạn muốn ngưng hoạt động {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Delay')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Delay', N'Thời gian chờ (giây)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DiaBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DiaBan_Title', N'Địa bàn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Direction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Direction', N'Hướng chuyển động', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'District_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'District_Label_Code', N'Mã Quận/Huyện/TP', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'District_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'District_Label_Name', N'Tên Quận/Huyện/TP', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'District_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'District_Title', N'Quận/Huyện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Districts_Belong_Province')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Districts_Belong_Province', N'Quận/Huyện trực thuộc Tỉnh/Thành phố {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'DocType_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'DocType_Title', N'Loại biểu mẫu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Doc_Label_FolderName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Doc_Label_FolderName', N'Thư mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Doc_Label_Path')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Doc_Label_Path', N'Đường dẫn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXD_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXD_Manager', N'Export văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXD_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXD_SpanDate', N'Thời gian phát hành', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXP_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXP_Manager', N'Export hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXP_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXP_SpanDate', N'Thời gian', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXV_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXV_Manager', N'Export video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'EXV_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'EXV_SpanDate', N'Thời gian', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Employee_Avatar')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Employee_Avatar', N'Ảnh đại diện nhân viên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Error_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Error_Title', N'Lỗi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FanpageBtn_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FanpageBtn_Link', N'https://www.facebook.com/profile.php?id=100069123480296', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileManager_Label_CreatedDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileManager_Label_CreatedDate', N'Ngày tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileManager_Label_FileExt')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileManager_Label_FileExt', N'Phần mở rộng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileManager_Label_FileName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileManager_Label_FileName', N'Tên tệp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileManager_Label_Files')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileManager_Label_Files', N'Tệp tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileManager_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileManager_Title', N'Quản lý tệp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileName', N'Tập tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'FileUpload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'FileUpload', N'Tập tin đính kèm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Flow_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Flow_Title', N'Sơ đồ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Folder_Label_CreatedBy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Folder_Label_CreatedBy', N'Người tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Folder_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Folder_Label_Name', N'Tên thư mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Folder_Label_ParentFolder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Folder_Label_ParentFolder', N'Thư mục cha', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Folder_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Folder_Title', N'Thư mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Form_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Form_Code', N'Mã', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Form_Desc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Form_Desc', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Form_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Form_Name', N'Tên biểu mẫu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Form_RefDocs')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Form_RefDocs', N'Tệp đính kèm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Form_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Form_Title', N'Biểu mẫu, Quy định', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_Action')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_Action', N'Thao tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_Area')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_Area', N'Area', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_BelongModule')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_BelongModule', N'Thuộc module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_CodeType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_CodeType', N'CodeType', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_Description', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Label_Function')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Label_Function', N'Chức năng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Function_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Function_Title', N'Chức năng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Generator_QR_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Generator_QR_Code', N'Tạo lại mã QR Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HTML_KeyHTML')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HTML_KeyHTML', N'Từ khóa HTML', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HTML_KeyHTML_EN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HTML_KeyHTML_EN', N'Từ khóa HTML tiếng Anh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HTML_KeyHTML_VN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HTML_KeyHTML_VN', N'Từ khóa HTML tiếng Việt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_Icon', N'Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_LanguageKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_LanguageKey', N'Ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_Name', N'Tên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_Parent', N'Menu cha', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_Position')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_Position', N'Thứ tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_ShowIcon_Both')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_ShowIcon_Both', N'Hiện cả Icon và Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_ShowIcon_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_ShowIcon_Icon', N'Hiện Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_ShowIcon_Text')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_ShowIcon_Text', N'Hiện tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_StatusShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_StatusShow', N'Thể hiện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_Url')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_Url', N'Url', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_UseFor')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_UseFor', N'Vị trí', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_UseFor_Horizontal')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_UseFor_Horizontal', N'Menu Ngang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadMenu_UseFor_Vertical')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadMenu_UseFor_Vertical', N'Menu Dọc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HeadSlide_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HeadSlide_Title', N'Hình ảnh Slide', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HienThi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HienThi', N'Hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HienThiDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HienThiDiaBan_Label', N'Hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HienThiLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HienThiLoaiTaiChinh_Label', N'Hiển thị', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'HinhDaiDien')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'HinhDaiDien', N'Hình đại diện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Icon_Help_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Icon_Help_Label', N'Hỗ trợ công dân', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Image_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Image_Title', N'Hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Import_File')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Import_File', N'Tệp tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Info_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Info_Title', N'Thông tin thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction', N'tương tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Answer', N'Trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Date', N'Ngày', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_IsShow', N'Hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Manager', N'Quản lý tương tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Question', N'Thắc mắc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Search_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Search_Title', N'Tìm kiếm câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Interaction_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Interaction_Title', N'Tương tác Công dân', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_CronExpression')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_CronExpression', N'Lịch thực hiện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_IsActive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_IsActive', N'Hoạt động', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_JobDescription')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_JobDescription', N'Mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_JobLibrary')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_JobLibrary', N'Thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_JobName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_JobName', N'Tên dịch vụ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_Name', N'Tên tác vụ nền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Job_Label_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Job_Label_Status', N'Trạng thái', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'KeyLanguage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'KeyLanguage', N'Khóa ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'KeyLanguageEN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'KeyLanguageEN', N'Nội dung Tiếng Anh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'KeyLanguageVN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'KeyLanguageVN', N'Nội dung Tiếng Việt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_LanhDao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_LanhDao', N'Chủ trì', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_LanhDao_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_LanhDao_Manager', N'Quản lý chủ trì', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_LanhDao_Ten')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_LanhDao_Ten', N'Tên chủ trì', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich', N'Lịch công tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_LichTuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_LichTuan', N'Lịch công tác tuần', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_ChinhThuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_ChinhThuc', N'Chính thức', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_LanhDaoId')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_LanhDaoId', N'Chủ trì', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_Manager', N'Quản lý lịch công tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_Nam')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_Nam', N'Năm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_PathFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_PathFile', N'Tập tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_TenFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_TenFile', N'Tên tập tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_Title', N'Lịch công tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LCT_Lich_Tuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LCT_Lich_Tuan', N'Tuần', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Label_Search')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Label_Search', N'Tìm kiếm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Label_ShowQRcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Label_ShowQRcode', N'Nhận mã OTP qua Google Authenticator', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LanguageDesc_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LanguageDesc_Label', N'Tên ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LanguageKey_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LanguageKey_Label', N'Ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Language_English')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Language_English', N'Tiếng Anh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Language_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Language_Title', N'Ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Language_Title_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Language_Title_Add', N'Thêm mới ngôn ngữ Anh - Việt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Language_VietNam')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Language_VietNam', N'Việt Nam', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LichCongTacViewFile_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LichCongTacViewFile_DisplayNumber', N'Số file hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LichSuThaoTac_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LichSuThaoTac_Title', N'Lịch sử thao tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LinhVuc_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LinhVuc_Label_Name', N'Tên lĩnh vực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LinhVuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LinhVuc_Title', N'Lĩnh vực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LoaiHinhDiTich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LoaiHinhDiTich_Title', N'Loại hình di sản văn hóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LoaiTaiChinh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LoaiTaiChinh_Title', N'Loại tài chính', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LoaiVanBan_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LoaiVanBan_Label_Name', N'Tên loại văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'LoaiVanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'LoaiVanBan_Title', N'Loại văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Log_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Log_Manager', N'Xem báo cáo thao tác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Login_Fail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Login_Fail', N'Đăng nhập không thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Login_Fail_IMEI')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Login_Fail_IMEI', N'Tài khoản đã được sử dụng ở một thiết bị khác', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Login_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Login_Success', N'Đăng nhập thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Login_To_Send_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Login_To_Send_Question', N'Đăng nhập để gửi câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MaCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MaCapDiTich_Label', N'Mã cấp di tích', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MaDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MaDiaBan_Label', N'Mã địa bàn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MaLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MaLoaiHinhDiTich_Label', N'Mã loại hình di sản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MaLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MaLoaiTaiChinh_Label', N'Mã loại tài chính', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MailSubject_CancelRegisterNews_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MailSubject_CancelRegisterNews_Message', N'Hủy đăng ký nhận tin bài thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MailSubject_NewsForRegister_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MailSubject_NewsForRegister_Message', N'Trân trọng thông báo đến Quý khách hàng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MailSubject_RegisterNews_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MailSubject_RegisterNews_Message', N'Đăng ký nhận tin bài thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MailSubject_ResetPassword_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MailSubject_ResetPassword_Message', N'Đặt lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ManagerHTML_KeyHTML')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ManagerHTML_KeyHTML', N'Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ManagerMenuLink_IsShowIcon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ManagerMenuLink_IsShowIcon', N'Thể hiện menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ManagerMenuLink_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ManagerMenuLink_Title', N'Menu liên kết', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MediaAlbum')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MediaAlbum', N'Thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'MediaAlbum_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'MediaAlbum_Title', N'Thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_CheckOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_CheckOTP', N'Xác minh 2 lớp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Icon', N'Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_IsHave')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_IsHave', N'Đã quét mã', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_IsShow', N'Hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Link', N'Link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_LinkFunction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_LinkFunction', N'Nhóm chức năng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Name', N'Tên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Parent', N'Menu cha', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Position')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Position', N'Vị trí', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Label_Select_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Label_Select_Parent', N'Menu cha', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Menu_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Menu_Title', N'Menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_ActiveEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_ActiveEmail', N'Tài khoản của bạn đã quá hạn vui lòng kích hoạt lại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_ActiveEmail_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_ActiveEmail_Title', N'Kích hoạt email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Add_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Add_NewsRelated', N'Bạn muốn thêm {0} vào danh sách?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Approve', N'Xác nhận duyệt {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_ChapNhanDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_ChapNhanDieuChinh', N'Bạn chấp nhận duyệt yêu cầu điều chỉnh của bài viết {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_ChoDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_ChoDuyet', N'Bạn muốn chờ duyệt tin {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Confirm', N'Phê duyệt {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Delete', N'Bạn muốn xoá {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Delete_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Delete_NewsRelated', N'Bạn muốn xóa {0} ra khỏi danh sách?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Duyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Duyet', N'Bạn muốn duyệt hiển thị tin {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_DuyetHienThi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_DuyetHienThi', N'Duyệt hiển thị bình luận {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_ForgotPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_ForgotPassword', N'Hãy nhập email của bạn để đặt lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_KhongDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_KhongDuyet', N'Bạn muốn không duyệt tin {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_Remove_From_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_Remove_From_Role', N'Tài khoản {0} ra khỏi nhóm quyền {1}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_TuChoiDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_TuChoiDieuChinh', N'Bạn từ chối duyệt yêu cầu điều chỉnh của bài viết {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Confirm_YeuCauDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Confirm_YeuCauDieuChinh', N'Bạn muốn điều chỉnh tin bài {0} ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_ForgotPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_ForgotPassword', N'Quên mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Import_Failure')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Import_Failure', N'Import dữ liệu thất bại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Import_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Import_Success', N'Import dữ liệu thành công', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Label_AppKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Label_AppKey', N'Khóa cấu hình', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Label_AppValue')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Label_AppValue', N'Giá trị cấu hình', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Label_LabelKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Label_LabelKey', N'Mã khoá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Label_LangCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Label_LangCode', N'Ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Label_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Label_Message', N'Nội dung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Member_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Member_Register', N'Đăng ký tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_NotMember')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_NotMember', N'Chưa có tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Placeholder_AvatarInput')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Placeholder_AvatarInput', N'Kéo thả ảnh đại diện hoặc nhấn để chọn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_SetPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_SetPassword', N'Vui lòng nhập mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_Title', N'Nhãn chương trình', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Message_WelcomBack')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Message_WelcomBack', N'Chào mừng trở lại,', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_ContinueForm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_ContinueForm', N'Lưu và tiếp tục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Accessibility')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Accessibility', N'Quyền truy cập', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Active', N'Kích hoạt {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Add', N'Thêm mới {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Answer', N'Trả lời {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Approve', N'Duyệt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Authorize')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Authorize', N'Phân quyền {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_ChangePassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_ChangePassword', N'Đặt lại mật khẩu {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Confirm', N'Xác nhận {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Copy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Copy', N'Sao chép', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Deactive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Deactive', N'Ngưng hoạt động {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Delete', N'Xoá {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Duyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Duyet', N'Duyệt {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Edit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Edit', N'Cập nhật {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Import')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Import', N'Import dữ liệu {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Install')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Install', N'Cài đặt {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Permission')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Permission', N'Quyền thao tác {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Print')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Print', N'In {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_ReActive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_ReActive', N'Kích hoạt lại {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Register', N'Đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Resize')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Resize', N'Kích thước {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Send')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Send', N'Gửi {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_SendEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_SendEmail', N'Reset mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_SetPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_SetPassword', N'Đặt mật khẩu {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Modal_Title_Upload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Modal_Title_Upload', N'Tải lên {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Model_Title_PheDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Model_Title_PheDuyet', N'Phê duyệt {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Module_Message_Permision')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Module_Message_Permision', N'Phân quyền sử dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Module_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Module_Title', N'Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Most_View_News_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Most_View_News_Label', N'BÀI VIẾT XEM NHIỀU NHẤT', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewByCat_CatID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewByCat_CatID', N'Nhóm chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewByCat_CatID2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewByCat_CatID2', N'Nhóm chuyên mục 2', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewByCat_CatID3')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewByCat_CatID3', N'Nhóm chuyên mục 3', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewByCat_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewByCat_DisplayNumber', N'Số hình hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewByCat_ShowDescription')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewByCat_ShowDescription', N'Hiển thị mô tả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NewQuestion_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NewQuestion_Title', N'Câu hỏi mới', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'News_CatCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'News_CatCode', N'Chuyên mục tin tức', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'News_CatCodeTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'News_CatCodeTitle', N'Tiêu đề khối tin chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'News_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'News_DisplayNumber', N'Số lượng tin hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NgayCapNhat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NgayCapNhat', N'Ngày cập nhật', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NgayHetHieuLuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NgayHetHieuLuc_Title', N'Ngày hết hiệu lực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NgayKhoaDangKy_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NgayKhoaDangKy_Date', N'Ngày khóa đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NgayKhoaDangKy_Reason')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NgayKhoaDangKy_Reason', N'Lý do', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NgayKhoaDangKy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NgayKhoaDangKy_Title', N'Khóa đăng ký tham quan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NoiBanHanh_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NoiBanHanh_Label_Name', N'Tên nơi ban hành', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'NoiBanHanh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'NoiBanHanh_Title', N'Nơi ban hành', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Option_Label_IsCorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Option_Label_IsCorrect', N'Lựa chọn này là đúng ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Option_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Option_Label_Name', N'Câu trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Option_Label_Result')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Option_Label_Result', N'Kết quả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Option_Label_ViewOrder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Option_Label_ViewOrder', N'Thứ tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Option_Label_Vote')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Option_Label_Vote', N'Lượt bình trọn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Options_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Options_Title', N'Câu trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Page_Key')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Page_Key', N'Mã trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Page_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Page_Name', N'Tên trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Page_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Page_Title', N'Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PanelModule_Label_Module')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PanelModule_Label_Module', N'Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PanelModule_Label_PanelName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PanelModule_Label_PanelName', N'Tên panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PanelModule_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PanelModule_Title', N'Module cho panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_Active', N'Trạng thái kích hoạt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_Note', N'Ghi chú Panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_NumCols')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_NumCols', N'Số cột hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_Ordinal')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_Ordinal', N'Thứ tự sắp xếp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_Title', N'Panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panel_Width')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panel_Width', N'Độ rộng Panel (%)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Panels_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Panels_Title', N'Quản lý các Panel cho giao diện {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_Action_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_Action_Add', N'Thêm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_Action_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_Action_Delete', N'Xoá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_Action_Edit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_Action_Edit', N'Cập nhật', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_Action_View')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_Action_View', N'Xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_FunctionName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_FunctionName', N'Chức năng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permission_ModuleName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permission_ModuleName', N'Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Permit_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Permit_Title', N'Quyền xử lý', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Picture')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Picture', N'hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Placeholer_Search_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Placeholer_Search_Question', N'Nhập nội dung câu hỏi cần tìm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Please_Check_Info_Via_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Please_Check_Info_Via_Email', N'Thông tin tài khoản đã gửi qua email [{0}]. Vui lòng kiểm tra email.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Please_Type_Account_Info')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Please_Type_Account_Info', N'Vui lòng nhập thông tin tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Province_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Province_Label_Code', N'Mã Tỉnh/Thành phố', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Province_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Province_Label_Name', N'Tên Tỉnh/Thành phố', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Province_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Province_Title', N'Tỉnh/Thành phố', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PublicCate_Label_CateType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PublicCate_Label_CateType', N'Loại danh mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PublicCate_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PublicCate_Label_Name', N'Tên danh mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'PublicCate_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'PublicCate_Title', N'Danh mục dùng chung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Answer', N'Giải đáp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Answer_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Answer_Contents', N'Nội dung phản hồi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Answer_RefFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Answer_RefFile', N'Tệp đính kèm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Date', N'Ngày hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Field')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Field', N'Lĩnh vực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_IsShow', N'Hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Item')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Item', N'hỏi đáp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Manager', N'Quản lý hỏi đáp', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Member_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Member_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Member_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Member_FullName', N'Họ tên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Member_IDCardNo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Member_IDCardNo', N'CCCD', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Member_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Member_Phone', N'Điện thoại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question', N'Câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_QuestionCateName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_QuestionCateName', N'Tên chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_QuestionCate_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_QuestionCate_Title', N'Chuyên mục câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_Content')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_Content', N'Mô tả chi tiết câu hỏi (nếu có)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_Contents', N'Nội dung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_HasAnswered')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_HasAnswered', N'Đã trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_RefFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_RefFile', N'Tệp đính kèm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_Status', N'Trạng thái', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Question_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Question_Title', N'Câu hỏi thường gặp', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_Title', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QA_UpdateDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QA_UpdateDate', N'Ngày cập nhật', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QLTBThongBao_Tieude')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QLTBThongBao_Tieude', N'Tiêu đề thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QLTBThongBao_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QLTBThongBao_Title', N'Quản lý thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QLTBThongBao_TrichDanThongBao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QLTBThongBao_TrichDanThongBao', N'Trích dẫn thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QTTBMucLuc_MaMucLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QTTBMucLuc_MaMucLuc', N'Mã mục lục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QTTBMucLuc_TenMucLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QTTBMucLuc_TenMucLuc', N'Tên mục lục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QTTBQuanLyTag_TagsName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QTTBQuanLyTag_TagsName', N'Tên Tag', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QTTB_Author_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QTTB_Author_Label', N'Họ tên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QTTB_Content_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QTTB_Content_Label', N'Nội dung bình luận', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_CatID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_CatID', N'Mã chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_CatName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_CatName', N'Tên chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_HeSoNhuanBut')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_HeSoNhuanBut', N'Hệ số nhuận bút', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_News_Category_ID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_News_Category_ID', N'Chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_TenTacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_TenTacGia', N'Tên tác giả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'QuanTriTinBai_URL_RSS')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'QuanTriTinBai_URL_RSS', N'Đường dẫn URL', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Question_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Question_Contents', N'Nội dung câu hỏi:', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Question_Status_All')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Question_Status_All', N'Tất cả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Question_Status_HadAnswer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Question_Status_HadAnswer', N'Đã trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Question_Status_NotAnswerYet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Question_Status_NotAnswerYet', N'Chưa trả lời', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Question_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Question_Title', N'Câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'RSS_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'RSS_Title', N'RSS', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ReActive_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ReActive_ConfirmMessage', N'Bạn muốn kích hoạt lại {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Reason_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Reason_Label', N'Lý do', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Reason_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Reason_Title', N'Lý do', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'RegisterNews')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'RegisterNews', N'Đăng ký nhận tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'RegisterNews_CreatedDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'RegisterNews_CreatedDate', N'Ngày đăng ký', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'RegisterNews_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'RegisterNews_Email', N'Email nhận tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Register_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Register_Email', N'Email nhận tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ResetPassword_Token_Expired_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ResetPassword_Token_Expired_Message', N'Hết hạn đặt lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ResetPassword_Token_Incorrect_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ResetPassword_Token_Incorrect_Message', N'Thông tin đặt lại mật khẩu không chính xác. Vui lòng kiểm tra lại.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Role_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Role_Label_Name', N'Tên', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Role_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Role_Title', N'Nhóm quyền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Search_Results_Found')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Search_Results_Found', N'{0} kết quả được tìm thấy', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Send_Email_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Send_Email_Code', N'Gửi mã qua email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SiteMap_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SiteMap_Title', N'Site Map', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Slide_Height')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Slide_Height', N'Chiều cao', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Slide_IsShowTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Slide_IsShowTitle', N'Hiển thị tên ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Slide_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Slide_Title', N'Tiêu đề Slide', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SoLuong')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SoLuong', N'Số lượng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SoLuong_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SoLuong_Title', N'Số lượng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Statistics_Label_Month')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Statistics_Label_Month', N'Tháng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Statistics_Label_Year')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Statistics_Label_Year', N'Năm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Statistics_News_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Statistics_News_Title', N'Thống kê tin bài', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Statistics_VanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Statistics_VanBan_Title', N'Thống kê văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SuDungCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SuDungCapDiTich_Label', N'Sử dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SuDungLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SuDungLoaiHinhDiTich_Label', N'Sử dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SubDomain_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SubDomain_Label', N'Sub domain', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SubpageName_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SubpageName_Label', N'Tên trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Subpage_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Subpage_Title', N'Trang thành phần', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Success_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Success_Title', N'Thành công', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Config')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Config', N'Tên khảo sát', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_EndDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_EndDate', N'Ngày kết thúc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_IsPublishAll')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_IsPublishAll', N'Khảo sát công khai ?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_Order')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_Order', N'Thứ Tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_Question', N'Câu Hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_StartDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_StartDate', N'Ngày bắt đầu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Label_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Label_Type', N'Loại câu hỏi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Survey_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Survey_Title', N'Quản lý khảo sát', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Surveys_Config')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Surveys_Config', N'Cấu hình khảo sát ý kiến', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Surveys_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Surveys_Title', N'Khảo Sát', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysConfig_ConfigDesc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysConfig_ConfigDesc', N'Ý nghĩa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysConfig_ConfigKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysConfig_ConfigKey', N'Khóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysConfig_ConfigValue')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysConfig_ConfigValue', N'Giá trị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysConfig_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysConfig_Title', N'Cấu hình ứng dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysJob_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysJob_Title', N'Job', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'SysLanguage_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'SysLanguage_Title', N'Ngôn ngữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TB_BinhLuan_Status_Hide_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TB_BinhLuan_Status_Hide_Label', N'Bị ẩn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TB_BinhLuan_Status_New_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TB_BinhLuan_Status_New_Label', N'Mới', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TB_BinhLuan_Status_Show_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TB_BinhLuan_Status_Show_Label', N'Công khai', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_BoPhan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_BoPhan', N'Bộ phận', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_ButDanh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_ButDanh', N'Bút danh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_GhiChu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_GhiChu', N'Ghi chú', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_Phone', N'Điện thoại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_QuanLyTacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_QuanLyTacGia', N'Quản lý tác giả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TG_TacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TG_TacGia', N'Tác giả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_Author')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_Author', N'Tác giả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_DateEnd')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_DateEnd', N'Ngày kết thúc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_DateStart')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_DateStart', N'Ngày bắt đầu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_Headline')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_Headline', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_Money')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_Money', N'Tổng tiền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_SumCharacter')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_SumCharacter', N'Tổng ký tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_SumImage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_SumImage', N'Tổng hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_SumImage2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_SumImage2', N'Tổng hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TKNB_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TKNB_Title', N'Thống kê nhuận bút', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Team_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Team_Label_Code', N'Mã Khu vực', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Team_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Team_Label_Name', N'Tên Khu vực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Team_Label_Ward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Team_Label_Ward', N'Phường/Xã', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Team_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Team_Title', N'Khu vực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Teams_Belong_Ward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Teams_Belong_Ward', N'Khu vực trực thuộc Phường/Xã {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TenCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TenCapDiTich_Label', N'Tên cấp di tích', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TenDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TenDiaBan_Label', N'Tên địa bàn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TenFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TenFile', N'Tên tập tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TenLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TenLoaiHinhDiTich_Label', N'Tên loại hình di sản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TenLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TenLoaiTaiChinh_Label', N'Tên loại tài chính', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai', N'Thể loại tin', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai_Label_Code', N'Mã thể loại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai_Label_DateStart')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai_Label_DateStart', N'Ngày áp dụng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai_Label_Money')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai_Label_Money', N'Nhuận bút', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai_Label_Name', N'Tên thể loại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TheLoaiTinBai_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TheLoaiTinBai_Title', N'Thể loại tin bài', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBaoSlide_ThongBaoSlide')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBaoSlide_ThongBaoSlide', N'Chọn thông báo trình chiếu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_BgColor_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_BgColor_Label', N'Màu nền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_FontSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_FontSize_Label', N'Cỡ chữ (px)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_IsShowTitle_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_IsShowTitle_Label', N'Hiện tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_PageSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_PageSize_Label', N'Số lượng thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_TextColor_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_TextColor_Label', N'Màu chữ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_ThongBao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_ThongBao', N'Chọn thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThongBao_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThongBao_Title', N'Thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThuTuCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThuTuCapDiTich_Label', N'Thứ tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThuTuLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThuTuLoaiHinhDiTich_Label', N'Thứ tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ThuTuLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ThuTuLoaiTaiChinh_Label', N'Thứ tự', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_Content_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_Content_Label', N'Nội dung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_FileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_FileOrLink_Label', N'File hoặc link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_HideFileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_HideFileOrLink_Label', N'Ẩn file hoặc link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_TieuDe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_TieuDe_Label', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_Title', N'Tin tài chính', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_TrichDan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_TrichDan_Label', N'Trích dẫn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_TuKhoa_Label', N'Từ khóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTaiChinh_UrlFileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTaiChinh_UrlFileOrLink_Label', N'Link hoặc file', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTongHopV2_ChieuCao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTongHopV2_ChieuCao', N'Chiều cao khung tin (px)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTongHopV2_SoTinMoi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTongHopV2_SoTinMoi', N'Số lượng tin mới', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTongHopV2_SoTinNoiBat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTongHopV2_SoTinNoiBat', N'Số lượng tin nổi bật', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinTongHopV2_TuChuyen')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinTongHopV2_TuChuyen', N'Thời gian tự chuyển (giây)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TinXemNhieu_PageSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TinXemNhieu_PageSize_Label', N'Số bài viết / trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TitlePicture')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TitlePicture', N'Tiêu đề hình ảnh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TitleType_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TitleType_Title', N'Chức danh, chức vụ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet', N'Bài viết', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet_LuotXem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet_LuotXem', N'Lượt xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet_NgayDang')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet_NgayDang', N'Ngày đăng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet_NgayTao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet_NgayTao', N'Ngày tạo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet_ThoiHanDang')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet_ThoiHanDang', N'Thời gian đăng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_BaiViet_Tieude')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_BaiViet_Tieude', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_ChuyenMuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_ChuyenMuc', N'Chuyên mục', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_DiSanVanHoa')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_DiSanVanHoa', N'Di sản văn hóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_NewsRelated', N'Tin liên quan', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_LuotTai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_LuotTai', N'Lượt tải', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_LuotXem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_LuotXem', N'Lượt xem', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_NgayHetHieuLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_NgayHetHieuLuc', N'Ngày hết hiệu lực', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_NgayPhatHanh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_NgayPhatHanh', N'Ngày phát hành', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_NoiDung')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_NoiDung', N'Nội dung', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_SoKyHieu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_SoKyHieu', N'Số ký hiệu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_TacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_TacGia', N'Tác giả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_TieuDe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_TieuDe', N'Tiêu đề', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_TomTat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_TomTat', N'Tóm tắt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_TrichYeu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_TrichYeu', N'Trích yếu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Title_VanBan_TuKhoa')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Title_VanBan_TuKhoa', N'Từ khóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Tooltip_Fanpage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Tooltip_Fanpage', N'Fanpage UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Tooltip_LienHe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Tooltip_LienHe', N'Gửi câu hỏi đến UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Tooltip_Zalo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Tooltip_Zalo', N'Zalo UBND Phường Tây Nha Trang', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'TuKhoa_Label', N'Từ khóa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Type_Notify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Type_Notify', N'Tin thông báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Type_Propagate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Type_Propagate', N'Tin tuyên truyền quảng bá', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Unit_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Unit_Label_Code', N'Mã đơn vị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Unit_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Unit_Label_Name', N'Tên đơn vị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Unit_Label_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Unit_Label_Parent', N'Thuộc đơn vị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Unit_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Unit_Title', N'Sơ đồ tổ chức', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'UpdatedBy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'UpdatedBy_Title', N'Cập nhật bởi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Current_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Current_Email', N'Email người dùng hiện tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Current_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Current_FullName', N'Họ và tên người dùng hiện tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Current_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Current_UserName', N'Tên đăng nhập hiện tại', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_Avatar')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_Avatar', N'Ảnh đại diện người dùng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_ConfirmPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_ConfirmPassword', N'Nhập lại mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_FullName', N'Tên đầy đủ', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_Group')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_Group', N'Nhóm quyền', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_OfficeName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_OfficeName', N'Tên đơn vị, phòng ban', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_Password', N'Mật khẩu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Label_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Label_UserName', N'Tài khoản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'User_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'User_Title', N'Người dùng', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Users_Belong_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Users_Belong_Role', N'Danh sách tài khoản được phân quyền {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'VanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'VanBan_Title', N'Văn bản', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'VideoByAlbum_AlbumID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'VideoByAlbum_AlbumID', N'Nhóm thư viện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'VideoByAlbum_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'VideoByAlbum_DisplayNumber', N'Số video hiển thị', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Browser_Warning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Browser_Warning', N'Trình duyệt của bạn không hỗ trợ xem video.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Image', N'Hình ảnh thu nhỏ video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Label', N'Quản lý video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Label_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Label_Image', N'Hình ảnh đại diện video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Label_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Label_Title', N'Tiêu đề Video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_NotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_NotFound', N'Không tìm thấy video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Title', N'Tiêu đề video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Video_Watch')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Video_Watch', N'Xem video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ViewAll_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ViewAll_Title', N'Xem tất cả', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Ward_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Ward_Label_Code', N'Mã Xã/Phường', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Ward_Label_District')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Ward_Label_District', N'Quận/Huyện', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Ward_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Ward_Label_Name', N'Tên Phường/Xã', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Ward_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Ward_Title', N'Phường/Xã', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Wards_Belong_District')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Wards_Belong_District', N'Phường/Xã trực thuộc Quận/Huyện {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'Warning_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'Warning_Title', N'Cảnh báo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'vi-VN' AND LabelKey = 'ZaloBtn_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('vi-VN', 'ZaloBtn_Link', N'https://zalo.me/', GETDATE());
GO

-- ==========================================================================================
-- PHẦN 2: ĐỒNG BỘ THÔNG BÁO TIẾNG ANH (LangCode = 'en-US')
-- ==========================================================================================

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Account_Info')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Account_Info', N'Account Information', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ActionTypeAdd')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ActionTypeAdd', N'Add', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ActionTypeDelete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ActionTypeDelete', N'Delete', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ActionTypeEdit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ActionTypeEdit', N'Edit', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ActionTypeView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ActionTypeView', N'View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Add_User_To_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Add_User_To_Role', N'Account to role group {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_Code', N'Gallery Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_Name', N'Gallery Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_Name2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_Name2', N'Gallery Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_Status', N'Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_Title', N'Gallery', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_URL')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_URL', N'Gallery Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Label_View')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Label_View', N'Views', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Album_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Album_Title', N'Gallery Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Amount')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Amount', N'Quantity', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Answer_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Answer_Contents', N'Response Content:', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Answer_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Answer_Title', N'Feedback Response', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppConfig_Label_KeyName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppConfig_Label_KeyName', N'Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppConfig_Label_Value')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppConfig_Label_Value', N'Value', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppConfig_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppConfig_Title', N'System Configuration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_ChiuTrachNhiem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_ChiuTrachNhiem', N'Mr. Nguyen Chi Dung - Vice Chairman of West Nha Trang Ward People''s Committee', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_ChuQuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_ChuQuan', N'West Nha Trang Ward People''s Committee', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_DiaChi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_DiaChi', N'No. 480 Luong Dinh Cua, West Nha Trang Ward, Khanh Hoa Province', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_DienThoai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_DienThoai', N'02583.892.377', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_Email', N'ubnd.phuongtaynhatrang@khanhhoa.gov.vn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_Fax')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_Fax', N'02583.892.378', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_GiayPhep')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_GiayPhep', N'License No. 01/GP-STTTT issued on 03/01/2024', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_LienHe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_LienHe', N'Email: ubndtaynhatrang@khanhhoa.gov.vn', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppFooter_Nguon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppFooter_Nguon', N'© Copyright by People''s Committee of West Nha Trang Ward, Khanh Hoa Province. Please cite source ''West Nha Trang Ward Web Portal''.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_Active', N'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_LayoutName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_LayoutName', N'Layout Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_LayoutView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_LayoutView', N'Layout View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_Note', N'Note', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_NumberCol')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_NumberCol', N'Number of Columns', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_NumberContentPanel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_NumberContentPanel', N'Number of Content Panels', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Label_ZipFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Label_ZipFile', N'Layout Zip File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppLayout_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppLayout_Title', N'Layout Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_AssemblyName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_AssemblyName', N'Assembly Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_Description', N'Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_MainController')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_MainController', N'Main Controller', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_ModuleFolder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_ModuleFolder', N'Module Folder', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_ModuleName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_ModuleName', N'Module Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_ModuleView')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_ModuleView', N'Module View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_Note', N'Note', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_PermissionUsers')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_PermissionUsers', N'Permission Users', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppModule_Label_ZipFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppModule_Label_ZipFile', N'Zip Package File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'AppPanel_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'AppPanel_Title', N'Panel Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'App_Owner_DisplayName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'App_Owner_DisplayName', N'People''s Committee of West Nha Trang Ward', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'App_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'App_Title', N'West Nha Trang Ward Portal', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Auth_Response_Incorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Auth_Response_Incorrect', N'Incorrect username or password', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_AccessDenied')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_AccessDenied', N'Access Denied', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_AuthenticationRequired')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_AuthenticationRequired', N'System login required', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_AuthenticationTokenExpired')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_AuthenticationTokenExpired', N'Authentication token has expired. Please log in again.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Confirm_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Confirm_Password', N'Confirm Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Current_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Current_Password', N'Current Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_IDCardNo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_IDCardNo', N'Citizen ID Card (CCCD)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_IncorrectOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_IncorrectOTP', N'Incorrect OTP code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Login')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Login', N'Login', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_LoginFail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_LoginFail', N'Login failed', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_LoginIncorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_LoginIncorrect', N'Incorrect username or password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_LoginSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_LoginSuccess', N'Logged in successfully', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_New_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_New_Password', N'New Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Passcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Passcode', N'Passcode', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Password', N'Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Profile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Profile', N'Personal Profile', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_RecoverPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_RecoverPassword', N'Recover Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_RememberMe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_RememberMe', N'Remember Me', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_RequireEmailForRecover')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_RequireEmailForRecover', N'Enter your email address and we will send you recovery instructions:', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_RequireEmailForVerify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_RequireEmailForVerify', N'A verification code will be sent to your email, please enter the code.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_Reset_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_Reset_Password', N'Reset Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_TimeoutOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_TimeoutOTP', N'OTP verification code has expired', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_UserName', N'Username', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_UserNotExist')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_UserNotExist', N'Account does not exist', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_UserOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_UserOTP', N'OTP Verification Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Authorize_VerifyEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Authorize_VerifyEmail', N'Email Verification', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'BannerTable_BannerTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'BannerTable_BannerTitle', N'Banner Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'BannerTable_TagName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'BannerTable_TagName', N'Banner Group', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Banner')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Banner', N'Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Banner_en')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Banner_en', N'Banner (English)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Image', N'Banner Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_Description', N'Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_Link', N'Link Banner', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_Show')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_Show', N'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_TagName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_TagName', N'Banner Group', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_Type', N'Banner Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Label_URL')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Label_URL', N'Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_RefUrl')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_RefUrl', N'Referral URL', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Banner_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Banner_Title', N'Banner Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'BinhLuan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'BinhLuan_Title', N'Comments', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Active', N'Activate', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Add', N'Add', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Approve', N'Synchronize', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Back')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Back', N'Back', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Cancel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Cancel', N'Cancel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_ChangePassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_ChangePassword', N'Change Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Clear')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Clear', N'Clear All', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Close')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Close', N'Close', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Confirm', N'Confirm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_ConfirmRegister')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_ConfirmRegister', N'Confirm Password', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Copy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Copy', N'Copy', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Delete', N'Delete', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Disable')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Disable', N'Disable', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Download')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Download', N'Download', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Enable')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Enable', N'Enable', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Export')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Export', N'Export', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_ExportExcel')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_ExportExcel', N'Export Excel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Forward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Forward', N'Forward', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Generate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Generate', N'Generate', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Import')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Import', N'Import', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Login')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Login', N'Login', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Logout')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Logout', N'Logout', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_No')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_No', N'No', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Preview')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Preview', N'Preview', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Print')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Print', N'Print', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Profile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Profile', N'Personal Profile', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Register', N'Register', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Reset')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Reset', N'Reset', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Save')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Save', N'Save', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Search')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Search', N'Search', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Send')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Send', N'Send', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_SendCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_SendCode', N'Send Verification Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Send_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Send_Question', N'Submit Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Upload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Upload', N'Upload', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Button_Yes')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Button_Yes', N'Yes', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CapDiTich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CapDiTich_Title', N'Monument Rank', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CatAutoSlide_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CatAutoSlide_DisplayNumber', N'Number of Displayed Articles', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Cate_ProcedureType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Cate_ProcedureType', N'Penalty Procedure Field', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Cate_TitleType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Cate_TitleType', N'Cate Title Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Cate_TrainingForm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Cate_TrainingForm', N'Cate Training Form', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Cate_TrainingType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Cate_TrainingType', N'Cate Training Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Cate_UnionType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Cate_UnionType', N'Cate Union Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Category_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Category_Code', N'Category Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Category_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Category_Name', N'Category Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Category_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Category_Title', N'Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Category_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Category_Type', N'Category Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CauHinhDangKy_NgayDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CauHinhDangKy_NgayDangKy_Label', N'Registration Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CauHinhDangKy_SoLuong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CauHinhDangKy_SoLuong_Label', N'Quantity', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CauHinhDangKy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CauHinhDangKy_Title', N'Cau Hinh Dang Ky', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CauHinhRSS_ChonChuyenMuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CauHinhRSS_ChonChuyenMuc', N'Select Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'CauHinhRSS_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'CauHinhRSS_Title', N'RSS Configuration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ChuyenMuc_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ChuyenMuc_Label_Name', N'Category Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ChuyenMuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ChuyenMuc_Title', N'Document Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Code_Verify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Code_Verify', N'Verification Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Column_Action')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Column_Action', N'Actions', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Column_No')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Column_No', N'No.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Combobox_Select')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Combobox_Select', N'Combobox Select', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Combobox_Select_DiemThamQuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Combobox_Select_DiemThamQuan', N'Combobox Select Diem Tham Quan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Combobox_Select_User')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Combobox_Select_User', N'Combobox Select User', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AccessDenied')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AccessDenied', N'Sorry! You do not have permission', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AccessDenied_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AccessDenied_Message', N'You do not have permission to access this feature. Please contact administrator.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Add', N'Add new data', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AddError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AddError', N'Failed to add new {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AddInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AddInfo', N'Add data: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AddSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AddSuccess', N'Add new {0} successfully', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_AddWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_AddWarning', N'Warning when adding data: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Approve', N'Approve data', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ApproveError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ApproveError', N'Failed to approve {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ApproveInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ApproveInfo', N'Approval information: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ApproveSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ApproveSuccess', N'Approve {0} successfully', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ApproveWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ApproveWarning', N'Warning when approving data: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ConfirmError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ConfirmError', N'Common Confirm Error', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ConfirmMessage', N'Common Confirm Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_ConfirmSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_ConfirmSuccess', N'Common Confirm Success', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Confirm_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Confirm_Active', N'Common Confirm Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Confirm_Del_PanelModule')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Confirm_Del_PanelModule', N'Common Confirm Del Panel Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DataExisted')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DataExisted', N'Data already exists', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DataLimit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DataLimit', N'Data limit exceeded', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DataNotExist')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DataNotExist', N'Data does not exist', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Delete', N'Delete data', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DeleteError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DeleteError', N'Failed to delete {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DeleteInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DeleteInfo', N'Deletion information: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DeleteSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DeleteSuccess', N'Delete {0} successfully', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_DeleteWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_DeleteWarning', N'Warning when deleting data: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Error')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Error', N'Common Error', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Error_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Error_Message', N'Common Error Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_FileNotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_FileNotFound', N'Common File Not Found', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_FormatNotCorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_FormatNotCorrect', N'Common Format Not Correct', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Lock')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Lock', N'Common Lock', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_MessageCompareNotMatch')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_MessageCompareNotMatch', N'{0} does not match {1}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_MessageConfirm_ChangeStatus')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_MessageConfirm_ChangeStatus', N'Common Message Confirm Change Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_Choose')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_Choose', N'-- Select --', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_ChooseAFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_ChooseAFile', N'Common Message Choose A File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_ChooseAImage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_ChooseAImage', N'Common Message Choose A Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_ChooseAReport')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_ChooseAReport', N'Common Message Choose A Report', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_Generate_Failure')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_Generate_Failure', N'Common Message Generate Failure', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_Generate_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_Generate_Success', N'Common Message Generate Success', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Message_Summary')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Message_Summary', N'Summary', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_NonFormat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_NonFormat', N'Invalid format', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_NonFormatError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_NonFormatError', N'Common Non Format Error', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_NonFormatSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_NonFormatSuccess', N'Common Non Format Success', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_NotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_NotFound', N'Common Not Found', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_NotFound_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_NotFound_Message', N'Common Not Found Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_RequiredMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_RequiredMessage', N'Please enter {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_TypeNotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_TypeNotFound', N'Common Type Not Found', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_Update')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_Update', N'Update data', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_UpdateError')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_UpdateError', N'Failed to update {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_UpdateInfo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_UpdateInfo', N'Update information: {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_UpdateSuccess')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_UpdateSuccess', N'Update {0} successfully', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Common_UpdateWarning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Common_UpdateWarning', N'Warning when updating data: {0}', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Condition_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Condition_Title', N'Condition', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ConfigSkin_Color')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ConfigSkin_Color', N'Skin Color', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ConfigSkin_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ConfigSkin_Title', N'Skin Configuration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_Content')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_Content', N'Contact Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_Email', N'Contact Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_Name', N'Full Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_PageTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_PageTitle', N'Contact', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_Phone', N'Phone Number', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Contact_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Contact_Title', N'Contact Information', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Control_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Control_Title', N'Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Control_Title_EN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Control_Title_EN', N'English Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Control_Title_VN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Control_Title_VN', N'Vietnamese Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Create_new_qrcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Create_new_qrcode', N'Generate New QR Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_Email_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_Email_Label', N'Registrant Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_NgayHen_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_NgayHen_Label', N'Appointment Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_PageTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_PageTitle', N'Project Registration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_SoDienThoai_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_SoDienThoai_Label', N'Registrant Phone Number', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_TenDuAn_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_TenDuAn_Label', N'Project Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_TenNguoiDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_TenNguoiDangKy_Label', N'Registrant Full Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyDuAn_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyDuAn_Title', N'Project Registration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_DangKyThuyetMinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_DangKyThuyetMinh_Label', N'Register Audio Guide', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_DiaDiemThamQuan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_DiaDiemThamQuan_Label', N'Visiting Location', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_NgayDangKy_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_NgayDangKy_Label', N'Registration Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_SdtNguoiLienHe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_SdtNguoiLienHe_Label', N'Dang Ky Tham Quan Sdt Nguoi Lien He', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_SoDienThoai_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_SoDienThoai_Label', N'Phone Number', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_SoLuong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_SoLuong_Label', N'Number of Visitors', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_Status_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_Status_Label', N'Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_TenNguoiLienHe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_TenNguoiLienHe_Label', N'Dang Ky Tham Quan Ten Nguoi Lien He', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_TenTruong_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_TenTruong_Label', N'Dang Ky Tham Quan Ten Truong', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_ThoiGian_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_ThoiGian_Label', N'Time', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_ThongTinChiTiet_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_ThongTinChiTiet_Label', N'Dang Ky Tham Quan Thong Tin Chi Tiet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_ThongTinCoBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_ThongTinCoBan_Label', N'Dang Ky Tham Quan Thong Tin Co Ban', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_Title', N'Visit Registration Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_TuKhoa_Label', N'Search Keyword', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DangKyThamQuan_UrlCongVan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DangKyThamQuan_UrlCongVan_Label', N'Dang Ky Tham Quan Url Cong Van', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Deactive_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Deactive_ConfirmMessage', N'Do you want to deactivate {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Delay')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Delay', N'Delay Time (seconds)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DiaBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DiaBan_Title', N'Territory / Area', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Direction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Direction', N'Display Direction', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'District_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'District_Label_Code', N'District Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'District_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'District_Label_Name', N'District Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'District_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'District_Title', N'District', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Districts_Belong_Province')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Districts_Belong_Province', N'Districts belonging to Province/City {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'DocType_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'DocType_Title', N'Form / Template Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Doc_Label_FolderName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Doc_Label_FolderName', N'Folder Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Doc_Label_Path')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Doc_Label_Path', N'Document File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXD_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXD_Manager', N'Export Documents', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXD_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXD_SpanDate', N'Release Period', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXP_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXP_Manager', N'Export Images', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXP_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXP_SpanDate', N'Time Period', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXV_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXV_Manager', N'Export Video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'EXV_SpanDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'EXV_SpanDate', N'Time Period', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Employee_Avatar')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Employee_Avatar', N'Employee Avatar', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Error_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Error_Title', N'Error Notification', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FanpageBtn_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FanpageBtn_Link', N'https://www.facebook.com/profile.php?id=100069123480296', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileManager_Label_CreatedDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileManager_Label_CreatedDate', N'Created Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileManager_Label_FileExt')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileManager_Label_FileExt', N'File Manager File Ext', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileManager_Label_FileName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileManager_Label_FileName', N'File Manager File Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileManager_Label_Files')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileManager_Label_Files', N'File Manager Files', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileManager_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileManager_Title', N'File Manager', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileName', N'File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'FileUpload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'FileUpload', N'File Upload', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Flow_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Flow_Title', N'Workflow Diagram', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Folder_Label_CreatedBy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Folder_Label_CreatedBy', N'Creator', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Folder_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Folder_Label_Name', N'Folder Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Folder_Label_ParentFolder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Folder_Label_ParentFolder', N'Folder Parent Folder', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Folder_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Folder_Title', N'Folder', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Form_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Form_Code', N'Form Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Form_Desc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Form_Desc', N'Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Form_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Form_Name', N'Form Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Form_RefDocs')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Form_RefDocs', N'Form Ref Docs', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Form_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Form_Title', N'Form', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_Action')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_Action', N'Action', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_Area')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_Area', N'Area', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_BelongModule')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_BelongModule', N'Belongs to Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_CodeType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_CodeType', N'Function Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_Description')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_Description', N'Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Label_Function')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Label_Function', N'Function', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Function_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Function_Title', N'System Functions', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Generator_QR_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Generator_QR_Code', N'Regenerate QR Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HTML_KeyHTML')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HTML_KeyHTML', N'HTML Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HTML_KeyHTML_EN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HTML_KeyHTML_EN', N'English HTML Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HTML_KeyHTML_VN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HTML_KeyHTML_VN', N'Vietnamese HTML Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_Icon', N'Menu Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_LanguageKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_LanguageKey', N'Language', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_Name', N'Menu Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_Parent', N'Parent Menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_Position')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_Position', N'Menu Position', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_ShowIcon_Both')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_ShowIcon_Both', N'Head Menu Show Icon Both', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_ShowIcon_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_ShowIcon_Icon', N'Head Menu Show Icon Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_ShowIcon_Text')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_ShowIcon_Text', N'Head Menu Show Icon Text', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_StatusShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_StatusShow', N'Display Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_Url')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_Url', N'Menu URL', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_UseFor')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_UseFor', N'Use For', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_UseFor_Horizontal')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_UseFor_Horizontal', N'Horizontal Menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadMenu_UseFor_Vertical')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadMenu_UseFor_Vertical', N'Head Menu Use For Vertical', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HeadSlide_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HeadSlide_Title', N'Header Slide Images', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HienThi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HienThi', N'Display', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HienThiDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HienThiDiaBan_Label', N'Display Territory', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HienThiLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HienThiLoaiTaiChinh_Label', N'Display Financial Type', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'HinhDaiDien')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'HinhDaiDien', N'Hinh Dai Dien', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Icon_Help_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Icon_Help_Label', N'Citizen Support', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Image_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Image_Title', N'Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Import_File')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Import_File', N'Data File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Info_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Info_Title', N'Notification Info', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction', N'Interaction', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Answer', N'Interaction Answer', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Date', N'Interaction Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_IsShow', N'Display', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Manager', N'Interaction Manager', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Question', N'Interaction Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Search_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Search_Title', N'Interaction Search', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Interaction_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Interaction_Title', N'Interaction', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_CronExpression')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_CronExpression', N'Cron Expression', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_IsActive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_IsActive', N'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_JobDescription')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_JobDescription', N'Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_JobLibrary')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_JobLibrary', N'Library', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_JobName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_JobName', N'Service Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_Name', N'Job Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Job_Label_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Job_Label_Status', N'Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'KeyLanguage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'KeyLanguage', N'Language Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'KeyLanguageEN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'KeyLanguageEN', N'English Language Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'KeyLanguageVN')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'KeyLanguageVN', N'Vietnamese Language Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_LanhDao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_LanhDao', N'Chairperson', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_LanhDao_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_LanhDao_Manager', N'Leader Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_LanhDao_Ten')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_LanhDao_Ten', N'Leader Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich', N'L C T Lich', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_LichTuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_LichTuan', N'L C T Lich Tuan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_ChinhThuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_ChinhThuc', N'L C T Lich Chinh Thuc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_LanhDaoId')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_LanhDaoId', N'Leader', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_Manager', N'L C T Lich Manager', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_Nam')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_Nam', N'L C T Lich Nam', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_PathFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_PathFile', N'Attachment File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_TenFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_TenFile', N'L C T Lich Ten File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_Title', N'L C T Lich', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LCT_Lich_Tuan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LCT_Lich_Tuan', N'L C T Lich Tuan', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Label_Search')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Label_Search', N'Search', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Label_ShowQRcode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Label_ShowQRcode', N'Receive OTP via Google Authenticator', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LanguageDesc_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LanguageDesc_Label', N'Language Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LanguageKey_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LanguageKey_Label', N'Language', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Language_English')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Language_English', N'Language English', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Language_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Language_Title', N'Language', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Language_Title_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Language_Title_Add', N'Language Add', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Language_VietNam')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Language_VietNam', N'Language Viet Nam', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LichCongTacViewFile_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LichCongTacViewFile_DisplayNumber', N'Number of Files Displayed', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LichSuThaoTac_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LichSuThaoTac_Title', N'Activity Log', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LinhVuc_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LinhVuc_Label_Name', N'Field Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LinhVuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LinhVuc_Title', N'Field / Sector', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LoaiHinhDiTich_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LoaiHinhDiTich_Title', N'Cultural Heritage Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LoaiTaiChinh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LoaiTaiChinh_Title', N'Financial Category', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LoaiVanBan_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LoaiVanBan_Label_Name', N'Document Type Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'LoaiVanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'LoaiVanBan_Title', N'Document Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Log_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Log_Manager', N'Activity Reports', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Login_Fail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Login_Fail', N'Login Fail', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Login_Fail_IMEI')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Login_Fail_IMEI', N'Login Fail I M E I', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Login_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Login_Success', N'Login Success', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Login_To_Send_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Login_To_Send_Question', N'Login To Send Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MaCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MaCapDiTich_Label', N'Monument Rank Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MaDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MaDiaBan_Label', N'Territory Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MaLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MaLoaiHinhDiTich_Label', N'Heritage Type Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MaLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MaLoaiTaiChinh_Label', N'Financial Category Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MailSubject_CancelRegisterNews_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MailSubject_CancelRegisterNews_Message', N'Mail Subject Cancel Register News Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MailSubject_NewsForRegister_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MailSubject_NewsForRegister_Message', N'Mail Subject News For Register Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MailSubject_RegisterNews_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MailSubject_RegisterNews_Message', N'Mail Subject Register News Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MailSubject_ResetPassword_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MailSubject_ResetPassword_Message', N'Mail Subject Reset Password Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ManagerHTML_KeyHTML')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ManagerHTML_KeyHTML', N'HTML Content Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ManagerMenuLink_IsShowIcon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ManagerMenuLink_IsShowIcon', N'Show Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ManagerMenuLink_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ManagerMenuLink_Title', N'Web Links Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MediaAlbum')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MediaAlbum', N'Media Album', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'MediaAlbum_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'MediaAlbum_Title', N'Media Gallery', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_CheckOTP')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_CheckOTP', N'2-Factor Verification', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Icon')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Icon', N'Menu Icon', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_IsHave')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_IsHave', N'QR Code Scanned', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_IsShow', N'Display', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Link', N'Menu Link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_LinkFunction')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_LinkFunction', N'Menu Link Function', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Name', N'Menu Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Parent', N'Parent Menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Position')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Position', N'Menu Position', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Label_Select_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Label_Select_Parent', N'Parent Menu', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Menu_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Menu_Title', N'Menu Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_ActiveEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_ActiveEmail', N'Your account has expired, please reactivate', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_ActiveEmail_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_ActiveEmail_Title', N'Activate Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Add_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Add_NewsRelated', N'Do you want to add {0} to the list?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Approve', N'Message Confirm Approve', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_ChapNhanDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_ChapNhanDieuChinh', N'Message Confirm Chap Nhan Dieu Chinh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_ChoDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_ChoDuyet', N'Message Confirm Cho Duyet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Confirm', N'Approve {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Delete', N'Are you sure you want to delete {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Delete_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Delete_NewsRelated', N'Message Confirm Delete News Related', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Duyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Duyet', N'Message Confirm Duyet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_DuyetHienThi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_DuyetHienThi', N'Message Confirm Duyet Hien Thi', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_ForgotPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_ForgotPassword', N'Message Confirm Forgot Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_KhongDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_KhongDuyet', N'Message Confirm Khong Duyet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_Remove_From_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_Remove_From_Role', N'Message Confirm Remove From Role', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_TuChoiDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_TuChoiDieuChinh', N'Message Confirm Tu Choi Dieu Chinh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Confirm_YeuCauDieuChinh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Confirm_YeuCauDieuChinh', N'Message Confirm Yeu Cau Dieu Chinh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_ForgotPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_ForgotPassword', N'Message Forgot Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Import_Failure')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Import_Failure', N'Message Import Failure', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Import_Success')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Import_Success', N'Message Import Success', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Label_AppKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Label_AppKey', N'Configuration Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Label_AppValue')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Label_AppValue', N'Configuration Value', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Label_LabelKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Label_LabelKey', N'Message Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Label_LangCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Label_LangCode', N'Message Lang Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Label_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Label_Message', N'Message Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Member_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Member_Register', N'Message Member Register', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_NotMember')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_NotMember', N'Message Not Member', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Placeholder_AvatarInput')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Placeholder_AvatarInput', N'Message Placeholder Avatar Input', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_SetPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_SetPassword', N'Message Set Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_Title', N'Message', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Message_WelcomBack')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Message_WelcomBack', N'Message Welcom Back', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_ContinueForm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_ContinueForm', N'Save and Continue', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Accessibility')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Accessibility', N'Access Permissions', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Active', N'Activate {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Add', N'Add New {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Answer', N'Modal Answer', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Approve')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Approve', N'Modal Approve', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Authorize')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Authorize', N'Modal Authorize', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_ChangePassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_ChangePassword', N'Modal Change Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Confirm')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Confirm', N'Modal Confirm', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Copy')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Copy', N'Modal Copy', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Deactive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Deactive', N'Modal Deactive', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Delete', N'Delete {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Duyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Duyet', N'Modal Duyet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Edit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Edit', N'Edit {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Import')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Import', N'Modal Import', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Install')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Install', N'Modal Install', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Permission')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Permission', N'Modal Permission', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Print')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Print', N'Print {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_ReActive')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_ReActive', N'Modal Re Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Register')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Register', N'Modal Register', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Resize')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Resize', N'Modal Resize', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Send')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Send', N'Modal Send', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_SendEmail')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_SendEmail', N'Modal Send Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_SetPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_SetPassword', N'Modal Set Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Modal_Title_Upload')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Modal_Title_Upload', N'Modal Upload', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Model_Title_PheDuyet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Model_Title_PheDuyet', N'Approve {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Module_Message_Permision')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Module_Message_Permision', N'Assign Access Permissions', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Module_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Module_Title', N'Module Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Most_View_News_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Most_View_News_Label', N'MOST VIEWED ARTICLES', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewByCat_CatID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewByCat_CatID', N'News Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewByCat_CatID2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewByCat_CatID2', N'Category 2', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewByCat_CatID3')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewByCat_CatID3', N'Category 3', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewByCat_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewByCat_DisplayNumber', N'Number of Displayed Images', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewByCat_ShowDescription')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewByCat_ShowDescription', N'Show Description', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NewQuestion_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NewQuestion_Title', N'New Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'News_CatCode')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'News_CatCode', N'News Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'News_CatCodeTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'News_CatCodeTitle', N'Category Block Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'News_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'News_DisplayNumber', N'Number of Articles to Display', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NgayCapNhat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NgayCapNhat', N'Updated date', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NgayHetHieuLuc_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NgayHetHieuLuc_Title', N'Expiration Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NgayKhoaDangKy_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NgayKhoaDangKy_Date', N'Ngay Khoa Dang Ky Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NgayKhoaDangKy_Reason')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NgayKhoaDangKy_Reason', N'Ngay Khoa Dang Ky Reason', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NgayKhoaDangKy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NgayKhoaDangKy_Title', N'Ngay Khoa Dang Ky', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NoiBanHanh_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NoiBanHanh_Label_Name', N'Issuing Agency Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'NoiBanHanh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'NoiBanHanh_Title', N'Issuing Agency', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Option_Label_IsCorrect')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Option_Label_IsCorrect', N'Correct Answer', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Option_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Option_Label_Name', N'Option Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Option_Label_Result')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Option_Label_Result', N'Option Result', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Option_Label_ViewOrder')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Option_Label_ViewOrder', N'Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Option_Label_Vote')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Option_Label_Vote', N'Option Vote', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Options_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Options_Title', N'Answers', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Page_Key')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Page_Key', N'trang Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Page_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Page_Name', N'trang Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Page_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Page_Title', N'Page Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PanelModule_Label_Module')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PanelModule_Label_Module', N'Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PanelModule_Label_PanelName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PanelModule_Label_PanelName', N'panel Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PanelModule_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PanelModule_Title', N'Module for Panel', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_Active')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_Active', N'Active Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_Note')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_Note', N'Panel Note', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_NumCols')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_NumCols', N'Number of Columns', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_Ordinal')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_Ordinal', N'Display Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_Title', N'Panel Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panel_Width')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panel_Width', N'Panel Width (%)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Panels_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Panels_Title', N'Manage Panels for Layout {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_Action_Add')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_Action_Add', N'Permission Action Add', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_Action_Delete')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_Action_Delete', N'Permission Action Delete', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_Action_Edit')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_Action_Edit', N'Permission Action Edit', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_Action_View')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_Action_View', N'View', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_FunctionName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_FunctionName', N'Permission Function Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permission_ModuleName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permission_ModuleName', N'Module', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Permit_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Permit_Title', N'Processing Permission', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Picture')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Picture', N'Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Placeholer_Search_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Placeholer_Search_Question', N'Enter search query for question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Please_Check_Info_Via_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Please_Check_Info_Via_Email', N'Account information has been sent to email [{0}]. Please check your inbox.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Please_Type_Account_Info')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Please_Type_Account_Info', N'Please enter account information', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Province_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Province_Label_Code', N'Province Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Province_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Province_Label_Name', N'Province Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Province_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Province_Title', N'Province', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PublicCate_Label_CateType')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PublicCate_Label_CateType', N'Public Cate Cate Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PublicCate_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PublicCate_Label_Name', N'Public Cate Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'PublicCate_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'PublicCate_Title', N'Public Cate', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Answer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Answer', N'Answer / Solution', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Answer_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Answer_Contents', N'Response Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Answer_RefFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Answer_RefFile', N'Attached File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Date')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Date', N'Q A Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Field')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Field', N'Q A Field', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_IsShow')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_IsShow', N'Display', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Item')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Item', N'Q&a', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Manager')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Manager', N'Q A Manager', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Member_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Member_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Member_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Member_FullName', N'Full name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Member_IDCardNo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Member_IDCardNo', N'CCCD', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Member_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Member_Phone', N'Phone', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question', N'Q A Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_QuestionCateName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_QuestionCateName', N'Q A Question Cate Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_QuestionCate_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_QuestionCate_Title', N'Q A Question Cate', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_Content')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_Content', N'Question Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_Contents', N'Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_HasAnswered')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_HasAnswered', N'Q A Question Has Answered', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_RefFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_RefFile', N'Q A Question Ref File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_Status')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_Status', N'Status', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Question_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Question_Title', N'Question Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_Title', N'Q&A Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QA_UpdateDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QA_UpdateDate', N'Updated date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QLTBThongBao_Tieude')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QLTBThongBao_Tieude', N'Notice Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QLTBThongBao_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QLTBThongBao_Title', N'Notice Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QLTBThongBao_TrichDanThongBao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QLTBThongBao_TrichDanThongBao', N'Notice Excerpt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QTTBMucLuc_MaMucLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QTTBMucLuc_MaMucLuc', N'Table of Contents Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QTTBMucLuc_TenMucLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QTTBMucLuc_TenMucLuc', N'Table of Contents Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QTTBQuanLyTag_TagsName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QTTBQuanLyTag_TagsName', N'Tag Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QTTB_Author_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QTTB_Author_Label', N'Full name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QTTB_Content_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QTTB_Content_Label', N'Comment Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_CatID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_CatID', N'Quan Tri Tin Bai Cat I D', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_CatName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_CatName', N'Quan Tri Tin Bai Cat Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_HeSoNhuanBut')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_HeSoNhuanBut', N'Quan Tri Tin Bai He So Nhuan But', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_News_Category_ID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_News_Category_ID', N'News Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_TenTacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_TenTacGia', N'Name of Author', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'QuanTriTinBai_URL_RSS')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'QuanTriTinBai_URL_RSS', N'RSS URL', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Question_Contents')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Question_Contents', N'Question Contents', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Question_Status_All')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Question_Status_All', N'Question Status All', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Question_Status_HadAnswer')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Question_Status_HadAnswer', N'Question Status Had Answer', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Question_Status_NotAnswerYet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Question_Status_NotAnswerYet', N'Question Status Not Answer Yet', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Question_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Question_Title', N'Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'RSS_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'RSS_Title', N'RSS', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ReActive_ConfirmMessage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ReActive_ConfirmMessage', N'Do you want to reactivate {0}?', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Reason_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Reason_Label', N'Reason', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Reason_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Reason_Title', N'Reason', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'RegisterNews')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'RegisterNews', N'Register News', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'RegisterNews_CreatedDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'RegisterNews_CreatedDate', N'Registration Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'RegisterNews_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'RegisterNews_Email', N'Newsletter Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Register_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Register_Email', N'Registration Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ResetPassword_Token_Expired_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ResetPassword_Token_Expired_Message', N'Password reset token has expired', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ResetPassword_Token_Incorrect_Message')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ResetPassword_Token_Incorrect_Message', N'Password reset information is incorrect. Please verify and try again.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Role_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Role_Label_Name', N'Role Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Role_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Role_Title', N'Role Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Search_Results_Found')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Search_Results_Found', N'{0} results found', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Send_Email_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Send_Email_Code', N'Send code via email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SiteMap_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SiteMap_Title', N'Site Map', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Slide_Height')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Slide_Height', N'Height', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Slide_IsShowTitle')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Slide_IsShowTitle', N'Show Slide Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Slide_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Slide_Title', N'Slide Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SoLuong')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SoLuong', N'Quantity', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SoLuong_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SoLuong_Title', N'Quantity', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Statistics_Label_Month')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Statistics_Label_Month', N'Statistics Month', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Statistics_Label_Year')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Statistics_Label_Year', N'Statistics Year', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Statistics_News_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Statistics_News_Title', N'Statistics News', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Statistics_VanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Statistics_VanBan_Title', N'Statistics Van Ban', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SuDungCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SuDungCapDiTich_Label', N'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SuDungLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SuDungLoaiHinhDiTich_Label', N'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SubDomain_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SubDomain_Label', N'Sub domain', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SubpageName_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SubpageName_Label', N'trang Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Subpage_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Subpage_Title', N'Subpage Component', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Success_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Success_Title', N'Success Notification', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Config')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Config', N'Survey Configuration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_EndDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_EndDate', N'End Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_IsPublishAll')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_IsPublishAll', N'Publish to All', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_Order')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_Order', N'Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_Question')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_Question', N'Survey Question', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_StartDate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_StartDate', N'Start Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Label_Type')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Label_Type', N'Survey Type', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Survey_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Survey_Title', N'Survey Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Surveys_Config')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Surveys_Config', N'Survey Configuration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Surveys_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Surveys_Title', N'Survey', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysConfig_ConfigDesc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysConfig_ConfigDesc', N'Sys Config Config Desc', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysConfig_ConfigKey')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysConfig_ConfigKey', N'Sys Config Config Key', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysConfig_ConfigValue')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysConfig_ConfigValue', N'Sys Config Config Value', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysConfig_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysConfig_Title', N'Sys Config', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysJob_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysJob_Title', N'Job', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'SysLanguage_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'SysLanguage_Title', N'System Languages', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TB_BinhLuan_Status_Hide_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TB_BinhLuan_Status_Hide_Label', N'Hidden', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TB_BinhLuan_Status_New_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TB_BinhLuan_Status_New_Label', N'New', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TB_BinhLuan_Status_Show_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TB_BinhLuan_Status_Show_Label', N'Public', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_BoPhan')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_BoPhan', N'Department', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_ButDanh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_ButDanh', N'Pseudonym / Pen Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_GhiChu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_GhiChu', N'Note', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_Phone')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_Phone', N'Phone', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_QuanLyTacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_QuanLyTacGia', N'Author Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TG_TacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TG_TacGia', N'Author', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_Author')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_Author', N'Author', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_DateEnd')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_DateEnd', N'End Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_DateStart')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_DateStart', N'Start Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_Headline')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_Headline', N'Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_Money')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_Money', N'T K N B Money', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_SumCharacter')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_SumCharacter', N'T K N B Sum Character', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_SumImage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_SumImage', N'T K N B Sum Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_SumImage2')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_SumImage2', N'T K N B Sum Image2', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TKNB_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TKNB_Title', N'Advanced Search', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Team_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Team_Label_Code', N'Team Code', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Team_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Team_Label_Name', N'Team Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Team_Label_Ward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Team_Label_Ward', N'Team Ward', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Team_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Team_Title', N'Team', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Teams_Belong_Ward')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Teams_Belong_Ward', N'Teams belonging to Ward/Commune {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TenCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TenCapDiTich_Label', N'Monument Rank Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TenDiaBan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TenDiaBan_Label', N'Territory Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TenFile')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TenFile', N'Ten File', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TenLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TenLoaiHinhDiTich_Label', N'Heritage Type Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TenLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TenLoaiTaiChinh_Label', N'Financial Category Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai', N'The Loai Tin Bai', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai_Label_Code', N'The Loai Tin Bai Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai_Label_DateStart')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai_Label_DateStart', N'The Loai Tin Bai Date Start', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai_Label_Money')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai_Label_Money', N'The Loai Tin Bai Money', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai_Label_Name', N'The Loai Tin Bai Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TheLoaiTinBai_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TheLoaiTinBai_Title', N'The Loai Tin Bai', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBaoSlide_ThongBaoSlide')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBaoSlide_ThongBaoSlide', N'Select Slide Notice', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_BgColor_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_BgColor_Label', N'Background Color', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_FontSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_FontSize_Label', N'Font Size', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_IsShowTitle_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_IsShowTitle_Label', N'Show Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_PageSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_PageSize_Label', N'Page Size', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_TextColor_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_TextColor_Label', N'Text Color', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_ThongBao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_ThongBao', N'Select Notice', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThongBao_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThongBao_Title', N'Notice', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThuTuCapDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThuTuCapDiTich_Label', N'Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThuTuLoaiHinhDiTich_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThuTuLoaiHinhDiTich_Label', N'Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ThuTuLoaiTaiChinh_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ThuTuLoaiTaiChinh_Label', N'Order', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_Content_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_Content_Label', N'Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_FileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_FileOrLink_Label', N'Tin Tai Chinh File Or Link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_HideFileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_HideFileOrLink_Label', N'Tin Tai Chinh Hide File Or Link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_TieuDe_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_TieuDe_Label', N'Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_Title', N'Tin Tai Chinh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_TrichDan_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_TrichDan_Label', N'Excerpt', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_TuKhoa_Label', N'Keywords', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTaiChinh_UrlFileOrLink_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTaiChinh_UrlFileOrLink_Label', N'Tin Tai Chinh Url File Or Link', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTongHopV2_ChieuCao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTongHopV2_ChieuCao', N'News Box Height (px)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTongHopV2_SoTinMoi')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTongHopV2_SoTinMoi', N'Number of Recent Articles', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTongHopV2_SoTinNoiBat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTongHopV2_SoTinNoiBat', N'Number of Featured Articles', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinTongHopV2_TuChuyen')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinTongHopV2_TuChuyen', N'Auto Switch Interval (seconds)', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TinXemNhieu_PageSize_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TinXemNhieu_PageSize_Label', N'Most Viewed Page Size', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TitlePicture')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TitlePicture', N'Title Picture', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TitleType_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TitleType_Title', N'Title / Position', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet', N'Article', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet_LuotXem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet_LuotXem', N'Views', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet_NgayDang')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet_NgayDang', N'Published Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet_NgayTao')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet_NgayTao', N'Created date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet_ThoiHanDang')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet_ThoiHanDang', N'Publication Expiration', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_BaiViet_Tieude')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_BaiViet_Tieude', N'Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_ChuyenMuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_ChuyenMuc', N'Category', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_DiSanVanHoa')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_DiSanVanHoa', N'Di San Van Hoa', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_NewsRelated')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_NewsRelated', N'News Related', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_LuotTai')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_LuotTai', N'Van Ban Luot Tai', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_LuotXem')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_LuotXem', N'Views', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_NgayHetHieuLuc')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_NgayHetHieuLuc', N'Expiration Date', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_NgayPhatHanh')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_NgayPhatHanh', N'Van Ban Ngay Phat Hanh', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_NoiDung')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_NoiDung', N'Content', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_SoKyHieu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_SoKyHieu', N'Document Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_TacGia')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_TacGia', N'Author', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_TieuDe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_TieuDe', N'Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_TomTat')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_TomTat', N'Van Ban Tom Tat', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_TrichYeu')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_TrichYeu', N'Abstract', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Title_VanBan_TuKhoa')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Title_VanBan_TuKhoa', N'Document Keyword', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Tooltip_Fanpage')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Tooltip_Fanpage', N'West Nha Trang Ward People''s Committee Fanpage', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Tooltip_LienHe')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Tooltip_LienHe', N'Send inquiry to West Nha Trang Ward People''s Committee', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Tooltip_Zalo')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Tooltip_Zalo', N'West Nha Trang Ward People''s Committee Zalo', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'TuKhoa_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'TuKhoa_Label', N'Keyword', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Type_Notify')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Type_Notify', N'Official Notices', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Type_Propagate')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Type_Propagate', N'Promotional News', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Unit_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Unit_Label_Code', N'Unit Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Unit_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Unit_Label_Name', N'Unit Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Unit_Label_Parent')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Unit_Label_Parent', N'Unit Parent', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Unit_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Unit_Title', N'Unit', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'UpdatedBy_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'UpdatedBy_Title', N'Updated By', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Current_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Current_Email', N'Current User Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Current_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Current_FullName', N'Current User Full Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Current_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Current_UserName', N'Current Username', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_Avatar')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_Avatar', N'User Avatar', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_ConfirmPassword')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_ConfirmPassword', N'Confirm Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_Email')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_Email', N'Email', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_FullName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_FullName', N'Full Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_Group')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_Group', N'Role Group', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_OfficeName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_OfficeName', N'Department / Office Name', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_Password')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_Password', N'Password', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Label_UserName')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Label_UserName', N'Username', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'User_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'User_Title', N'User Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Users_Belong_Role')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Users_Belong_Role', N'List of accounts assigned to role {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'VanBan_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'VanBan_Title', N'Document', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'VideoByAlbum_AlbumID')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'VideoByAlbum_AlbumID', N'Gallery Group', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'VideoByAlbum_DisplayNumber')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'VideoByAlbum_DisplayNumber', N'Number of Displayed Videos', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Browser_Warning')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Browser_Warning', N'Your browser does not support video playback.', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Image', N'Video Thumbnail', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Label')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Label', N'Video Management', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Label_Image')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Label_Image', N'Video Thumbnail Image', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Label_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Label_Title', N'Video Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_NotFound')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_NotFound', N'Video not found', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Title', N'Video Title', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Video_Watch')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Video_Watch', N'Xem video', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ViewAll_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ViewAll_Title', N'View All', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Ward_Label_Code')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Ward_Label_Code', N'Ward Code', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Ward_Label_District')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Ward_Label_District', N'Ward District', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Ward_Label_Name')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Ward_Label_Name', N'Ward Name', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Ward_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Ward_Title', N'Ward', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Wards_Belong_District')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Wards_Belong_District', N'Wards/Communes belonging to District {0}', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'Warning_Title')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'Warning_Title', N'Warning Notification', GETDATE());
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LangCode = 'en-US' AND LabelKey = 'ZaloBtn_Link')
    INSERT INTO Sys_Messages (LangCode, LabelKey, Message, ModifyDate) VALUES ('en-US', 'ZaloBtn_Link', N'https://zalo.me/', GETDATE());
GO

-- ==========================================================================================
-- PHẦN 3: KIỂM THỬ XÁC NHẬN TOÀN VẸN DỮ LIỆU SAU ĐỒNG BỘ
-- ==========================================================================================

SELECT LangCode, COUNT(*) AS TotalMessages
FROM Sys_Messages
GROUP BY LangCode;
GO
