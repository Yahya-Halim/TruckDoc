/* TruckDoc Database Script */

IF EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = N'TruckDB')
BEGIN
    ALTER DATABASE TruckDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TruckDB;
END
GO

CREATE DATABASE TruckDB;
GO

USE TruckDB;
GO

-- Expenses Table
CREATE TABLE [dbo].[Expense] (
    [ExpenseId]   INT             IDENTITY (1, 1) NOT NULL,
    [DriverName]  NVARCHAR (100)  NOT NULL,
    [Category]    NVARCHAR (50)   NOT NULL,
    [FileName]    NVARCHAR (255)  NULL,
    [FilePath]    NVARCHAR (1000) NULL,
    [DateAdded]   DATETIME        DEFAULT GETDATE() NOT NULL,
    [Company]     NVARCHAR (100)  NOT NULL,
    [IsActive]    BIT             DEFAULT 1 NOT NULL,
    CONSTRAINT [PK_Expense] PRIMARY KEY ([ExpenseId])
);
GO

-- Stored Procedures for CRUD
CREATE PROCEDURE [dbo].[sp_InsertExpense]
(
    @DriverName NVARCHAR(100),
    @Category   NVARCHAR(50),
    @FileName   NVARCHAR(255) = NULL,
    @FilePath   NVARCHAR(1000) = NULL,
    @DateAdded  DATETIME,
    @Company    NVARCHAR(100)
)
AS
BEGIN
    INSERT INTO [dbo].[Expense] ([DriverName], [Category], [FileName], [FilePath], [DateAdded], [Company])
    VALUES (@DriverName, @Category, @FileName, @FilePath, @DateAdded, @Company);
    SELECT SCOPE_IDENTITY() AS NewExpenseId;
END
GO

CREATE PROCEDURE [dbo].[sp_SelectAllExpenses]
AS
BEGIN
    SELECT [ExpenseId], [DriverName], [Category], [FileName], [FilePath], [DateAdded], [Company], [IsActive]
    FROM [dbo].[Expense]
    ORDER BY [DateAdded] DESC;
END
GO

CREATE PROCEDURE [dbo].[sp_UpdateExpense]
(
    @ExpenseId  INT,
    @DriverName NVARCHAR(100),
    @Category   NVARCHAR(50),
    @FileName   NVARCHAR(255),
    @FilePath   NVARCHAR(1000),
    @DateAdded  DATETIME,
    @Company    NVARCHAR(100)
)
AS
BEGIN
    UPDATE [dbo].[Expense]
    SET [DriverName] = @DriverName,
        [Category] = @Category,
        [FileName] = @FileName,
        [FilePath] = @FilePath,
        [DateAdded] = @DateAdded,
        [Company] = @Company
    WHERE [ExpenseId] = @ExpenseId;
END
GO

CREATE PROCEDURE [dbo].[sp_DeactivateExpense]
(
    @ExpenseId INT
)
AS
BEGIN
    UPDATE [dbo].[Expense]
    SET [IsActive] = 0
    WHERE [ExpenseId] = @ExpenseId;
END
GO
