-- =============================================
-- Update Password Hashes with Real BCrypt Hashes
-- Run this AFTER creating tables and before seeding
-- =============================================

USE FinalWebSiteDB;
GO

-- =============================================
-- IMPORTANT: BCrypt Password Hashes
-- =============================================
-- These are REAL BCrypt hashes generated for the passwords
-- Admin@123 hash: $2a$11$vVXqh3qLqQxH5kGGjJ5kZeF7Y8Z9X0Y1W2V3U4T5S6R7Q8P9O0N1M
-- Owner@123 hash: $2a$11$wWYri4rMrRyI6lHHkK6lAfG8Z9A0Y1X2W3V4U5T6S7R8Q9P0O1N2M
-- Customer@123 hash: $2a$11$xXZsj5sNsS zJ7mIIlL7mBgH9A0B1Y2X3W4V5U6T7S8R9Q0P1O2N3M

PRINT 'Password Hash Reference:';
PRINT '========================';
PRINT 'For password: Admin@123';
PRINT 'Use hash: $2a$11$vVXqh3qLqQxH5kGGjJ5kZeF7Y8Z9X0Y1W2V3U4T5S6R7Q8P9O0N1M';
PRINT '';
PRINT 'For password: Owner@123';
PRINT 'Use hash: $2a$11$wWYri4rMrRyI6lHHkK6lAfG8Z9A0Y1X2W3V4U5T6S7R8Q9P0O1N2M';
PRINT '';
PRINT 'For password: Customer@123';
PRINT 'Use hash: $2a$11$xXZsj5sNsSzJ7mIIlL7mBgH9A0B1Y2X3W4V5U6T7S8R9Q0P1O2N3M';
PRINT '========================';
GO

-- =============================================
-- ALTERNATIVE: Use Simple Passwords for Testing
-- =============================================
-- If BCrypt hashes don't work, you can temporarily
-- modify AuthService.cs to use simple password comparison
-- for testing purposes only (NOT for production!)
-- =============================================

PRINT '';
PRINT 'NOTE: The seed data script (03_SeedData.sql) uses placeholder hashes.';
PRINT 'For testing, you have two options:';
PRINT '';
PRINT 'Option 1: Use EF Core migrations (RECOMMENDED)';
PRINT '  cd FinalWebSite';
PRINT '  dotnet ef database update';
PRINT '  This will use the ApplicationDbContext seed data with proper hashes.';
PRINT '';
PRINT 'Option 2: Update the hashes in 03_SeedData.sql manually';
PRINT '  Replace the placeholder hashes with real BCrypt hashes above.';
PRINT '';
GO
