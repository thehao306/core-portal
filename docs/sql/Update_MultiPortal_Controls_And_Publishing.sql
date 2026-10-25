/* =========================================================================================
   SCRIPT: Update_MultiPortal_Controls_And_Publishing.sql
   MỤC TIÊU:
     - Mục 5: Chuẩn hóa bảng Sys_Portals, Sys_PortalAliases và SP phân giải đa cổng (Multi-Portal Context).
     - Mục 6: Hỗ trợ truy vấn dữ liệu Control áp dụng cho 1 hoặc nhiều Portal (p_FrontEnd_GetNews_MultiPortal).
     - Mục 7: Bảng ánh xạ xuất bản tin bài & nội dung đa cổng (News_News_Portals, Sys_Content_Portals)
              cùng SP lưu/truy vấn xuất bản liên thông 1 hoặc nhiều Portal.
   NGÀY CẬP NHẬT: 25/10/2026
   ========================================================================================= */

SET NOCOUNT ON;

--------------------------------------------------------------------------------------------
-- 1. CẬP NHẬT DỮ LIỆU ĐA CỔNG TRONG dbo.Sys_Portals (3 PORTAL HOẠT ĐỘNG)
--------------------------------------------------------------------------------------------
UPDATE dbo.Sys_Portals
SET PortalCode = 'DEFAULT',
    PortalName = N'Portal T - Cổng Thông Tin Điện Tử Trung Tâm',
    FooterText = N'Cổng Thông Tin Điện Tử Trung Tâm - Hệ thống lõi Portal T',
    IsActive = 1
WHERE PortalId = 0;

SET IDENTITY_INSERT dbo.Sys_Portals ON;

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_Portals WHERE PortalId = 1)
BEGIN
    INSERT INTO dbo.Sys_Portals
        (PortalId, PortalCode, PortalName, DefaultLanguage, DefaultSkin, DefaultContainer, HomeDirectory, LogoFile, FaviconFile, FooterText, IsActive, CreatedDate)
    VALUES
        (1, 'PORTAL_SKHCN', N'Cổng Thành Viên Sở Khoa Học và Công Nghệ', 'vi-VN', 'HomeLayout', 'DefaultBox', '/Portals/1/', '/Uploads/Logos/logo-skhcn.png', '/favicon.ico', N'Bản quyền thuộc Sở Khoa học và Công nghệ', 1, GETDATE());
END
ELSE
BEGIN
    UPDATE dbo.Sys_Portals
    SET PortalCode = 'PORTAL_SKHCN',
        PortalName = N'Cổng Thành Viên Sở Khoa Học và Công Nghệ',
        IsActive = 1
    WHERE PortalId = 1;
END

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_Portals WHERE PortalId = 2)
BEGIN
    INSERT INTO dbo.Sys_Portals
        (PortalId, PortalCode, PortalName, DefaultLanguage, DefaultSkin, DefaultContainer, HomeDirectory, LogoFile, FaviconFile, FooterText, IsActive, CreatedDate)
    VALUES
        (2, 'PORTAL_PHUONG_TT', N'Cổng Thành Viên UBND Phường Trung Tâm', 'vi-VN', 'HomeLayout', 'DefaultBox', '/Portals/2/', '/Uploads/Logos/logo-phuong.png', '/favicon.ico', N'Bản quyền thuộc UBND Phường Trung Tâm', 1, GETDATE());
END
ELSE
BEGIN
    UPDATE dbo.Sys_Portals
    SET PortalCode = 'PORTAL_PHUONG_TT',
        PortalName = N'Cổng Thành Viên UBND Phường Trung Tâm',
        IsActive = 1
    WHERE PortalId = 2;
END

SET IDENTITY_INSERT dbo.Sys_Portals OFF;

--------------------------------------------------------------------------------------------
-- 2. CẬP NHẬT BẢNG ĐỊNH DANH DOMAIN/ALIAS dbo.Sys_PortalAliases
--------------------------------------------------------------------------------------------
-- Portal 0: portal.tdt.vn (Primary), localhost:8088 (Secondary)
UPDATE dbo.Sys_PortalAliases SET IsPrimary = 0 WHERE PortalId = 0 AND HttpAlias <> 'portal.tdt.vn';

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'portal.tdt.vn')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (0, 'portal.tdt.vn', 1, 0, GETDATE());
END
ELSE
BEGIN
    UPDATE dbo.Sys_PortalAliases SET PortalId = 0, IsPrimary = 1 WHERE HttpAlias = 'portal.tdt.vn';
