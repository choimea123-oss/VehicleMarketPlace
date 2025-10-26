-- Add missing columns to OwnerProfiles table
-- Run this if migration fails

USE FinalWebSiteDB;
GO

-- Check if columns exist before adding
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OwnerProfiles]') AND name = 'HasAgreedToTerms')
BEGIN
    ALTER TABLE OwnerProfiles
    ADD HasAgreedToTerms BIT NOT NULL DEFAULT 0;
    PRINT 'Added HasAgreedToTerms column';
END
ELSE
BEGIN
    PRINT 'HasAgreedToTerms column already exists';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OwnerProfiles]') AND name = 'VerifiedAt')
BEGIN
    ALTER TABLE OwnerProfiles
    ADD VerifiedAt DATETIME2 NULL;
    PRINT 'Added VerifiedAt column';
END
ELSE
BEGIN
    PRINT 'VerifiedAt column already exists';
END
GO

-- Update existing records to have agreed to terms
UPDATE OwnerProfiles
SET HasAgreedToTerms = 1
WHERE HasAgreedToTerms = 0;
GO

-- Set VerifiedAt for already verified owners
UPDATE OwnerProfiles
SET VerifiedAt = CreatedAt
WHERE IsVerified = 1 AND VerifiedAt IS NULL;
GO

PRINT 'Migration completed successfully!';
GO
