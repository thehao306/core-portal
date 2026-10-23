-- =========================================================================================
-- FILE: docs/sql/Update_TayNhaTrang_To_PortalT.sql
-- DỰ ÁN: Core Portal Website (DNN Architecture) - Solution PortalT.sln
-- HƯỚNG DẪN THỰC THI:
--   sqlcmd -S 10.57.30.16 -d coreportal.cenit.vn -U coreportal.cenit.vn -P "fg@dFr1g2Fv" -f 65001 -i docs/sql/Update_TayNhaTrang_To_PortalT.sql
-- MỤC ĐÍCH: Cập nhật toàn bộ nhãn nhận diện "Tây Nha Trang" ở BackEnd và hệ thống thành "Portal T"
-- =========================================================================================

SET NOCOUNT ON;
BEGIN TRANSACTION;

BEGIN TRY
    PRINT N'>>> 1. CẬP NHẬT SYS_MESSAGES (NHÃN THÔNG BÁO VÀ TIÊU ĐỀ HỆ THỐNG)...';

    -- 1.1 App_Title & App_Owner_DisplayName
    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'App_Title' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'App_Title' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'App_Owner_DisplayName' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'App_Owner_DisplayName' AND LangCode = 'en-US';

    -- 1.2 Footer & Chủ quản
    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_ChuQuan' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_ChuQuan' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = REPLACE(Message, N'Phường Tây Nha Trang', N'Portal T'), ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_ChiuTrachNhiem' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = REPLACE(Message, N'West Nha Trang Ward', N'Portal T'), ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_ChiuTrachNhiem' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = REPLACE(Message, N'Phường Tây Nha Trang', N'Portal T'), ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_DiaChi' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = REPLACE(Message, N'West Nha Trang Ward', N'Portal T'), ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_DiaChi' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = N'© Bản quyền thuộc Portal T. Vui lòng trích dẫn nguồn ''Portal T'' khi phát hành lại thông tin từ website này.', ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_Nguon' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'© Copyright by Portal T. Please cite source ''Portal T'' when republishing information from this website.', ModifyDate = GETDATE() WHERE LabelKey = 'AppFooter_Nguon' AND LangCode = 'en-US';

    -- 1.3 Tooltips
    UPDATE Sys_Messages SET Message = N'Fanpage Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_Fanpage' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Portal T Fanpage', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_Fanpage' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = N'Gửi câu hỏi đến Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_LienHe' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Send inquiry to Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_LienHe' AND LangCode = 'en-US';

    UPDATE Sys_Messages SET Message = N'Zalo Portal T', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_Zalo' AND LangCode = 'vi-VN';
    UPDATE Sys_Messages SET Message = N'Portal T Zalo', ModifyDate = GETDATE() WHERE LabelKey = 'Tooltip_Zalo' AND LangCode = 'en-US';

    PRINT N'>>> 2. CẬP NHẬT SYS_CONFIGS (CẤU HÌNH THAM SỐ VÀ META BACKEND)...';

    UPDATE Sys_Configs SET ConfigValue = REPLACE(ConfigValue, N'Phường Tây Nha Trang', N'Portal T') WHERE ConfigValue LIKE N'%Phường Tây Nha Trang%';
    UPDATE Sys_Configs SET ConfigValue = REPLACE(ConfigValue, N'Tây Nha Trang', N'Portal T') WHERE ConfigValue LIKE N'%Tây Nha Trang%';
    UPDATE Sys_Configs SET ConfigValue = REPLACE(ConfigValue, N'tay nha trang', N'portal t') WHERE ConfigValue LIKE N'%tay nha trang%';
    UPDATE Sys_Configs SET ConfigValue = REPLACE(ConfigValue, N'taynhatrang', N'portalt') WHERE ConfigValue LIKE N'%taynhatrang%';

    PRINT N'>>> 3. ĐỐI CHIẾU KIỂM TRA SAU KHI CẬP NHẬT...';

    SELECT 'Sys_Messages' as Tbl, LangCode, LabelKey, Message 
    FROM Sys_Messages 
    WHERE LabelKey IN ('App_Title', 'App_Owner_DisplayName', 'AppFooter_ChuQuan', 'AppFooter_ChiuTrachNhiem', 'AppFooter_DiaChi', 'AppFooter_Nguon', 'Tooltip_Fanpage', 'Tooltip_LienHe', 'Tooltip_Zalo')
    ORDER BY LabelKey, LangCode;

    SELECT 'Sys_Configs' as Tbl, ConfigKey, ConfigValue 
    FROM Sys_Configs 
    WHERE ConfigKey IN ('meta_Copyright', 'meta_Home_PageTitle', 'meta_Home_Description', 'meta_RSS_PageTitle', 'meta_SiteMap_PageTitle', 'meta_VanBan_PageTitle');

    COMMIT TRANSACTION;
    PRINT N'>>> HOÀN TẤT CẬP NHẬT TOÀN DIỆN SANG PORTAL T THÀNH CÔNG!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(N'Lỗi cập nhật CSDL: %s', 16, 1, @ErrMsg);
END CATCH;
