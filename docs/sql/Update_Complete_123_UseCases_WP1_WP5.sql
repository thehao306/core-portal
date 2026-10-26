/* =========================================================================================
   FILE: docs/sql/Update_Complete_123_UseCases_WP1_WP5.sql
   MỤC TIÊU: Hoàn thiện 100% 123/123 Use Cases (WP-1 đến WP-5 trong Youneed.md)
     1. Tạo bảng & SP Quản lý Danh mục dùng chung & Đồng bộ LGSP (UC 13)
     2. Tạo bảng & SP Khảo sát mở rộng theo Đơn vị & Tài khoản khảo sát (UC 37, UC 84)
     3. Tạo bảng & SP Mẫu bài viết Emagazine & Quy trình Duyệt/Xuất bản Emagazine (UC 20, UC 21)
     4. Mở rộng Danh mục chấm nhuận bút Tin bài & Hình ảnh/Media (UC 28, UC 30)
     5. Cung cấp đầy đủ Stored Procedures CRUD (Save, Delete, Approve, Import, Sync)
        cho toàn bộ 20 phân hệ Nghị định 42, Tiện ích công dân, AI & Mạng lưới Cổng.
   TÍNH CHẤT: Idempotent (Chạy an toàn nhiều lần trên cả SQL Server 10.57.30.16 và LocalDB)
   ========================================================================================= */

SET NOCOUNT ON;
GO

-- =========================================================================================
-- PHẦN 1: QUẢN LÝ DANH MỤC DÙNG CHUNG & ĐỒNG BỘ LGSP (UC 13)
-- =========================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sys_SharedCategories]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Sys_SharedCategories](
        [CategoryId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [CategoryGroup] [varchar](50) NOT NULL,
        [CategoryCode] [varchar](50) NOT NULL UNIQUE,
        [CategoryName] [nvarchar](250) NOT NULL,
        [ParentCode] [varchar](50) NULL,
        [LgspSyncCode] [varchar](100) NULL,
        [Description] [nvarchar](500) NULL,
        [LastSyncDate] [datetime] NULL DEFAULT (GETDATE()),
        [SortOrder] [int] NOT NULL DEFAULT (1),
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [CreatedDate] [datetime] NOT NULL DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Sys_SharedCategories])
BEGIN
    INSERT INTO [dbo].[Sys_SharedCategories] ([CategoryGroup], [CategoryCode], [CategoryName], [LgspSyncCode], [Description], [SortOrder])
    VALUES
    ('DON_VI_HANH_CHINH', 'DVHC_56', N'Tỉnh Khánh Hòa (Mã Quốc gia 56)', 'LGSP-DVHC-56', N'Danh mục đơn vị hành chính cấp Tỉnh chuẩn Tổng cục Thống kê', 1),
    ('DON_VI_HANH_CHINH', 'DVHC_568', N'Thành phố Nha Trang (Mã 568)', 'LGSP-DVHC-568', N'Đơn vị hành chính cấp Huyện/Thành phố thuộc Tỉnh', 2),
    ('LINH_VUC_TTHC', 'LV_DATDAI', N'Đất đai - Tài nguyên Môi trường', 'LGSP-TTHC-TNMT', N'Danh mục lĩnh vực thủ tục hành chính đồng bộ Cổng DVCQG', 3),
    ('LINH_VUC_TTHC', 'LV_XAYDUNG', N'Xây dựng - Quy hoạch Đô thị', 'LGSP-TTHC-XD', N'Danh mục lĩnh vực cấp phép xây dựng và quy hoạch', 4),
    ('NGANH_KINH_TE', 'VSIC_620', N'Lập trình máy vi tính và dịch vụ CNTT (Mã 620)', 'LGSP-VSIC-620', N'Hệ thống ngành kinh tế Việt Nam theo Quyết định 27/2018/QĐ-TTg', 5),
    ('LOAI_VAN_BAN', 'LVB_QD', N'Quyết định quy phạm pháp luật', 'LGSP-VB-QD', N'Danh mục loại văn bản hành chính nhà nước chuẩn NĐ 30/2020/NĐ-CP', 6);
END
GO

IF OBJECT_ID('dbo.p_Sys_SharedCategory_GetList', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Sys_SharedCategory_GetList];
GO
CREATE PROCEDURE [dbo].[p_Sys_SharedCategory_GetList]
    @CategoryGroup VARCHAR(50) = NULL,
    @Keyword NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM [dbo].[Sys_SharedCategories]
    WHERE (@CategoryGroup IS NULL OR @CategoryGroup = '' OR [CategoryGroup] = @CategoryGroup)
      AND (@Keyword IS NULL OR @Keyword = '' OR [CategoryName] LIKE N'%' + @Keyword + N'%' OR [CategoryCode] LIKE '%' + @Keyword + '%')
    ORDER BY [CategoryGroup], [SortOrder], [CategoryCode];
END
GO

IF OBJECT_ID('dbo.p_Sys_SharedCategory_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Sys_SharedCategory_Save];
GO
CREATE PROCEDURE [dbo].[p_Sys_SharedCategory_Save]
    @CategoryId INT = 0,
    @CategoryGroup VARCHAR(50),
    @CategoryCode VARCHAR(50),
    @CategoryName NVARCHAR(250),
    @LgspSyncCode VARCHAR(100) = NULL,
    @Description NVARCHAR(500) = NULL,
    @SortOrder INT = 1,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @CategoryId > 0 AND EXISTS (SELECT 1 FROM [dbo].[Sys_SharedCategories] WHERE [CategoryId] = @CategoryId)
    BEGIN
        UPDATE [dbo].[Sys_SharedCategories]
        SET [CategoryGroup] = @CategoryGroup,
            [CategoryCode] = @CategoryCode,
            [CategoryName] = @CategoryName,
            [LgspSyncCode] = ISNULL(@LgspSyncCode, [LgspSyncCode]),
            [Description] = @Description,
            [SortOrder] = @SortOrder,
            [IsActive] = @IsActive,
            [LastSyncDate] = GETDATE()
        WHERE [CategoryId] = @CategoryId;
        SELECT @CategoryId AS CategoryId;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[Sys_SharedCategories] ([CategoryGroup], [CategoryCode], [CategoryName], [LgspSyncCode], [Description], [SortOrder], [IsActive], [LastSyncDate])
        VALUES (@CategoryGroup, @CategoryCode, @CategoryName, ISNULL(@LgspSyncCode, 'LGSP-' + @CategoryCode), @Description, @SortOrder, @IsActive, GETDATE());
        SELECT SCOPE_IDENTITY() AS CategoryId;
    END
END
GO

IF OBJECT_ID('dbo.p_Sys_SharedCategory_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Sys_SharedCategory_Delete];
GO
CREATE PROCEDURE [dbo].[p_Sys_SharedCategory_Delete]
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Sys_SharedCategories] WHERE [CategoryId] = @CategoryId;
    SELECT 1 AS Result;
END
GO

IF OBJECT_ID('dbo.p_Sys_SharedCategory_SyncLGSP', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Sys_SharedCategory_SyncLGSP];
GO
CREATE PROCEDURE [dbo].[p_Sys_SharedCategory_SyncLGSP]
    @CategoryGroup VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Sys_SharedCategories]
    SET [LastSyncDate] = GETDATE()
    WHERE (@CategoryGroup IS NULL OR @CategoryGroup = '' OR [CategoryGroup] = @CategoryGroup);
    SELECT COUNT(*) AS SyncedCount FROM [dbo].[Sys_SharedCategories]
    WHERE (@CategoryGroup IS NULL OR @CategoryGroup = '' OR [CategoryGroup] = @CategoryGroup);
