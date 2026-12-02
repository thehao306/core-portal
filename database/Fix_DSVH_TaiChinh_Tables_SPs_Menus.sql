-- =============================================================================
-- Migration Script: Khởi tạo Bảng, Index, 9 Stored Procedures & Đồng bộ Menu/Quyền
-- cho 2 chức năng Loại tài chính (DSVH_LoaiTaiChinh) & Tin tài chính (DSVH_TinTaiChinh)
-- Tương thích SQL Server 2012+ | Idempotent (chạy lại nhiều lần an toàn)
-- =============================================================================
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- =============================================================================
-- 1. BẢNG DSVH_LoaiTaiChinh (Loại tài chính)
-- =============================================================================
IF OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DSVH_LoaiTaiChinh] (
        [LoaiTaiChinh_ID] INT IDENTITY(1,1) NOT NULL,
        [MaLoaiTaiChinh]  NVARCHAR(250)     NOT NULL,
        [TenLoaiTaiChinh] NVARCHAR(500)     NOT NULL,
        [ThuTu]           INT               NOT NULL CONSTRAINT [DF_DSVH_LoaiTaiChinh_ThuTu] DEFAULT (1),
        [HienThi]         BIT               NOT NULL CONSTRAINT [DF_DSVH_LoaiTaiChinh_HienThi] DEFAULT (1),
        [IsDeleted]       BIT               NOT NULL CONSTRAINT [DF_DSVH_LoaiTaiChinh_IsDeleted] DEFAULT (0),
        [CreatedBy]       NVARCHAR(250)     NULL,
        [CreatedOn]       DATETIME          NOT NULL CONSTRAINT [DF_DSVH_LoaiTaiChinh_CreatedOn] DEFAULT (GETDATE()),
        [LastModifiedBy]  NVARCHAR(250)     NULL,
        [LastModifiedOn]  DATETIME          NULL,
        CONSTRAINT [PK_DSVH_LoaiTaiChinh] PRIMARY KEY CLUSTERED ([LoaiTaiChinh_ID] ASC)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DSVH_LoaiTaiChinh_IsDeleted_ThuTu' AND object_id = OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DSVH_LoaiTaiChinh_IsDeleted_ThuTu]
    ON [dbo].[DSVH_LoaiTaiChinh] ([IsDeleted], [ThuTu], [LoaiTaiChinh_ID])
    INCLUDE ([MaLoaiTaiChinh], [TenLoaiTaiChinh], [HienThi]);
END
GO

-- =============================================================================
-- 2. BẢNG DSVH_TinTaiChinh (Tin tài chính)
-- =============================================================================
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DSVH_TinTaiChinh] (
        [TinTaiChinh_ID]  INT IDENTITY(1,1) NOT NULL,
        [LoaiTaiChinh_ID] INT               NOT NULL,
        [TieuDe]          NVARCHAR(500)     NOT NULL,
        [TrichDan]        NVARCHAR(MAX)     NULL,
        [Content]         NVARCHAR(MAX)     NULL,
        [TuKhoa]          NVARCHAR(500)     NULL,
        [LanguageKey]     NVARCHAR(50)      NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_LanguageKey] DEFAULT (N'vi-VN'),
        [FileOrLink]      INT               NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_FileOrLink] DEFAULT (1),
        [UrlFileOrLink]   NVARCHAR(1000)    NULL,
        [HideFileOrLink]  BIT               NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_HideFileOrLink] DEFAULT (0),
        [NgayCongKhai]    DATETIME          NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_NgayCongKhai] DEFAULT (GETDATE()),
        [NgayTao]         DATETIME          NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_NgayTao] DEFAULT (GETDATE()),
        [NguoiTao]        NVARCHAR(250)     NULL,
        [IsDeleted]       BIT               NOT NULL CONSTRAINT [DF_DSVH_TinTaiChinh_IsDeleted] DEFAULT (0),
        [LastModifiedBy]  NVARCHAR(250)     NULL,
        [LastModifiedOn]  DATETIME          NULL,
        CONSTRAINT [PK_DSVH_TinTaiChinh] PRIMARY KEY CLUSTERED ([TinTaiChinh_ID] ASC),
        CONSTRAINT [FK_DSVH_TinTaiChinh_LoaiTaiChinh] FOREIGN KEY ([LoaiTaiChinh_ID])
            REFERENCES [dbo].[DSVH_LoaiTaiChinh] ([LoaiTaiChinh_ID])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DSVH_TinTaiChinh_IsDeleted_Lang_NgayCongKhai' AND object_id = OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DSVH_TinTaiChinh_IsDeleted_Lang_NgayCongKhai]
    ON [dbo].[DSVH_TinTaiChinh] ([IsDeleted], [LanguageKey], [NgayCongKhai] DESC)
    INCLUDE ([LoaiTaiChinh_ID], [TieuDe], [TuKhoa], [FileOrLink], [HideFileOrLink]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DSVH_TinTaiChinh_LoaiTaiChinh_ID' AND object_id = OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DSVH_TinTaiChinh_LoaiTaiChinh_ID]
    ON [dbo].[DSVH_TinTaiChinh] ([LoaiTaiChinh_ID], [IsDeleted]);
END
GO

-- =============================================================================
-- 3. STORED PROCEDURES: DSVH_LoaiTaiChinh (4 SPs)
-- =============================================================================

-- 3.1 DSVH_LoaiTaiChinh_Get
IF OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh_Get]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Get];
GO
CREATE PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Get]
    @Search     NVARCHAR(250) = NULL,
    @Order      NVARCHAR(50)  = N'0',
    @OrderDir   NVARCHAR(10)  = N'ASC',
    @StartIndex INT           = 0,
    @PageSize   INT           = -1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSearch NVARCHAR(250) = NULLIF(LTRIM(RTRIM(@Search)), N'');
    DECLARE @CleanOrder  NVARCHAR(50)  = ISNULL(NULLIF(LTRIM(RTRIM(@Order)), N''), N'0');
    DECLARE @CleanDir    NVARCHAR(10)  = CASE WHEN UPPER(LTRIM(RTRIM(ISNULL(@OrderDir, N'ASC')))) = N'DESC' THEN N'DESC' ELSE N'ASC' END;
    DECLARE @CleanStart  INT           = CASE WHEN ISNULL(@StartIndex, 0) < 0 THEN 0 ELSE ISNULL(@StartIndex, 0) END;
    DECLARE @CleanSize   INT           = ISNULL(@PageSize, -1);

    ;WITH T AS (
        SELECT
            ROW_NUMBER() OVER (
                ORDER BY
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'1' THEN d.MaLoaiTaiChinh  END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'1' THEN d.MaLoaiTaiChinh  END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'2' THEN d.TenLoaiTaiChinh END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'2' THEN d.TenLoaiTaiChinh END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'3' THEN d.ThuTu           END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'3' THEN d.ThuTu           END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'4' THEN d.HienThi         END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'4' THEN d.HienThi         END DESC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'0' THEN d.ThuTu           END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'0' THEN d.ThuTu           END ASC,
                    d.LoaiTaiChinh_ID ASC
            ) AS RowIndex,
            d.LoaiTaiChinh_ID,
            d.MaLoaiTaiChinh,
            d.TenLoaiTaiChinh,
            d.ThuTu,
            d.HienThi,
            d.CreatedBy,
            d.CreatedOn,
            d.LastModifiedBy,
            d.LastModifiedOn
        FROM [dbo].[DSVH_LoaiTaiChinh] AS d
        WHERE d.IsDeleted = 0
          AND (
              @CleanSearch IS NULL
              OR d.MaLoaiTaiChinh LIKE N'%' + @CleanSearch + N'%'
              OR d.TenLoaiTaiChinh LIKE N'%' + @CleanSearch + N'%'
          )
    )
    SELECT
        T.*,
        (SELECT COUNT(1) FROM T) AS TotalRow
    FROM T
    WHERE (@CleanSize > 0 AND T.RowIndex BETWEEN @CleanStart + 1 AND @CleanStart + @CleanSize)
       OR @CleanSize <= 0
    ORDER BY T.RowIndex;
