-- =====================================================================================================================
-- SCRIPT: Update_MultiCategory_MultiGenre_MultiPortal_News.sql
-- MỤC TIÊU:
--   1. Hỗ trợ 1 bài viết thuộc NHIỀU CHUYÊN MỤC (dbo.News_News_Categories) và NHIỀU THỂ LOẠI (dbo.News_News_TheLoais)
--   2. Hỗ trợ xuất bản 1 bài viết lên 1 hoặc NHIỀU PORTAL (dbo.News_News_Portals & dbo.Sys_Content_Portals)
--   3. Cập nhật News_NewsByID, News_NewsByCat, News_News_GetAllByCatIDRelates
--      và tạo SP dbo.p_News_SaveMultiMeta tương thích mọi cấu hình QUOTED_IDENTIFIER.
-- =====================================================================================================================

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

-- 1. Bảng ánh xạ N-N: Tin bài - Nhiều Chuyên mục (dbo.News_News_Categories)
IF OBJECT_ID('dbo.News_News_Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.News_News_Categories (
        NewsId INT NOT NULL,
        CatID NVARCHAR(150) NOT NULL,
        IsPrimary BIT NOT NULL DEFAULT(0),
        SortOrder INT NOT NULL DEFAULT(0),
        CreatedDate DATETIME NOT NULL DEFAULT(GETDATE()),
        CONSTRAINT PK_News_News_Categories PRIMARY KEY (NewsId, CatID)
    );
    CREATE INDEX IX_News_News_Categories_CatID ON dbo.News_News_Categories(CatID, NewsId);
END
GO

-- Backfill chuyên mục chính từ bảng News_News
INSERT INTO dbo.News_News_Categories (NewsId, CatID, IsPrimary, SortOrder, CreatedDate)
SELECT nn.ID, LTRIM(RTRIM(nn.CatID)), 1, 0, ISNULL(nn.CreatedDate, GETDATE())
FROM dbo.News_News nn WITH (NOLOCK)
WHERE nn.CatID IS NOT NULL AND LTRIM(RTRIM(nn.CatID)) <> ''
  AND NOT EXISTS (
      SELECT 1 FROM dbo.News_News_Categories nnc
      WHERE nnc.NewsId = nn.ID AND nnc.CatID = LTRIM(RTRIM(nn.CatID))
  );
GO