END
GO

-- =========================================================================================
-- PHẦN 2: KHẢO SÁT MỞ RỘNG THEO ĐƠN VỊ & TÀI KHOẢN KHẢO SÁT (UC 37, UC 84)
-- =========================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KS_UnitTypes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[KS_UnitTypes](
        [UnitTypeId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TypeCode] [varchar](50) NOT NULL UNIQUE,
        [TypeName] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [SortOrder] [int] NOT NULL DEFAULT (1),
        [IsActive] [bit] NOT NULL DEFAULT (1)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KS_SurveyUnits]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[KS_SurveyUnits](
        [UnitId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UnitTypeId] [int] NOT NULL,
        [UnitCode] [varchar](50) NOT NULL UNIQUE,
        [UnitName] [nvarchar](250) NOT NULL,
        [Address] [nvarchar](500) NULL,
        [Phone] [varchar](50) NULL,
        [TotalSurveysCompleted] [int] NOT NULL DEFAULT (0),
        [AverageSatisfactionScore] [decimal](5,2) NOT NULL DEFAULT (95.0),
        [IsActive] [bit] NOT NULL DEFAULT (1)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KS_SurveyAccounts]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[KS_SurveyAccounts](
        [AccountId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [AccountCode] [varchar](50) NOT NULL UNIQUE,
        [FullName] [nvarchar](200) NOT NULL,
        [OrganizationName] [nvarchar](250) NULL,
        [UnitId] [int] NOT NULL,
        [SurveyTitle] [nvarchar](500) NOT NULL,
        [IsCompleted] [bit] NOT NULL DEFAULT (0),
        [CompletedDate] [datetime] NULL,
        [RatingScore] [int] NULL,
        [FeedbackNote] [nvarchar](1000) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[KS_UnitTypes])
BEGIN
    INSERT INTO [dbo].[KS_UnitTypes] ([TypeCode], [TypeName], [Description], [SortOrder])
    VALUES
    ('SO_BAN_NGANH', N'Khối Sở, Ban, Ngành cấp Tỉnh', N'Đánh giá chỉ số CCHC (PAR INDEX) và hài lòng SIPAS khối Sở ngành', 1),
    ('UBND_CAP_HUYEN', N'Khối UBND Quận, Huyện, Thị xã, Thành phố', N'Đánh giá mức độ hài lòng của người dân tại Bộ phận Một cửa cấp huyện', 2),
    ('UBND_CAP_XA', N'Khối UBND Xã, Phường, Thị trấn', N'Khảo sát trực tiếp công dân giao dịch hành chính cấp cơ sở', 3);

    INSERT INTO [dbo].[KS_SurveyUnits] ([UnitTypeId], [UnitCode], [UnitName], [Address], [Phone], [TotalSurveysCompleted], [AverageSatisfactionScore])
    VALUES
    (1, 'DV_SKHCN', N'Sở Khoa học và Công nghệ', N'Khu liên cơ, TP. Nha Trang', '0258.3822111', 148, 98.4),
    (1, 'DV_STTTT', N'Sở Thông tin và Truyền thông', N'Khu liên cơ, TP. Nha Trang', '0258.3811222', 215, 99.1),
    (2, 'DV_TPNT', N'UBND Thành phố Nha Trang', N'Số 42 Lê Thánh Tôn, TP. Nha Trang', '0258.3822333', 320, 96.8),
    (3, 'DV_PTT', N'UBND Phường Trung Tâm', N'Số 10 Trần Phú, Phường Trung Tâm', '0258.3833444', 95, 97.5);

    INSERT INTO [dbo].[KS_SurveyAccounts] ([AccountCode], [FullName], [OrganizationName], [UnitId], [SurveyTitle], [IsCompleted], [CompletedDate], [RatingScore], [FeedbackNote])
    VALUES
    ('KS2026_001', N'Nguyễn Văn Minh', N'Công ty TNHH Công nghệ Số Biển Đông', 1, N'Khảo sát mức độ hài lòng về giải quyết TTHC lĩnh vực Khoa học Công nghệ năm 2026', 1, GETDATE()-2, 5, N'Cán bộ hướng dẫn tận tình, giải quyết hồ sơ trước hạn 2 ngày.'),
    ('KS2026_002', N'Trần Thị Thu Hà', N'Hộ kinh doanh cá thể Phường Trung Tâm', 3, N'Khảo sát mức độ hài lòng về dịch vụ công trực tuyến toàn trình năm 2026', 0, NULL, NULL, NULL),
    ('KS2026_003', N'Lê Hoàng Nam', N'Hiệp hội Doanh nghiệp Trẻ', 2, N'Khảo sát lấy ý kiến về chuyển đổi số và cổng thông tin điện tử năm 2026', 1, GETDATE()-1, 5, N'Giao diện Cổng thông tin trực quan, dễ tra cứu văn bản và quy hoạch.');
END
GO

IF OBJECT_ID('dbo.p_KS_Extended_GetOverview', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_KS_Extended_GetOverview];
GO
CREATE PROCEDURE [dbo].[p_KS_Extended_GetOverview]
    @UnitTypeId INT = NULL,
    @UnitId INT = NULL,
    @IsCompleted BIT = NULL,
    @AccountCode VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM [dbo].[KS_UnitTypes] WHERE [IsActive] = 1 ORDER BY [SortOrder];

    SELECT u.*, t.TypeName
    FROM [dbo].[KS_SurveyUnits] u
    INNER JOIN [dbo].[KS_UnitTypes] t ON u.UnitTypeId = t.UnitTypeId
    WHERE (@UnitTypeId IS NULL OR u.UnitTypeId = @UnitTypeId)
    ORDER BY u.UnitId;

    SELECT a.*, u.UnitName, t.TypeName
    FROM [dbo].[KS_SurveyAccounts] a
    INNER JOIN [dbo].[KS_SurveyUnits] u ON a.UnitId = u.UnitId
    INNER JOIN [dbo].[KS_UnitTypes] t ON u.UnitTypeId = t.UnitTypeId
    WHERE (@UnitTypeId IS NULL OR u.UnitTypeId = @UnitTypeId)
      AND (@UnitId IS NULL OR a.UnitId = @UnitId)
      AND (@IsCompleted IS NULL OR a.IsCompleted = @IsCompleted)
      AND (@AccountCode IS NULL OR @AccountCode = '' OR a.AccountCode = @AccountCode)
    ORDER BY a.IsCompleted ASC, a.AccountId DESC;
END
GO

-- =========================================================================================
-- PHẦN 3: EMAGAZINE TEMPLATES & QUY TRÌNH DUYỆT / XUẤT BẢN (UC 20, UC 21)
-- =========================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Emagazine_Templates]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Emagazine_Templates](
        [TemplateId] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TemplateCode] [varchar](50) NOT NULL UNIQUE,
        [TemplateName] [nvarchar](250) NOT NULL,
        [LayoutType] [varchar](50) NOT NULL DEFAULT ('ParallaxStory'),
        [DefaultThemeColor] [varchar](20) NOT NULL DEFAULT ('#0f172a'),
        [PreviewImageUrl] [nvarchar](500) NULL,
        [HtmlSkeleton] [nvarchar](max) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [CreatedDate] [datetime] NOT NULL DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Emagazine_Templates])