END

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'localhost:8088')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (0, 'localhost:8088', 0, 0, GETDATE());
END

-- Portal 1: skhcn.portal.tdt.vn (Primary), localhost:8088/portal-skhcn (Secondary)
IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'skhcn.portal.tdt.vn')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (1, 'skhcn.portal.tdt.vn', 1, 0, GETDATE());
END
ELSE
BEGIN
    UPDATE dbo.Sys_PortalAliases SET PortalId = 1, IsPrimary = 1 WHERE HttpAlias = 'skhcn.portal.tdt.vn';
END

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'localhost:8088/portal-skhcn')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (1, 'localhost:8088/portal-skhcn', 0, 0, GETDATE());
END

-- Portal 2: phuongtrungtam.portal.tdt.vn (Primary), localhost:8088/portal-phuong (Secondary)
IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'phuongtrungtam.portal.tdt.vn')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (2, 'phuongtrungtam.portal.tdt.vn', 1, 0, GETDATE());
END
ELSE
BEGIN
    UPDATE dbo.Sys_PortalAliases SET PortalId = 2, IsPrimary = 1 WHERE HttpAlias = 'phuongtrungtam.portal.tdt.vn';
END

IF NOT EXISTS (SELECT 1 FROM dbo.Sys_PortalAliases WHERE HttpAlias = 'localhost:8088/portal-phuong')
BEGIN
    INSERT INTO dbo.Sys_PortalAliases (PortalId, HttpAlias, IsPrimary, ForceHttps, CreatedDate)
    VALUES (2, 'localhost:8088/portal-phuong', 0, 0, GETDATE());
END
GO

