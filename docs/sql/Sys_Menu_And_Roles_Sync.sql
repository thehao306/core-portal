-- =========================================================================================
-- FILE: docs/sql/Sys_Menu_And_Roles_Sync.sql
-- DỰ ÁN: Core Portal Website (DNN Architecture) - Solution PortalT.sln
-- HƯỚNG DẪN CHẠY: Bắt buộc dùng flag -f 65001 khi chạy qua sqlcmd để không lỗi Unicode:
--   sqlcmd -S 10.57.30.16 -d coreportal.cenit.vn -U coreportal.cenit.vn -P "fg@dFr1g2Fv" -f 65001 -i docs/sql/Sys_Menu_And_Roles_Sync.sql
-- MỤC ĐÍCH: 
--   1. Tạo / cập nhật các nhóm quyền chuẩn hóa (Administrator, PortalAdmin, BanBienTap, PhongVien, ChuyenVien).
--   2. Khởi tạo tài khoản admin (System Admin) với mật khẩu chuẩn PBKDF2 (Cntt@1234).
--   3. Gán toàn quyền truy cập & quản trị cho tài khoản trildm.kha và admin.
--   4. Đăng ký 23 Functions & FunctionActions cho các module mới hoàn thiện trên task.md.
--   5. Thiết lập 4 nhóm Menu Chuyên đề mới trên BackEnd Sidebar Menu (Chính quyền số NĐ 42,
--      Tiện ích Công dân, Trí tuệ Nhân tạo AI, Mạng lưới Cổng & Xuất bản).
-- TÍNH CHẤT: Idempotent (Chạy an toàn nhiều lần không trùng lặp, có Transaction & Error Handling).
-- =========================================================================================

SET NOCOUNT ON;
BEGIN TRANSACTION;