END
GO

-- 3.2 DSVH_LoaiTaiChinh_GetByID
IF OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh_GetByID]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_LoaiTaiChinh_GetByID];
GO
CREATE PROCEDURE [dbo].[DSVH_LoaiTaiChinh_GetByID]
    @LoaiTaiChinh_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        d.LoaiTaiChinh_ID,
        d.MaLoaiTaiChinh,
        d.TenLoaiTaiChinh,
        d.ThuTu,
        d.HienThi,
        d.CreatedBy,
        d.CreatedOn,
        d.LastModifiedBy,
        d.LastModifiedOn
    FROM [dbo].[DSVH_LoaiTaiChinh] AS d
    WHERE d.LoaiTaiChinh_ID = @LoaiTaiChinh_ID
      AND d.IsDeleted = 0;
END
GO

-- 3.3 DSVH_LoaiTaiChinh_Save
IF OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh_Save]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Save];
GO
CREATE PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Save]
    @LoaiTaiChinh_ID INT,
    @MaLoaiTaiChinh  NVARCHAR(250),
    @TenLoaiTaiChinh NVARCHAR(500),
    @ThuTu           INT,
    @HienThi         BIT,
    @User            NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Result INT = 0;
    DECLARE @CleanMa  NVARCHAR(250) = LTRIM(RTRIM(ISNULL(@MaLoaiTaiChinh, N'')));
    DECLARE @CleanTen NVARCHAR(500) = LTRIM(RTRIM(ISNULL(@TenLoaiTaiChinh, N'')));
    DECLARE @CleanThuTu INT = CASE WHEN ISNULL(@ThuTu, 0) < 1 THEN 1 ELSE @ThuTu END;
    DECLARE @CleanHienThi BIT = ISNULL(@HienThi, 0);
    DECLARE @CleanUser NVARCHAR(250) = ISNULL(NULLIF(LTRIM(RTRIM(@User)), N''), N'System');

    IF @CleanMa = N'' OR @CleanTen = N''
    BEGIN
        RETURN 0;
    END

    -- Kiểm tra trùng mã loại tài chính
    IF EXISTS (
        SELECT 1
        FROM [dbo].[DSVH_LoaiTaiChinh]
        WHERE IsDeleted = 0
          AND LOWER(LTRIM(RTRIM(MaLoaiTaiChinh))) = LOWER(@CleanMa)
          AND LoaiTaiChinh_ID <> ISNULL(@LoaiTaiChinh_ID, 0)
    )
    BEGIN
        RETURN -9;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        IF ISNULL(@LoaiTaiChinh_ID, 0) > 0
        BEGIN
            UPDATE [dbo].[DSVH_LoaiTaiChinh]
            SET MaLoaiTaiChinh  = @CleanMa,
                TenLoaiTaiChinh = @CleanTen,
                ThuTu           = @CleanThuTu,
                HienThi         = @CleanHienThi,
                LastModifiedBy  = @CleanUser,
                LastModifiedOn  = GETDATE()
            WHERE LoaiTaiChinh_ID = @LoaiTaiChinh_ID
              AND IsDeleted = 0;

            IF @@ROWCOUNT > 0
                SET @Result = @LoaiTaiChinh_ID;
            ELSE
                SET @Result = 0;
        END
        ELSE
        BEGIN
            INSERT INTO [dbo].[DSVH_LoaiTaiChinh] (
                MaLoaiTaiChinh,
                TenLoaiTaiChinh,
                ThuTu,
                HienThi,
                IsDeleted,
                CreatedBy,
                CreatedOn
            )
            VALUES (
                @CleanMa,
                @CleanTen,
                @CleanThuTu,
                @CleanHienThi,
                0,
                @CleanUser,
                GETDATE()
            );

            SET @Result = CAST(SCOPE_IDENTITY() AS INT);
        END

        COMMIT TRANSACTION;
        RETURN @Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        IF OBJECT_ID(N'[dbo].[Sys_ProcedureLogs]', N'U') IS NOT NULL
        BEGIN
            INSERT INTO [dbo].[Sys_ProcedureLogs] ([LogDate], [ProcedureName], [ErrorLine], [ErrorMessage], [AdditionalInfo])
            VALUES (GETDATE(), N'DSVH_LoaiTaiChinh_Save', ERROR_LINE(), ERROR_MESSAGE(), @CleanMa);
        END

        RETURN 0;
    END CATCH