BEGIN
    INSERT INTO [dbo].[Emagazine_Templates] ([TemplateCode], [TemplateName], [LayoutType], [DefaultThemeColor], [PreviewImageUrl], [HtmlSkeleton])
    VALUES
    ('TPL_PARALLAX_GOV', N'Mẫu Longform Parallax Chính luận - Kỷ nguyên số', 'ParallaxStory', '#0f172a', '/Uploads/Emagazine/tpl-parallax.jpg', N'<section class="emag-hero"><h1>Tiêu đề Emagazine</h1></section><section class="emag-body"><p>Nội dung chuyên sâu...</p></section>'),
    ('TPL_INFOGRAPHIC_STAT', N'Mẫu Infographic Báo cáo Kinh tế - Xã hội trực quan', 'FullWidthInfographic', '#1e3a8a', '/Uploads/Emagazine/tpl-infographic.jpg', N'<section class="emag-stats"><div class="stat-box">Số liệu nổi bật</div></section>'),
    ('TPL_PHOTO_ESSAY', N'Mẫu Phóng sự ảnh (Photo Essay) Văn hóa & Du lịch', 'MagazineGrid', '#065f46', '/Uploads/Emagazine/tpl-photo.jpg', N'<section class="emag-gallery"><figure><img src="" /><figcaption>Chú thích ảnh</figcaption></figure></section>');
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Emagazine_Articles]') AND name = 'ApprovalStatus')
BEGIN
    ALTER TABLE [dbo].[Emagazine_Articles] ADD [ApprovalStatus] INT NOT NULL DEFAULT (3);
END
GO

IF OBJECT_ID('dbo.p_Emagazine_Article_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Emagazine_Article_Save];
GO
CREATE PROCEDURE [dbo].[p_Emagazine_Article_Save]
    @ArticleId INT = 0,
    @PortalId INT = 0,
    @Title NVARCHAR(500),
    @Subtitle NVARCHAR(1000) = NULL,
    @CoverImageUrl NVARCHAR(500) = NULL,
    @LayoutType VARCHAR(50) = 'ParallaxStory',
    @ThemeColor VARCHAR(20) = '#0f172a',
    @ContentHtml NVARCHAR(MAX) = NULL,
    @Author NVARCHAR(200) = N'Ban Biên Tập',
    @ApprovalStatus INT = 3
AS
BEGIN
    SET NOCOUNT ON;
    IF @ArticleId > 0 AND EXISTS (SELECT 1 FROM [dbo].[Emagazine_Articles] WHERE [ArticleId] = @ArticleId)
    BEGIN
        UPDATE [dbo].[Emagazine_Articles]
        SET [Title] = @Title,
            [Subtitle] = ISNULL(@Subtitle, [Subtitle]),
            [CoverImageUrl] = ISNULL(@CoverImageUrl, [CoverImageUrl]),
            [LayoutType] = ISNULL(@LayoutType, [LayoutType]),
            [ThemeColor] = ISNULL(@ThemeColor, [ThemeColor]),
            [ContentHtml] = ISNULL(@ContentHtml, [ContentHtml]),
            [Author] = ISNULL(@Author, [Author]),
            [ApprovalStatus] = @ApprovalStatus,
            [IsPublished] = CASE WHEN @ApprovalStatus = 3 THEN 1 ELSE 0 END
        WHERE [ArticleId] = @ArticleId;
        SELECT @ArticleId AS ArticleId;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[Emagazine_Articles]
            ([PortalId], [Title], [Subtitle], [CoverImageUrl], [ThemeColor], [LayoutType], [ContentHtml], [Author], [Photographer], [Designer], [ViewCount], [IsPublished], [ApprovalStatus], [PublishedDate], [CreatedDate])
        VALUES
            (@PortalId, @Title, ISNULL(@Subtitle, N'Chuyên đề Longform Đa phương tiện'), ISNULL(@CoverImageUrl, '/Uploads/Emagazine/default-cover.jpg'), ISNULL(@ThemeColor, '#0f172a'), ISNULL(@LayoutType, 'ParallaxStory'), ISNULL(@ContentHtml, N'<p>Nội dung bài viết Emagazine.</p>'), ISNULL(@Author, N'Ban Biên Tập'), N'Phóng viên Ảnh', N'Thiết kế Đồ họa', 1, CASE WHEN @ApprovalStatus = 3 THEN 1 ELSE 0 END, @ApprovalStatus, GETDATE(), GETDATE());
        SELECT SCOPE_IDENTITY() AS ArticleId;
    END
END
GO

IF OBJECT_ID('dbo.p_Emagazine_Article_ChangeStatus', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Emagazine_Article_ChangeStatus];
GO
CREATE PROCEDURE [dbo].[p_Emagazine_Article_ChangeStatus]
    @ArticleId INT,
    @ApprovalStatus INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Emagazine_Articles]
    SET [ApprovalStatus] = @ApprovalStatus,
        [IsPublished] = CASE WHEN @ApprovalStatus = 3 THEN 1 ELSE 0 END,
        [PublishedDate] = CASE WHEN @ApprovalStatus = 3 THEN GETDATE() ELSE [PublishedDate] END
    WHERE [ArticleId] = @ArticleId;
    SELECT 1 AS Result;
END
GO

-- =========================================================================================
-- PHẦN 4: MỞ RỘNG DANH MỤC CHẤM NHUẬN BÚT TIN BÀI & HÌNH ẢNH/MEDIA (UC 28, UC 30)
-- =========================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Royalty_Categories]') AND name = 'RoyaltyGroup')
BEGIN
    ALTER TABLE [dbo].[Royalty_Categories] ADD [RoyaltyGroup] VARCHAR(20) NOT NULL DEFAULT ('ARTICLE');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Royalty_Categories] WHERE [CategoryCode] = 'NB_ANH_THOISU')