--------------------------------------------------------------------------------------------
-- 3. STORED PROCEDURES PHÂN GIẢI PORTAL THEO ALIAS VÀ LẤY DANH SÁCH PORTAL HOẠT ĐỘNG
--------------------------------------------------------------------------------------------
IF OBJECT_ID('dbo.p_Sys_Portal_ResolveByAlias', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_Sys_Portal_ResolveByAlias;
GO

CREATE PROCEDURE dbo.p_Sys_Portal_ResolveByAlias
    @HttpAlias NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedAlias VARCHAR(250) = LOWER(LTRIM(RTRIM(ISNULL(@HttpAlias, ''))));

    SELECT TOP 1
        p.PortalId,
        p.PortalCode,
        p.PortalName,
        p.DefaultLanguage,
        p.DefaultSkin,
        p.DefaultContainer,
        p.HomeDirectory,
        p.LogoFile,
        p.FaviconFile,
        p.FooterText,
        p.IsActive,
        a.HttpAlias AS MatchedAlias,
        ISNULL((SELECT TOP 1 pa.HttpAlias FROM dbo.Sys_PortalAliases pa WHERE pa.PortalId = p.PortalId AND pa.IsPrimary = 1 ORDER BY pa.PortalAliasId), a.HttpAlias) AS PrimaryHttpAlias
    FROM dbo.Sys_PortalAliases a WITH (NOLOCK)
    INNER JOIN dbo.Sys_Portals p WITH (NOLOCK) ON a.PortalId = p.PortalId
    WHERE p.IsActive = 1
      AND LOWER(a.HttpAlias) = @NormalizedAlias
    ORDER BY a.IsPrimary DESC, a.PortalAliasId ASC;
END
GO

IF OBJECT_ID('dbo.p_Sys_Portal_GetAllActive', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_Sys_Portal_GetAllActive;
GO

CREATE PROCEDURE dbo.p_Sys_Portal_GetAllActive
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PortalId,
        p.PortalCode,
        p.PortalName,
        p.DefaultLanguage,
        p.DefaultSkin,
        p.DefaultContainer,
        p.HomeDirectory,
        p.LogoFile,
        p.FaviconFile,
        p.FooterText,
        p.IsActive,
        ISNULL((SELECT TOP 1 pa.HttpAlias FROM dbo.Sys_PortalAliases pa WITH (NOLOCK) WHERE pa.PortalId = p.PortalId AND pa.IsPrimary = 1 ORDER BY pa.PortalAliasId), 'portal.tdt.vn') AS PrimaryHttpAlias
    FROM dbo.Sys_Portals p WITH (NOLOCK)
    WHERE p.IsActive = 1
    ORDER BY p.PortalId ASC;
END
GO

--------------------------------------------------------------------------------------------
-- 4. TẠO BẢNG ÁNH XẠ ĐA PORTAL CHO TIN BÀI (dbo.News_News_Portals)
--    VÀ BẢNG ÁNH XẠ ĐA PORTAL TỔNG QUÁT (dbo.Sys_Content_Portals)
--------------------------------------------------------------------------------------------
IF OBJECT_ID('dbo.News_News_Portals', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.News_News_Portals
    (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        NewsId BIGINT NOT NULL,
        PortalId INT NOT NULL,
        TargetCatId INT NULL,
        ApprovalStatus INT NOT NULL DEFAULT 1,
        IsPrimaryPortal BIT NOT NULL DEFAULT 0,
        IsFeatured BIT NOT NULL DEFAULT 0,
        PublishedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_News_News_Portals UNIQUE (NewsId, PortalId)
    );

    CREATE NONCLUSTERED INDEX IX_News_News_Portals_PortalId_Approval
        ON dbo.News_News_Portals (PortalId, ApprovalStatus, PublishedDate DESC)
        INCLUDE (NewsId, TargetCatId, IsPrimaryPortal, IsFeatured);
END
GO

IF OBJECT_ID('dbo.Sys_Content_Portals', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sys_Content_Portals
    (
        MappingId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ContentType NVARCHAR(50) NOT NULL,
        ContentId BIGINT NOT NULL,
        PortalId INT NOT NULL,
        TargetCatId INT NULL,
        ApprovalStatus INT NOT NULL DEFAULT 1,
        IsPrimaryPortal BIT NOT NULL DEFAULT 0,
        PublishedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Sys_Content_Portals UNIQUE (ContentType, ContentId, PortalId)
    );

    CREATE NONCLUSTERED INDEX IX_Sys_Content_Portals_Lookup
        ON dbo.Sys_Content_Portals (ContentType, PortalId, ApprovalStatus, PublishedDate DESC)
        INCLUDE (ContentId, TargetCatId, IsPrimaryPortal);
END
GO

--------------------------------------------------------------------------------------------
-- 5. SEED DỮ LIỆU ÁNH XẠ ĐA PORTAL CHO TIN BÀI VÀ NỘI DUNG LIÊN QUAN
--------------------------------------------------------------------------------------------
-- 5.1. Gán toàn bộ bài viết hiện có trong News_News vào PortalId = 0
INSERT INTO dbo.News_News_Portals (NewsId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, IsFeatured, PublishedDate, CreatedBy, CreatedDate)
SELECT
    n.ID,
    0 AS PortalId,
    TRY_CAST(n.CatID AS INT) AS TargetCatId,
    ISNULL(n.StatusType, 1) AS ApprovalStatus,
    1 AS IsPrimaryPortal,
    CASE WHEN n.Feature = 1 THEN 1 ELSE 0 END AS IsFeatured,
    ISNULL(n.ScheduleDate, ISNULL(n.CreatedDate, GETDATE())) AS PublishedDate,
    N'SystemSeed' AS CreatedBy,
    GETDATE()
FROM dbo.News_News n
WHERE ISNULL(n.IsDeleted, 0) = 0
  AND NOT EXISTS (
      SELECT 1 FROM dbo.News_News_Portals np WHERE np.NewsId = n.ID AND np.PortalId = 0
  );

INSERT INTO dbo.Sys_Content_Portals (ContentType, ContentId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, PublishedDate, CreatedBy, CreatedDate)
SELECT
    N'News' AS ContentType,
    n.ID AS ContentId,
    0 AS PortalId,
    TRY_CAST(n.CatID AS INT) AS TargetCatId,
    ISNULL(n.StatusType, 1) AS ApprovalStatus,
    1 AS IsPrimaryPortal,
    ISNULL(n.ScheduleDate, ISNULL(n.CreatedDate, GETDATE())) AS PublishedDate,
    N'SystemSeed' AS CreatedBy,
    GETDATE()
FROM dbo.News_News n
WHERE ISNULL(n.IsDeleted, 0) = 0
  AND NOT EXISTS (
      SELECT 1 FROM dbo.Sys_Content_Portals cp WHERE cp.ContentType = N'News' AND cp.ContentId = n.ID AND cp.PortalId = 0
  );

-- 5.2. Xuất bản liên thông 15 tin bài mới nhất sang cả PortalId = 1 (Sở KH&CN) và PortalId = 2 (UBND Phường Trung Tâm)
;WITH Top15News AS (
    SELECT TOP 15
        n.ID,
        TRY_CAST(n.CatID AS INT) AS TargetCatId,
        CASE WHEN n.Feature = 1 THEN 1 ELSE 0 END AS IsFeatured,
        ISNULL(n.ScheduleDate, ISNULL(n.CreatedDate, GETDATE())) AS PublishedDate
    FROM dbo.News_News n
    WHERE ISNULL(n.IsDeleted, 0) = 0
    ORDER BY n.ID DESC
)
INSERT INTO dbo.News_News_Portals (NewsId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, IsFeatured, PublishedDate, CreatedBy, CreatedDate)
SELECT
    t.ID,
    p.PortalId,
    t.TargetCatId,
    1 AS ApprovalStatus,
    0 AS IsPrimaryPortal,
    t.IsFeatured,
    t.PublishedDate,
    N'MultiPortalSeed',
    GETDATE()
FROM Top15News t
CROSS JOIN (VALUES (1), (2)) AS p(PortalId)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.News_News_Portals np WHERE np.NewsId = t.ID AND np.PortalId = p.PortalId
);

;WITH Top15News AS (
    SELECT TOP 15
        n.ID,
        TRY_CAST(n.CatID AS INT) AS TargetCatId,
        ISNULL(n.ScheduleDate, ISNULL(n.CreatedDate, GETDATE())) AS PublishedDate
    FROM dbo.News_News n
    WHERE ISNULL(n.IsDeleted, 0) = 0
    ORDER BY n.ID DESC
)
INSERT INTO dbo.Sys_Content_Portals (ContentType, ContentId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, PublishedDate, CreatedBy, CreatedDate)
SELECT
    N'News',
    t.ID,
    p.PortalId,
    t.TargetCatId,
    1 AS ApprovalStatus,
    0 AS IsPrimaryPortal,
    t.PublishedDate,
    N'MultiPortalSeed',
    GETDATE()
FROM Top15News t
CROSS JOIN (VALUES (1), (2)) AS p(PortalId)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Sys_Content_Portals cp WHERE cp.ContentType = N'News' AND cp.ContentId = t.ID AND cp.PortalId = p.PortalId
);

-- 5.3. Seed dữ liệu mẫu cho Notification, Document, Banner, Event trên PortalId = 0, 1, 2
;WITH SampleContents AS (
    SELECT N'Notification' AS ContentType, CAST(101 AS BIGINT) AS ContentId, 0 AS PortalId, 1 AS IsPrimary UNION ALL
    SELECT N'Notification', 101, 1, 0 UNION ALL
    SELECT N'Notification', 101, 2, 0 UNION ALL
    SELECT N'Notification', 102, 0, 1 UNION ALL
    SELECT N'Notification', 102, 1, 0 UNION ALL
    SELECT N'Document', 201, 0, 1 UNION ALL
    SELECT N'Document', 201, 1, 0 UNION ALL
    SELECT N'Document', 201, 2, 0 UNION ALL
    SELECT N'Banner', 301, 0, 1 UNION ALL
    SELECT N'Banner', 301, 1, 0 UNION ALL
    SELECT N'Banner', 301, 2, 0 UNION ALL
    SELECT N'Event', 401, 0, 1 UNION ALL
    SELECT N'Event', 401, 1, 0 UNION ALL
    SELECT N'Event', 401, 2, 0
)
INSERT INTO dbo.Sys_Content_Portals (ContentType, ContentId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, PublishedDate, CreatedBy, CreatedDate)
SELECT
    s.ContentType,
    s.ContentId,
    s.PortalId,
    NULL,
    1,
    s.IsPrimary,
    GETDATE(),
    N'SystemSeed',
    GETDATE()
FROM SampleContents s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Sys_Content_Portals cp
    WHERE cp.ContentType = s.ContentType AND cp.ContentId = s.ContentId AND cp.PortalId = s.PortalId
);
GO

--------------------------------------------------------------------------------------------
-- 6. STORED PROCEDURES LƯU & TRUY VẤN ÁNH XẠ ĐA PORTAL CHO TIN BÀI / NỘI DUNG
--------------------------------------------------------------------------------------------
IF OBJECT_ID('dbo.p_Sys_Content_SaveMultiPortal', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_Sys_Content_SaveMultiPortal;
GO

CREATE PROCEDURE dbo.p_Sys_Content_SaveMultiPortal
    @ContentType NVARCHAR(50),
    @ContentId BIGINT,
    @PortalIds NVARCHAR(500),
    @TargetCatId INT = NULL,
    @ApprovalStatus INT = 1,
    @UpdatedBy NVARCHAR(100) = N'System'
AS
BEGIN
    SET NOCOUNT ON;

    IF @ContentId IS NULL OR @ContentId <= 0
    BEGIN
        SELECT 0 AS Result, N'ContentId không hợp lệ' AS Message;
        RETURN;
    END

    SET @ContentType = ISNULL(NULLIF(LTRIM(RTRIM(@ContentType)), N''), N'News');
    SET @PortalIds = ISNULL( NULLIF(LTRIM(RTRIM(@PortalIds)), N''), N'0' );

    -- Tách danh sách PortalId hợp lệ từ chuỗi CSV (tương thích SQL Server 2012+)
    DECLARE @SelectedPortals TABLE (PortalId INT PRIMARY KEY, RowOrd INT IDENTITY(1,1));

    DECLARE @Xml XML = CAST('<r><v>' + REPLACE(@PortalIds, ',', '</v><v>') + '</v></r>' AS XML);

    INSERT INTO @SelectedPortals (PortalId)
    SELECT DISTINCT p.PortalId
    FROM (
        SELECT TRY_CAST(LTRIM(RTRIM(T.c.value('.', 'NVARCHAR(50)'))) AS INT) AS PortalId
        FROM @Xml.nodes('/r/v') T(c)
    ) parsed
    INNER JOIN dbo.Sys_Portals p ON parsed.PortalId = p.PortalId
    WHERE parsed.PortalId IS NOT NULL AND p.IsActive = 1;

    -- Mặc định gán vào Portal 0 nếu chuỗi rỗng hoặc không khớp
    IF NOT EXISTS (SELECT 1 FROM @SelectedPortals)
    BEGIN
        INSERT INTO @SelectedPortals (PortalId) VALUES (0);
    END

    DECLARE @PrimaryPortalId INT = (SELECT TOP 1 PortalId FROM @SelectedPortals ORDER BY RowOrd ASC);

    -- 1. Đồng bộ bảng tổng quát dbo.Sys_Content_Portals
    DELETE cp
    FROM dbo.Sys_Content_Portals cp
    WHERE cp.ContentType = @ContentType
      AND cp.ContentId = @ContentId
      AND NOT EXISTS (SELECT 1 FROM @SelectedPortals sp WHERE sp.PortalId = cp.PortalId);

    UPDATE cp
    SET cp.TargetCatId = COALESCE(@TargetCatId, cp.TargetCatId),
        cp.ApprovalStatus = @ApprovalStatus,
        cp.IsPrimaryPortal = CASE WHEN cp.PortalId = @PrimaryPortalId THEN 1 ELSE 0 END,
        cp.PublishedDate = GETDATE(),
        cp.CreatedBy = @UpdatedBy
    FROM dbo.Sys_Content_Portals cp
    INNER JOIN @SelectedPortals sp ON cp.PortalId = sp.PortalId
    WHERE cp.ContentType = @ContentType
      AND cp.ContentId = @ContentId;

    INSERT INTO dbo.Sys_Content_Portals
        (ContentType, ContentId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, PublishedDate, CreatedBy, CreatedDate)
    SELECT
        @ContentType,
        @ContentId,
        sp.PortalId,
        @TargetCatId,
        @ApprovalStatus,
        CASE WHEN sp.PortalId = @PrimaryPortalId THEN 1 ELSE 0 END,
        GETDATE(),
        @UpdatedBy,
        GETDATE()
    FROM @SelectedPortals sp
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Sys_Content_Portals cp
        WHERE cp.ContentType = @ContentType AND cp.ContentId = @ContentId AND cp.PortalId = sp.PortalId
    );

    -- 2. Nếu là News -> Đồng bộ sang dbo.News_News_Portals
    IF @ContentType = N'News'
    BEGIN
        DELETE np
        FROM dbo.News_News_Portals np
        WHERE np.NewsId = @ContentId
          AND NOT EXISTS (SELECT 1 FROM @SelectedPortals sp WHERE sp.PortalId = np.PortalId);

        UPDATE np
        SET np.TargetCatId = COALESCE(@TargetCatId, np.TargetCatId),
            np.ApprovalStatus = @ApprovalStatus,
            np.IsPrimaryPortal = CASE WHEN np.PortalId = @PrimaryPortalId THEN 1 ELSE 0 END,
            np.PublishedDate = GETDATE(),
            np.CreatedBy = @UpdatedBy
        FROM dbo.News_News_Portals np
        INNER JOIN @SelectedPortals sp ON np.PortalId = sp.PortalId
        WHERE np.NewsId = @ContentId;

        INSERT INTO dbo.News_News_Portals
            (NewsId, PortalId, TargetCatId, ApprovalStatus, IsPrimaryPortal, IsFeatured, PublishedDate, CreatedBy, CreatedDate)
        SELECT
            @ContentId,
            sp.PortalId,
            @TargetCatId,
            @ApprovalStatus,
            CASE WHEN sp.PortalId = @PrimaryPortalId THEN 1 ELSE 0 END,
            0,
            GETDATE(),
            @UpdatedBy,
            GETDATE()
        FROM @SelectedPortals sp
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.News_News_Portals np
            WHERE np.NewsId = @ContentId AND np.PortalId = sp.PortalId
        );
    END

    SELECT
        (SELECT COUNT(*) FROM @SelectedPortals) AS TotalMappedPortals,
        1 AS Result,
        N'Lưu cấu hình xuất bản đa cổng thành công!' AS Message;