BEGIN TRY
    PRINT N'>>> BƯỚC 1: KHỞI TẠO VÀ CẬP NHẬT CÁC NHÓM VAI TRÒ (SYS_ROLES)...';

    -- 1.1 Role Administrator (RoleId = 1)
    IF NOT EXISTS (SELECT 1 FROM Sys_Roles WHERE RoleId = 1)
    BEGIN
        SET IDENTITY_INSERT Sys_Roles ON;
        INSERT INTO Sys_Roles (RoleId, Name, IsDeleted, PortalId, IsSystemRole)
        VALUES (1, N'Administrator', 0, NULL, 1);
        SET IDENTITY_INSERT Sys_Roles OFF;
    END
    ELSE
    BEGIN
        UPDATE Sys_Roles SET IsDeleted = 0, IsSystemRole = 1 WHERE RoleId = 1;
    END

    -- 1.2 Role PortalAdmin (Quản trị cổng)
    IF NOT EXISTS (SELECT 1 FROM Sys_Roles WHERE Name = N'PortalAdmin')
    BEGIN
        INSERT INTO Sys_Roles (Name, IsDeleted, PortalId, IsSystemRole)
        VALUES (N'PortalAdmin', 0, NULL, 0);
    END
    ELSE
    BEGIN
        UPDATE Sys_Roles SET IsDeleted = 0 WHERE Name = N'PortalAdmin';
    END

    -- 1.3 Role BanBienTap (Ban biên tập)
    IF NOT EXISTS (SELECT 1 FROM Sys_Roles WHERE Name = N'BanBienTap')
    BEGIN
        INSERT INTO Sys_Roles (Name, IsDeleted, PortalId, IsSystemRole)
        VALUES (N'BanBienTap', 0, NULL, 0);
    END
    ELSE
    BEGIN
        UPDATE Sys_Roles SET IsDeleted = 0 WHERE Name = N'BanBienTap';
    END

    -- 1.4 Role PhongVien (Phóng viên / CTV)
    IF NOT EXISTS (SELECT 1 FROM Sys_Roles WHERE Name = N'PhongVien')
    BEGIN
        INSERT INTO Sys_Roles (Name, IsDeleted, PortalId, IsSystemRole)
        VALUES (N'PhongVien', 0, NULL, 0);
    END
    ELSE
    BEGIN
        UPDATE Sys_Roles SET IsDeleted = 0 WHERE Name = N'PhongVien';
    END

    -- 1.5 Role ChuyenVien (Chuyên viên nghiệp vụ NĐ 42 & Công dân)
    IF NOT EXISTS (SELECT 1 FROM Sys_Roles WHERE Name = N'ChuyenVien')
    BEGIN
        INSERT INTO Sys_Roles (Name, IsDeleted, PortalId, IsSystemRole)
        VALUES (N'ChuyenVien', 0, NULL, 0);
    END
    ELSE
    BEGIN
        UPDATE Sys_Roles SET IsDeleted = 0 WHERE Name = N'ChuyenVien';
    END

    PRINT N'>>> BƯỚC 2: KHỞI TẠO TÀI KHOẢN ADMIN VÀ CẬP NHẬT TÀI KHOẢN TRILDM.KHA...';

    -- 2.1 Tài khoản admin (mật khẩu Cntt@1234 mã hóa chuẩn PBKDF2)
    DECLARE @AdminUserId INT;
    IF NOT EXISTS (SELECT 1 FROM Sys_Users WHERE UserName = 'admin')
    BEGIN
        INSERT INTO Sys_Users (
            OfficeName, FullName, UserName, Email, Password, Salt,
            IsActive, IsOnline, IsDeleted, IsLocked, AccessFailedCount,
            CreatedDate, CreatedBy, IsFirstLogin, IsCheckOTP, LanguageKey
        )
        VALUES (
            N'Cổng TTĐT', N'Quản trị viên Hệ thống (System Admin)', 'admin', 'admin@portal.gov.vn',
            'PBKDF2$100000.PVvrH8OWSrsgQJlfeEIH0AGXKCzQihiMYhqMhOCor9U=$z0/aiCTv4f2jHzri3wanBEXeLFcePx3ie6MFboMTZIc+WAxvLXDqysYndclxxo71XEuYB5HTB9kiYcPlGuIT5A==',
            '', 1, 0, 0, 0, 0, GETDATE(), 'System', 0, 0, 'vi-VN'
        );
        SET @AdminUserId = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @AdminUserId = UserId FROM Sys_Users WHERE UserName = 'admin';
        UPDATE Sys_Users
        SET FullName = N'Quản trị viên Hệ thống (System Admin)',
            Email = 'admin@portal.gov.vn',
            Password = 'PBKDF2$100000.PVvrH8OWSrsgQJlfeEIH0AGXKCzQihiMYhqMhOCor9U=$z0/aiCTv4f2jHzri3wanBEXeLFcePx3ie6MFboMTZIc+WAxvLXDqysYndclxxo71XEuYB5HTB9kiYcPlGuIT5A==',
            IsActive = 1,
            IsDeleted = 0,
            IsLocked = 0,
            AccessFailedCount = 0
        WHERE UserId = @AdminUserId;
    END

    -- 2.2 Lấy UserId của trildm.kha
    DECLARE @TriUserId INT;
    SELECT @TriUserId = UserId FROM Sys_Users WHERE UserName = 'trildm.kha';
    IF @TriUserId IS NULL SET @TriUserId = 4;

    -- 2.3 Gán quyền Module BackEnd (ModuleId = 1) trong Sys_PermissionModule
    IF NOT EXISTS (SELECT 1 FROM Sys_PermissionModule WHERE UserId = @AdminUserId AND ModuleId = 1)
    BEGIN
        INSERT INTO Sys_PermissionModule (UserId, ModuleId) VALUES (@AdminUserId, 1);
    END

    IF NOT EXISTS (SELECT 1 FROM Sys_PermissionModule WHERE UserId = @TriUserId AND ModuleId = 1)
    BEGIN
        INSERT INTO Sys_PermissionModule (UserId, ModuleId) VALUES (@TriUserId, 1);
    END

    -- 2.4 Gán vai trò trong Sys_UserRoles
    DECLARE @RoleAdminId INT = 1;
    DECLARE @RolePortalAdminId INT;
    DECLARE @RoleBanBienTapId INT;
    DECLARE @RolePhongVienId INT;
    DECLARE @RoleChuyenVienId INT;

    SELECT @RolePortalAdminId = RoleId FROM Sys_Roles WHERE Name = N'PortalAdmin';
    SELECT @RoleBanBienTapId = RoleId FROM Sys_Roles WHERE Name = N'BanBienTap';
    SELECT @RolePhongVienId = RoleId FROM Sys_Roles WHERE Name = N'PhongVien';
    SELECT @RoleChuyenVienId = RoleId FROM Sys_Roles WHERE Name = N'ChuyenVien';

    -- admin có Administrator và PortalAdmin
    IF NOT EXISTS (SELECT 1 FROM Sys_UserRoles WHERE UserId = @AdminUserId AND RoleId = @RoleAdminId)
        INSERT INTO Sys_UserRoles (UserId, RoleId) VALUES (@AdminUserId, @RoleAdminId);

    IF @RolePortalAdminId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Sys_UserRoles WHERE UserId = @AdminUserId AND RoleId = @RolePortalAdminId)
        INSERT INTO Sys_UserRoles (UserId, RoleId) VALUES (@AdminUserId, @RolePortalAdminId);

    -- trildm.kha có Administrator và PortalAdmin
    IF NOT EXISTS (SELECT 1 FROM Sys_UserRoles WHERE UserId = @TriUserId AND RoleId = @RoleAdminId)
        INSERT INTO Sys_UserRoles (UserId, RoleId) VALUES (@TriUserId, @RoleAdminId);

    IF @RolePortalAdminId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Sys_UserRoles WHERE UserId = @TriUserId AND RoleId = @RolePortalAdminId)
        INSERT INTO Sys_UserRoles (UserId, RoleId) VALUES (@TriUserId, @RolePortalAdminId);

    PRINT N'>>> BƯỚC 3: ĐĂNG KÝ FUNCTIONS VÀ FUNCTION ACTIONS CHO CÁC MODULE MỚI...';

    -- Bảng tạm danh sách các module cần đăng ký
    DECLARE @ModuleList TABLE (
        Name VARCHAR(100),
        Description NVARCHAR(250)
    );

    INSERT INTO @ModuleList (Name, Description) VALUES
    ('BudgetModule', N'Quản trị & Công khai Ngân sách Nhà nước'),
    ('PlanningModule', N'Quản trị Bản đồ số Quy hoạch Đô thị GIS'),
    ('EnterpriseModule', N'Cơ sở dữ liệu Doanh nghiệp Địa phương'),
    ('PublicProjectModule', N'Quản lý Đề án / Dự án Đầu tư Công'),
    ('ScienceTopicModule', N'Cơ sở dữ liệu Đề tài Khoa học & Công nghệ'),
    ('AdminProcedureModule', N'Thủ tục Hành chính & DVC Trực tuyến'),
    ('OfficialGazetteModule', N'Quản trị Ấn phẩm Công báo & Flipbook 3D'),
    ('OrganizationModule', N'Danh bạ điện tử & Sơ đồ tổ chức phân cấp'),
    ('CitizenReceptionModule', N'Lịch tiếp công dân định kỳ của Lãnh đạo'),
    ('DraftDocumentModule', N'Lấy ý kiến Dự thảo Văn bản quy phạm pháp luật'),
    ('OnlineDialogModule', N'Đối thoại trực tuyến với Lãnh đạo'),
    ('AudioPlayerModule', N'Thư viện Audio / Podcast bản tin số'),
    ('TimelineModule', N'Quản trị Dòng sự kiện nổi bật (Timeline Events)'),
    ('DynamicFormModule', N'Dynamic Form Builder dựng biểu mẫu khảo sát'),
    ('PartnerModule', N'Quản trị Khách hàng & Đối tác liên kết'),
    ('SMSBrandnameModule', N'Nhắn tin SMS Brandname chỉ đạo điều hành'),
    ('AIAdminModule', N'Trung tâm Cấu hình Tham số AI & Trợ lý biên tập'),
    ('AIChatbotModule', N'Trợ lý ảo AI Chatbot phục vụ công dân'),
    ('NetworkHubModule', N'Mạng lưới Cổng thành viên Hub-and-Spoke'),
    ('EmagazineModule', N'Tạp chí điện tử Long-form Emagazine'),
    ('RoyaltyAdminModule', N'Quản lý & Duyệt chi Nhuận bút 3 cấp'),
    ('DigitalSignatureModule', N'Tích hợp Ký số Điện tử USB Token & SmartCA'),
    ('RssCrawlerModule', N'Tự động Thu thập Tin tức RSS Feed 2.0');

    DECLARE @CurName VARCHAR(100);
    DECLARE @CurDesc NVARCHAR(250);
    DECLARE @CurFunctionId INT;
    DECLARE @CurActionId INT;

    DECLARE mod_cursor CURSOR FOR SELECT Name, Description FROM @ModuleList;
    OPEN mod_cursor;
    FETCH NEXT FROM mod_cursor INTO @CurName, @CurDesc;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Đảm bảo Function tồn tại trong Sys_Functions
        IF NOT EXISTS (SELECT 1 FROM Sys_Functions WHERE Name = @CurName AND ModuleId = 1)
        BEGIN
            INSERT INTO Sys_Functions (ModuleId, Area, Name, Description, IsDeleted)
            VALUES (1, 'Controls', @CurName, @CurDesc, 0);
            SET @CurFunctionId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            SELECT @CurFunctionId = FunctionId FROM Sys_Functions WHERE Name = @CurName AND ModuleId = 1;
            UPDATE Sys_Functions SET Description = @CurDesc, IsDeleted = 0, Area = 'Controls' WHERE FunctionId = @CurFunctionId;
        END

        -- Đảm bảo các Actions chuẩn tồn tại: View, Index, Add, Edit, Delete
        DECLARE @Actions TABLE (Act VARCHAR(50));
        DELETE FROM @Actions;
        INSERT INTO @Actions VALUES ('View'), ('Index'), ('Add'), ('Edit'), ('Delete');

        DECLARE @CurAct VARCHAR(50);
        DECLARE act_cursor CURSOR FOR SELECT Act FROM @Actions;
        OPEN act_cursor;
        FETCH NEXT FROM act_cursor INTO @CurAct;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Sys_FunctionActions WHERE FunctionId = @CurFunctionId AND Action = @CurAct)
            BEGIN
                INSERT INTO Sys_FunctionActions (FunctionId, Action, IsDeleted)
                VALUES (@CurFunctionId, @CurAct, 0);
            END
            ELSE
            BEGIN
                UPDATE Sys_FunctionActions SET IsDeleted = 0 WHERE FunctionId = @CurFunctionId AND Action = @CurAct;
            END

            -- Cấp quyền trong Sys_Permissions cho Administrator (RoleId = 1)
            IF NOT EXISTS (SELECT 1 FROM Sys_Permissions WHERE RoleId = @RoleAdminId AND FunctionId = @CurFunctionId AND Action = @CurAct)
            BEGIN
                INSERT INTO Sys_Permissions (RoleId, FunctionId, Action)
                VALUES (@RoleAdminId, @CurFunctionId, @CurAct);
            END

            -- Cấp quyền trong Sys_Permissions cho PortalAdmin
            IF @RolePortalAdminId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Sys_Permissions WHERE RoleId = @RolePortalAdminId AND FunctionId = @CurFunctionId AND Action = @CurAct)
            BEGIN
                INSERT INTO Sys_Permissions (RoleId, FunctionId, Action)
                VALUES (@RolePortalAdminId, @CurFunctionId, @CurAct);
            END

            FETCH NEXT FROM act_cursor INTO @CurAct;
        END
        CLOSE act_cursor;
        DEALLOCATE act_cursor;

        FETCH NEXT FROM mod_cursor INTO @CurName, @CurDesc;
    END
    CLOSE mod_cursor;
    DEALLOCATE mod_cursor;

    PRINT N'>>> BƯỚC 4: THIẾT LẬP 4 NHÓM MENU CHA TRÊN BACKEND SIDEBAR...';

    -- Điều chỉnh vị trí của Quản trị chung (MenuId = 1) và Cấu hình (MenuId = 7) để nhường chỗ cho 4 nhóm mới
    UPDATE Sys_Menus SET Position = 10 WHERE MenuId = 1;
    UPDATE Sys_Menus SET Position = 11 WHERE MenuId = 7;

    DECLARE @P_GovId INT;
    DECLARE @P_CitizenId INT;
    DECLARE @P_AIId INT;
    DECLARE @P_PublishId INT;

    -- 4.1 Nhóm 1: Chính quyền số (NĐ 42) - Position 6
    IF NOT EXISTS (SELECT 1 FROM Sys_Menus WHERE Name = N'Chính quyền số (NĐ 42)' AND (ParentId IS NULL OR ParentId = 0))
    BEGIN
        INSERT INTO Sys_Menus (Name, Position, LevelMenu, Depth, ParentId, Link, Icon, FunctionActionId, IsShow, IsDelete)
        VALUES (N'Chính quyền số (NĐ 42)', 6, 1, '', NULL, '#', 'fas fa-landmark', NULL, 1, 0);
        SET @P_GovId = SCOPE_IDENTITY();
        UPDATE Sys_Menus SET Depth = CAST(@P_GovId AS VARCHAR) WHERE MenuId = @P_GovId;
    END
    ELSE
    BEGIN
        SELECT @P_GovId = MenuId FROM Sys_Menus WHERE Name = N'Chính quyền số (NĐ 42)' AND (ParentId IS NULL OR ParentId = 0);
        UPDATE Sys_Menus SET Position = 6, Icon = 'fas fa-landmark', IsShow = 1, IsDelete = 0 WHERE MenuId = @P_GovId;
    END

    -- 4.2 Nhóm 2: Tiện ích Công dân - Position 7
    IF NOT EXISTS (SELECT 1 FROM Sys_Menus WHERE Name = N'Tiện ích Công dân' AND (ParentId IS NULL OR ParentId = 0))
    BEGIN
        INSERT INTO Sys_Menus (Name, Position, LevelMenu, Depth, ParentId, Link, Icon, FunctionActionId, IsShow, IsDelete)
        VALUES (N'Tiện ích Công dân', 7, 1, '', NULL, '#', 'fas fa-users-cog', NULL, 1, 0);
        SET @P_CitizenId = SCOPE_IDENTITY();
        UPDATE Sys_Menus SET Depth = CAST(@P_CitizenId AS VARCHAR) WHERE MenuId = @P_CitizenId;
    END
    ELSE
    BEGIN
        SELECT @P_CitizenId = MenuId FROM Sys_Menus WHERE Name = N'Tiện ích Công dân' AND (ParentId IS NULL OR ParentId = 0);
        UPDATE Sys_Menus SET Position = 7, Icon = 'fas fa-users-cog', IsShow = 1, IsDelete = 0 WHERE MenuId = @P_CitizenId;
    END

    -- 4.3 Nhóm 3: Trí tuệ Nhân tạo (AI) - Position 8
    IF NOT EXISTS (SELECT 1 FROM Sys_Menus WHERE Name = N'Trí tuệ Nhân tạo (AI)' AND (ParentId IS NULL OR ParentId = 0))
    BEGIN
        INSERT INTO Sys_Menus (Name, Position, LevelMenu, Depth, ParentId, Link, Icon, FunctionActionId, IsShow, IsDelete)
        VALUES (N'Trí tuệ Nhân tạo (AI)', 8, 1, '', NULL, '#', 'fas fa-robot', NULL, 1, 0);
        SET @P_AIId = SCOPE_IDENTITY();
        UPDATE Sys_Menus SET Depth = CAST(@P_AIId AS VARCHAR) WHERE MenuId = @P_AIId;
    END
    ELSE
    BEGIN
        SELECT @P_AIId = MenuId FROM Sys_Menus WHERE Name = N'Trí tuệ Nhân tạo (AI)' AND (ParentId IS NULL OR ParentId = 0);
        UPDATE Sys_Menus SET Position = 8, Icon = 'fas fa-robot', IsShow = 1, IsDelete = 0 WHERE MenuId = @P_AIId;
    END

    -- 4.4 Nhóm 4: Mạng lưới Cổng & Xuất bản - Position 9
    IF NOT EXISTS (SELECT 1 FROM Sys_Menus WHERE Name = N'Mạng lưới Cổng & Xuất bản' AND (ParentId IS NULL OR ParentId = 0))
    BEGIN
        INSERT INTO Sys_Menus (Name, Position, LevelMenu, Depth, ParentId, Link, Icon, FunctionActionId, IsShow, IsDelete)
        VALUES (N'Mạng lưới Cổng & Xuất bản', 9, 1, '', NULL, '#', 'fas fa-network-wired', NULL, 1, 0);
        SET @P_PublishId = SCOPE_IDENTITY();
        UPDATE Sys_Menus SET Depth = CAST(@P_PublishId AS VARCHAR) WHERE MenuId = @P_PublishId;
    END
    ELSE
    BEGIN
        SELECT @P_PublishId = MenuId FROM Sys_Menus WHERE Name = N'Mạng lưới Cổng & Xuất bản' AND (ParentId IS NULL OR ParentId = 0);
        UPDATE Sys_Menus SET Position = 9, Icon = 'fas fa-network-wired', IsShow = 1, IsDelete = 0 WHERE MenuId = @P_PublishId;
    END

    PRINT N'>>> BƯỚC 5: TẠO VÀ CẬP NHẬT CÁC MENU CON TRỰC THUỘC 4 NHÓM CHUYÊN ĐỀ...';

    -- Thủ tục trợ giúp chèn hoặc cập nhật menu con
    -- Cấu trúc: (ParentId, Name, Link, Icon, FunctionName, Position)
    DECLARE @SubMenuList TABLE (
        ParentId INT,
        Name NVARCHAR(250),
        Link VARCHAR(250),
        Icon NVARCHAR(100),
        FunctionName VARCHAR(100),
        Position INT
    );

    -- Nhóm 1: Chính quyền số (NĐ 42)
    INSERT INTO @SubMenuList VALUES
    (@P_GovId, N'Công khai ngân sách', '/Controls/BudgetModule', 'fas fa-file-invoice-dollar', 'BudgetModule', 0),
    (@P_GovId, N'Bản đồ quy hoạch đô thị (GIS)', '/Controls/PlanningModule', 'fas fa-map-marked-alt', 'PlanningModule', 1),
    (@P_GovId, N'CSDL Doanh nghiệp địa phương', '/Controls/EnterpriseModule', 'fas fa-building', 'EnterpriseModule', 2),
    (@P_GovId, N'Đề án & Dự án đầu tư công', '/Controls/PublicProjectModule', 'fas fa-hard-hat', 'PublicProjectModule', 3),
    (@P_GovId, N'Đề tài Khoa học & Công nghệ', '/Controls/ScienceTopicModule', 'fas fa-flask', 'ScienceTopicModule', 4),
    (@P_GovId, N'Thủ tục hành chính & DVC trực tuyến', '/Controls/AdminProcedureModule', 'fas fa-clipboard-check', 'AdminProcedureModule', 5),
    (@P_GovId, N'Ấn phẩm Công báo & Flipbook', '/Controls/OfficialGazetteModule', 'fas fa-book-reader', 'OfficialGazetteModule', 6);

    -- Nhóm 2: Tiện ích Công dân
    INSERT INTO @SubMenuList VALUES
    (@P_CitizenId, N'Danh bạ & Sơ đồ tổ chức', '/Controls/OrganizationModule', 'fas fa-sitemap', 'OrganizationModule', 0),
    (@P_CitizenId, N'Lịch tiếp công dân lãnh đạo', '/Controls/CitizenReceptionModule', 'far fa-calendar-alt', 'CitizenReceptionModule', 1),
    (@P_CitizenId, N'Lấy ý kiến Dự thảo văn bản', '/Controls/DraftDocumentModule', 'fas fa-comments', 'DraftDocumentModule', 2),
    (@P_CitizenId, N'Đối thoại trực tuyến', '/Controls/OnlineDialogModule', 'fas fa-headset', 'OnlineDialogModule', 3),
    (@P_CitizenId, N'Thư viện Audio / Podcast', '/Controls/AudioPlayerModule', 'fas fa-podcast', 'AudioPlayerModule', 4),
    (@P_CitizenId, N'Dòng sự kiện nổi bật (Timeline)', '/Controls/TimelineModule', 'fas fa-stream', 'TimelineModule', 5),
    (@P_CitizenId, N'Biểu mẫu khảo sát (Form Builder)', '/Controls/DynamicFormModule', 'fas fa-poll-h', 'DynamicFormModule', 6),
    (@P_CitizenId, N'Khách hàng & Đối tác liên kết', '/Controls/PartnerModule', 'fas fa-handshake', 'PartnerModule', 7),
    (@P_CitizenId, N'Phát thanh khẩn cấp SMS Brandname', '/Controls/SMSBrandnameModule', 'fas fa-sms', 'SMSBrandnameModule', 8);

    -- Nhóm 3: Trí tuệ Nhân tạo (AI)
    INSERT INTO @SubMenuList VALUES
    (@P_AIId, N'Cấu hình Tham số AI Provider', '/Controls/AIAdminModule?viewTemplate=_ProviderSettings', 'fas fa-sliders-h', 'AIAdminModule', 0),
    (@P_AIId, N'Trợ lý Biên tập & Rà soát nội dung', '/Controls/AIAdminModule?viewTemplate=_ContentAssistant', 'fas fa-magic', 'AIAdminModule', 1),
    (@P_AIId, N'Trợ lý ảo Chatbot công dân', '/Controls/AIChatbotModule', 'fas fa-comments-dollar', 'AIChatbotModule', 2),
    (@P_AIId, N'Bóc tách tài liệu OCR Doc Intelligence', '/Controls/AIAdminModule?viewTemplate=_OcrExtractor', 'fas fa-file-invoice', 'AIAdminModule', 3);

    -- Nhóm 4: Mạng lưới Cổng & Xuất bản
    INSERT INTO @SubMenuList VALUES
    (@P_PublishId, N'Mạng lưới Cổng thành viên & Sync', '/Controls/NetworkHubModule?viewTemplate=_NetworkPortalList', 'fas fa-network-wired', 'NetworkHubModule', 0),
    (@P_PublishId, N'Dashboard Báo cáo Toàn mạng lưới', '/Controls/NetworkHubModule?viewTemplate=_NetworkDashboard', 'fas fa-tachometer-alt', 'NetworkHubModule', 1),
    (@P_PublishId, N'Tạp chí điện tử Emagazine', '/Controls/EmagazineModule', 'fas fa-newspaper', 'EmagazineModule', 2),
    (@P_PublishId, N'Quản lý & Duyệt chi Nhuận bút', '/Controls/RoyaltyAdminModule', 'fas fa-money-bill-wave', 'RoyaltyAdminModule', 3),
    (@P_PublishId, N'Ký số Điện tử USB Token / SmartCA', '/Controls/DigitalSignatureModule', 'fas fa-file-signature', 'DigitalSignatureModule', 4),
    (@P_PublishId, N'Thu thập tin tự động RSS 2.0', '/Controls/RssCrawlerModule', 'fas fa-rss-square', 'RssCrawlerModule', 5),
    (@P_PublishId, N'Sơ đồ Cổng Trực quan (Sitemap)', '/Controls/NetworkHubModule?viewTemplate=_NetworkSitemap', 'fas fa-project-diagram', 'NetworkHubModule', 6);

    DECLARE @S_ParentId INT;
    DECLARE @S_Name NVARCHAR(250);
    DECLARE @S_Link VARCHAR(250);
    DECLARE @S_Icon NVARCHAR(100);
    DECLARE @S_FunctionName VARCHAR(100);
    DECLARE @S_Position INT;
    DECLARE @S_FunctionActionId INT;
    DECLARE @S_MenuId INT;

    DECLARE sub_cursor CURSOR FOR
    SELECT ParentId, Name, Link, Icon, FunctionName, Position FROM @SubMenuList;
    OPEN sub_cursor;
    FETCH NEXT FROM sub_cursor INTO @S_ParentId, @S_Name, @S_Link, @S_Icon, @S_FunctionName, @S_Position;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Lấy FunctionActionId (Action = 'View')
        SELECT @S_FunctionActionId = fa.FunctionActionId
        FROM Sys_FunctionActions fa
        INNER JOIN Sys_Functions f ON fa.FunctionId = f.FunctionId
        WHERE f.Name = @S_FunctionName AND fa.Action = 'View';

        IF NOT EXISTS (SELECT 1 FROM Sys_Menus WHERE ParentId = @S_ParentId AND Name = @S_Name)
        BEGIN
            INSERT INTO Sys_Menus (
                Name, Position, LevelMenu, Depth, ParentId, Link, Icon, FunctionActionId, IsShow, IsDelete
            )
            VALUES (
                @S_Name, @S_Position, 2, '', @S_ParentId, @S_Link, @S_Icon, @S_FunctionActionId, 1, 0
            );
            SET @S_MenuId = SCOPE_IDENTITY();
            UPDATE Sys_Menus
            SET Depth = CAST(@S_ParentId AS VARCHAR) + ',' + CAST(@S_MenuId AS VARCHAR)
            WHERE MenuId = @S_MenuId;
        END
        ELSE
        BEGIN
            SELECT @S_MenuId = MenuId FROM Sys_Menus WHERE ParentId = @S_ParentId AND Name = @S_Name;
            UPDATE Sys_Menus
            SET Position = @S_Position,
                Link = @S_Link,
                Icon = @S_Icon,
                FunctionActionId = @S_FunctionActionId,
                LevelMenu = 2,
                Depth = CAST(@S_ParentId AS VARCHAR) + ',' + CAST(@S_MenuId AS VARCHAR),
                IsShow = 1,
                IsDelete = 0
            WHERE MenuId = @S_MenuId;
        END

        FETCH NEXT FROM sub_cursor INTO @S_ParentId, @S_Name, @S_Link, @S_Icon, @S_FunctionName, @S_Position;
    END
    CLOSE sub_cursor;
    DEALLOCATE sub_cursor;

    COMMIT TRANSACTION;
    PRINT N'>>> ĐỒNG BỘ MENU VÀ PHÂN QUYỀN HỆ THỐNG HOÀN TẤT THÀNH CÔNG 100%!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrSev INT = ERROR_SEVERITY();
    DECLARE @ErrState INT = ERROR_STATE();
    PRINT N'>>> LỖI XẢY RA TRONG QUÁ TRÌNH THỰC THI: ' + @ErrMsg;
    RAISERROR(@ErrMsg, @ErrSev, @ErrState);
END CATCH;