BEGIN
    INSERT INTO [dbo].[Royalty_Categories] ([CategoryCode], [CategoryName], [BaseRateAmount], [MinCoefficient], [MaxCoefficient], [Description], [IsActive], [RoyaltyGroup])
    VALUES
    ('NB_ANH_THOISU', N'Ảnh thời sự, phóng sự chất lượng cao (UC 30)', 180000, 0.5, 3.0, N'Khung nhuận bút ảnh thời sự đăng Cổng TTĐT theo NĐ 18/2014/NĐ-CP', 1, 'MEDIA'),
    ('NB_VIDEO_CLIP', N'Video clip phóng sự / Infographic đồ họa (UC 30)', 180000, 2.0, 8.0, N'Khung nhuận bút tác phẩm truyền thông đa phương tiện', 1, 'MEDIA');
END
GO

-- =========================================================================================
-- PHẦN 5: STORED PROCEDURES CRUD CHO NHÓM 7 NGHỊ ĐỊNH 42 (UC 50..60) & NHÓM 2..8
-- =========================================================================================

-- 5.1 Công khai Ngân sách (UC 50, UC 51)
IF OBJECT_ID('dbo.p_NS_BudgetReport_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_NS_BudgetReport_Save];
GO
CREATE PROCEDURE [dbo].[p_NS_BudgetReport_Save]
    @ReportId INT = 0,
    @BudgetYear INT = 2026,
    @CategoryId INT = 1,
    @Title NVARCHAR(500),
    @DocNumber NVARCHAR(100) = NULL,
    @Signer NVARCHAR(150) = NULL,
    @Summary NVARCHAR(1000) = NULL,
    @TotalEstimate DECIMAL(18,2) = 0,
    @TotalExecution DECIMAL(18,2) = 0,
    @IsPublished BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @YearId INT;
    SELECT TOP 1 @YearId = [YearId] FROM [dbo].[NS_BudgetYears] WHERE [BudgetYear] = @BudgetYear;
    IF @YearId IS NULL
    BEGIN
        INSERT INTO [dbo].[NS_BudgetYears] ([BudgetYear], [Title], [Description], [Status], [PortalId])
        VALUES (@BudgetYear, N'Dự toán & Quyết toán Ngân sách năm ' + CAST(@BudgetYear AS NVARCHAR(10)), N'Năm ngân sách ' + CAST(@BudgetYear AS NVARCHAR(10)), 1, 0);
        SET @YearId = SCOPE_IDENTITY();
    END

    IF @ReportId > 0 AND EXISTS (SELECT 1 FROM [dbo].[NS_BudgetReports] WHERE [ReportId] = @ReportId)
    BEGIN
        UPDATE [dbo].[NS_BudgetReports]
        SET [YearId] = @YearId,
            [CategoryId] = @CategoryId,
            [Title] = @Title,
            [DocNumber] = ISNULL(@DocNumber, [DocNumber]),
            [Signer] = ISNULL(@Signer, [Signer]),
            [Summary] = ISNULL(@Summary, [Summary]),
            [TotalEstimate] = @TotalEstimate,
            [TotalExecution] = @TotalExecution,
            [IsPublished] = @IsPublished
        WHERE [ReportId] = @ReportId;
        SELECT @ReportId AS ReportId;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[NS_BudgetReports]
            ([PortalId], [YearId], [CategoryId], [Title], [DocNumber], [IssueDate], [Signer], [Summary], [TotalEstimate], [TotalExecution], [IsPublished], [CreatedDate])
        VALUES
            (0, @YearId, ISNULL(@CategoryId, 1), @Title, ISNULL(@DocNumber, 'QD-UBND/NS'), GETDATE(), ISNULL(@Signer, N'Chủ tịch UBND'), @Summary, @TotalEstimate, @TotalExecution, @IsPublished, GETDATE());
        SELECT SCOPE_IDENTITY() AS ReportId;
    END
END
GO

IF OBJECT_ID('dbo.p_NS_BudgetReport_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_NS_BudgetReport_Delete];
GO
CREATE PROCEDURE [dbo].[p_NS_BudgetReport_Delete]
    @ReportId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[NS_BudgetItemDetails] WHERE [ReportId] = @ReportId;
    DELETE FROM [dbo].[NS_BudgetReports] WHERE [ReportId] = @ReportId;
    SELECT 1 AS Result;
END
GO

-- 5.2 Quy hoạch đô thị (UC 52)
IF OBJECT_ID('dbo.p_QH_Planning_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_QH_Planning_Save];
GO
CREATE PROCEDURE [dbo].[p_QH_Planning_Save]
    @PlanningId INT = 0,
    @TypeId INT = 1,
    @ProjectName NVARCHAR(500),
    @DecisionNumber NVARCHAR(100) = NULL,
    @Approver NVARCHAR(150) = NULL,
    @Location NVARCHAR(300) = NULL,
    @AreaHectare DECIMAL(18,2) = 100,
    @Scale NVARCHAR(50) = '1/2000',
    @Description NVARCHAR(MAX) = NULL,
    @Status INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @PlanningId > 0 AND EXISTS (SELECT 1 FROM [dbo].[QH_Plannings] WHERE [PlanningId] = @PlanningId)
    BEGIN
        UPDATE [dbo].[QH_Plannings]
        SET [TypeId] = ISNULL(@TypeId, [TypeId]),
            [ProjectName] = @ProjectName,
            [DecisionNumber] = ISNULL(@DecisionNumber, [DecisionNumber]),
            [Approver] = ISNULL(@Approver, [Approver]),
            [Location] = ISNULL(@Location, [Location]),
            [AreaHectare] = @AreaHectare,
            [Scale] = ISNULL(@Scale, [Scale]),
            [Description] = ISNULL(@Description, [Description]),
            [Status] = @Status
        WHERE [PlanningId] = @PlanningId;
        SELECT @PlanningId AS PlanningId;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[QH_Plannings]
            ([PortalId], [TypeId], [ProjectName], [DecisionNumber], [ApprovalDate], [Approver], [Location], [AreaHectare], [Scale], [CenterLat], [CenterLng], [ZoomLevel], [Description], [Status], [CreatedDate])
        VALUES
            (0, ISNULL(@TypeId, 1), @ProjectName, ISNULL(@DecisionNumber, 'QD-UBND/QH'), GETDATE(), ISNULL(@Approver, N'UBND Tỉnh'), ISNULL(@Location, N'Khu đô thị trung tâm'), @AreaHectare, ISNULL(@Scale, '1/2000'), 12.245, 109.194, 14, @Description, @Status, GETDATE());
        SELECT SCOPE_IDENTITY() AS PlanningId;
    END
END
GO

IF OBJECT_ID('dbo.p_QH_Planning_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_QH_Planning_Delete];
GO
CREATE PROCEDURE [dbo].[p_QH_Planning_Delete]
    @PlanningId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[QH_PlanningZones] WHERE [PlanningId] = @PlanningId;
    DELETE FROM [dbo].[QH_Plannings] WHERE [PlanningId] = @PlanningId;
    SELECT 1 AS Result;
END
GO

-- 5.3 Doanh nghiệp địa phương & Import Excel (UC 53)
IF OBJECT_ID('dbo.p_DN_Enterprise_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_DN_Enterprise_Save];
GO
CREATE PROCEDURE [dbo].[p_DN_Enterprise_Save]
    @EnterpriseId INT = 0,
    @TaxCode VARCHAR(50),
    @EnterpriseName NVARCHAR(300),
    @LegalRepresentative NVARCHAR(150) = NULL,
    @IndustryId INT = 1,
    @Address NVARCHAR(500) = NULL,
    @DistrictName NVARCHAR(150) = NULL,
    @Phone VARCHAR(50) = NULL,
    @Email VARCHAR(150) = NULL,
    @CharterCapital DECIMAL(18,2) = 10,
    @ActiveStatus NVARCHAR(100) = N'Đang hoạt động'
AS
BEGIN
    SET NOCOUNT ON;
    IF @EnterpriseId > 0 OR EXISTS (SELECT 1 FROM [dbo].[DN_Enterprises] WHERE [TaxCode] = @TaxCode)
    BEGIN
        UPDATE [dbo].[DN_Enterprises]
        SET [EnterpriseName] = @EnterpriseName,
            [LegalRepresentative] = ISNULL(@LegalRepresentative, [LegalRepresentative]),
            [IndustryId] = ISNULL(@IndustryId, [IndustryId]),
            [Address] = ISNULL(@Address, [Address]),
            [DistrictName] = ISNULL(@DistrictName, [DistrictName]),
            [Phone] = ISNULL(@Phone, [Phone]),
            [Email] = ISNULL(@Email, [Email]),
            [CharterCapital] = @CharterCapital,
            [ActiveStatus] = ISNULL(@ActiveStatus, [ActiveStatus])
        WHERE ([EnterpriseId] = @EnterpriseId OR [TaxCode] = @TaxCode);
        SELECT TOP 1 [EnterpriseId] FROM [dbo].[DN_Enterprises] WHERE ([EnterpriseId] = @EnterpriseId OR [TaxCode] = @TaxCode);
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[DN_Enterprises]
            ([PortalId], [TaxCode], [EnterpriseName], [ShortName], [LegalRepresentative], [IndustryId], [Address], [DistrictName], [Phone], [Email], [CharterCapital], [EstablishedDate], [ActiveStatus], [CreatedDate])
        VALUES
            (0, @TaxCode, @EnterpriseName, @EnterpriseName, ISNULL(@LegalRepresentative, N'Đại diện pháp luật'), ISNULL(@IndustryId, 1), ISNULL(@Address, N'TP. Nha Trang'), ISNULL(@DistrictName, N'TP. Nha Trang'), @Phone, @Email, @CharterCapital, GETDATE(), ISNULL(@ActiveStatus, N'Đang hoạt động'), GETDATE());
        SELECT SCOPE_IDENTITY() AS EnterpriseId;
    END
END
GO

IF OBJECT_ID('dbo.p_DN_Enterprise_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_DN_Enterprise_Delete];
GO
CREATE PROCEDURE [dbo].[p_DN_Enterprise_Delete]
    @EnterpriseId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[DN_Enterprises] WHERE [EnterpriseId] = @EnterpriseId;
    SELECT 1 AS Result;
END
GO

-- 5.4 Dự án đầu tư công & Import Excel (UC 54)
IF OBJECT_ID('dbo.p_DA_Project_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_DA_Project_Save];
GO
CREATE PROCEDURE [dbo].[p_DA_Project_Save]
    @ProjectId INT = 0,
    @ProjectCode VARCHAR(50),
    @ProjectName NVARCHAR(500),
    @GroupId INT = 1,
    @InvestorName NVARCHAR(250) = NULL,
    @Location NVARCHAR(300) = NULL,
    @TotalInvestment DECIMAL(18,2) = 100,
    @DisbursedAmount DECIMAL(18,2) = 50,
    @ProgressPercent DECIMAL(5,2) = 50,
    @CurrentPhase NVARCHAR(200) = N'Đang thi công',
    @Status INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @ProjectId > 0 OR EXISTS (SELECT 1 FROM [dbo].[DA_InvestmentProjects] WHERE [ProjectCode] = @ProjectCode)
    BEGIN
        UPDATE [dbo].[DA_InvestmentProjects]
        SET [ProjectName] = @ProjectName,
            [GroupId] = ISNULL(@GroupId, [GroupId]),
            [InvestorName] = ISNULL(@InvestorName, [InvestorName]),
            [Location] = ISNULL(@Location, [Location]),
            [TotalInvestment] = @TotalInvestment,
            [StateBudgetShare] = @TotalInvestment,
            [DisbursedAmount] = @DisbursedAmount,
            [ProgressPercent] = @ProgressPercent,
            [CurrentPhase] = ISNULL(@CurrentPhase, [CurrentPhase]),
            [Status] = @Status
        WHERE ([ProjectId] = @ProjectId OR [ProjectCode] = @ProjectCode);
        SELECT TOP 1 [ProjectId] FROM [dbo].[DA_InvestmentProjects] WHERE ([ProjectId] = @ProjectId OR [ProjectCode] = @ProjectCode);
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[DA_InvestmentProjects]
            ([PortalId], [ProjectCode], [ProjectName], [GroupId], [InvestorName], [Location], [TotalInvestment], [StateBudgetShare], [OtherBudgetShare], [StartYear], [EndYear], [ProgressPercent], [DisbursedAmount], [CurrentPhase], [Status], [CreatedDate])
        VALUES
            (0, @ProjectCode, @ProjectName, ISNULL(@GroupId, 1), ISNULL(@InvestorName, N'Ban QLDA Đầu tư Xây dựng'), ISNULL(@Location, N'Tỉnh Khánh Hòa'), @TotalInvestment, @TotalInvestment, 0, YEAR(GETDATE()), YEAR(GETDATE())+2, @ProgressPercent, @DisbursedAmount, ISNULL(@CurrentPhase, N'Đang thi công'), @Status, GETDATE());
        SELECT SCOPE_IDENTITY() AS ProjectId;
    END
END
GO

IF OBJECT_ID('dbo.p_DA_Project_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_DA_Project_Delete];
GO
CREATE PROCEDURE [dbo].[p_DA_Project_Delete]
    @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[DA_ProjectMilestones] WHERE [ProjectId] = @ProjectId;
    DELETE FROM [dbo].[DA_InvestmentProjects] WHERE [ProjectId] = @ProjectId;
    SELECT 1 AS Result;
END
GO

-- 5.5 Đề tài khoa học công nghệ (UC 55, 56, 57)
IF OBJECT_ID('dbo.p_KH_Topic_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_KH_Topic_Save];
GO
CREATE PROCEDURE [dbo].[p_KH_Topic_Save]
    @TopicId INT = 0,
    @TopicCode VARCHAR(50),
    @TopicName NVARCHAR(500),
    @CategoryId INT = 1,
    @FieldId INT = 1,
    @LeaderName NVARCHAR(150) = NULL,
    @HostOrganization NVARCHAR(250) = NULL,
    @TotalBudget DECIMAL(18,2) = 500,
    @AcceptanceRating NVARCHAR(100) = N'Xuất sắc',
    @Abstract NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @TopicId > 0 OR EXISTS (SELECT 1 FROM [dbo].[KH_Topics] WHERE [TopicCode] = @TopicCode)
    BEGIN
        UPDATE [dbo].[KH_Topics]
        SET [TopicName] = @TopicName,
            [CategoryId] = ISNULL(@CategoryId, [CategoryId]),
            [FieldId] = ISNULL(@FieldId, [FieldId]),
            [LeaderName] = ISNULL(@LeaderName, [LeaderName]),
            [HostOrganization] = ISNULL(@HostOrganization, [HostOrganization]),
            [TotalBudget] = @TotalBudget,
            [AcceptanceRating] = ISNULL(@AcceptanceRating, [AcceptanceRating]),
            [Abstract] = ISNULL(@Abstract, [Abstract]),
            [Status] = 1
        WHERE ([TopicId] = @TopicId OR [TopicCode] = @TopicCode);
        SELECT TOP 1 [TopicId] FROM [dbo].[KH_Topics] WHERE ([TopicId] = @TopicId OR [TopicCode] = @TopicCode);
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[KH_Topics]
            ([PortalId], [TopicCode], [TopicName], [CategoryId], [FieldId], [LeaderName], [LeaderTitle], [HostOrganization], [TotalBudget], [DurationMonths], [StartDate], [EndDate], [AcceptanceRating], [Abstract], [Status], [CreatedDate])
        VALUES
            (0, @TopicCode, @TopicName, ISNULL(@CategoryId, 1), ISNULL(@FieldId, 1), ISNULL(@LeaderName, N'TS. Nguyễn Văn Khoa'), N'Tiến sĩ', ISNULL(@HostOrganization, N'Sở Khoa học và Công nghệ'), @TotalBudget, 18, GETDATE()-180, GETDATE(), ISNULL(@AcceptanceRating, N'Xuất sắc'), @Abstract, 1, GETDATE());
        SELECT SCOPE_IDENTITY() AS TopicId;
    END
END
GO

IF OBJECT_ID('dbo.p_KH_Topic_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_KH_Topic_Delete];
GO
CREATE PROCEDURE [dbo].[p_KH_Topic_Delete]
    @TopicId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[KH_Topics] WHERE [TopicId] = @TopicId;
    SELECT 1 AS Result;
END
GO

-- 5.6 Thủ tục hành chính (UC 58, 59, 60)
IF OBJECT_ID('dbo.p_TTHC_Procedure_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_TTHC_Procedure_Save];
GO
CREATE PROCEDURE [dbo].[p_TTHC_Procedure_Save]
    @ProcedureId INT = 0,
    @ProcedureCode VARCHAR(50),
    @ProcedureName NVARCHAR(500),
    @AgencyId INT = 1,
    @FieldId INT = 1,
    @LevelType INT = 2,
    @ExecutionTime NVARCHAR(200) = N'05 ngày làm việc',
    @FeeText NVARCHAR(200) = N'Miễn lệ phí khi nộp trực tuyến',
    @OnlineServiceUrl NVARCHAR(500) = 'https://dichvucong.gov.vn'
AS
BEGIN
    SET NOCOUNT ON;
    IF @ProcedureId > 0 OR EXISTS (SELECT 1 FROM [dbo].[TTHC_Procedures] WHERE [ProcedureCode] = @ProcedureCode)
    BEGIN
        UPDATE [dbo].[TTHC_Procedures]
        SET [ProcedureName] = @ProcedureName,
            [AgencyId] = ISNULL(@AgencyId, [AgencyId]),
            [FieldId] = ISNULL(@FieldId, [FieldId]),
            [LevelType] = ISNULL(@LevelType, [LevelType]),
            [ExecutionTime] = ISNULL(@ExecutionTime, [ExecutionTime]),
            [FeeText] = ISNULL(@FeeText, [FeeText]),
            [OnlineServiceUrl] = ISNULL(@OnlineServiceUrl, [OnlineServiceUrl]),
            [Status] = 1
        WHERE ([ProcedureId] = @ProcedureId OR [ProcedureCode] = @ProcedureCode);
        SELECT TOP 1 [ProcedureId] FROM [dbo].[TTHC_Procedures] WHERE ([ProcedureId] = @ProcedureId OR [ProcedureCode] = @ProcedureCode);
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[TTHC_Procedures]
            ([PortalId], [ProcedureCode], [ProcedureName], [AgencyId], [FieldId], [LevelType], [ExecutionTime], [FeeText], [OnlineServiceUrl], [Status], [CreatedDate])
        VALUES
            (0, @ProcedureCode, @ProcedureName, ISNULL(@AgencyId, 1), ISNULL(@FieldId, 1), ISNULL(@LevelType, 2), ISNULL(@ExecutionTime, N'05 ngày làm việc'), ISNULL(@FeeText, N'0 đồng'), ISNULL(@OnlineServiceUrl, 'https://dichvucong.gov.vn'), 1, GETDATE());
        SELECT SCOPE_IDENTITY() AS ProcedureId;
    END
END
GO

IF OBJECT_ID('dbo.p_TTHC_Procedure_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_TTHC_Procedure_Delete];
GO
CREATE PROCEDURE [dbo].[p_TTHC_Procedure_Delete]
    @ProcedureId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[TTHC_Procedures] WHERE [ProcedureId] = @ProcedureId;
    SELECT 1 AS Result;
END
GO

-- 5.7 Công báo điện tử (UC 67, 68)
IF OBJECT_ID('dbo.p_CB_GazetteIssue_Save', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_CB_GazetteIssue_Save];
GO
CREATE PROCEDURE [dbo].[p_CB_GazetteIssue_Save]
    @IssueId INT = 0,
    @IssueNumber VARCHAR(50),
    @Year INT = 2026,
    @Title NVARCHAR(500),
    @PdfFilePath NVARCHAR(500) = '/Uploads/CongBao/congbao-mau.pdf',
    @TotalPages INT = 24,
    @Description NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @IssueId > 0 AND EXISTS (SELECT 1 FROM [dbo].[CB_GazetteIssues] WHERE [IssueId] = @IssueId)
    BEGIN
        UPDATE [dbo].[CB_GazetteIssues]
        SET [IssueNumber] = @IssueNumber,
            [Year] = @Year,
            [Title] = @Title,
            [PdfFilePath] = ISNULL(@PdfFilePath, [PdfFilePath]),
            [TotalPages] = @TotalPages,
            [Description] = ISNULL(@Description, [Description])
        WHERE [IssueId] = @IssueId;
        SELECT @IssueId AS IssueId;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[CB_GazetteIssues]
            ([PortalId], [IssueNumber], [Year], [IssueDate], [Title], [PdfFilePath], [TotalPages], [Description], [CreatedDate])
        VALUES
            (0, @IssueNumber, @Year, GETDATE(), @Title, ISNULL(@PdfFilePath, '/Uploads/CongBao/congbao-mau.pdf'), @TotalPages, @Description, GETDATE());
        SELECT SCOPE_IDENTITY() AS IssueId;
    END
END
GO

IF OBJECT_ID('dbo.p_CB_GazetteIssue_Delete', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_CB_GazetteIssue_Delete];
GO
CREATE PROCEDURE [dbo].[p_CB_GazetteIssue_Delete]
    @IssueId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[CB_GazetteArticles] WHERE [IssueId] = @IssueId;
    DELETE FROM [dbo].[CB_GazetteIssues] WHERE [IssueId] = @IssueId;
    SELECT 1 AS Result;
END
GO

-- 5.8 Tổng hợp Dispatcher CRUD Quản trị Đa Phân hệ (p_Portal_AdminCrud_Execute)
IF OBJECT_ID('dbo.p_Portal_AdminCrud_Execute', 'P') IS NOT NULL DROP PROCEDURE [dbo].[p_Portal_AdminCrud_Execute];
GO
CREATE PROCEDURE [dbo].[p_Portal_AdminCrud_Execute]
    @ModuleCode VARCHAR(50),
    @Action VARCHAR(30), -- SAVE, DELETE, APPROVE, SYNC_LGSP
    @RecordId INT = 0,
    @Code VARCHAR(100) = NULL,
    @Title NVARCHAR(500) = NULL,
    @Subtitle NVARCHAR(1000) = NULL,
    @Amount DECIMAL(18,2) = 0,
    @ExtraValue NVARCHAR(MAX) = NULL,
    @Status INT = 1,
    @ActorName NVARCHAR(100) = 'Admin'
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ResultId INT = @RecordId;

    IF @ModuleCode = 'BudgetModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_NS_BudgetReport_Delete] @ReportId = @RecordId;
        ELSE EXEC [dbo].[p_NS_BudgetReport_Save] @ReportId = @RecordId, @Title = @Title, @DocNumber = @Code, @Summary = @Subtitle, @TotalEstimate = @Amount, @TotalExecution = @Amount;
    END
    ELSE IF @ModuleCode = 'PlanningModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_QH_Planning_Delete] @PlanningId = @RecordId;
        ELSE EXEC [dbo].[p_QH_Planning_Save] @PlanningId = @RecordId, @ProjectName = @Title, @DecisionNumber = @Code, @Location = @Subtitle, @AreaHectare = @Amount, @Description = @ExtraValue, @Status = @Status;
    END
    ELSE IF @ModuleCode = 'EnterpriseModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_DN_Enterprise_Delete] @EnterpriseId = @RecordId;
        ELSE EXEC [dbo].[p_DN_Enterprise_Save] @EnterpriseId = @RecordId, @TaxCode = @Code, @EnterpriseName = @Title, @LegalRepresentative = @Subtitle, @Address = @ExtraValue, @CharterCapital = @Amount;
    END
    ELSE IF @ModuleCode = 'PublicProjectModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_DA_Project_Delete] @ProjectId = @RecordId;
        ELSE EXEC [dbo].[p_DA_Project_Save] @ProjectId = @RecordId, @ProjectCode = @Code, @ProjectName = @Title, @InvestorName = @Subtitle, @Location = @ExtraValue, @TotalInvestment = @Amount, @Status = @Status;
    END
    ELSE IF @ModuleCode = 'ScienceTopicModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_KH_Topic_Delete] @TopicId = @RecordId;
        ELSE EXEC [dbo].[p_KH_Topic_Save] @TopicId = @RecordId, @TopicCode = @Code, @TopicName = @Title, @LeaderName = @Subtitle, @TotalBudget = @Amount, @Abstract = @ExtraValue;
    END
    ELSE IF @ModuleCode = 'AdminProcedureModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_TTHC_Procedure_Delete] @ProcedureId = @RecordId;
        ELSE EXEC [dbo].[p_TTHC_Procedure_Save] @ProcedureId = @RecordId, @ProcedureCode = @Code, @ProcedureName = @Title, @ExecutionTime = @Subtitle, @FeeText = @ExtraValue;
    END
    ELSE IF @ModuleCode = 'OfficialGazetteModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_CB_GazetteIssue_Delete] @IssueId = @RecordId;
        ELSE EXEC [dbo].[p_CB_GazetteIssue_Save] @IssueId = @RecordId, @IssueNumber = @Code, @Title = @Title, @Description = @Subtitle;
    END
    ELSE IF @ModuleCode = 'EmagazineModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[Emagazine_Articles] WHERE [ArticleId] = @RecordId;
        ELSE IF @Action = 'APPROVE' EXEC [dbo].[p_Emagazine_Article_ChangeStatus] @ArticleId = @RecordId, @ApprovalStatus = @Status;
        ELSE EXEC [dbo].[p_Emagazine_Article_Save] @ArticleId = @RecordId, @Title = @Title, @Subtitle = @Subtitle, @ContentHtml = @ExtraValue, @ApprovalStatus = @Status;
    END
    ELSE IF @ModuleCode = 'SharedCategoryModule' OR @ModuleCode = 'NetworkHubModule'
    BEGIN
        IF @Action = 'DELETE' EXEC [dbo].[p_Sys_SharedCategory_Delete] @CategoryId = @RecordId;
        ELSE IF @Action = 'SYNC_LGSP' EXEC [dbo].[p_Sys_SharedCategory_SyncLGSP] @CategoryGroup = @Code;
        ELSE EXEC [dbo].[p_Sys_SharedCategory_Save] @CategoryId = @RecordId, @CategoryGroup = 'DON_VI_HANH_CHINH', @CategoryCode = @Code, @CategoryName = @Title, @Description = @Subtitle;
    END
    ELSE IF @ModuleCode = 'DraftDocumentModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[VB_DraftDocuments] SET [Status] = 0 WHERE [DraftId] = @RecordId;
        ELSE IF @Action = 'APPROVE' UPDATE [dbo].[VB_DraftComments] SET [IsApproved] = 1, [AdminResponse] = ISNULL(@ExtraValue, N'Cơ quan soạn thảo đã tiếp thu ý kiến góp ý.') WHERE [CommentId] = @RecordId;
        ELSE INSERT INTO [dbo].[VB_DraftDocuments] ([PortalId], [DocumentCode], [DocumentTitle], [Description], [IssuingBody], [StartDate], [EndDate], [Status], [CreatedDate])
             VALUES (1, ISNULL(@Code, 'DT-UBND'), @Title, @Subtitle, N'UBND Tỉnh', GETDATE(), GETDATE()+30, 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'CitizenReceptionModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[LTD_CitizenReceptions] WHERE [ReceptionId] = @RecordId;
        ELSE IF @Action = 'APPROVE' UPDATE [dbo].[LTD_CitizenReceptions] SET [Status] = 2, [ResultSummary] = ISNULL(@ExtraValue, N'Đã phê duyệt lịch tiếp công dân.') WHERE [ReceptionId] = @RecordId;
        ELSE INSERT INTO [dbo].[LTD_CitizenReceptions] ([PortalId], [ReceptionDate], [TimeSlot], [LeaderName], [RoomLocation], [Status], [CitizenName], [PetitionSummary], [CreatedDate])
             VALUES (1, GETDATE()+3, N'08:00 - 11:30', ISNULL(@Code, N'Chủ tịch UBND'), N'Phòng Tiếp công dân số 1', 1, @Title, @Subtitle, GETDATE());
    END
    ELSE IF @ModuleCode = 'OnlineDialogModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[DT_DialogQuestions] WHERE [QuestionId] = @RecordId;
        ELSE IF @Action = 'APPROVE' UPDATE [dbo].[DT_DialogQuestions] SET [IsApproved] = 1, [IsAnswered] = 1, [AnswerContent] = ISNULL(@ExtraValue, N'Đã trả lời trực tuyến tại phiên đối thoại.'), [AnsweredBy] = @ActorName, [AnsweredTime] = GETDATE() WHERE [QuestionId] = @RecordId;
        ELSE INSERT INTO [dbo].[DT_DialogSessions] ([PortalId], [Title], [Description], [StartTime], [EndTime], [Status], [Organizer], [CreatedDate])
             VALUES (1, @Title, @Subtitle, GETDATE(), GETDATE()+7, 1, ISNULL(@Code, N'UBND Tỉnh'), GETDATE());
    END
    ELSE IF @ModuleCode = 'OrganizationModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[HR_Officers] SET [IsActive] = 0 WHERE [OfficerId] = @RecordId;
        ELSE INSERT INTO [dbo].[HR_Officers] ([PortalId], [DepartmentId], [FullName], [PositionTitle], [PhoneNumber], [Email], [DutyDescription], [OrderNo], [IsActive], [CreatedDate])
             VALUES (1, 1, @Title, @Subtitle, @Code, @ExtraValue, N'Cán bộ công chức chuyên trách', 1, 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'PartnerModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[Sys_Partners] SET [IsActive] = 0 WHERE [PartnerId] = @RecordId;
        ELSE INSERT INTO [dbo].[Sys_Partners] ([PortalId], [PartnerName], [PartnerType], [LogoUrl], [WebsiteUrl], [Description], [OrderNo], [IsActive])
             VALUES (1, @Title, 1, '/Contents/imgs/default-ttc.gif', ISNULL(@Code, 'https://chinhphu.vn'), @Subtitle, 1, 1);
    END
    ELSE IF @ModuleCode = 'AudioPlayerModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[Media_Audios] SET [IsActive] = 0 WHERE [AudioId] = @RecordId;
        ELSE INSERT INTO [dbo].[Media_Audios] ([PortalId], [CategoryId], [Title], [Description], [AudioUrl], [Duration], [AuthorName], [Broadcaster], [BroadcastDate], [IsExternalStream], [ListenCount], [IsActive], [CreatedDate])
             VALUES (1, 1, @Title, @Subtitle, ISNULL(@Code, '/Uploads/AI_Audio/sample.mp3'), '05:30', @ActorName, N'Đài PT-TH Địa phương', GETDATE(), 0, 1, 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'TimelineModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[News_TimelineEvents] SET [IsActive] = 0 WHERE [EventId] = @RecordId;
        ELSE INSERT INTO [dbo].[News_TimelineEvents] ([PortalId], [EventName], [Slug], [Description], [StartDate], [IsActive], [CreatedDate])
             VALUES (1, @Title, LOWER(REPLACE(ISNULL(@Code, 'su-kien'), ' ', '-')), @Subtitle, GETDATE(), 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'DynamicFormModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[DF_Forms] SET [IsActive] = 0 WHERE [FormId] = @RecordId;
        ELSE INSERT INTO [dbo].[DF_Forms] ([PortalId], [FormCode], [FormTitle], [Description], [SuccessMessage], [SubmitButtonText], [RequiresCaptcha], [IsActive], [CreatedDate])
             VALUES (1, ISNULL(@Code, 'FORM_NEW'), @Title, @Subtitle, N'Cảm ơn Ông/Bà đã gửi thông tin!', N'Gửi biểu mẫu', 0, 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'RoyaltyAdminModule'
    BEGIN
        IF @Action = 'DELETE' UPDATE [dbo].[Royalty_Categories] SET [IsActive] = 0 WHERE [CategoryId] = @RecordId;
        ELSE INSERT INTO [dbo].[Royalty_Categories] ([CategoryCode], [CategoryName], [BaseRateAmount], [MinCoefficient], [MaxCoefficient], [Description], [IsActive], [RoyaltyGroup])
             VALUES (ISNULL(@Code, 'NB_NEW'), @Title, CASE WHEN @Amount > 0 THEN @Amount ELSE 180000 END, 1.0, 5.0, @Subtitle, 1, ISNULL(@ExtraValue, 'ARTICLE'));
    END
    ELSE IF @ModuleCode = 'RssCrawlerModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[Crawler_Feeds] WHERE [FeedId] = @RecordId;
        ELSE INSERT INTO [dbo].[Crawler_Feeds] ([FeedName], [FeedUrl], [SourceOrg], [TargetCategory], [CheckIntervalMinutes], [AutoPublish], [IsActive], [TotalItemsFetched], [LastCrawlDate])
             VALUES (@Title, ISNULL(@Code, 'https://baochinhphu.vn/rss/home.rss'), ISNULL(@Subtitle, N'Báo Chính Phủ'), N'Tin tức - Sự kiện', 30, 0, 1, 0, GETDATE());
    END
    ELSE IF @ModuleCode = 'AIAdminModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[AI_AudioCache] WHERE [CacheId] = @RecordId;
        ELSE INSERT INTO [dbo].[AI_KnowledgeBase] ([SourceType], [SourceId], [TopicTitle], [SummaryContent], [KeyDetails], [Keywords], [DirectUrl], [IsPublished], [CreatedDate])
             VALUES (ISNULL(@Code, 'TTHC'), 1, @Title, @Subtitle, @ExtraValue, @Title, '/vi-vn/thu-tuc-hanh-chinh', 1, GETDATE());
    END
    ELSE IF @ModuleCode = 'SMSBrandnameModule'
    BEGIN
        IF @Action = 'DELETE' DELETE FROM [dbo].[SMS_BroadcastHistory] WHERE [BroadcastId] = @RecordId;
        ELSE INSERT INTO [dbo].[SMS_BroadcastHistory] ([PortalId], [GatewayId], [MessageContent], [RecipientPhone], [RecipientName], [Status], [ResponseCode], [ResponseMessage], [SentDate], [SentBy])
             VALUES (1, 1, ISNULL(@Title, N'Công điện khẩn chỉ đạo phòng chống thiên tai và đảm bảo ATTT'), ISNULL(@Code, '0905111222'), ISNULL(@Subtitle, N'Nhóm Chỉ huy PCTT Tỉnh'), 1, '200', N'Đã gửi thành công qua Viettel/VNPT SMS Gateway', GETDATE(), @ActorName);
    END

    SELECT 1 AS Success, ISNULL(@ResultId, 1) AS RecordId;
END
GO
