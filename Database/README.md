# FinalWebSite Database Scripts

Complete SQL scripts for manual database setup and deployment.

## 📁 Files Overview

| File | Purpose | When to Use |
|------|---------|-------------|
| `01_CreateDatabase.sql` | Creates FinalWebSiteDB database | First time setup on new server |
| `02_CreateTables.sql` | Creates all 13 tables with relationships | After database creation |
| `03_SeedData.sql` | Inserts demo data for testing | Development and testing |
| `04_DeploymentGuide.md` | Complete deployment instructions | Reference for all deployment scenarios |
| `README.md` | This file | Quick reference |

---

## 🚀 Quick Start

### For Local Development (SQL Server Management Studio)

1. **Open SSMS** and connect to your SQL Server instance
   - For LocalDB: `(localdb)\MSSQLLocalDB`
   - For SQL Server: `localhost` or your server name

2. **Execute scripts in order:**
   ```
   File → Open → File → Select script → Press F5
   ```
   - Execute `01_CreateDatabase_Simple.sql` (⭐ **USE THIS ONE**)
   - OR Execute `01_CreateDatabase.sql` (only if you have MSSQL15.MSSQLSERVER installed)
   - Execute `02_CreateTables.sql`
   - Execute `03_SeedData.sql`

   **Note:** Use `01_CreateDatabase_Simple.sql` if you get file path errors. It works with any SQL Server installation.

3. **Verify:**
   ```sql
   USE FinalWebSiteDB;
   SELECT COUNT(*) FROM Companies;  -- Should return 3
   SELECT COUNT(*) FROM Units;      -- Should return 25
   ```

4. **Update connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

---

### For Production Deployment

See **04_DeploymentGuide.md** for complete instructions including:
- Azure SQL Database setup
- AWS RDS configuration
- Dedicated server deployment
- Connection string security
- Backup strategies

---

## 📊 Database Schema

### Tables Created (13 total)

1. **Companies** - Vehicle trading companies
2. **Admins** - System administrators
3. **OwnerProfiles** - Vehicle owners
4. **Customers** - Buyers
5. **Units** - Vehicles/inventory
6. **Payments** - Payment transactions
7. **Sales** - Sale records
8. **Commissions** - Commission tracking
9. **DiscountRules** - Discount configurations
10. **InventoryTransactions** - Stock changes
11. **Notifications** - User notifications
12. **AuditLogs** - System audit trail
13. **Receipts** - Sale receipts

---

## 🔐 Demo Credentials

After running seed data:

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@finalwebsite.com | Admin@123 |
| Owner | owner1@drifters.com | Owner@123 |
| Customer | customer1@email.com | Customer@123 |

---

## 📦 Seed Data Summary

- **3 Companies:**
  - Drifters Concept Vehicle Trading (Makilala)
  - Ram Car Display (Makilala)
  - Red Concept (Kidapawan)

- **1 Admin Account**
- **10 Owner Accounts** (3-4 per company)
- **10 Customer Accounts** (with loyalty points)
- **25 Vehicles** (8 sedans/hatchbacks, 9 SUVs, 8 luxury vehicles)

---

## 🛠️ Alternative: Using EF Core Migrations

Instead of manual scripts, you can use EF Core:

```bash
cd FinalWebSite
dotnet ef database update
```

This automatically:
- Creates database
- Creates tables
- Seeds data

---

## 📝 Script Details

### 01_CreateDatabase.sql
- Drops existing database (if exists)
- Creates new FinalWebSiteDB
- Sets recovery model to SIMPLE
- Configures auto-growth settings

### 02_CreateTables.sql
- Creates all 13 tables
- Defines primary keys
- Sets up foreign key relationships
- Creates indexes for performance
- Adds check constraints
- Configures default values

### 03_SeedData.sql
- Inserts 3 companies with descriptions
- Creates 1 admin account
- Adds 10 owner profiles (9 approved, 1 pending)
- Inserts 10 customers with loyalty points
- Seeds 25 vehicles with images and details
- Uses BCrypt password hashes

---

## 🔍 Verification Queries

After running scripts, verify with:

```sql
USE FinalWebSiteDB;
GO

-- Check all tables exist
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Check record counts
SELECT 
    'Companies' AS TableName, COUNT(*) AS Records FROM Companies
UNION ALL SELECT 'Admins', COUNT(*) FROM Admins
UNION ALL SELECT 'OwnerProfiles', COUNT(*) FROM OwnerProfiles
UNION ALL SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL SELECT 'Units', COUNT(*) FROM Units;

-- View sample data
SELECT TOP 5 * FROM Companies;
SELECT TOP 5 * FROM Units;
```

---

## 🚨 Troubleshooting

### "Database already exists"
```sql
USE master;
DROP DATABASE FinalWebSiteDB;
-- Then re-run 01_CreateDatabase.sql
```

### "Cannot open database"
- Check SQL Server service is running
- Verify you have permissions
- Try connecting with SSMS first

### "Login failed"
- Check connection string credentials
- Verify SQL Server authentication is enabled
- Check firewall settings

---

## 📞 Need Help?

1. See **04_DeploymentGuide.md** for detailed instructions
2. Check **TROUBLESHOOTING.md** in project root
3. Verify SQL Server version compatibility (2019+)

---

## 🔄 Updates and Maintenance

### To Add New Data:
Create additional INSERT statements in a new file:
```sql
USE FinalWebSiteDB;
GO

INSERT INTO Units (VehicleName, Model, ...)
VALUES ('New Vehicle', 'Model', ...);
```

### To Modify Schema:
1. Create new migration file
2. Test in development first
3. Apply to production during maintenance window

### To Backup:
```sql
BACKUP DATABASE FinalWebSiteDB
TO DISK = 'C:\Backups\FinalWebSiteDB.bak';
```

---

**Database Version:** 1.0  
**Last Updated:** January 2025  
**Compatible With:** SQL Server 2019+, Azure SQL Database, AWS RDS SQL Server