-- 2. Bảng ánh xạ N-N: Tin bài - Nhiều Thể loại (dbo.News_News_TheLoais)
IF OBJECT_ID('dbo.News_News_TheLoais', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.News_News_TheLoais (
        NewsId INT NOT NULL,
        TheLoai_ID VARCHAR(50) NOT NULL,
        IsPrimary BIT NOT NULL DEFAULT(0),
        SortOrder INT NOT NULL DEFAULT(0),
        CreatedDate DATETIME NOT NULL DEFAULT(GETDATE()),
        CONSTRAINT PK_News_News_TheLoais PRIMARY KEY (NewsId, TheLoai_ID)
    );
    CREATE INDEX IX_News_News_TheLoais_TheLoaiID ON dbo.News_News_TheLoais(TheLoai_ID, NewsId);
END
GO

-- Backfill thể loại chính từ bảng News_News
INSERT INTO dbo.News_News_TheLoais (NewsId, TheLoai_ID, IsPrimary, SortOrder, CreatedDate)
SELECT nn.ID, LTRIM(RTRIM(nn.TheLoai_ID)), 1, 0, ISNULL(nn.CreatedDate, GETDATE())
FROM dbo.News_News nn WITH (NOLOCK)
WHERE nn.TheLoai_ID IS NOT NULL AND LTRIM(RTRIM(nn.TheLoai_ID)) <> ''
  AND NOT EXISTS (
      SELECT 1 FROM dbo.News_News_TheLoais nnt
      WHERE nnt.NewsId = nn.ID AND nnt.TheLoai_ID = LTRIM(RTRIM(nn.TheLoai_ID))
  );
GO

-- 3. Backfill ánh xạ Portal mặc định (PortalId = 0) cho toàn bộ bài viết chưa có trong News_News_Portals
IF OBJECT_ID('dbo.News_News_Portals', 'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.News_News_Portals (NewsId, PortalId, IsPrimaryPortal, ApprovalStatus, PublishedDate, CreatedBy)
    SELECT nn.ID, 0, 1, 1, ISNULL(nn.ScheduleDate, GETDATE()), N'system'
    FROM dbo.News_News nn WITH (NOLOCK)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.News_News_Portals nnp WHERE nnp.NewsId = nn.ID
    );
END
GO

-- 4. Stored Procedure dbo.p_News_SaveMultiMeta: Lưu đồng bộ Đa Chuyên mục + Đa Thể loại + Đa Portal cho 1 bài viết
IF OBJECT_ID('dbo.p_News_SaveMultiMeta', 'P') IS NOT NULL
    DROP PROCEDURE dbo.p_News_SaveMultiMeta;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE PROCEDURE dbo.p_News_SaveMultiMeta
    @NewsId INT,
    @CatIdsCsv NVARCHAR(MAX) = NULL,
    @TheLoaiIdsCsv NVARCHAR(MAX) = NULL,
    @PortalIdsCsv NVARCHAR(MAX) = NULL,
    @ScopeMode INT = 1,
    @UpdatedBy NVARCHAR(100) = N'admin'
AS
BEGIN
    SET NOCOUNT ON;
    IF @NewsId IS NULL OR @NewsId <= 0 RETURN;

    DECLARE @pos INT;
    DECLARE @item NVARCHAR(250);
    DECLARE @workCsv NVARCHAR(MAX);

    -- 4.1. Xử lý Đa Chuyên mục (@CatIdsCsv)
    IF @CatIdsCsv IS NOT NULL AND LEN(LTRIM(RTRIM(@CatIdsCsv))) > 0
    BEGIN
        DECLARE @tblCat TABLE (RowNum INT IDENTITY(1,1), CatID NVARCHAR(150));
        SET @workCsv = REPLACE(@CatIdsCsv, ';', ',') + ',';
        WHILE CHARINDEX(',', @workCsv) > 0
        BEGIN
            SET @pos = CHARINDEX(',', @workCsv);
            SET @item = LTRIM(RTRIM(SUBSTRING(@workCsv, 1, @pos - 1)));
            SET @workCsv = SUBSTRING(@workCsv, @pos + 1, LEN(@workCsv));
            IF LEN(@item) > 0 AND NOT EXISTS (SELECT 1 FROM @tblCat WHERE CatID = @item)
            BEGIN
                INSERT INTO @tblCat (CatID) VALUES (@item);
            END
        END

        IF EXISTS (SELECT 1 FROM @tblCat)
        BEGIN
            DECLARE @PrimaryCatID NVARCHAR(150);
            SELECT TOP 1 @PrimaryCatID = CatID FROM @tblCat ORDER BY RowNum ASC;

            UPDATE dbo.News_News SET CatID = @PrimaryCatID WHERE ID = @NewsId;

            DELETE FROM dbo.News_News_Categories WHERE NewsId = @NewsId;

            INSERT INTO dbo.News_News_Categories (NewsId, CatID, IsPrimary, SortOrder, CreatedDate)
            SELECT @NewsId, CatID, CASE WHEN RowNum = 1 THEN 1 ELSE 0 END, RowNum - 1, GETDATE()
            FROM @tblCat;
        END
    END

    -- 4.2. Xử lý Đa Thể loại (@TheLoaiIdsCsv)
    IF @TheLoaiIdsCsv IS NOT NULL AND LEN(LTRIM(RTRIM(@TheLoaiIdsCsv))) > 0
    BEGIN
        DECLARE @tblTl TABLE (RowNum INT IDENTITY(1,1), TheLoai_ID VARCHAR(50));
        SET @workCsv = REPLACE(@TheLoaiIdsCsv, ';', ',') + ',';
        WHILE CHARINDEX(',', @workCsv) > 0
        BEGIN
            SET @pos = CHARINDEX(',', @workCsv);
            SET @item = LTRIM(RTRIM(SUBSTRING(@workCsv, 1, @pos - 1)));
            SET @workCsv = SUBSTRING(@workCsv, @pos + 1, LEN(@workCsv));
            IF LEN(@item) > 0 AND NOT EXISTS (SELECT 1 FROM @tblTl WHERE TheLoai_ID = @item)
            BEGIN
                INSERT INTO @tblTl (TheLoai_ID) VALUES (LEFT(@item, 50));
            END
        END

        IF EXISTS (SELECT 1 FROM @tblTl)
        BEGIN
            DECLARE @PrimaryTheLoaiID VARCHAR(50);
            SELECT TOP 1 @PrimaryTheLoaiID = TheLoai_ID FROM @tblTl ORDER BY RowNum ASC;

            UPDATE dbo.News_News SET TheLoai_ID = @PrimaryTheLoaiID WHERE ID = @NewsId;

            DELETE FROM dbo.News_News_TheLoais WHERE NewsId = @NewsId;

            INSERT INTO dbo.News_News_TheLoais (NewsId, TheLoai_ID, IsPrimary, SortOrder, CreatedDate)
            SELECT @NewsId, TheLoai_ID, CASE WHEN RowNum = 1 THEN 1 ELSE 0 END, RowNum - 1, GETDATE()
            FROM @tblTl;
        END
    END

    -- 4.3. Xử lý Đa Portal (@PortalIdsCsv & @ScopeMode)
    IF @ScopeMode = 2 AND OBJECT_ID('dbo.Sys_Portals', 'U') IS NOT NULL
    BEGIN
        SELECT @PortalIdsCsv = STUFF((
            SELECT ',' + CAST(PortalId AS VARCHAR(10))
            FROM dbo.Sys_Portals
            WHERE IsActive = 1
            ORDER BY PortalId
            FOR XML PATH('')
        ), 1, 1, '');
    END

    IF @PortalIdsCsv IS NOT NULL AND LEN(LTRIM(RTRIM(@PortalIdsCsv))) > 0
    BEGIN
        DECLARE @tblPortals TABLE (RowNum INT IDENTITY(1,1), PortalId INT);
        SET @workCsv = REPLACE(@PortalIdsCsv, ';', ',') + ',';
        WHILE CHARINDEX(',', @workCsv) > 0
        BEGIN
            SET @pos = CHARINDEX(',', @workCsv);
            SET @item = LTRIM(RTRIM(SUBSTRING(@workCsv, 1, @pos - 1)));
            SET @workCsv = SUBSTRING(@workCsv, @pos + 1, LEN(@workCsv));
            IF LEN(@item) > 0 AND ISNUMERIC(@item) = 1
            BEGIN
                DECLARE @pid INT = CAST(@item AS INT);
                IF NOT EXISTS (SELECT 1 FROM @tblPortals WHERE PortalId = @pid)
                    INSERT INTO @tblPortals (PortalId) VALUES (@pid);
            END
        END

        IF EXISTS (SELECT 1 FROM @tblPortals)
        BEGIN
            IF OBJECT_ID('dbo.News_News_Portals', 'U') IS NOT NULL
            BEGIN
                DELETE FROM dbo.News_News_Portals WHERE NewsId = @NewsId;
                INSERT INTO dbo.News_News_Portals (NewsId, PortalId, IsPrimaryPortal, ApprovalStatus, PublishedDate, CreatedBy)
                SELECT @NewsId, PortalId, CASE WHEN RowNum = 1 THEN 1 ELSE 0 END, 1, GETDATE(), @UpdatedBy
                FROM @tblPortals;
            END

            IF OBJECT_ID('dbo.Sys_Content_Portals', 'U') IS NOT NULL
            BEGIN
                DELETE FROM dbo.Sys_Content_Portals WHERE ContentType = 'News' AND ContentId = @NewsId;
                INSERT INTO dbo.Sys_Content_Portals (ContentType, ContentId, PortalId, IsPrimaryPortal, ApprovalStatus, PublishedDate, CreatedBy)
                SELECT 'News', @NewsId, PortalId, CASE WHEN RowNum = 1 THEN 1 ELSE 0 END, 1, GETDATE(), @UpdatedBy
                FROM @tblPortals;
            END
        END
    END
END
GO

-- 5. Cập nhật Stored Procedure dbo.News_NewsByID trả về đầy đủ Đa Chuyên mục, Đa Thể loại và Đa Portal
IF OBJECT_ID('dbo.News_NewsByID', 'P') IS NOT NULL
    DROP PROCEDURE dbo.News_NewsByID;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE PROCEDURE [dbo].[News_NewsByID]
    @ID INT,
    @CULTURE VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT nn.[ID]
      ,nn.[CatID]
      ,CatName = ISNULL(
          STUFF((
              SELECT N', ' + nc2.CatName
              FROM dbo.News_News_Categories nnc WITH (NOLOCK)
              INNER JOIN dbo.News_Category nc2 WITH (NOLOCK) ON nnc.CatID = nc2.CatID
              WHERE nnc.NewsId = nn.ID
              ORDER BY nnc.IsPrimary DESC, nnc.SortOrder ASC
              FOR XML PATH('')
          ), 1, 2, N''),
          nc.[CatName]
      )
      ,CatIDsCsv = ISNULL(
          STUFF((
              SELECT ',' + nnc.CatID
              FROM dbo.News_News_Categories nnc WITH (NOLOCK)
              WHERE nnc.NewsId = nn.ID
              ORDER BY nnc.IsPrimary DESC, nnc.SortOrder ASC
              FOR XML PATH('')
          ), 1, 1, ''),
          nn.CatID
      )
      ,nn.[Headline]
      ,nn.[Description]
      ,ImageUrl = LEFT(
                   nn.ImageUrl,
                   CASE 
                        WHEN CHARINDEX(';FileID=', nn.ImageUrl) -1 < 0 THEN LEN(nn.ImageUrl)
                        ELSE CHARINDEX(';FileID=', nn.ImageUrl) -1
                   END
               )
      ,nn.[ImageFbUrl]
      ,nn.[Source]
      ,nn.[AllowComment]
      ,nn.[Published]
      ,nn.[CreatedDate]
      ,nn.[CreateID]
      ,nn.[ModifyDate]
      ,nn.[ModifyID]
      ,nn.[TotalView]
      ,nn.[Content]
      ,nn.[KeyWords]
      ,nn.[StartDate]
      ,nn.[EndDate]
      ,nn.[Feature]
      ,nn.[Writer]
      ,nn.[DonVi]
      ,nn.[FromOuter]
      ,nn.[PostFace]
      ,nn.[AllowShare]
      ,nn.[ImageDesc]
      ,nn.[StatusType]
      ,nn.[ScheduleDate]
      ,nn.[IsSetAlarm]
      ,nn.[UniqueKey]
      ,nn.[TheLoai_ID]
      ,TheLoai_Name = ISNULL(
          STUFF((
              SELECT N', ' + tl2.TenTheLoai
              FROM dbo.News_News_TheLoais nnt WITH (NOLOCK)
              INNER JOIN dbo.TU_TheLoaiTinBai tl2 WITH (NOLOCK) ON nnt.TheLoai_ID = tl2.KyHieu
              WHERE nnt.NewsId = nn.ID
              ORDER BY nnt.IsPrimary DESC, nnt.SortOrder ASC
              FOR XML PATH('')
          ), 1, 2, N''),
          tl.[TenTheLoai]
      )
      ,TheLoaiIDsCsv = ISNULL(
          STUFF((
              SELECT ',' + nnt.TheLoai_ID
              FROM dbo.News_News_TheLoais nnt WITH (NOLOCK)
              WHERE nnt.NewsId = nn.ID
              ORDER BY nnt.IsPrimary DESC, nnt.SortOrder ASC
              FOR XML PATH('')
          ), 1, 1, ''),
          nn.TheLoai_ID
      )
      ,PortalIDsCsv = ISNULL(
          STUFF((
              SELECT ',' + CAST(nnp.PortalId AS VARCHAR(10))
              FROM dbo.News_News_Portals nnp WITH (NOLOCK)
              WHERE nnp.NewsId = nn.ID
              ORDER BY nnp.IsPrimaryPortal DESC, nnp.PortalId ASC
              FOR XML PATH('')
          ), 1, 1, ''),
          '0'
      )
      ,PortalNames = ISNULL(
          STUFF((
              SELECT N', ' + sp.PortalName
              FROM dbo.News_News_Portals nnp WITH (NOLOCK)
              INNER JOIN dbo.Sys_Portals sp WITH (NOLOCK) ON nnp.PortalId = sp.PortalId
              WHERE nnp.NewsId = nn.ID
              ORDER BY nnp.IsPrimaryPortal DESC, nnp.PortalId ASC
              FOR XML PATH('')
          ), 1, 2, N''),
          N'Cổng TTĐT Trung tâm'
      )
      ,nn.[Infographic]
      ,nn.[ToiUuAnhDaiDien]
      ,nn.Reason
      ,nn.NewsType
      ,nn.LanguageKey
      ,nn.FileAttach
      ,ISNULL(STUFF(
           (
               SELECT DISTINCT ',' + CAST(dtdb.Tags_ID AS VARCHAR(20))
               FROM   (
                          SELECT ttn.Tags_ID,
                                 ttn.News_ID
                          FROM   TU_Tags_News AS ttn
                          WHERE  ttn.News_ID = @ID
                      ) AS dtdb
               WHERE  dtdb.News_ID = nn.ID 
                      FOR XML PATH('')
           ),
           1,
           1,
           ''
       ),'') AS Tags
      ,(
          SELECT COUNT(DanhGiaID)
          FROM News_DanhGia
          WHERE NewsID = @ID
      ) AS SoLuotDanhGia
      ,(
          SELECT SUM(DiemDanhGia)
          FROM News_DanhGia
          WHERE NewsID = @ID
      ) AS TongDiem
    FROM News_News AS nn
        LEFT JOIN News_Category AS nc ON nn.CatID = nc.CatID
        LEFT JOIN TU_TheLoaiTinBai AS tl ON nn.TheLoai_ID = tl.KyHieu
    WHERE nn.ID = @ID AND (nn.LanguageKey = @CULTURE OR @CULTURE IS NULL);
END
GO

-- 6. Cập nhật Stored Procedure dbo.News_NewsByCat hỗ trợ tìm theo Đa Chuyên mục và trả về thông tin Đa Chuyên mục + Đa Thể loại + Đa Portal
IF OBJECT_ID('dbo.News_NewsByCat', 'P') IS NOT NULL
    DROP PROCEDURE dbo.News_NewsByCat;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE PROCEDURE [dbo].[News_NewsByCat]
    @CatID NVARCHAR(250),
    @StatusType INT,
    @Title NVARCHAR(MAX),
    @StartCreatedDate DATETIME,
    @EndCreatedDate DATETIME,
    @StartPostedDate DATETIME,
    @EndPostedDate DATETIME,
    @Tags NVARCHAR(MAX),
    @Search NVARCHAR(250),
    @Order VARCHAR(3) = '0',
    @OrderDir VARCHAR(4) = 'ASC',
    @PageIndex INT = 0,
    @PageSize INT = 10,
    @LanguageKey VARCHAR(5) = NULL,
    @NewsType INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Order = ISNULL(@Order, '0');
    SET @OrderDir = UPPER(ISNULL(@OrderDir, 'ASC'));
    SET @PageIndex = ISNULL(@PageIndex, 0);
    SET @PageSize = ISNULL(@PageSize, 10);
    SET @Search = ISNULL(@Search, '');
    SET @CatID = ISNULL(@CatID, '');
    SET @Tags = ISNULL(@Tags, '');
    SET @Title = ISNULL(@Title, '');
    SET @LanguageKey = ISNULL(@LanguageKey, '');

    DECLARE @NextEndCreatedDate DATETIME = CASE WHEN @EndCreatedDate IS NOT NULL THEN DATEADD(DAY, 1, @EndCreatedDate) ELSE NULL END;
    DECLARE @NextEndPostedDate DATETIME = CASE WHEN @EndPostedDate IS NOT NULL THEN DATEADD(DAY, 1, @EndPostedDate) ELSE NULL END;

    WITH T AS (
        SELECT  
            RowIndex = ROW_NUMBER() OVER (
                ORDER BY 
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '0' THEN d.CreatedDate END ASC,
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '1' THEN d.CatID END ASC,
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '2' THEN d.Headline END ASC,
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '3' THEN d.StatusType END ASC,
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '4' THEN d.CreatedDate END ASC,
                    CASE WHEN @OrderDir = 'ASC' AND @Order = '5' THEN d.ScheduleDate END ASC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '0' THEN d.CreatedDate END DESC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '1' THEN d.CatID END DESC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '2' THEN d.Headline END DESC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '3' THEN d.StatusType END DESC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '4' THEN d.CreatedDate END DESC,
                    CASE WHEN @OrderDir = 'DESC' AND @Order = '5' THEN d.ScheduleDate END DESC
            ),
            d.ID,
            d.CatID,
            d.Headline,
            d.[Description],
            d.ImageUrl,
            d.Source,
            d.AllowComment,
            d.Published,
            d.CreatedDate,
            d.CreateID,
            d.ModifyDate,
            d.ModifyID,
            d.TotalView,
            d.KeyWords,
            d.StartDate,
            d.EndDate,
            d.Feature,
            d.Writer,
            d.DonVi,
            d.FromOuter,
            d.PostFace,
            d.AllowShare,
            d.ImageDesc,
            d.StatusType,
            d.ScheduleDate,
            d.IsSetAlarm,
            c.CatName AS PrimaryCatName,
            d.TheLoai_ID,
            tl.TenTheLoai AS PrimaryTheLoaiName,
            d.Infographic,
            TotalRow = COUNT(1) OVER () 
        FROM News_News d WITH (NOLOCK)
        LEFT JOIN News_Category c WITH (NOLOCK) ON d.CatID = c.CatID
        LEFT JOIN TU_TheLoaiTinBai tl WITH (NOLOCK) ON d.TheLoai_ID = tl.KyHieu
        WHERE 
            (@StatusType = -1 OR d.StatusType = @StatusType)
            AND (
                @CatID = ''
                OR d.CatID = @CatID
                OR EXISTS (
                    SELECT 1 FROM dbo.News_News_Categories nnc WITH (NOLOCK)
                    WHERE nnc.NewsId = d.ID AND nnc.CatID = @CatID
                )
            )
            AND (@Tags = '' OR d.KeyWords LIKE N'%' + @Tags + '%')
            AND (@Title = '' OR d.Headline LIKE N'%' + @Title + '%')
            AND (@Search = '' OR d.Headline LIKE N'%' + @Search + '%' OR d.KeyWords LIKE N'%' + @Search + '%')
            AND (@LanguageKey = '' OR d.LanguageKey = @LanguageKey)
            AND (@StartCreatedDate IS NULL OR d.CreatedDate >= @StartCreatedDate)
            AND (@NextEndCreatedDate IS NULL OR d.CreatedDate < @NextEndCreatedDate)
            AND (@StartPostedDate IS NULL OR d.ScheduleDate >= @StartPostedDate)
            AND (@NextEndPostedDate IS NULL OR d.ScheduleDate < @NextEndPostedDate)
            AND (@NewsType IS NULL 
                OR (@NewsType = 0 AND (d.NewsType = 0 OR d.NewsType IS NULL))
                OR (@NewsType <> 0 AND d.NewsType = @NewsType)
            )
    )
    SELECT  
        T.RowIndex,
        T.ID,
        T.CatID,
        Headline = [dbo].[fc_SubStringStyle](T.Headline, 170, 0),
        T.[Description],
        T.ImageUrl,
        T.Source,
        T.AllowComment,
        T.Published,
        T.CreatedDate,
        T.CreateID,
        T.ModifyDate,
        T.ModifyID,
        T.TotalView,
        T.KeyWords,
        T.StartDate,
        T.EndDate,
        T.Feature,
        T.Writer,
        T.DonVi,
        T.FromOuter,
        T.PostFace,
        T.AllowShare,
        T.ImageDesc,
        T.StatusType,
        T.ScheduleDate,
        T.IsSetAlarm,
        CatName = ISNULL(
            STUFF((
                SELECT N', ' + nc2.CatName
                FROM dbo.News_News_Categories nnc WITH (NOLOCK)
                INNER JOIN dbo.News_Category nc2 WITH (NOLOCK) ON nnc.CatID = nc2.CatID
                WHERE nnc.NewsId = T.ID
                ORDER BY nnc.IsPrimary DESC, nnc.SortOrder ASC
                FOR XML PATH('')
            ), 1, 2, N''),
            T.PrimaryCatName
        ),
        TheLoai_ID = T.TheLoai_ID,
        TheLoai_Name = ISNULL(
            STUFF((
                SELECT N', ' + tl2.TenTheLoai
                FROM dbo.News_News_TheLoais nnt WITH (NOLOCK)
                INNER JOIN dbo.TU_TheLoaiTinBai tl2 WITH (NOLOCK) ON nnt.TheLoai_ID = tl2.KyHieu
                WHERE nnt.NewsId = T.ID
                ORDER BY nnt.IsPrimary DESC, nnt.SortOrder ASC
                FOR XML PATH('')
            ), 1, 2, N''),
            T.PrimaryTheLoaiName
        ),
        PortalIDsCsv = ISNULL(
            STUFF((
                SELECT ',' + CAST(nnp.PortalId AS VARCHAR(10))
                FROM dbo.News_News_Portals nnp WITH (NOLOCK)
                WHERE nnp.NewsId = T.ID
                ORDER BY nnp.IsPrimaryPortal DESC, nnp.PortalId ASC
                FOR XML PATH('')
            ), 1, 1, ''),
            '0'
        ),
        PortalNames = ISNULL(
            STUFF((
                SELECT N', ' + sp.PortalName
                FROM dbo.News_News_Portals nnp WITH (NOLOCK)
                INNER JOIN dbo.Sys_Portals sp WITH (NOLOCK) ON nnp.PortalId = sp.PortalId
                WHERE nnp.NewsId = T.ID
                ORDER BY nnp.IsPrimaryPortal DESC, nnp.PortalId ASC
                FOR XML PATH('')
            ), 1, 2, N''),
            N'Cổng TTĐT Trung tâm'
        ),
        T.Infographic,
        T.TotalRow
    FROM T
    WHERE @PageSize <= 0 OR T.RowIndex BETWEEN @PageIndex + 1 AND @PageIndex + @PageSize
    OPTION (RECOMPILE);
END
GO