END
GO

-- 3.4 DSVH_LoaiTaiChinh_Delete
IF OBJECT_ID(N'[dbo].[DSVH_LoaiTaiChinh_Delete]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Delete];
GO
CREATE PROCEDURE [dbo].[DSVH_LoaiTaiChinh_Delete]
    @LoaiTaiChinh_ID INT,
    @User            NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanUser NVARCHAR(250) = ISNULL(NULLIF(LTRIM(RTRIM(@User)), N''), N'System');

    -- Chặn xóa nếu đã được sử dụng trong Tin tài chính
    IF EXISTS (
        SELECT 1
        FROM [dbo].[DSVH_TinTaiChinh]
        WHERE LoaiTaiChinh_ID = @LoaiTaiChinh_ID
          AND IsDeleted = 0
    )
    BEGIN
        RETURN -8;
    END

    UPDATE [dbo].[DSVH_LoaiTaiChinh]
    SET IsDeleted      = 1,
        LastModifiedBy = @CleanUser,
        LastModifiedOn = GETDATE()
    WHERE LoaiTaiChinh_ID = @LoaiTaiChinh_ID
      AND IsDeleted = 0;

    IF @@ROWCOUNT > 0
        RETURN 1;

    RETURN 0;
END
GO

-- =============================================================================
-- 4. STORED PROCEDURES: DSVH_TinTaiChinh (5 SPs)
-- =============================================================================

-- 4.1 DSVH_TinTaiChinh_Get
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh_Get]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_TinTaiChinh_Get];
GO
CREATE PROCEDURE [dbo].[DSVH_TinTaiChinh_Get]
    @Search      NVARCHAR(250) = NULL,
    @Order       NVARCHAR(50)  = N'0',
    @OrderDir    NVARCHAR(10)  = N'DESC',
    @StartIndex  INT           = 0,
    @PageSize    INT           = -1,
    @Culture     NVARCHAR(50)  = NULL,
    @LanguageKey NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSearch NVARCHAR(250) = NULLIF(LTRIM(RTRIM(@Search)), N'');
    DECLARE @CleanOrder  NVARCHAR(50)  = ISNULL(NULLIF(LTRIM(RTRIM(@Order)), N''), N'0');
    DECLARE @CleanDir    NVARCHAR(10)  = CASE WHEN UPPER(LTRIM(RTRIM(ISNULL(@OrderDir, N'DESC')))) = N'ASC' THEN N'ASC' ELSE N'DESC' END;
    DECLARE @CleanStart  INT           = CASE WHEN ISNULL(@StartIndex, 0) < 0 THEN 0 ELSE ISNULL(@StartIndex, 0) END;
    DECLARE @CleanSize   INT           = ISNULL(@PageSize, -1);
    DECLARE @CleanLang   NVARCHAR(50)  = NULLIF(LTRIM(RTRIM(ISNULL(NULLIF(LTRIM(RTRIM(@LanguageKey)), N''), @Culture))), N'');

    ;WITH T AS (
        SELECT
            ROW_NUMBER() OVER (
                ORDER BY
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'1' THEN t.TieuDe          END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'1' THEN t.TieuDe          END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'2' THEN LEFT(ISNULL(t.TrichDan, N''), 250) END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'2' THEN LEFT(ISNULL(t.TrichDan, N''), 250) END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'3' THEN t.TuKhoa          END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'3' THEN t.TuKhoa          END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'4' THEN l.TenLoaiTaiChinh END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'4' THEN l.TenLoaiTaiChinh END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'5' THEN t.UrlFileOrLink   END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'5' THEN t.UrlFileOrLink   END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'6' THEN t.HideFileOrLink  END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'6' THEN t.HideFileOrLink  END DESC,
                    CASE WHEN @CleanDir = N'ASC'  AND @CleanOrder = N'0' THEN t.NgayCongKhai    END ASC,
                    CASE WHEN @CleanDir = N'DESC' AND @CleanOrder = N'0' THEN t.NgayCongKhai    END DESC,
                    t.TinTaiChinh_ID DESC
            ) AS RowIndex,
            t.TinTaiChinh_ID,
            t.LoaiTaiChinh_ID,
            ISNULL(l.MaLoaiTaiChinh, N'')  AS MaLoaiTaiChinh,
            ISNULL(l.TenLoaiTaiChinh, N'') AS TenLoaiTaiChinh,
            t.TieuDe,
            t.TrichDan,
            t.Content,
            t.TuKhoa,
            t.FileOrLink,
            t.UrlFileOrLink,
            t.HideFileOrLink,
            t.LanguageKey,
            t.NgayTao,
            t.NgayCongKhai,
            t.NguoiTao
        FROM [dbo].[DSVH_TinTaiChinh] AS t
        LEFT JOIN [dbo].[DSVH_LoaiTaiChinh] AS l
            ON t.LoaiTaiChinh_ID = l.LoaiTaiChinh_ID
           AND l.IsDeleted = 0
        WHERE t.IsDeleted = 0
          AND (
              @CleanLang IS NULL
              OR LOWER(LTRIM(RTRIM(t.LanguageKey))) = LOWER(@CleanLang)
          )
          AND (
              @CleanSearch IS NULL
              OR t.TieuDe LIKE N'%' + @CleanSearch + N'%'
              OR ISNULL(t.TrichDan, N'') LIKE N'%' + @CleanSearch + N'%'
              OR ISNULL(t.TuKhoa, N'') LIKE N'%' + @CleanSearch + N'%'
              OR ISNULL(l.TenLoaiTaiChinh, N'') LIKE N'%' + @CleanSearch + N'%'
          )
    )
    SELECT
        T.*,
        (SELECT COUNT(1) FROM T) AS TotalRow
    FROM T
    WHERE (@CleanSize > 0 AND T.RowIndex BETWEEN @CleanStart + 1 AND @CleanStart + @CleanSize)
       OR @CleanSize <= 0
    ORDER BY T.RowIndex;
