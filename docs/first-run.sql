-- First run on an empty database. The app has no screens for creating a group or the first teacher.

-- 1. A group: a student cannot register without one.
IF NOT EXISTS (SELECT 1 FROM [Group])
    INSERT INTO [Group] (GroupNumber, InstitutionNumber, [Year], Faculty, Speciality, CuratorOfGroupId, Created, LastModified)
    VALUES (N'КН-21', N'1', 2026, N'Факультет', N'Спеціальність', 0, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET());

-- 2. The first teacher: register on the site, put your email here and run the script again. Then sign in anew.
DECLARE @email nvarchar(256) = N'';
DECLARE @userId nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE NormalizedEmail = UPPER(@email));

IF @userId IS NOT NULL AND EXISTS (SELECT 1 FROM [Student] WHERE UserId = @userId)
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = N'Teacher')
        INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES (NEWID(), N'Teacher', N'TEACHER');

    INSERT INTO [Teacher] (UserId, LastName, FirstName, MiddleName, Created, LastModified)
    SELECT UserId, LastName, FirstName, MiddleName, Created, LastModified FROM [Student] WHERE UserId = @userId;
    DELETE FROM [Student] WHERE UserId = @userId;

    DELETE FROM AspNetUserRoles WHERE UserId = @userId;
    INSERT INTO AspNetUserRoles (UserId, RoleId) SELECT @userId, Id FROM AspNetRoles WHERE Name = N'Teacher';

    COMMIT;
END
