# FinalWebSite Database Deployment Guide

## 📋 Table of Contents
1. [Local Development Setup](#local-development-setup)
2. [Production Deployment](#production-deployment)
3. [Connection String Configuration](#connection-string-configuration)
4. [Manual SQL Script Execution](#manual-sql-script-execution)
5. [EF Core Migrations](#ef-core-migrations)
6. [Backup and Restore](#backup-and-restore)

---

## 🖥️ Local Development Setup

### Option 1: Using EF Core Migrations (Recommended)

```bash
# Navigate to project directory
cd "C:\Users\DepEd\Desktop\Final WebSite\FinalWebSite"

# Create migration
dotnet ef migrations add InitialCreate

# Update database (creates database and tables)
dotnet ef database update
```

**This will:**
- Create FinalWebSiteDB database
- Create all 13 tables
- Seed demo data automatically

---

### Option 2: Using SQL Scripts (Manual)

**Step 1: Open SQL Server Management Studio (SSMS)**
- Connect to: `(localdb)\MSSQLLocalDB` or your SQL Server instance

**Step 2: Execute Scripts in Order**

```sql
-- 1. Create Database
-- Open: Database/01_CreateDatabase.sql
-- Execute (F5)

-- 2. Create Tables
-- Open: Database/02_CreateTables.sql
-- Execute (F5)

-- 3. Seed Data
-- Open: Database/03_SeedData.sql
-- Execute (F5)
```

**Step 3: Verify Installation**

```sql
USE FinalWebSiteDB;
GO

-- Check all tables exist
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Check data counts
SELECT 'Companies' AS TableName, COUNT(*) AS RecordCount FROM Companies
UNION ALL
SELECT 'Admins', COUNT(*) FROM Admins
UNION ALL
SELECT 'OwnerProfiles', COUNT(*) FROM OwnerProfiles
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL
SELECT 'Units', COUNT(*) FROM Units;
```

**Expected Results:**
- Companies: 3
- Admins: 1
- OwnerProfiles: 10
- Customers: 10
- Units: 25

---

## 🚀 Production Deployment

### Step 1: Choose Hosting Provider

**Recommended Options:**

1. **Azure SQL Database** (Recommended)
   - Fully managed
   - Automatic backups
   - High availability
   - Scalable

2. **AWS RDS for SQL Server**
   - Managed service
   - Multi-AZ deployment
   - Automated backups

3. **Dedicated SQL Server**
   - Full control
   - On-premises or VPS
   - Manual management

---

### Step 2: Create Production Database

#### For Azure SQL Database:

**A. Create Database via Azure Portal:**
1. Go to Azure Portal (portal.azure.com)
2. Create Resource → SQL Database
3. Configure:
   - Database name: `FinalWebSiteDB`
   - Server: Create new or use existing
   - Pricing tier: Basic/Standard (based on needs)
   - Backup: Geo-redundant

**B. Get Connection String:**
```
Server=tcp:yourserver.database.windows.net,1433;
Initial Catalog=FinalWebSiteDB;
Persist Security Info=False;
User ID=youradmin;
Password=YourPassword123!;
MultipleActiveResultSets=True;
Encrypt=True;
TrustServerCertificate=False;
Connection Timeout=30;
```

**C. Configure Firewall:**
- Add your IP address
- Add Azure services access

**D. Execute Scripts:**
1. Connect via SSMS or Azure Data Studio
2. Run scripts in order:
   - 02_CreateTables.sql (skip 01 as database exists)
   - 03_SeedData.sql

---

#### For AWS RDS:

**A. Create RDS Instance:**
1. Go to AWS Console → RDS
2. Create database → SQL Server
3. Configure:
   - DB instance identifier: `finalwebsite-db`
   - Master username: `admin`
   - Master password: (secure password)
   - DB instance class: db.t3.small (or larger)
   - Storage: 20 GB (auto-scaling enabled)

**B. Get Endpoint:**
```
finalwebsite-db.xxxxxxxxx.us-east-1.rds.amazonaws.com
```

**C. Connection String:**
```
Server=finalwebsite-db.xxxxxxxxx.us-east-1.rds.amazonaws.com,1433;
Database=FinalWebSiteDB;
User Id=admin;
Password=YourPassword123!;
MultipleActiveResultSets=true;
```

**D. Security Group:**
- Allow inbound traffic on port 1433
- From your application server IP

---

#### For Dedicated Server:

**A. Install SQL Server:**
1. Download SQL Server 2019/2022
2. Install with default settings
3. Enable TCP/IP protocol
4. Configure Windows Firewall

**B. Connection String:**
```
Server=YOUR_SERVER_IP,1433;
Database=FinalWebSiteDB;
User Id=sa;
Password=YourPassword123!;
MultipleActiveResultSets=true;
```

---

### Step 3: Update appsettings.json

**Development (appsettings.Development.json):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Production (appsettings.Production.json):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_PRODUCTION_SERVER;Database=FinalWebSiteDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;Encrypt=True;"
  }
}
```

**Using Environment Variables (Most Secure):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "#{ConnectionString}#"
  }
}
```

Then set environment variable:
```bash
# Windows
setx ConnectionStrings__DefaultConnection "Server=...;Database=...;"

# Linux/Mac
export ConnectionStrings__DefaultConnection="Server=...;Database=...;"
```

---

### Step 4: Deploy Application

**Option A: Azure App Service**

```bash
# Publish application
dotnet publish -c Release -o ./publish

# Deploy to Azure (using Azure CLI)
az webapp up --name finalwebsite --resource-group myResourceGroup --location eastus
```

**Option B: IIS (Windows Server)**

1. Publish application:
   ```bash
   dotnet publish -c Release -o C:\inetpub\wwwroot\FinalWebSite
   ```

2. Configure IIS:
   - Create new website
   - Point to publish folder
   - Set application pool (.NET CLR Version: No Managed Code)
   - Configure bindings (HTTP/HTTPS)

3. Install .NET 8.0 Hosting Bundle on server

**Option C: Docker**

```dockerfile
# Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FinalWebSite.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinalWebSite.dll"]
```

```bash
# Build and run
docker build -t finalwebsite .
docker run -d -p 8080:80 --name finalwebsite-app finalwebsite
```

---

## 🔐 Connection String Configuration

### Secure Connection String Storage

**1. User Secrets (Development):**
```bash
cd FinalWebSite
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=...;"
```

**2. Azure Key Vault (Production):**
```csharp
// Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

**3. Environment Variables:**
```bash
# Set in hosting environment
ConnectionStrings__DefaultConnection=Server=...;Database=...;
```

---

### Connection String Formats

**SQL Server Authentication:**
```
Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;MultipleActiveResultSets=true;
```

**Windows Authentication:**
```
Server=myServerAddress;Database=myDataBase;Trusted_Connection=True;MultipleActiveResultSets=true;
```

**Azure SQL Database:**
```
Server=tcp:myserver.database.windows.net,1433;Initial Catalog=myDataBase;Persist Security Info=False;User ID=myUsername;Password=myPassword;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

**LocalDB:**
```
Server=(localdb)\\MSSQLLocalDB;Database=myDataBase;Trusted_Connection=True;MultipleActiveResultSets=true;
```

---

## 📜 Manual SQL Script Execution

### Using SQL Server Management Studio (SSMS)

**Step 1: Connect to Server**
- Server name: `(localdb)\MSSQLLocalDB` or your server
- Authentication: Windows Authentication or SQL Server Authentication

**Step 2: Open Script**
- File → Open → File
- Navigate to `Database/01_CreateDatabase.sql`

**Step 3: Execute**
- Press F5 or click Execute button
- Check Messages tab for success/errors

**Step 4: Repeat for Other Scripts**
- Execute 02_CreateTables.sql
- Execute 03_SeedData.sql

---

### Using Azure Data Studio

**Step 1: Connect**
- New Connection
- Server: Your server address
- Authentication type: SQL Login or Windows Authentication
- Database: master (for creating database)

**Step 2: Open and Execute Scripts**
- File → Open File
- Select script
- Click Run or press F5

---

### Using Command Line (sqlcmd)

```bash
# Create database
sqlcmd -S (localdb)\MSSQLLocalDB -i "Database/01_CreateDatabase.sql"

# Create tables
sqlcmd -S (localdb)\MSSQLLocalDB -d FinalWebSiteDB -i "Database/02_CreateTables.sql"

# Seed data
sqlcmd -S (localdb)\MSSQLLocalDB -d FinalWebSiteDB -i "Database/03_SeedData.sql"
```

**For remote server:**
```bash
sqlcmd -S myserver.database.windows.net -U myusername -P mypassword -d FinalWebSiteDB -i "Database/02_CreateTables.sql"
```

---

## 🔄 EF Core Migrations

### Create Migration

```bash
cd FinalWebSite
dotnet ef migrations add InitialCreate
```

### Update Database

```bash
# Local
dotnet ef database update

# Specific connection string
dotnet ef database update --connection "Server=...;Database=...;"
```

### Generate SQL Script

```bash
# Generate script without executing
dotnet ef migrations script -o migration.sql

# Generate script for specific migration
dotnet ef migrations script InitialCreate AddNewFeature -o update.sql
```

### Remove Last Migration

```bash
dotnet ef migrations remove
```

### List Migrations

```bash
dotnet ef migrations list
```

---

## 💾 Backup and Restore

### Backup Database

**Using SSMS:**
1. Right-click database → Tasks → Back Up
2. Choose backup type: Full
3. Select destination
4. Click OK

**Using T-SQL:**
```sql
BACKUP DATABASE FinalWebSiteDB
TO DISK = 'C:\Backups\FinalWebSiteDB.bak'
WITH FORMAT, MEDIANAME = 'FinalWebSiteBackup',
NAME = 'Full Backup of FinalWebSiteDB';
```

**Using Command Line:**
```bash
sqlcmd -S (localdb)\MSSQLLocalDB -Q "BACKUP DATABASE FinalWebSiteDB TO DISK='C:\Backups\FinalWebSiteDB.bak'"
```

---

### Restore Database

**Using SSMS:**
1. Right-click Databases → Restore Database
2. Select Device → Browse to .bak file
3. Click OK

**Using T-SQL:**
```sql
USE master;
GO

-- Set database to single user mode
ALTER DATABASE FinalWebSiteDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Restore
RESTORE DATABASE FinalWebSiteDB
FROM DISK = 'C:\Backups\FinalWebSiteDB.bak'
WITH REPLACE;
GO

-- Set back to multi user
ALTER DATABASE FinalWebSiteDB SET MULTI_USER;
GO
```

---

### Automated Backups

**SQL Server Agent Job (for production):**
```sql
-- Create backup job
USE msdb;
GO

EXEC sp_add_job
    @job_name = N'FinalWebSiteDB Daily Backup';
GO

EXEC sp_add_jobstep
    @job_name = N'FinalWebSiteDB Daily Backup',
    @step_name = N'Backup Database',
    @subsystem = N'TSQL',
    @command = N'BACKUP DATABASE FinalWebSiteDB TO DISK = ''C:\Backups\FinalWebSiteDB_'' + CONVERT(VARCHAR, GETDATE(), 112) + ''.bak''';
GO

EXEC sp_add_schedule
    @schedule_name = N'Daily at 2 AM',
    @freq_type = 4,
    @freq_interval = 1,
    @active_start_time = 020000;
GO

EXEC sp_attach_schedule
    @job_name = N'FinalWebSiteDB Daily Backup',
    @schedule_name = N'Daily at 2 AM';
GO
```

---

## ✅ Verification Checklist

After deployment, verify:

- [ ] Database created successfully
- [ ] All 13 tables exist
- [ ] Seed data inserted (3 companies, 1 admin, 10 owners, 10 customers, 25 vehicles)
- [ ] Application connects to database
- [ ] Login works with demo credentials
- [ ] CRUD operations functional
- [ ] Backups configured (production)
- [ ] Connection string secured
- [ ] Firewall rules configured
- [ ] SSL/TLS enabled (production)

---

## 🆘 Troubleshooting

### Cannot Connect to Database

**Check:**
1. Server name is correct
2. SQL Server service is running
3. TCP/IP protocol is enabled
4. Firewall allows port 1433
5. Credentials are correct

**Test Connection:**
```bash
sqlcmd -S yourserver -U username -P password -Q "SELECT @@VERSION"
```

### Migration Fails

**Solution:**
```bash
# Drop database and recreate
dotnet ef database drop
dotnet ef database update
```

### Seed Data Not Inserted

**Check:**
```sql
SELECT COUNT(*) FROM Companies;
SELECT COUNT(*) FROM Admins;
SELECT COUNT(*) FROM OwnerProfiles;
```

**Re-run seed script:**
```bash
sqlcmd -S yourserver -d FinalWebSiteDB -i "Database/03_SeedData.sql"
```

---

## 📞 Support

For issues:
1. Check TROUBLESHOOTING.md
2. Review error messages in SQL Server logs
3. Verify connection string format
4. Test with SQL Server Management Studio first

---

**Last Updated:** January 2025  
**Database Version:** 1.0  
**Compatible with:** SQL Server 2019+, Azure SQL Database
