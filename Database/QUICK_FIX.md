# Quick Fix for Database Errors

## ❌ Error 1: Database Creation Failed

```
Msg 5133, Level 16, State 1, Line 18
Directory lookup for the file "C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\FinalWebSiteDB.mdf" failed with the operating system error 3(The system cannot find the path specified.).
```

### ✅ Solution

**Use the simplified script instead:**

---

## ❌ Error 2: Invalid Column Name (Runtime Error)

```
Microsoft.Data.SqlClient.SqlException: Invalid column name 'IsActive'.
Invalid column name 'LastLoginAt'.
Invalid column name 'Role'.
```

### ✅ Solution

**The database was created with old scripts. You need to:**

1. **Drop the existing database** (if you already created it)
2. **Re-run the updated scripts**

```sql
-- In SSMS, execute this first:
USE master;
GO

DROP DATABASE FinalWebSiteDB;
GO

-- Then run the updated scripts:
-- 1. 01_CreateDatabase_Simple.sql
-- 2. 02_CreateTables.sql (UPDATED - includes new Admin columns)
-- 3. 03_SeedData.sql (UPDATED - includes new Admin columns)
```

**The updated scripts now include:**
- `Role` column in Admins table
- `IsActive` column in Admins table  
- `LastLoginAt` column in Admins table

---

## 🚀 RECOMMENDED SOLUTION: Use EF Core Migrations

### ⭐ Best Option: Automatic Database Setup

Instead of running SQL scripts manually, use EF Core migrations which:
- ✅ Creates database automatically
- ✅ Creates all tables with correct schema
- ✅ Seeds data with REAL BCrypt password hashes
- ✅ No manual SQL script execution needed

```bash
cd FinalWebSite
dotnet ef database update
```

**This is the EASIEST and MOST RELIABLE method!**

---

## 🔧 Alternative: Manual SQL Scripts (If You Prefer)

### Step 1: Open SQL Server Management Studio (SSMS)

Connect to your SQL Server instance.

### Step 2: Execute the Simplified Script

Instead of `01_CreateDatabase.sql`, use:

**`01_CreateDatabase_Simple.sql`**

This script works with ANY SQL Server installation because it doesn't specify file paths.

### Step 3: Continue with Other Scripts

After the database is created, execute:
1. `02_CreateTables.sql`
2. `03_SeedData.sql`

**⚠️ WARNING:** The SQL seed script uses placeholder BCrypt hashes that won't work for login. You'll need to either:
- Use EF Core migrations instead (recommended)
- Or manually update password hashes after seeding

---

## 📋 Complete Steps

```sql
-- 1. Execute this first (in SSMS)
-- File: 01_CreateDatabase_Simple.sql
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'FinalWebSiteDB')
BEGIN
    ALTER DATABASE FinalWebSiteDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FinalWebSiteDB;
END
GO

CREATE DATABASE FinalWebSiteDB;
GO

ALTER DATABASE FinalWebSiteDB SET RECOVERY SIMPLE;
GO

USE FinalWebSiteDB;
GO

PRINT 'Database FinalWebSiteDB created successfully!';
GO

-- 2. Then execute: 02_CreateTables.sql
-- 3. Finally execute: 03_SeedData.sql
```

---

## 🔍 Why This Happened

The original `01_CreateDatabase.sql` script specifies explicit file paths:
```sql
FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\...'
```

This path only exists if you have:
- SQL Server 2019 (MSSQL15)
- Named instance: MSSQLSERVER
- Default installation path

**The simplified script lets SQL Server use its default file location automatically.**

---

## 🎯 Quick Commands

### Option 1: Use Simplified Script (Recommended)
```bash
# In SSMS, execute in order:
1. 01_CreateDatabase_Simple.sql
2. 02_CreateTables.sql
3. 03_SeedData.sql
```

### Option 2: Use EF Core Migrations (Easiest)
```bash
cd FinalWebSite
dotnet ef database update
```

This automatically creates everything without any SQL scripts!

---

## ✅ Verification

After running the scripts, verify:

```sql
USE FinalWebSiteDB;
GO

-- Should return 13 tables
SELECT COUNT(*) AS TableCount
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';

-- Should return data counts
SELECT 'Companies' AS TableName, COUNT(*) AS Records FROM Companies
UNION ALL SELECT 'Units', COUNT(*) FROM Units;
-- Expected: Companies=3, Units=25
```

---

## 📞 Still Having Issues?

### Issue: "Cannot connect to SQL Server"
**Solution:** Make sure SQL Server service is running
```
Services → SQL Server (MSSQLSERVER) → Start
```

### Issue: "Login failed"
**Solution:** Use Windows Authentication in SSMS

### Issue: "Database already exists"
**Solution:** Drop it first
```sql
USE master;
DROP DATABASE FinalWebSiteDB;
```

---

## 🚀 Next Steps

After database is created:

1. **Update connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

2. **Run the application**:
   ```bash
   cd FinalWebSite
   dotnet run
   ```

3. **Open browser**: https://localhost:5001

4. **Login with demo credentials**:
   - Admin: admin@finalwebsite.com / Admin@123
   - Owner: owner1@drifters.com / Owner@123
   - Customer: customer1@email.com / Customer@123

---

**Problem Solved! ✅**

Use `01_CreateDatabase_Simple.sql` instead of `01_CreateDatabase.sql` and you're good to go!
