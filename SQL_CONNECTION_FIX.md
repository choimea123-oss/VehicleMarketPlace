# SQL Server Connection Timeout - Fix Guide

## 🔴 Error Message
```
Microsoft.Data.SqlClient.SqlException: 'Connection Timeout Expired.
The timeout period elapsed during the post-login phase.
Duration: [Post-Login] complete=14022ms
```

## ✅ What I Fixed

### **1. Updated Connection String**

**Before:**
```json
"DefaultConnection": "Data Source=DESKTOP-0NNCBC3\\SQLEXPRESS;Initial Catalog=FinalWebSiteDB;Integrated Security=True;Trust Server Certificate=True;MultipleActiveResultSets=True"
```

**After:**
```json
"DefaultConnection": "Data Source=DESKTOP-0NNCBC3\\SQLEXPRESS;Initial Catalog=FinalWebSiteDB;Integrated Security=True;Trust Server Certificate=True;MultipleActiveResultSets=True;Connection Timeout=60;Pooling=true;Max Pool Size=200;Min Pool Size=5;Connect Timeout=60"
```

### **Added Parameters:**
- `Connection Timeout=60` - Increased from default 15s to 60s
- `Connect Timeout=60` - Backup timeout parameter
- `Pooling=true` - Enable connection pooling
- `Max Pool Size=200` - Allow up to 200 connections
- `Min Pool Size=5` - Keep 5 connections ready

---

## 🔧 Additional Steps to Try

### **Step 1: Restart SQL Server Service**

Run in PowerShell (as Administrator):
```powershell
# Stop SQL Server
net stop "MSSQL$SQLEXPRESS"

# Start SQL Server
net start "MSSQL$SQLEXPRESS"
```

OR use Services Manager:
1. Press `Win + R`
2. Type `services.msc`
3. Find "SQL Server (SQLEXPRESS)"
4. Right-click → Restart

---

### **Step 2: Check SQL Server Configuration**

Open **SQL Server Configuration Manager**:
1. Press `Win + R`
2. Type `SQLServerManager15.msc` (or your version)
3. Check:
   - ✅ SQL Server (SQLEXPRESS) is Running
   - ✅ TCP/IP is Enabled
   - ✅ Named Pipes is Enabled

---

### **Step 3: Enable TCP/IP Protocol**

If TCP/IP is disabled:
1. Open SQL Server Configuration Manager
2. Navigate to: **SQL Server Network Configuration** → **Protocols for SQLEXPRESS**
3. Right-click **TCP/IP** → **Enable**
4. Restart SQL Server service

---

### **Step 4: Check Windows Firewall**

Make sure SQL Server is allowed:
```powershell
# Allow SQL Server through firewall
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

---

### **Step 5: Verify Database Exists**

Connect to SQL Server and check:
```sql
-- Check if database exists
SELECT name FROM sys.databases WHERE name = 'FinalWebSiteDB'

-- If not exists, you may need to run migrations
```

---

### **Step 6: Run Database Migrations**

In your project directory:
```powershell
# Update database
dotnet ef database update
```

---

## 🚨 Quick Troubleshooting Checklist

- [ ] **SQL Server Service is Running**
  - Check Services Manager
  - Service name: "SQL Server (SQLEXPRESS)"

- [ ] **Connection String is Correct**
  - Server name: `DESKTOP-0NNCBC3\SQLEXPRESS`
  - Database: `FinalWebSiteDB`
  - Updated with new timeout values

- [ ] **TCP/IP Protocol Enabled**
  - In SQL Server Configuration Manager
  - Under Protocols for SQLEXPRESS

- [ ] **Database Exists**
  - Run migrations if needed
  - Check in SSMS or Azure Data Studio

- [ ] **No Other Apps Blocking**
  - Close other database-heavy apps
  - Check Task Manager for high SQL usage

- [ ] **Restart Application**
  - Stop IIS Express / Kestrel
  - Rebuild solution
  - Start fresh

---

## 🔄 Restart Steps

### **1. Stop Application**
```powershell
# Stop running application
# Press Ctrl+C in terminal or stop in Visual Studio
```

### **2. Rebuild Solution**
```powershell
dotnet clean
dotnet build
```

### **3. Run Application**
```powershell
dotnet run
```

---

## 💡 Common Causes & Solutions

### **Cause 1: SQL Server Not Running**
**Solution:**
- Start SQL Server service
- Set to Automatic startup

### **Cause 2: Slow Server Response**
**Solution:**
- ✅ Increased timeout to 60 seconds
- Check server performance
- Close unnecessary applications

### **Cause 3: Connection Pool Exhaustion**
**Solution:**
- ✅ Added connection pooling settings
- Increased Max Pool Size to 200

### **Cause 4: Network/Firewall Issues**
**Solution:**
- Allow SQL Server in firewall
- Check network connectivity
- Try using `127.0.0.1` instead of server name

### **Cause 5: Database Migrations Pending**
**Solution:**
- Run `dotnet ef database update`
- Check migration status

---

## 🔍 Advanced Troubleshooting

### **Test Connection String:**

Create a test file `TestConnection.cs`:
```csharp
using Microsoft.Data.SqlClient;

var connectionString = "Data Source=DESKTOP-0NNCBC3\\SQLEXPRESS;Initial Catalog=FinalWebSiteDB;Integrated Security=True;Trust Server Certificate=True;Connection Timeout=60";

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("✅ Connection successful!");
    connection.Close();
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Connection failed: {ex.Message}");
}
```

Run:
```powershell
dotnet script TestConnection.cs
```

---

### **Check SQL Server Logs:**

Location:
```
C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\Log\ERRORLOG
```

Look for:
- Connection errors
- Authentication issues
- Resource problems

---

### **Monitor Active Connections:**

Run in SQL Server:
```sql
-- Check active connections
SELECT 
    DB_NAME(dbid) as DatabaseName,
    COUNT(dbid) as ConnectionCount
FROM sys.sysprocesses
WHERE dbid > 0
GROUP BY dbid
```

---

## 📝 If Problem Persists

### **Option 1: Use LocalDB Instead**

Update connection string to:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

### **Option 2: Increase Timeout Further**

```json
"Connection Timeout=120" // 2 minutes
```

### **Option 3: Check Server Resources**

Open Task Manager:
- Check CPU usage
- Check Memory usage
- Check Disk usage

If SQL Server is consuming too much:
- Close other applications
- Restart computer
- Check for SQL Server updates

---

## ✅ Updated Files

- ✅ `appsettings.json` - Connection timeout increased to 60s
- ✅ Added connection pooling settings
- ✅ Optimized for better connection management

---

## 🎯 Next Steps

1. **Stop the application** (if running)
2. **Restart SQL Server service**
3. **Rebuild the solution**
4. **Run the application again**
5. **Test the connection**

If still getting errors:
- Check SQL Server error logs
- Verify database exists
- Run migrations: `dotnet ef database update`
- Check Windows Event Viewer for SQL errors

---

## 📞 Still Need Help?

Check:
1. Is SQL Server Express installed?
2. Is the service running?
3. Can you connect via SSMS (SQL Server Management Studio)?
4. Are there any pending Windows updates?

---

**Date**: October 25, 2025  
**Status**: ✅ Connection string updated with timeout and pooling settings
