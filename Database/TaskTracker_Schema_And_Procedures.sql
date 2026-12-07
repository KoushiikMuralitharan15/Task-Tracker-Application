-- ============================================================================
-- TaskTracker Database Recovery Script
-- Reconstructed from ADO.NET repositories and modernized for Clean Architecture
-- Target: Microsoft SQL Server
-- ============================================================================

IF DB_ID(N'TaskTracker') IS NULL
BEGIN
    CREATE DATABASE [TaskTracker];
END
GO

USE [TaskTracker];
GO

-- ============================================================================
-- 1. TABLES
-- ============================================================================

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        UserName    NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Users_UserName UNIQUE,
        passcode    NVARCHAR(255)     NOT NULL, -- Stores BCrypt password hash
        CreatedAt   DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tasks
    (
        TaskID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tasks PRIMARY KEY,
        FUserId          INT               NOT NULL,
        ClientName       NVARCHAR(150)     NOT NULL,
        ProjectName      NVARCHAR(150)     NOT NULL,
        title            NVARCHAR(200)     NOT NULL,
        ETA              DECIMAL(10, 2)    NOT NULL CONSTRAINT DF_Tasks_ETA DEFAULT (0),
        TaskDate         DATE              NOT NULL,
        AssignedTo       NVARCHAR(150)     NOT NULL,
        AssignedBy       NVARCHAR(150)     NOT NULL,
        SupportType      NVARCHAR(100)     NOT NULL,
        PriorityType     NVARCHAR(50)      NOT NULL,
        DescriptionField NVARCHAR(MAX)     NULL,
        CreatedAt        DATETIME2         NOT NULL CONSTRAINT DF_Tasks_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Tasks_Users FOREIGN KEY (FUserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX IX_Tasks_FUserId_TaskDate
        ON dbo.Tasks (FUserId, TaskDate);
END
GO

IF OBJECT_ID(N'dbo.Activities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Activities
    (
        ActivityId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Activities PRIMARY KEY,
        TaskId           INT               NOT NULL,
        Title            NVARCHAR(200)     NOT NULL,
        DescriptionField NVARCHAR(MAX)     NULL,
        ActivityHours    DECIMAL(10, 2)    NOT NULL CONSTRAINT DF_Activities_ActivityHours DEFAULT (0),
        CreatedAt        DATETIME2         NOT NULL CONSTRAINT DF_Activities_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Activities_Tasks FOREIGN KEY (TaskId) REFERENCES dbo.Tasks(TaskID) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX IX_Activities_TaskId
        ON dbo.Activities (TaskId);
END
GO

-- ============================================================================
-- 2. USER STORED PROCEDURES
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_add_user
    @userName NVARCHAR(100),
    @password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT OFF;

    IF EXISTS (SELECT 1 FROM dbo.Users WHERE UserName = @userName)
    BEGIN
        THROW 50001, 'Username already exists.', 1;
    END

    INSERT INTO dbo.Users (UserName, passcode)
    VALUES (@userName, @password);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS UserId;
END
GO

-- Note: With BCrypt hashing in the Application/Infrastructure layer,
-- lookup is performed by @userName and the hash is verified in C#.
-- @password is kept optional for backward compatibility with legacy callers.
CREATE OR ALTER PROCEDURE dbo.sp_get_logged_user
    @userName NVARCHAR(100),
    @password NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UserId,
        UserName,
        passcode
    FROM dbo.Users
    WHERE UserName = @userName
      AND (@password IS NULL OR passcode = @password);
END
GO

-- ============================================================================
-- 3. TASK STORED PROCEDURES
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_add_tasks
    @fUserId          INT,
    @clientName       NVARCHAR(150),
    @projectName      NVARCHAR(150),
    @Title            NVARCHAR(200),
    @ETa              DECIMAL(10, 2),
    @taskDate         DATE,
    @assignedTo       NVARCHAR(150),
    @assignedBy       NVARCHAR(150),
    @supportType      NVARCHAR(100),
    @priorityType     NVARCHAR(50),
    @descriptionField NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tasks
    (
        FUserId, ClientName, ProjectName, title, ETA, TaskDate,
        AssignedTo, AssignedBy, SupportType, PriorityType, DescriptionField
    )
    VALUES
    (
        @fUserId, @clientName, @projectName, @Title, @ETa, @taskDate,
        @assignedTo, @assignedBy, @supportType, @priorityType, @descriptionField
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewTaskId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_edit_task
    @taskID           INT,
    @fUserId          INT,
    @clientName       NVARCHAR(150),
    @projectName      NVARCHAR(150),
    @Title            NVARCHAR(200),
    @ETa              DECIMAL(10, 2),
    @taskDate         DATE,
    @assignedTo       NVARCHAR(150),
    @assignedBy       NVARCHAR(150),
    @supportType      NVARCHAR(100),
    @priorityType     NVARCHAR(50),
    @descriptionField NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT OFF;

    UPDATE dbo.Tasks
    SET
        ClientName       = @clientName,
        ProjectName      = @projectName,
        title            = @Title,
        ETA              = @ETa,
        TaskDate         = @taskDate,
        AssignedTo       = @assignedTo,
        AssignedBy       = @assignedBy,
        SupportType      = @supportType,
        PriorityType     = @priorityType,
        DescriptionField = @descriptionField
    WHERE TaskID = @taskID
      AND FUserId = @fUserId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_delete_task
    @taskID  INT,
    @fUserId INT
AS
BEGIN
    SET NOCOUNT OFF;

    DELETE FROM dbo.Tasks
    WHERE TaskID = @taskID
      AND FUserId = @fUserId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_task_by_date
    @TaskDate DATE,
    @userId   INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        FUserId,
        TaskID,
        ClientName,
        ProjectName,
        title,
        ETA,
        CONVERT(VARCHAR(10), TaskDate, 23) AS TaskDate,
        AssignedTo,
        AssignedBy,
        SupportType,
        PriorityType,
        ISNULL(DescriptionField, '') AS DescriptionField
    FROM dbo.Tasks
    WHERE FUserId = @userId
      AND TaskDate = @TaskDate
    ORDER BY TaskID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_task_by_taskId
    @taskId INT,
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        FUserId,
        TaskID,
        ClientName,
        ProjectName,
        title,
        ETA,
        CONVERT(VARCHAR(10), TaskDate, 23) AS TaskDate,
        AssignedTo,
        AssignedBy,
        SupportType,
        PriorityType,
        ISNULL(DescriptionField, '') AS DescriptionField
    FROM dbo.Tasks
    WHERE TaskID = @taskId
      AND FUserId = @userId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_total_tasks
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS TotalTasks
    FROM dbo.Tasks
    WHERE FUserId = @userId;
END
GO

-- ============================================================================
-- 4. ACTIVITY STORED PROCEDURES
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_add_activities
    @taskId           INT,
    @userId           INT,
    @Title            NVARCHAR(200),
    @DescriptionField NVARCHAR(MAX) = NULL,
    @ActivityHours    DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT OFF;

    IF NOT EXISTS (SELECT 1 FROM dbo.Tasks WHERE TaskID = @taskId AND FUserId = @userId)
    BEGIN
        THROW 50002, 'Task not found for this user.', 1;
    END

    INSERT INTO dbo.Activities (TaskId, Title, DescriptionField, ActivityHours)
    VALUES (@taskId, @Title, @DescriptionField, @ActivityHours);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewActivityId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_edit_activity
    @activityId       INT,
    @userId           INT,
    @Title            NVARCHAR(200),
    @DescriptionField NVARCHAR(MAX) = NULL,
    @ActivityHours    DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT OFF;

    UPDATE a
    SET
        a.Title            = @Title,
        a.DescriptionField = @DescriptionField,
        a.ActivityHours    = @ActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE a.ActivityId = @activityId
      AND t.FUserId = @userId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_delete_activity
    @activityId INT,
    @userId     INT
AS
BEGIN
    SET NOCOUNT OFF;

    DELETE a
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE a.ActivityId = @activityId
      AND t.FUserId = @userId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_activity
    @taskId INT,
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.TaskId,
        a.ActivityId,
        a.Title,
        ISNULL(a.DescriptionField, '') AS DescriptionField,
        a.ActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE a.TaskId = @taskId
      AND t.FUserId = @userId
    ORDER BY a.ActivityId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_activity_by_task
    @taskId INT,
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.TaskId,
        a.ActivityId,
        a.Title,
        ISNULL(a.DescriptionField, '') AS DescriptionField,
        a.ActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE a.TaskId = @taskId
      AND t.FUserId = @userId
    ORDER BY a.ActivityId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_get_activities_by_user
    @userId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.TaskId,
        a.ActivityId,
        a.Title,
        ISNULL(a.DescriptionField, '') AS DescriptionField,
        a.ActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE t.FUserId = @userId
    ORDER BY a.ActivityId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_to_get_single_activity
    @activityId INT,
    @userId     INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.TaskId,
        a.ActivityId,
        a.Title,
        ISNULL(a.DescriptionField, '') AS DescriptionField,
        a.ActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE a.ActivityId = @activityId
      AND t.FUserId = @userId;
END
GO

CREATE OR ALTER PROCEDURE dbo.get_activities_by_usrId
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Result set 1: Total activity count (INT)
    SELECT COUNT(*) AS ActivityCount
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE t.FUserId = @UserId;

    -- Result set 2: Total activity hours (DECIMAL)
    SELECT CAST(ISNULL(SUM(a.ActivityHours), 0) AS DECIMAL(10, 2)) AS TotalActivityHours
    FROM dbo.Activities a
    INNER JOIN dbo.Tasks t ON a.TaskId = t.TaskID
    WHERE t.FUserId = @UserId;
END
GO