END
GO

-- 4.2 DSVH_TinTaiChinh_GetByID
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh_GetByID]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_TinTaiChinh_GetByID];
GO
CREATE PROCEDURE [dbo].[DSVH_TinTaiChinh_GetByID]
    @TinTaiChinh_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        t.TinTaiChinh_ID,
        t.LoaiTaiChinh_ID,
        ISNULL(l.MaLoaiTaiChinh, N'')  AS MaLoaiTaiChinh,
        ISNULL(l.TenLoaiTaiChinh, N'') AS TenLoaiTaiChinh,
        t.TieuDe,
        t.TrichDan,
        t.Content,
        t.TuKhoa,
        t.FileOrLink,
        t.UrlFileOrLink,
        t.HideFileOrLink,
        t.LanguageKey,
        t.NgayTao,
        t.NgayCongKhai,
        t.NguoiTao
    FROM [dbo].[DSVH_TinTaiChinh] AS t
    LEFT JOIN [dbo].[DSVH_LoaiTaiChinh] AS l
        ON t.LoaiTaiChinh_ID = l.LoaiTaiChinh_ID
       AND l.IsDeleted = 0
    WHERE t.TinTaiChinh_ID = @TinTaiChinh_ID
      AND t.IsDeleted = 0;
END
GO

-- 4.3 DSVH_TinTaiChinh_Save
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh_Save]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_TinTaiChinh_Save];
GO
CREATE PROCEDURE [dbo].[DSVH_TinTaiChinh_Save]
    @TinTaiChinh_ID  INT,
    @TieuDe          NVARCHAR(500),
    @TrichDan        NVARCHAR(MAX),
    @Content         NVARCHAR(MAX),
    @TuKhoa          NVARCHAR(500),
    @LoaiTaiChinh_ID INT,
    @LanguageKey     NVARCHAR(50),
    @FileOrLink      INT,
    @UrlFileOrLink   NVARCHAR(1000),
    @HideFileOrLink  BIT,
    @NgayCongKhai    DATETIME,
    @User            NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Result INT = 0;
    DECLARE @CleanTieuDe NVARCHAR(500) = LTRIM(RTRIM(ISNULL(@TieuDe, N'')));
    DECLARE @CleanLang   NVARCHAR(50)  = ISNULL(NULLIF(LTRIM(RTRIM(@LanguageKey)), N''), N'vi-VN');
    DECLARE @CleanFileOrLink INT       = CASE WHEN @FileOrLink IN (1, 2) THEN @FileOrLink ELSE 1 END;
    DECLARE @CleanHide   BIT           = ISNULL(@HideFileOrLink, 0);
    DECLARE @CleanNgayCK DATETIME      = CASE WHEN @NgayCongKhai IS NULL OR @NgayCongKhai < '1900-01-01' THEN GETDATE() ELSE @NgayCongKhai END;
    DECLARE @CleanUser   NVARCHAR(250) = ISNULL(NULLIF(LTRIM(RTRIM(@User)), N''), N'System');

    IF @CleanTieuDe = N'' OR ISNULL(@LoaiTaiChinh_ID, 0) <= 0
    BEGIN
        RETURN 0;
    END

    -- Kiểm tra Loại tài chính hợp lệ
    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[DSVH_LoaiTaiChinh]
        WHERE LoaiTaiChinh_ID = @LoaiTaiChinh_ID
          AND IsDeleted = 0
    )
    BEGIN
        RETURN 0;
    END

    -- Kiểm tra trùng tiêu đề trong cùng loại tài chính và ngôn ngữ
    IF EXISTS (
        SELECT 1
        FROM [dbo].[DSVH_TinTaiChinh]
        WHERE IsDeleted = 0
          AND LoaiTaiChinh_ID = @LoaiTaiChinh_ID
          AND LOWER(LTRIM(RTRIM(LanguageKey))) = LOWER(@CleanLang)
          AND LOWER(LTRIM(RTRIM(TieuDe))) = LOWER(@CleanTieuDe)
          AND TinTaiChinh_ID <> ISNULL(@TinTaiChinh_ID, 0)
    )
    BEGIN
        RETURN -9;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        IF ISNULL(@TinTaiChinh_ID, 0) > 0
        BEGIN
            UPDATE [dbo].[DSVH_TinTaiChinh]
            SET TieuDe          = @CleanTieuDe,
                TrichDan        = @TrichDan,
                Content         = @Content,
                TuKhoa          = @TuKhoa,
                LoaiTaiChinh_ID = @LoaiTaiChinh_ID,
                LanguageKey     = @CleanLang,
                FileOrLink      = @CleanFileOrLink,
                UrlFileOrLink   = @UrlFileOrLink,
                HideFileOrLink  = @CleanHide,
                NgayCongKhai    = @CleanNgayCK,
                LastModifiedBy  = @CleanUser,
                LastModifiedOn  = GETDATE()
            WHERE TinTaiChinh_ID = @TinTaiChinh_ID
              AND IsDeleted = 0;

            IF @@ROWCOUNT > 0
                SET @Result = @TinTaiChinh_ID;
            ELSE
                SET @Result = 0;
        END
        ELSE
        BEGIN
            INSERT INTO [dbo].[DSVH_TinTaiChinh] (
                LoaiTaiChinh_ID,
                TieuDe,
                TrichDan,
                Content,
                TuKhoa,
                LanguageKey,
                FileOrLink,
                UrlFileOrLink,
                HideFileOrLink,
                NgayCongKhai,
                NgayTao,
                NguoiTao,
                IsDeleted
            )
            VALUES (
                @LoaiTaiChinh_ID,
                @CleanTieuDe,
                @TrichDan,
                @Content,
                @TuKhoa,
                @CleanLang,
                @CleanFileOrLink,
                @UrlFileOrLink,
                @CleanHide,
                @CleanNgayCK,
                GETDATE(),
                @CleanUser,
                0
            );

            SET @Result = CAST(SCOPE_IDENTITY() AS INT);
        END

        COMMIT TRANSACTION;
        RETURN @Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        IF OBJECT_ID(N'[dbo].[Sys_ProcedureLogs]', N'U') IS NOT NULL
        BEGIN
            INSERT INTO [dbo].[Sys_ProcedureLogs] ([LogDate], [ProcedureName], [ErrorLine], [ErrorMessage], [AdditionalInfo])
            VALUES (GETDATE(), N'DSVH_TinTaiChinh_Save', ERROR_LINE(), ERROR_MESSAGE(), @CleanTieuDe);
        END

        RETURN 0;
    END CATCH
