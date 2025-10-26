-- Add missing columns to Customers table
-- Run this to fix Customer schema mismatch

USE FinalWebSiteDB;
GO

-- Check if columns exist before adding
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND name = 'PurchaseCount')
BEGIN
    ALTER TABLE Customers
    ADD PurchaseCount INT NOT NULL DEFAULT 0;
    PRINT 'Added PurchaseCount column';
END
ELSE
BEGIN
    PRINT 'PurchaseCount column already exists';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND name = 'LastPurchaseDate')
BEGIN
    ALTER TABLE Customers
    ADD LastPurchaseDate DATETIME2 NULL;
    PRINT 'Added LastPurchaseDate column';
END
ELSE
BEGIN
    PRINT 'LastPurchaseDate column already exists';
END
GO

PRINT 'Customer table migration completed successfully!';
GO
