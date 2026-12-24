-- Motora database creation script
-- Derived from the SSMS schema export of the Motora database.
-- Run this script first, then run 02_Tables.sql and 03_ConstraintsAndIndexes.sql in order.
--
-- The original export used a hosting-specific database name, hardcoded SQL Server
-- data/log file paths, server-specific database options, and deployment-specific
-- database users. Those are intentionally not included so the scripts can run on
-- any local SQL Server instance using its configured default data/log locations.
--
-- The scripts create and target the database name [Motora]. If you choose a different
-- database name, update it here and in 02_Tables.sql and 03_ConstraintsAndIndexes.sql.

USE [master];
GO

CREATE DATABASE [Motora];
GO

USE [Motora];
GO