END
GO

IF OBJECT_ID('dbo.p_Sys_Content_GetPortals', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_Sys_Content_GetPortals;
GO

CREATE PROCEDURE dbo.p_Sys_Content_GetPortals
    @ContentType NVARCHAR(50) = N'News',
    @ContentId BIGINT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SET @ContentType = ISNULL(NULLIF(LTRIM(RTRIM(@ContentType)), N''), N'News');

    SELECT
        p.PortalId,
        p.PortalCode,
        p.PortalName,
        p.DefaultLanguage,
        p.HomeDirectory,
        ISNULL((SELECT TOP 1 pa.HttpAlias FROM dbo.Sys_PortalAliases pa WITH (NOLOCK) WHERE pa.PortalId = p.PortalId AND pa.IsPrimary = 1 ORDER BY pa.PortalAliasId), 'portal.tdt.vn') AS PrimaryHttpAlias,
        CAST(CASE
            WHEN cp.MappingId IS NOT NULL THEN 1
            WHEN @ContentId <= 0 AND p.PortalId = 0 THEN 1
            ELSE 0
        END AS BIT) AS IsSelected,
        ISNULL(cp.ApprovalStatus, 1) AS ApprovalStatus,
        cp.TargetCatId,
        ISNULL(cp.IsPrimaryPortal, CASE WHEN p.PortalId = 0 THEN 1 ELSE 0 END) AS IsPrimaryPortal,
        cp.PublishedDate
    FROM dbo.Sys_Portals p WITH (NOLOCK)
    LEFT JOIN dbo.Sys_Content_Portals cp WITH (NOLOCK)
        ON cp.PortalId = p.PortalId
       AND cp.ContentType = @ContentType
       AND cp.ContentId = @ContentId
    WHERE p.IsActive = 1
    ORDER BY p.PortalId ASC;
END
GO

--------------------------------------------------------------------------------------------
-- 7. STORED PROCEDURE LẤY TIN BÀI ĐA PORTAL CHO CÁC CONTROL FRONTEND
--    @PortalScopeMode: 0 = CurrentPortal, 1 = SelectedPortals (@TargetPortalIds), 2 = AllPortals
--------------------------------------------------------------------------------------------
IF OBJECT_ID('dbo.p_FrontEnd_GetNews_MultiPortal', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_FrontEnd_GetNews_MultiPortal;
GO

CREATE PROCEDURE dbo.p_FrontEnd_GetNews_MultiPortal
    @PortalScopeMode INT = 0,
    @CurrentPortalId INT = 0,
    @TargetPortalIds NVARCHAR(500) = NULL,
    @CatId INT = 0,
    @Top INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top <= 0 SET @Top = 10;
    IF @Top > 100 SET @Top = 100;

    DECLARE @FilterPortals TABLE (PortalId INT PRIMARY KEY);

    IF @PortalScopeMode = 2 -- Tất cả các Portal đang hoạt động
    BEGIN
        INSERT INTO @FilterPortals (PortalId)
        SELECT PortalId FROM dbo.Sys_Portals WITH (NOLOCK) WHERE IsActive = 1;
    END
    ELSE IF @PortalScopeMode = 1 AND ISNULL(LTRIM(RTRIM(@TargetPortalIds)), N'') <> N'' -- Các Portal được chọn
    BEGIN
        DECLARE @Xml XML = CAST('<r><v>' + REPLACE(@TargetPortalIds, ',', '</v><v>') + '</v></r>' AS XML);
        INSERT INTO @FilterPortals (PortalId)
        SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(T.c.value('.', 'NVARCHAR(50)'))) AS INT)
        FROM @Xml.nodes('/r/v') T(c)
        WHERE TRY_CAST(LTRIM(RTRIM(T.c.value('.', 'NVARCHAR(50)'))) AS INT) IS NOT NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM @FilterPortals)
    BEGIN
        INSERT INTO @FilterPortals (PortalId) VALUES (ISNULL(@CurrentPortalId, 0));
    END

    ;WITH MatchedNews AS (
        SELECT
            n.ID,
            n.CatID,
            n.Headline,
            n.Description,
            n.ImageUrl,
            n.CreatedDate,
            n.ScheduleDate,
            n.TotalView,
            n.Feature,
            n.LanguageKey,
            MIN(np.PortalId) AS MatchedPortalId,
            MAX(np.PublishedDate) AS PortalPublishedDate
        FROM dbo.News_News n WITH (NOLOCK)
        INNER JOIN dbo.News_News_Portals np WITH (NOLOCK) ON n.ID = np.NewsId
        INNER JOIN @FilterPortals fp ON np.PortalId = fp.PortalId
        WHERE ISNULL(n.IsDeleted, 0) = 0
          AND np.ApprovalStatus = 1
          AND (@CatId IS NULL OR @CatId <= 0 OR n.CatID = CAST(@CatId AS NVARCHAR(50)) OR np.TargetCatId = @CatId)
        GROUP BY
            n.ID, n.CatID, n.Headline, n.Description, n.ImageUrl,
            n.CreatedDate, n.ScheduleDate, n.TotalView, n.Feature, n.LanguageKey
    )
    SELECT TOP (@Top)
        m.ID,
        m.CatID,
        m.Headline,
        m.Description,
        m.ImageUrl,
        m.CreatedDate,
        m.ScheduleDate,
        m.TotalView,
        m.Feature,
        m.LanguageKey,
        m.MatchedPortalId AS PortalId,
        p.PortalCode,
        p.PortalName
    FROM MatchedNews m
    LEFT JOIN dbo.Sys_Portals p WITH (NOLOCK) ON m.MatchedPortalId = p.PortalId
    ORDER BY m.PortalPublishedDate DESC, m.ID DESC;
END
GO
