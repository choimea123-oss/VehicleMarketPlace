# Deployment Guide (Web + Online Database)

This guide walks you through publishing the Vehicle Marketplace to Azure App Service with Azure SQL (online DB). It also includes environment configuration, EF Core migrations, and post-deploy checks.

## Prerequisites
- Azure Subscription (Owner/Contributor access)
- Visual Studio 2022 (or newer) or VS Code + Azure CLI
- .NET SDK matching this project
- SQL Server Management Studio (SSMS) or Azure Data Studio

## 1) Prepare Azure SQL
1. Create Azure SQL Server (single server) in Azure Portal.
   - Enable "Allow Azure services and resources to access this server".
   - Add your client IP to the firewall.
2. Create a SQL Database (Standard/Basic is fine for testing).
3. Get the ADO.NET connection string from the SQL Database blade.

Example (replace values):
```
Server=tcp:<server-name>.database.windows.net,1433;Initial Catalog=<db-name>;Persist Security Info=False;User ID=<admin-user>;Password=<password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

## 2) Configure connection string
Update the connection string in Azure App Service or use `appsettings.Production.json`.

- In Azure App Service → Configuration → Connection strings:
  - Name: `DefaultConnection`
  - Value: your ADO.NET connection string
  - Type: SQLAzure

Alternatively, `appsettings.Production.json`:
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<db>;User ID=<user>;Password=<pwd>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

`Program.cs` already uses `DefaultConnection` with retry (`EnableRetryOnFailure`) and `CommandTimeout(60)`.

## 3) Apply EF Core migrations to Azure SQL
Run from solution folder (PowerShell/Terminal). Replace placeholders.

```
# Add migration locally if needed
# dotnet ef migrations add InitialCreate

# Update Azure SQL
dotnet ef database update \
  --connection "Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<db>;User ID=<user>;Password=<pwd>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

Notes:
- If existing migrations exist, just run `database update` with the Azure connection.
- Ensure firewall allows your IP while running migration.

## 4) Publish to Azure App Service
Option A: Visual Studio
- Right-click project → Publish → Azure → Azure App Service → Create New or Select Existing
- After publish, in App Service → Configuration, set `DefaultConnection` connection string.
- Restart App Service.

Option B: GitHub Actions / Azure DevOps
- Create pipeline to build and deploy the project to App Service.
- Store `DefaultConnection` as App Service connection string (not in repo).

## 5) Post-deploy checks
- Browse the site URL over HTTPS
- Verify login/registration on phone, tablet, desktop
- Verify DB writes (registrations, units, add-ons, sales) are reflected in Azure SQL (SSMS/Azure Data Studio)
- Check SignalR notifications work for owner verification

## 6) Troubleshooting
- 500 Error: view App Service Logs → Diagnose and solve problems
- DB connection errors: test connection from SSMS; verify firewall, connection string, and credentials
- Migrations failing: ensure same EF Core version; run locally with the Azure connection; check permissions
- HTTPS redirect loops: ensure custom domains/SSL configured properly if using custom host

## 7) Performance and Reliability
- Scale App Service plan if needed
- Use Azure SQL DTU/vCore sizing based on load
- Consider Application Insights for monitoring

## 8) Mobile/Responsive Notes
- `_Layout.cshtml` includes viewport meta
- `wwwroot/css/site.css` optimizes readability and responsive breakpoints
- Wide tables become horizontally scrollable on mobile

## 9) Security
- Keep secrets out of source control; use App Service Connection Strings
- Review session options and idle timeouts in `Program.cs`
- Validate inputs with `[ValidateAntiForgeryToken]` on form POSTs

---
Deployment complete. Your app is now online with Azure SQL as the backing store.
