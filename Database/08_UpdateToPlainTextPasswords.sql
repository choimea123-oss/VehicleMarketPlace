-- =============================================
-- Update All Passwords to Plain Text
-- For Development/Testing Only
-- =============================================

USE FinalWebSiteDB;
GO

PRINT 'Updating all passwords to plain text...';
PRINT '';

-- Update Admin passwords
UPDATE Admins
SET PasswordHash = 'Admin@123';

PRINT 'Updated Admin passwords to: Admin@123';

-- Update Owner passwords
UPDATE OwnerProfiles
SET PasswordHash = 'Owner@123';

PRINT 'Updated Owner passwords to: Owner@123';

-- Update Customer passwords
UPDATE Customers
SET PasswordHash = 'Customer@123';

PRINT 'Updated Customer passwords to: Customer@123';

PRINT '';
PRINT '✅ All passwords updated to plain text!';
PRINT '';
PRINT 'Login Credentials:';
PRINT '==================';
PRINT 'Admin:';
PRINT '  Email: admin@finalwebsite.com';
PRINT '  Password: Admin@123';
PRINT '';
PRINT 'Owners (any of these):';
PRINT '  Email: juan@drifters.com (or any owner email)';
PRINT '  Password: Owner@123';
PRINT '';
PRINT 'Customers (any of these):';
PRINT '  Email: john.smith@email.com (or any customer email)';
PRINT '  Password: Customer@123';
PRINT '==================';
PRINT '';
PRINT '⚠️  WARNING: This is for development only!';
PRINT '    DO NOT use plain text passwords in production!';
GO

-- Verify the updates
PRINT 'Verification:';
PRINT '=============';
SELECT 'Admins' AS TableName, COUNT(*) AS UpdatedCount FROM Admins WHERE PasswordHash = 'Admin@123'
UNION ALL
SELECT 'OwnerProfiles', COUNT(*) FROM OwnerProfiles WHERE PasswordHash = 'Owner@123'
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers WHERE PasswordHash = 'Customer@123';
GO
