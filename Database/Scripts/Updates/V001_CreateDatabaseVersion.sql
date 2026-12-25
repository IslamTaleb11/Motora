-- V001 - Create the DatabaseVersion tracking table
-- Apply after all Baseline scripts.
-- Existing installations that already have the baseline schema apply this script once.
--
-- This file is part of the Database-First workflow. Do not modify it after publication;
-- if a correction is needed, create a new numbered update script instead.

USE [Motora];
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DatabaseVersion', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.DatabaseVersion
        (
            Version INT NOT NULL
                CONSTRAINT PK_DatabaseVersion PRIMARY KEY,
            Description NVARCHAR(255) NOT NULL,
            AppliedAt DATETIME2 NOT NULL
                CONSTRAINT DF_DatabaseVersion_AppliedAt DEFAULT SYSUTCDATETIME()
        );
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.DatabaseVersion WHERE Version = 1)
    BEGIN
        INSERT INTO dbo.DatabaseVersion (Version, Description)
        VALUES (1, N'Create DatabaseVersion tracking table');
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
