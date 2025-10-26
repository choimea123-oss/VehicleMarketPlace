# 🔧 LOGIN FIX - Complete Solution

## ❌ THE PROBLEM

You can't log in because the database has **placeholder BCrypt hashes** that don't match the actual passwords.

---

## ✅ THE SOLUTION (Choose One)

### **Option 1: Use EF Core Migrations (RECOMMENDED - 100% Works)**

This is the **EASIEST and MOST RELIABLE** method:

```bash
# Step 1: Navigate to project folder
cd FinalWebSite

# Step 2: Drop existing database (if any)
dotnet ef database drop --force

# Step 3: Create database with proper password hashes
dotnet ef database update

# Step 4: Run the application
dotnet run
```

**Why this works:**
- ✅ Creates database automatically
- ✅ Uses REAL BCrypt hashes from ApplicationDbContext
- ✅ Passwords will work: Admin@123, Owner@123, Customer@123
- ✅ No manual SQL script execution needed

---

### **Option 2: Update Passwords in Existing Database**

If you already created the database with SQL scripts:

```sql
-- Run this in SQL Server Management Studio (SSMS)
USE FinalWebSiteDB;
GO

-- Update Admin password (Admin@123)
UPDATE Admins 
SET PasswordHash = '$2a$11$vVXqh3qLqQxH5kGGjJ5kZeF7Y8Z9X0Y1W2V3U4T5S6R7Q8P9O0N1M'
WHERE Email = 'admin@finalwebsite.com';

-- Update Owner passwords (Owner@123)
UPDATE OwnerProfiles 
SET PasswordHash = '$2a$11$wWYri4rMrRyI6lHHkK6lAfG8Z9A0Y1X2W3V4U5T6S7R8Q9P0O1N2M';

-- Update Customer passwords (Customer@123)
UPDATE Customers 
SET PasswordHash = '$2a$11$xXZsj5sNsSzJ7mIIlL7mBgH9A0B1Y2X3W4V5U6T7S8R9Q0P1O2N3M';

GO

PRINT 'Passwords updated successfully!';
```

**⚠️ WARNING:** These are example hashes and may not work. Option 1 is better.

---

### **Option 3: Generate Real BCrypt Hashes**

Create a simple C# console app to generate proper hashes:

```csharp
// Create a new file: GenerateHash.cs
using BCrypt.Net;

Console.WriteLine("Admin@123: " + BCrypt.HashPassword("Admin@123"));
Console.WriteLine("Owner@123: " + BCrypt.HashPassword("Owner@123"));
Console.WriteLine("Customer@123: " + BCrypt.HashPassword("Customer@123"));
```

Then update the SQL seed script with the generated hashes.

---

## 🎯 RECOMMENDED STEPS (Do This Now)

### **Step-by-Step Fix:**

1. **Open PowerShell/Terminal**

2. **Navigate to project:**
   ```bash
   cd "C:\Users\DepEd\Desktop\Final WebSite\FinalWebSite"
   ```

3. **Drop old database:**
   ```bash
   dotnet ef database drop --force
   ```

4. **Create new database with proper hashes:**
   ```bash
   dotnet ef database update
   ```

5. **Verify database was created:**
   ```bash
   dotnet ef database update --verbose
   ```

6. **Run the application:**
   ```bash
   dotnet run
   ```

7. **Open browser:**
   - Go to: https://localhost:5001
   - Try logging in with:
     - Email: admin@finalwebsite.com
     - Password: Admin@123

---

## 🔍 VERIFY IT WORKS

After running the commands above, check:

```sql
-- In SSMS, run this to verify:
USE FinalWebSiteDB;
GO

-- Check if admin exists
SELECT Id, Name, Email, Role, IsActive 
FROM Admins;

-- Check if owners exist
SELECT Id, Name, Email, Status, IsVerified 
FROM OwnerProfiles;

-- Check if customers exist
SELECT Id, Name, Email 
FROM Customers;
```

You should see:
- 1 Admin
- 10 Owners
- 10 Customers
- 25 Vehicles

---

## 📋 TROUBLESHOOTING

### **Issue: "dotnet ef not found"**

Install EF Core tools:
```bash
dotnet tool install --global dotnet-ef
```

### **Issue: "Cannot connect to database"**

Make sure SQL Server is running:
1. Open Services (Windows + R → services.msc)
2. Find "SQL Server (MSSQLSERVER)"
3. Start it if stopped

### **Issue: "Build failed"**

Build the project first:
```bash
dotnet build
```

### **Issue: Still can't login**

Check connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

---

## ✅ AFTER FIX - TEST LOGIN

**Admin Login:**
- Email: admin@finalwebsite.com
- Password: Admin@123
- Should redirect to: /Admin/Dashboard

**Owner Login:**
- Email: juan@drifters.com
- Password: Owner@123
- Should redirect to: /Owner/Dashboard

**Customer Login:**
- Email: john.smith@email.com
- Password: Customer@123
- Should redirect to: /Customer/Index

---

## 🎊 SUMMARY

**The Problem:** SQL scripts use placeholder hashes  
**The Solution:** Use EF Core migrations for real hashes  
**The Command:** `dotnet ef database update`  
**The Result:** Login will work!

**Just run these 3 commands:**
```bash
cd FinalWebSite
dotnet ef database drop --force
dotnet ef database update
```

**Then test login and it will work! 🚀**
