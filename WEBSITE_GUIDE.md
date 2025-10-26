# FinalWebSite – System Guide

This guide explains the tools used, installation, database setup, deployment, data seeding, and core flows. Role‑specific user guides are provided separately:

- Admin: `ADMIN_GUIDE.md`
- Owner: `OWNER_GUIDE.md`
- Customer: `CUSTOMER_GUIDE.md`

## Tools and Technologies

- Framework: ASP.NET Core 8.0 MVC
- Language: C#
- Database: SQL Server (Express or full) via EF Core
- ORM: Entity Framework Core (Migrations)
- Real-time: SignalR (Inventory, Notifications)
- UI: Razor Views, Bootstrap 5, custom CSS (modern gradients, collapsible sidebar)
- Auth: Session-based login, PBKDF2 password hashing
- Patterns: Repository + Unit of Work, DI services

## Installation

- Prerequisites
  - .NET 8 SDK
  - SQL Server Express or Developer
  - Visual Studio 2022 or VS Code

- Steps
  1. Restore and build
     ```powershell
     dotnet restore
     dotnet build
     ```
  2. Set connection string in `FinalWebSite/appsettings.json`
     ```json
     {
       "ConnectionStrings": {
         "DefaultConnection": "Data Source=DESKTOP-0NNCBC3\\SQLEXPRESS;Initial Catalog=FinalWebSiteDB;Integrated Security=True;Trust Server Certificate=True;MultipleActiveResultSets=True"
       }
     }
     ```
  3. Apply EF migrations
     ```powershell
     dotnet ef database update
     ```
  4. Run
     ```powershell
     dotnet run
     ```

## Database Setup and Seeding

- Schema is created via EF Core migrations.
- Model seeding only inserts `Companies` to avoid plaintext credentials.
- On app startup (`Program.cs`):
  - Any plaintext passwords found are automatically upgraded to PBKDF2 hashes.
  - Development-only sample seed adds:
    - 3 verified Owners (1 per company), 2 Customers
    - A handful of Units with images
  - This runs only when tables are empty and `Environment == Development`.

## Security and Policies

- Password Policy: Min 6 chars, at least 1 number and 1 special character.
- Owners must be Active and Verified to log in.
- One Owner per Company enforced via unique index on `OwnerProfile.CompanyId`.

## Core Processes and Flows

- Registration
  - Owner and Customer registrations enforce password policy.
  - Owner accounts require Admin verification.
  - Passwords are stored as PBKDF2 hashes.

- Login
  - Admin/Owner/Customer via `Account/Login`.
  - Session stores `UserId`, `UserType`, `CompanyId` (for Owner).

- Inventory (Owner)
  - CRUD for Units, image gallery, stock updates, discount rules.
  - Visibility: `VisibleToCustomers`, `IsHidden`.

- Sales and Payments
  - Owner records sales, partial/full payments.
  - Commissions computed per sale; Admin can mark as paid.

- Receipts
  - Thermal print format with editable fields (Owner side only).

- Reports
  - Sales reports (daily/weekly/monthly/yearly + print/CSV).
  - Stock Level Report (summary buckets + table, export CSV, print).

- Notifications
  - Owner Notifications page (list, mark read/all).
  - SignalR channel available for real-time notifications.

## Deployment

- Use `DEPLOYMENT_GUIDE.md` for detailed options (IIS, Kestrel, Azure).
- Publish
  ```powershell
  dotnet publish -c Release -o ./publish
  ```
- Ensure production `appsettings.*.json` points to the intended SQL Server.
- Open firewall/SQL access as required for remote SQL Servers.

## Troubleshooting

- EF CLI tools version warning: safe to ignore, or update with `dotnet tool update --global dotnet-ef`.
- If DB is empty except Companies in Development, start the app once to trigger runtime seeding.
- Razor build errors on `@media`/`@page`: escape as `@@media` and `@@page` in Razor views.
