


USE TechNovaHR;
GO


-- AUTH


IF OBJECT_ID('dbo.sp_GetUserByUsername', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetUserByUsername;
GO
CREATE PROCEDURE dbo.sp_GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UserId,
        u.Username,
        u.PasswordHash,
        u.IsActive,
        r.RoleId,
        r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleId = r.RoleId
    WHERE u.Username = @Username;
END
GO


-- USERS 


IF OBJECT_ID('dbo.sp_GetUsers', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetUsers;
GO
CREATE PROCEDURE dbo.sp_GetUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UserId,
        u.Username,
        u.IsActive,
        u.CreatedAt,
        r.RoleId,
        r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleId = r.RoleId
    ORDER BY u.UserId;
END
GO

IF OBJECT_ID('dbo.sp_GetUserById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetUserById;
GO
CREATE PROCEDURE dbo.sp_GetUserById
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UserId,
        u.Username,
        u.PasswordHash,
        u.IsActive,
        u.CreatedAt,
        r.RoleId,
        r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleId = r.RoleId
    WHERE u.UserId = @UserId;
END
GO

IF OBJECT_ID('dbo.sp_CreateUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CreateUser;
GO
CREATE PROCEDURE dbo.sp_CreateUser
    @Username     NVARCHAR(100),
    @PasswordHash NVARCHAR(255),
    @RoleId       INT,
    @NewId        INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
    BEGIN
        SET @NewId = -1;
        RETURN;
    END

    INSERT INTO Users (Username, PasswordHash, RoleId, IsActive)
    VALUES (@Username, @PasswordHash, @RoleId, 1);

    SET @NewId = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_UpdateUserStatus', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateUserStatus;
GO
CREATE PROCEDURE dbo.sp_UpdateUserStatus
    @UserId   INT,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Users SET IsActive = @IsActive WHERE UserId = @UserId;
END
GO

IF OBJECT_ID('dbo.sp_DeleteUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteUser;
GO
CREATE PROCEDURE dbo.sp_DeleteUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Users WHERE UserId = @UserId AND Username != 'admin';
END
GO

IF OBJECT_ID('dbo.sp_GetRoles', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRoles;
GO
CREATE PROCEDURE dbo.sp_GetRoles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RoleId, RoleName FROM Roles ORDER BY RoleId;
END
GO


-- DEPARTMENTS


IF OBJECT_ID('dbo.sp_GetDepartments', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetDepartments;
GO
CREATE PROCEDURE dbo.sp_GetDepartments
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        DepartmentId,
        DepartmentCode,
        DepartmentName,
        CreatedAt
    FROM Departments
    ORDER BY DepartmentCode;
END
GO

IF OBJECT_ID('dbo.sp_GetDepartmentById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetDepartmentById;
GO
CREATE PROCEDURE dbo.sp_GetDepartmentById
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        DepartmentId,
        DepartmentCode,
        DepartmentName,
        CreatedAt
    FROM Departments
    WHERE DepartmentId = @DepartmentId;
END
GO

IF OBJECT_ID('dbo.sp_CreateDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CreateDepartment;
GO
CREATE PROCEDURE dbo.sp_CreateDepartment
    @DepartmentCode NVARCHAR(20),
    @DepartmentName NVARCHAR(100),
    @NewId          INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentCode = @DepartmentCode)
    BEGIN
        SET @NewId = -1; 
        RETURN;
    END

    INSERT INTO Departments (DepartmentCode, DepartmentName)
    VALUES (@DepartmentCode, @DepartmentName);

    SET @NewId = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_UpdateDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateDepartment;
GO
CREATE PROCEDURE dbo.sp_UpdateDepartment
    @DepartmentId   INT,
    @DepartmentCode NVARCHAR(20),
    @DepartmentName NVARCHAR(100),
    @RowsAffected   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM Departments
        WHERE DepartmentCode = @DepartmentCode AND DepartmentId != @DepartmentId
    )
    BEGIN
        SET @RowsAffected = -1; 
        RETURN;
    END

    UPDATE Departments
    SET DepartmentCode = @DepartmentCode,
        DepartmentName = @DepartmentName
    WHERE DepartmentId = @DepartmentId;

    SET @RowsAffected = @@ROWCOUNT;
END
GO

IF OBJECT_ID('dbo.sp_DeleteDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteDepartment;
GO
CREATE PROCEDURE dbo.sp_DeleteDepartment
    @DepartmentId INT,
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Departments WHERE DepartmentId = @DepartmentId;
    SET @RowsAffected = @@ROWCOUNT;
END
GO


-- EMPLOYEES


IF OBJECT_ID('dbo.sp_GetEmployees', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEmployees;
GO
CREATE PROCEDURE dbo.sp_GetEmployees
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.EmailAddress,
        e.DateOfBirth,
        e.Salary,
        e.CreatedAt,
        e.UpdatedAt,

        DATEDIFF(YEAR, e.DateOfBirth, GETDATE()) -
            CASE
                WHEN (MONTH(GETDATE()) < MONTH(e.DateOfBirth)) OR
                     (MONTH(GETDATE()) = MONTH(e.DateOfBirth) AND DAY(GETDATE()) < DAY(e.DateOfBirth))
                THEN 1 ELSE 0
            END AS Age,
        ISNULL(STRING_AGG(d.DepartmentName, ', ') WITHIN GROUP (ORDER BY d.DepartmentName), '') AS Departments,
        ISNULL(STRING_AGG(CAST(d.DepartmentId AS NVARCHAR(10)), ',') WITHIN GROUP (ORDER BY d.DepartmentId), '') AS DepartmentIds
    FROM Employees e
    LEFT JOIN EmployeeDepartments ed ON e.EmployeeId = ed.EmployeeId
    LEFT JOIN Departments d ON ed.DepartmentId = d.DepartmentId
    GROUP BY
        e.EmployeeId, e.FirstName, e.LastName, e.EmailAddress,
        e.DateOfBirth, e.Salary, e.CreatedAt, e.UpdatedAt
    ORDER BY e.LastName, e.FirstName;
END
GO

IF OBJECT_ID('dbo.sp_GetEmployeeById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEmployeeById;
GO
CREATE PROCEDURE dbo.sp_GetEmployeeById
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.EmailAddress,
        e.DateOfBirth,
        e.Salary,
        e.CreatedAt,
        e.UpdatedAt,
        DATEDIFF(YEAR, e.DateOfBirth, GETDATE()) -
            CASE
                WHEN (MONTH(GETDATE()) < MONTH(e.DateOfBirth)) OR
                     (MONTH(GETDATE()) = MONTH(e.DateOfBirth) AND DAY(GETDATE()) < DAY(e.DateOfBirth))
                THEN 1 ELSE 0
            END AS Age,
        ISNULL(STRING_AGG(d.DepartmentName, ', ') WITHIN GROUP (ORDER BY d.DepartmentName), '') AS Departments,
        ISNULL(STRING_AGG(CAST(d.DepartmentId AS NVARCHAR(10)), ',') WITHIN GROUP (ORDER BY d.DepartmentId), '') AS DepartmentIds
    FROM Employees e
    LEFT JOIN EmployeeDepartments ed ON e.EmployeeId = ed.EmployeeId
    LEFT JOIN Departments d ON ed.DepartmentId = d.DepartmentId
    WHERE e.EmployeeId = @EmployeeId
    GROUP BY
        e.EmployeeId, e.FirstName, e.LastName, e.EmailAddress,
        e.DateOfBirth, e.Salary, e.CreatedAt, e.UpdatedAt;
END
GO

IF OBJECT_ID('dbo.sp_GetEmployeeDepartments', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEmployeeDepartments;
GO
CREATE PROCEDURE dbo.sp_GetEmployeeDepartments
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.DepartmentId, d.DepartmentCode, d.DepartmentName
    FROM EmployeeDepartments ed
    INNER JOIN Departments d ON ed.DepartmentId = d.DepartmentId
    WHERE ed.EmployeeId = @EmployeeId;
END
GO

IF OBJECT_ID('dbo.sp_CreateEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CreateEmployee;
GO
CREATE PROCEDURE dbo.sp_CreateEmployee
    @FirstName    NVARCHAR(50),
    @LastName     NVARCHAR(50),
    @EmailAddress NVARCHAR(100),
    @DateOfBirth  DATE,
    @Salary       DECIMAL(18,2),
    @NewId        INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Employees WHERE EmailAddress = @EmailAddress)
    BEGIN
        SET @NewId = -1; 
        RETURN;
    END

    INSERT INTO Employees (FirstName, LastName, EmailAddress, DateOfBirth, Salary)
    VALUES (@FirstName, @LastName, @EmailAddress, @DateOfBirth, @Salary);

    SET @NewId = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_UpdateEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateEmployee;
GO
CREATE PROCEDURE dbo.sp_UpdateEmployee
    @EmployeeId   INT,
    @FirstName    NVARCHAR(50),
    @LastName     NVARCHAR(50),
    @EmailAddress NVARCHAR(100),
    @DateOfBirth  DATE,
    @Salary       DECIMAL(18,2),
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM Employees
        WHERE EmailAddress = @EmailAddress AND EmployeeId != @EmployeeId
    )
    BEGIN
        SET @RowsAffected = -1; 
        RETURN;
    END

    UPDATE Employees
    SET FirstName    = @FirstName,
        LastName     = @LastName,
        EmailAddress = @EmailAddress,
        DateOfBirth  = @DateOfBirth,
        Salary       = @Salary,
        UpdatedAt    = GETUTCDATE()
    WHERE EmployeeId = @EmployeeId;

    SET @RowsAffected = @@ROWCOUNT;
END
GO

IF OBJECT_ID('dbo.sp_DeleteEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteEmployee;
GO
CREATE PROCEDURE dbo.sp_DeleteEmployee
    @EmployeeId   INT,
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Employees WHERE EmployeeId = @EmployeeId;
    SET @RowsAffected = @@ROWCOUNT;
END
GO

IF OBJECT_ID('dbo.sp_AssignEmployeeDepartments', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_AssignEmployeeDepartments;
GO
CREATE PROCEDURE dbo.sp_AssignEmployeeDepartments
    @EmployeeId    INT,
    @DepartmentIds NVARCHAR(MAX)  
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM EmployeeDepartments WHERE EmployeeId = @EmployeeId;

        IF LEN(ISNULL(@DepartmentIds, '')) > 0
        BEGIN
            INSERT INTO EmployeeDepartments (EmployeeId, DepartmentId)
            SELECT @EmployeeId, CAST(TRIM(value) AS INT)
            FROM STRING_SPLIT(@DepartmentIds, ',')
            WHERE TRIM(value) != '';
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


-- EMPLOYEE REPORT 


IF OBJECT_ID('dbo.sp_GetEmployeeReport', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEmployeeReport;
GO
CREATE PROCEDURE dbo.sp_GetEmployeeReport
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.FirstName + ' ' + e.LastName AS FullName,
        e.EmailAddress,
        e.DateOfBirth,
        DATEDIFF(YEAR, e.DateOfBirth, GETDATE()) -
            CASE
                WHEN (MONTH(GETDATE()) < MONTH(e.DateOfBirth)) OR
                     (MONTH(GETDATE()) = MONTH(e.DateOfBirth) AND DAY(GETDATE()) < DAY(e.DateOfBirth))
                THEN 1 ELSE 0
            END AS Age,
        e.Salary,
        ISNULL(STRING_AGG(d.DepartmentCode + ' - ' + d.DepartmentName, ' | ')
            WITHIN GROUP (ORDER BY d.DepartmentCode), 'Unassigned') AS DepartmentInfo,
        COUNT(DISTINCT ed.DepartmentId) AS DepartmentCount
    FROM Employees e
    LEFT JOIN EmployeeDepartments ed ON e.EmployeeId = ed.EmployeeId
    LEFT JOIN Departments d ON ed.DepartmentId = d.DepartmentId
    GROUP BY
        e.EmployeeId, e.FirstName, e.LastName, e.EmailAddress,
        e.DateOfBirth, e.Salary
    ORDER BY e.LastName, e.FirstName;
END
GO

PRINT 'All stored procedures created successfully.';
GO
