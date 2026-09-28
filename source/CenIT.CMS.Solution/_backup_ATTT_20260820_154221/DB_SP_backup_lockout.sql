-- ===== p_Sys_User_SaveLogin =====
-- =============================================
-- Author:		<Author,,Name>
-- ALTER date: <ALTER Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[p_Sys_User_SaveLogin] 
-- Add the parameters for the stored procedure here
	@UserName NVARCHAR(250),
	@IsValid BIT,
	@IpLogIn VARCHAR(50),
	@Header NVARCHAR(2500)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @NeedLock              BIT = 0,
	        @AccessFailedCount     INT = 0;
	
	IF @IsValid = 0
	BEGIN
	    SELECT @AccessFailedCount = au.AccessFailedCount
	    FROM   Sys_Users AS au
	    WHERE  au.UserName = @UserName
	    
	    --SET @AccessFailedCount = @AccessFailedCount + 1
	    --IF @AccessFailedCount >= 5
	    --BEGIN
	    --    SET @NeedLock = 1
	    --END
	END
	ELSE
	BEGIN
	    SET @NeedLock = 0
	END
	
	IF @IpLogIn IS NOT NULL
	BEGIN
	    IF EXISTS(
	           SELECT 1
	           FROM   Sys_IPRequest AS ai
	           WHERE  ai.IP = @IpLogIn
	       )
	    BEGIN
	        UPDATE Sys_IPRequest
	        SET    LastestRequest     = GETDATE(),
	               IsLock             = @NeedLock
	        WHERE  IP                 = @IpLogIn
	    END
	    ELSE
	    BEGIN
	        INSERT INTO Sys_IPRequest
	          (
	            IP,
	            IsLock,
	            LastestRequest
	          )
	        VALUES
	          (
	            @IpLogIn,
	            @NeedLock,
	            GETDATE()
	          )
	    END
	END
	
	/*******************************************
	* Insert Log for Login
	*******************************************/
	INSERT INTO Sys_UserActiveLogs
	  (
	    UserName,
	    LoginOn,
	    LastLoginTime,
	    IP,
	    Header
	  )
	SELECT u.UserName,
	       GETDATE(),
	       GETDATE(),
	       @IpLogIn,
	       @Header
	FROM   Sys_Users AS u
	WHERE  u.UserName = @UserName
	
	/*******************************************
	* Return data user login
	*******************************************/
	IF @IsValid = 1
	BEGIN
	    UPDATE Sys_Users
	    SET    AccessFailedCount     = 0,
	           LockedDate            = NULL,
	           IsLocked              = 0
	    WHERE  UserName              = @UserName
	END
	ELSE
	BEGIN
	    UPDATE Sys_Users
	    SET    -- IDUser -- this column value is auto-generated
	           AccessFailedCount     = @AccessFailedCount,
	           LockedDate            = CASE 
	                             WHEN @NeedLock = 1 THEN GETDATE()
	                             ELSE NULL
	                        END,
	           IsLocked              = @NeedLock
	    WHERE  UserName              = @UserName
	END 
	
	RETURN @AccessFailedCount
	--exec [Sys_User_Login] 'thanhthanh', '123456'
END















-- ===== p_Sys_User_GetByUserName =====
-- p_Sys_User_GetByUserName 'nguyentp.kha'
CREATE PROCEDURE [dbo].[p_Sys_User_GetByUserName]
	@UserName VARCHAR(500)
AS
BEGIN
	SELECT u.UserId,
	       u.Email,
	       u.FullName,
	       u.UserName,
	       u.[Password],
	       u.Avatar,
	       u.Salt,
	       u.IsActive,
	       u.CreatedDate,
		   u.IsFirstLogin,
		   u.IsCheckOTP,
		   u.KeyQRcode,
		   u.LanguageKey
	FROM   Sys_Users AS u
	WHERE  (u.UserName = @UserName OR u.Email = @UserName)
END















