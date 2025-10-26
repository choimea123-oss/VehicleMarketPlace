-- =============================================
-- FinalWebSite Database Creation Script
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

-- Create database
CREATE DATABASE FinalWebSiteDB
ON PRIMARY 
(
    NAME = N'FinalWebSiteDB_Data',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\FinalWebSiteDB.mdf',
    SIZE = 100MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 10MB
)
LOG ON 
(
    NAME = N'FinalWebSiteDB_Log',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\FinalWebSiteDB_log.ldf',
    SIZE = 50MB,
    MAXSIZE = 2GB,
    FILEGROWTH = 10MB
);
GO

-- Set database options
ALTER DATABASE FinalWebSiteDB SET RECOVERY SIMPLE;
ALTER DATABASE FinalWebSiteDB SET AUTO_SHRINK OFF;
ALTER DATABASE FinalWebSiteDB SET AUTO_CREATE_STATISTICS ON;
ALTER DATABASE FinalWebSiteDB SET AUTO_UPDATE_STATISTICS ON;
GO

-- Use the database
USE FinalWebSiteDB;
GO

PRINT 'Database FinalWebSiteDB created successfully!';
GO
