-- Hospital Management HR System (Hospitaldb)
-- Compatible with SQL Server 2016+ / SQL Server Express / LocalDB

IF DB_ID(N'Hospitaldb') IS NULL
BEGIN
    CREATE DATABASE [Hospitaldb];
END
GO

USE [Hospitaldb];
GO

IF OBJECT_ID(N'dbo.Classes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Classes (
        ClassID          INT           NOT NULL PRIMARY KEY,
        ClassName        NVARCHAR(100) NOT NULL,
        ClassDate        VARCHAR(20)   NULL,
        ClassTime        VARCHAR(30)   NULL,
        ClassCurrentUser INT           NULL,
        ClassState       BIT           NOT NULL CONSTRAINT DF_Classes_ClassState DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.Jobs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Jobs (
        JobID          INT           NOT NULL PRIMARY KEY,
        JobName        NVARCHAR(100) NOT NULL,
        JobDate        VARCHAR(20)   NULL,
        JobTime        VARCHAR(30)   NULL,
        JobCurrentUser INT           NULL,
        JobState       BIT           NOT NULL CONSTRAINT DF_Jobs_JobState DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID                  INT            NOT NULL PRIMARY KEY,
        UserFullName            NVARCHAR(150)  NOT NULL,
        UserGender              NVARCHAR(20)   NULL,
        UserPhone               VARCHAR(30)    NULL,
        UserAddress             NVARCHAR(250)  NULL,
        UserBalance             DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Users_Balance DEFAULT (0),
        UserDOB                 DATE           NULL,
        UserAge                 NVARCHAR(80)   NULL,
        UserClassID             INT            NULL,
        UserClassName           NVARCHAR(100)  NULL,
        UserJobID               INT            NULL,
        UserJobName             NVARCHAR(100)  NULL,
        UserContractMonthSalary DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Users_Salary DEFAULT (0),
        UserSut                 BIT            NOT NULL CONSTRAINT DF_Users_Sut DEFAULT (0),
        UserSutFrom             VARCHAR(20)    NULL,
        UserSutTO               VARCHAR(20)    NULL,
        UserSun                 BIT            NOT NULL CONSTRAINT DF_Users_Sun DEFAULT (0),
        UserSunFrom             VARCHAR(20)    NULL,
        UserSunTo               VARCHAR(20)    NULL,
        UserMon                 BIT            NOT NULL CONSTRAINT DF_Users_Mon DEFAULT (0),
        UserMonFrom             VARCHAR(20)    NULL,
        UserMonTo               VARCHAR(20)    NULL,
        UserTue                 BIT            NOT NULL CONSTRAINT DF_Users_Tue DEFAULT (0),
        UserTueFrom             VARCHAR(20)    NULL,
        UserTueTo               VARCHAR(20)    NULL,
        UserWed                 BIT            NOT NULL CONSTRAINT DF_Users_Wed DEFAULT (0),
        UserWedFrom             VARCHAR(20)    NULL,
        UserWedTo               VARCHAR(20)    NULL,
        UserThu                 BIT            NOT NULL CONSTRAINT DF_Users_Thu DEFAULT (0),
        UserThuFrom             VARCHAR(20)    NULL,
        UserThuTo               VARCHAR(20)    NULL,
        UserFri                 BIT            NOT NULL CONSTRAINT DF_Users_Fri DEFAULT (0),
        UserFriFrom             VARCHAR(20)    NULL,
        UserFriTo               VARCHAR(20)    NULL,
        UserForProgram          BIT            NOT NULL CONSTRAINT DF_Users_Program DEFAULT (0),
        UserName                NVARCHAR(80)   NULL,
        UserPasswordHash        NVARCHAR(256)  NULL,
        UserVacOrdinary         INT            NOT NULL CONSTRAINT DF_Users_VacOrd DEFAULT (0),
        UserVacCasual           INT            NOT NULL CONSTRAINT DF_Users_VacCas DEFAULT (0),
        UserVacTotal            INT            NOT NULL CONSTRAINT DF_Users_VacTot DEFAULT (0),
        UserDate                VARCHAR(20)    NULL,
        UserTime                VARCHAR(30)    NULL,
        UserCurrentUser         INT            NULL,
        UserState               BIT            NOT NULL CONSTRAINT DF_Users_UserState DEFAULT (1),
        CONSTRAINT FK_Users_Classes FOREIGN KEY (UserClassID) REFERENCES dbo.Classes (ClassID),
        CONSTRAINT FK_Users_Jobs    FOREIGN KEY (UserJobID)   REFERENCES dbo.Jobs (JobID)
    );
END
GO

-- Default seed departments & jobs (only when empty)
IF NOT EXISTS (SELECT 1 FROM dbo.Classes)
BEGIN
    INSERT INTO dbo.Classes (ClassID, ClassName, ClassDate, ClassTime, ClassCurrentUser, ClassState)
    VALUES
        (1, N'الطوارئ',        CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (2, N'الباطنية',       CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (3, N'الجراحة',        CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (4, N'الإدارة العامة', CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Jobs)
BEGIN
    INSERT INTO dbo.Jobs (JobID, JobName, JobDate, JobTime, JobCurrentUser, JobState)
    VALUES
        (1, N'طبيب أخصائي', CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (2, N'ممرض / ممرضة', CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (3, N'صيدلي',       CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1),
        (4, N'مدير نظام',   CONVERT(VARCHAR(20), GETDATE(), 23), CONVERT(VARCHAR(30), GETDATE(), 8), 1, 1);
END
GO