END
GO

-- 4.4 DSVH_TinTaiChinh_Delete
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh_Delete]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_TinTaiChinh_Delete];
GO
CREATE PROCEDURE [dbo].[DSVH_TinTaiChinh_Delete]
    @TinTaiChinh_ID INT,
    @User           NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanUser NVARCHAR(250) = ISNULL(NULLIF(LTRIM(RTRIM(@User)), N''), N'System');

    UPDATE [dbo].[DSVH_TinTaiChinh]
    SET IsDeleted      = 1,
        LastModifiedBy = @CleanUser,
        LastModifiedOn = GETDATE()
    WHERE TinTaiChinh_ID = @TinTaiChinh_ID
      AND IsDeleted = 0;

    IF @@ROWCOUNT > 0
        RETURN 1;

    RETURN 0;
END
GO

-- 4.5 DSVH_TinTaiChinh_GetArticleById
IF OBJECT_ID(N'[dbo].[DSVH_TinTaiChinh_GetArticleById]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[DSVH_TinTaiChinh_GetArticleById];
GO
CREATE PROCEDURE [dbo].[DSVH_TinTaiChinh_GetArticleById]
    @TinTaiChinh_ID INT,
    @Culture        NVARCHAR(50) = N'vi-VN'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        t.TinTaiChinh_ID                         AS ID,
        ISNULL(l.MaLoaiTaiChinh, N'tintaichinh') AS CatID,
        ISNULL(l.TenLoaiTaiChinh, N'Tin tài chính') AS CatName,
        N'tintaichinh'                           AS CatTitle,
        t.TieuDe                                 AS Headline,
        ISNULL(t.TrichDan, N'')                  AS Description,
        ISNULL(t.Content, N'')                   AS Content,
        ISNULL(t.TuKhoa, N'')                    AS KeyWords,
        t.NgayTao                                AS CreatedDate,
        t.LastModifiedOn                         AS ModifyDate,
        t.NgayCongKhai                           AS StartDate,
        t.NgayCongKhai                           AS ScheduleDate,
        CAST(1 AS BIT)                           AS Published,
        1                                        AS StatusType,
        ISNULL(t.NguoiTao, N'')                  AS Writer
    FROM [dbo].[DSVH_TinTaiChinh] AS t
    LEFT JOIN [dbo].[DSVH_LoaiTaiChinh] AS l
        ON t.LoaiTaiChinh_ID = l.LoaiTaiChinh_ID
       AND l.IsDeleted = 0
    WHERE t.TinTaiChinh_ID = @TinTaiChinh_ID
      AND t.IsDeleted = 0
      AND (
          NULLIF(LTRIM(RTRIM(@Culture)), N'') IS NULL
          OR LOWER(LTRIM(RTRIM(t.LanguageKey))) = LOWER(LTRIM(RTRIM(@Culture)))
      );
END
GO

-- =============================================================================
-- 5. ĐỒNG BỘ MENU (BẬT HIỂN THỊ IsShow = 1) & PHÂN QUYỀN ADMINISTRATOR/PORTALADMIN
-- =============================================================================
IF OBJECT_ID(N'[dbo].[Sys_Menus]', N'U') IS NOT NULL
BEGIN
    UPDATE [dbo].[Sys_Menus]
    SET IsShow   = 1,
        IsDelete = 0,
        Link     = N'/BackEnd/DSVH_LoaiTaiChinh'
    WHERE MenuId = 68
       OR LOWER(Link) = N'/backend/dsvh_loaitaichinh';

    UPDATE [dbo].[Sys_Menus]
    SET IsShow   = 1,
        IsDelete = 0,
        Link     = N'/BackEnd/DSVH_TinTaiChinh'
    WHERE MenuId = 69
       OR LOWER(Link) = N'/backend/dsvh_tintaichinh';
END
GO

IF OBJECT_ID(N'[dbo].[Sys_Permissions]', N'U') IS NOT NULL
   AND OBJECT_ID(N'[dbo].[Sys_Functions]', N'U') IS NOT NULL
BEGIN
    DECLARE @Roles TABLE (RoleId INT);
    INSERT INTO @Roles (RoleId)
    SELECT RoleId FROM [dbo].[Sys_Roles] WHERE RoleId IN (1, 15);

    DECLARE @Actions TABLE (ActionName NVARCHAR(50));
    INSERT INTO @Actions (ActionName) VALUES (N'View'), (N'Add'), (N'Edit'), (N'Delete');

    INSERT INTO [dbo].[Sys_Permissions] ([RoleId], [FunctionId], [Action])
    SELECT r.RoleId, f.FunctionId, a.ActionName
    FROM @Roles r
    CROSS JOIN [dbo].[Sys_Functions] f
    CROSS JOIN @Actions a
    WHERE f.Name IN (N'DSVH_LoaiTaiChinh', N'DSVH_TinTaiChinh')
      AND f.IsDeleted = 0
      AND NOT EXISTS (
          SELECT 1
          FROM [dbo].[Sys_Permissions] p
          WHERE p.RoleId = r.RoleId
            AND p.FunctionId = f.FunctionId
            AND p.[Action] = a.ActionName
      );
END
GO
