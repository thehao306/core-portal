-- =========================================================================================
-- KỊCH BẢN CẬP NHẬT CSDL CHUẨN HÓA BỐ CỤC, CẤU TRÚC & YÊU CẦU KỸ THUẬT THEO THÔNG TƯ 22/2023 & TT 2026
-- CƠ QUAN: BỘ THÔNG TIN & TRUYỀN THÔNG / BỘ KHOA HỌC & CÔNG NGHỆ
-- HỆ THỐNG: CORE PORTAL WEBSITE (PORTAL T)
-- =========================================================================================

SET NOCOUNT ON;

-- 1. Bổ sung các bản ghi Sys_Messages chuẩn hóa
IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_License' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_License', 'vi-VN', N'Giấy phép thiết lập:', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Giấy phép thiết lập:', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_License' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_License' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_License', 'en-US', N'Establishment License:', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Establishment License:', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_License' AND LangCode = 'en-US';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_License_Value' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_License_Value', 'vi-VN', N'Giấy phép số: 68/GP-TTĐT do Cục PTTH&TTĐT cấp ngày 15/01/2024', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Giấy phép số: 68/GP-TTĐT do Cục PTTH&TTĐT cấp ngày 15/01/2024', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_License_Value' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_License_Value' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_License_Value', 'en-US', N'License No: 68/GP-TTĐT issued by Authority of Broadcasting and Electronic Information', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'License No: 68/GP-TTĐT issued by Authority of Broadcasting and Electronic Information', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_License_Value' AND LangCode = 'en-US';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_ContentManager_Value' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_ContentManager_Value', 'vi-VN', N'Trưởng Ban Biên Tập: Giám đốc Cổng Thông tin điện tử Portal T', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Trưởng Ban Biên Tập: Giám đốc Cổng Thông tin điện tử Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_ContentManager_Value' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_ContentManager_Value' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_ContentManager_Value', 'en-US', N'Editor-in-Chief: Director of Portal T Electronic Information Portal', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Editor-in-Chief: Director of Portal T Electronic Information Portal', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_ContentManager_Value' AND LangCode = 'en-US';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_EMC_Label' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_EMC_Label', 'vi-VN', N'Đã kết nối Hệ thống Giám sát, đo lường Chính phủ số (Hệ thống EMC)', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Đã kết nối Hệ thống Giám sát, đo lường Chính phủ số (Hệ thống EMC)', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_EMC_Label' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_EMC_Label' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_EMC_Label', 'en-US', N'Connected to Digital Government Monitoring System (EMC)', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Connected to Digital Government Monitoring System (EMC)', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_EMC_Label' AND LangCode = 'en-US';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_LastUpdated' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_LastUpdated', 'vi-VN', N'Cập nhật lần cuối:', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Cập nhật lần cuối:', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_LastUpdated' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_LastUpdated' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_LastUpdated', 'en-US', N'Last updated:', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'Last updated:', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_LastUpdated' AND LangCode = 'en-US';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_Member_Portals' AND LangCode = 'vi-VN')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_Member_Portals', 'vi-VN', N'CỔNG THÀNH VIÊN TRỰC THUỘC', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'CỔNG THÀNH VIÊN TRỰC THUỘC', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_Member_Portals' AND LangCode = 'vi-VN';

IF NOT EXISTS (SELECT 1 FROM Sys_Messages WHERE LabelKey = 'Footer_Member_Portals' AND LangCode = 'en-US')
    INSERT INTO Sys_Messages (LabelKey, LangCode, Message, ModifyDate) VALUES ('Footer_Member_Portals', 'en-US', N'MEMBER PORTALS', GETDATE());
ELSE
    UPDATE Sys_Messages SET Message = N'MEMBER PORTALS', ModifyDate = GETDATE() WHERE LabelKey = 'Footer_Member_Portals' AND LangCode = 'en-US';

