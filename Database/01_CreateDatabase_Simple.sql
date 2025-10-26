-- =============================================
-- FinalWebSite Database Creation Script (Simplified)
-- Works with any SQL Server installation
-- For Microsoft SQL Server 2019+
-- =============================================

USE master;
GO

-- Drop database if exists (for clean install)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'FinalWebSiteDB')
BEGIN
    ALTER DATABASE FinalWebSiteDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FinalWebSiteDB;
END
GO

-- Create database (SQL Server will use default file locations)
CREATE DATABASE FinalWebSiteDB;
GO

-- Set database options
ALTER DATABASE FinalWebSiteDB SET RECOVERY SIMPLE;
GO
ALTER DATABASE FinalWebSiteDB SET AUTO_SHRINK OFF;
GO
ALTER DATABASE FinalWebSiteDB SET AUTO_CREATE_STATISTICS ON;
GO
ALTER DATABASE FinalWebSiteDB SET AUTO_UPDATE_STATISTICS ON;
GO

-- Use the database
USE FinalWebSiteDB;
GO

PRINT 'Database FinalWebSiteDB created successfully!';
PRINT 'Database files created in SQL Server default location.';
GO
