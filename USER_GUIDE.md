# Vehicle Marketplace — User Guide and System Overview

This guide explains the system flow, roles, dashboards, and the purpose of each main button and feature for all three roles: Admin, Owner, and Customer. It also documents the tools, frameworks, and packages used by the website.

## System Overview
- The platform connects Companies, Owners, and Customers to list, browse, and purchase vehicles.
- Core features include inventory management, add-ons, discounts, commissions, sales and receipts, notifications, and reports.
- The UI is responsive and supports phones, tablets, and desktops.

## Roles
- Admin — Manages owners, companies, commissions, audits, and reports.
- Owner — Manages vehicles, add-ons, discounts, payments, and receipts.
- Customer — Browses companies and vehicles, selects add-ons, and completes purchases.

## Navigation and Layout
- Sidebar with role-specific links.
- Top area with titles and actions.
- Content area with cards, tables, and forms.

---
## Admin Guide

### Dashboard
- **Stats Cards (clickable)** — Navigate to relevant pages (Owners, Vehicles, Customers, Commissions).
- **Revenue Overview** — Shows totals for sales revenue, commissions paid, and pending.

### Pending Owners (`/Admin/PendingOwners`)
- **Approve** — Verifies and activates the owner; triggers a notification.
- **Reject** — Rejects the owner; triggers a notification.

### Manage Owners (`/Admin/ManageOwners`)
- View all owners, company affiliation, and status.

### Manage Customers (`/Admin/ManageCustomers`)
- View all customers and their creation dates.

### Manage Commissions (`/Admin/ManageCommissions`)
- **Commission %** — Whole-number percentage for each company/transaction.
- **Mark as Paid** — Sets commission `IsPaid=true` and records `PaidAt` timestamp. Adds audit log.
- **Commission History** — View Paid commissions only (via `/Admin/CommissionHistory`).

### Audit Logs (`/Admin/AuditLogs`)
- Filter by date range and/or user type.

---
## Owner Guide

### Dashboard (`/Owner/Dashboard`)
- **Total Vehicles / Available / Total Sales / Low Stock** — Click to navigate to units and transactions.

### Manage Vehicles (`/Owner/ManageUnits`)
- **Add Vehicle** — Create a new unit listing.
- **Edit / Hide / Delete** — Maintain inventory visibility and details.

### Manage Add-ons (`/AddOns`)
- **Create** — Add new add-ons with name, price (0 = FREE), description, image URL, active flag.
- **Edit / Delete** — Update or remove add-ons.
- Ownership is enforced: owners can only manage their own add-ons.

### Payments & Outstanding
- View payment summaries and outstanding balances.

### Receipts
- Generate and print friendly receipts (58/80mm compatible CSS).

---
## Customer Guide

### Companies and Vehicles
- **Company Details** — Filter by category (New/Used/Type/Price) and search bar; lists vehicles dynamically.
- **Vehicle Details** — View images, specs, and selectable add-ons with price or FREE badges.

### Cart and Checkout
- Add vehicle + add-ons to cart.
- Complete checkout and view orders.

---
## Data and Security
- Session-based authentication and role checks.
- Anti-forgery tokens on form POSTs.
- Audit logging for owner/customer registration and sensitive operations.
- SignalR notifications for real-time events (e.g., owner verification).

---
## Tools and Technologies

### Language & Framework
- **C# / ASP.NET Core MVC** (.NET)
- **Entity Framework Core** for ORM and migrations
- **SignalR** for real-time messaging

### Database
- **SQL Server / Azure SQL**

### Frontend
- **Bootstrap**-based responsive layout
- Custom CSS in `wwwroot/css/site.css`
- AJAX with jQuery (where applicable)

### Key Project Namespaces and Files
- `Program.cs` — service registrations, session, SignalR hubs, routing, DbContext.
- `Data/ApplicationDbContext.cs` — DbSets, model configurations, and seed data.
- `Controllers/` — MVC controllers for Admin, Owner, Customer, Companies, AddOns, etc.
- `Views/` — Razor views for all pages/features.
- `Hubs/` — SignalR hubs (`InventoryHub`, `NotificationHub`).
- `Services/` — Business logic services (Auth, Admin, Commission, Inventory, etc.).
- `Repositories/` — Unit of Work and repository layer.

### Packages (NuGet)
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.AspNetCore.SignalR`
- `Microsoft.AspNetCore.Session`

### Development Tools
- Visual Studio 2022 / VS Code
- SQL Server Management Studio / Azure Data Studio
- Azure CLI or Azure Portal for deployment

---
## Tips for Use (All Roles)
- Ensure stable internet when performing data writes (registrations, sales). The app uses SQL retry logic and longer timeouts to handle transient issues.
- On phones, tables are horizontally scrollable; avoid zooming by relying on the responsive layout.
- If text looks too small or truncated, rotate the device or check in landscape.

---
## Support
- For configuration and deployment, see `DEPLOYMENT_GUIDE.md`.
- For issues, capture screenshots and steps taken, then contact the administrator.
