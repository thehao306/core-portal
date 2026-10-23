-- FILE: docs/sql/Fix_Font_And_Avatar_Header.sql
-- DỰ ÁN: Core Portal Website (DNN Architecture) - CenIT Portal Solution
-- MỤC ĐÍCH: Sửa bảng mã FullName tài khoản Quản trị và đồng bộ Avatar Sys_Users
-- HƯỚNG DẪN CHẠY: Dùng flag -f 65001 với sqlcmd:
--   sqlcmd -S 10.57.30.16 -d coreportal.cenit.vn -U coreportal.cenit.vn -P "fg@dFr1g2Fv" -f 65001 -i docs/sql/Fix_Font_And_Avatar_Header.sql

SET NOCOUNT ON;

-- 1. Chuẩn hóa tên hiển thị tiếng Việt không mojibake cho tài khoản admin (UserId 72)
UPDATE dbo.Sys_Users
SET FullName = N'Quản trị viên Hệ thống (System Admin)',
    Avatar = 'avatar.png'
WHERE UserId = 72;

-- 2. Chuẩn hóa tên hiển thị và avatar cho tài khoản trildm.kha (UserId 4)
UPDATE dbo.Sys_Users
SET FullName = N'Lê Đình Minh Trí',
    Avatar = 'avatar.png'
WHERE UserId = 4;

-- 3. Kiểm tra xác nhận
SELECT UserId, UserName, FullName, Avatar 
FROM dbo.Sys_Users 
WHERE UserId IN (4, 72);
GO