-- 2. Cập nhật Sys_Configs lưu trữ thông số giám sát EMC và mạng xã hội
IF NOT EXISTS (SELECT 1 FROM Sys_Configs WHERE ConfigKey = 'EMC_Tracking_Code')
    INSERT INTO Sys_Configs (ConfigKey, ConfigValue, ConfigDesc, IsDeleted, CreatedBy, CreatedDate) 
    VALUES ('EMC_Tracking_Code', N'<script id="emc-tracking" type="text/javascript">window._emcSettings={portalId:"PORTAL-T-KH",govLevel:"Provincial",active:true};</script>', N'Mã nhúng giám sát EMC Chính phủ số', 0, 'admin', GETDATE());
ELSE
    UPDATE Sys_Configs SET ConfigValue = N'<script id="emc-tracking" type="text/javascript">window._emcSettings={portalId:"PORTAL-T-KH",govLevel:"Provincial",active:true};</script>', LastModifiedBy = 'admin', LastModifiedDate = GETDATE() WHERE ConfigKey = 'EMC_Tracking_Code';

IF NOT EXISTS (SELECT 1 FROM Sys_Configs WHERE ConfigKey = 'EMC_Badge_Enabled')
    INSERT INTO Sys_Configs (ConfigKey, ConfigValue, ConfigDesc, IsDeleted, CreatedBy, CreatedDate) 
    VALUES ('EMC_Badge_Enabled', N'true', N'Bật huy hiệu kết nối EMC', 0, 'admin', GETDATE());
ELSE
    UPDATE Sys_Configs SET ConfigValue = N'true', LastModifiedBy = 'admin', LastModifiedDate = GETDATE() WHERE ConfigKey = 'EMC_Badge_Enabled';

IF NOT EXISTS (SELECT 1 FROM Sys_Configs WHERE ConfigKey = 'Portal_Social_Zalo')
    INSERT INTO Sys_Configs (ConfigKey, ConfigValue, ConfigDesc, IsDeleted, CreatedBy, CreatedDate) 
    VALUES ('Portal_Social_Zalo', N'https://zalo.me/portalt_official', N'Kênh Zalo OA chính thức', 0, 'admin', GETDATE());
ELSE
    UPDATE Sys_Configs SET ConfigValue = N'https://zalo.me/portalt_official', LastModifiedBy = 'admin', LastModifiedDate = GETDATE() WHERE ConfigKey = 'Portal_Social_Zalo';

IF NOT EXISTS (SELECT 1 FROM Sys_Configs WHERE ConfigKey = 'Portal_Social_Facebook')
    INSERT INTO Sys_Configs (ConfigKey, ConfigValue, ConfigDesc, IsDeleted, CreatedBy, CreatedDate) 
    VALUES ('Portal_Social_Facebook', N'https://facebook.com/portalt.official', N'Trang Fanpage Facebook chính thức', 0, 'admin', GETDATE());
ELSE
    UPDATE Sys_Configs SET ConfigValue = N'https://facebook.com/portalt.official', LastModifiedBy = 'admin', LastModifiedDate = GETDATE() WHERE ConfigKey = 'Portal_Social_Facebook';

IF NOT EXISTS (SELECT 1 FROM Sys_Configs WHERE ConfigKey = 'Portal_Social_Youtube')
    INSERT INTO Sys_Configs (ConfigKey, ConfigValue, ConfigDesc, IsDeleted, CreatedBy, CreatedDate) 
    VALUES ('Portal_Social_Youtube', N'https://youtube.com/@portalt_official', N'Kênh Youtube chính thức', 0, 'admin', GETDATE());
ELSE
    UPDATE Sys_Configs SET ConfigValue = N'https://youtube.com/@portalt_official', LastModifiedBy = 'admin', LastModifiedDate = GETDATE() WHERE ConfigKey = 'Portal_Social_Youtube';

PRINT N'[SUCCESS] Đã cập nhật thành công các cấu hình Thông tư 22/2023 & Thông tư 2026 vào CSDL!';
