
USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'TechNovaHR')
BEGIN
    CREATE DATABASE TechNovaHR;
END
GO

USE TechNovaHR;
GO

-- DROP TABLES 

IF OBJECT_ID('dbo.EmployeeDepartments', 'U') IS NOT NULL DROP TABLE dbo.EmployeeDepartments;
IF OBJECT_ID('dbo.Employees', 'U') IS NOT NULL DROP TABLE dbo.Employees;
IF OBJECT_ID('dbo.Departments', 'U') IS NOT NULL DROP TABLE dbo.Departments;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID('dbo.Roles', 'U') IS NOT NULL DROP TABLE dbo.Roles;
GO


-- 1. ROLES 

CREATE TABLE Roles (
    RoleId   INT          IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO


-- 2. USERS TABLE

CREATE TABLE Users (
    UserId       INT           IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleId       INT           NOT NULL,
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO


-- 3. DEPARTMENTS TABLE

CREATE TABLE Departments (
    DepartmentId   INT           IDENTITY(1,1) PRIMARY KEY,
    DepartmentCode NVARCHAR(20)  NOT NULL UNIQUE,
    DepartmentName NVARCHAR(100) NOT NULL,
    CreatedAt      DATETIME2     NOT NULL DEFAULT GETUTCDATE()
);
GO

-- Index on DepartmentCode (as required)
CREATE NONCLUSTERED INDEX IX_Departments_DepartmentCode
    ON Departments(DepartmentCode);
GO


-- 4. EMPLOYEES TABLE


CREATE TABLE Employees (
    EmployeeId   INT            IDENTITY(1,1) PRIMARY KEY,
    FirstName    NVARCHAR(50)   NOT NULL,
    LastName     NVARCHAR(50)   NOT NULL,
    EmailAddress NVARCHAR(100)  NOT NULL UNIQUE,
    DateOfBirth  DATE           NOT NULL,
    Salary       DECIMAL(18,2)  NOT NULL,
    CreatedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt    DATETIME2      NULL
);
GO


CREATE NONCLUSTERED INDEX IX_Employees_EmailAddress
    ON Employees(EmailAddress);
GO


-- 5. EMPLOYEE-DEPARTMENTS 

CREATE TABLE EmployeeDepartments (
    EmployeeId   INT NOT NULL,
    DepartmentId INT NOT NULL,
    AssignedAt   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT PK_EmployeeDepartments PRIMARY KEY (EmployeeId, DepartmentId),
    CONSTRAINT FK_ED_Employee FOREIGN KEY (EmployeeId)
        REFERENCES Employees(EmployeeId) ON DELETE CASCADE,
    CONSTRAINT FK_ED_Department FOREIGN KEY (DepartmentId)
        REFERENCES Departments(DepartmentId) ON DELETE CASCADE
);
GO


-- 6. SEED DATA


-- Roles
INSERT INTO Roles (RoleName) VALUES ('Admin'), ('HR'), ('User');
GO

-- use a bycript password and insert it 

INSERT INTO Users (Username, PasswordHash, RoleId, IsActive)
VALUES (
    'admin',
    '$2a$11$rIjmKFNMd4RgezWgMCYNXeKWt4vmQ0R7.XNc0HsGZWJDi9jJiEJrm',
    1,  
    1
);
GO

-- Sample Departments
INSERT INTO Departments (DepartmentCode, DepartmentName)
VALUES
    ('ENG', 'Engineering'),
    ('HR', 'Human Resources'),
    ('FIN', 'Finance'),
    ('MKT', 'Marketing'),
    ('OPS', 'Operations');
GO

PRINT 'TechNovaHR schema created successfully.';
GO
