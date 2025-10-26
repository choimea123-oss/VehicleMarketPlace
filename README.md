# FinalWebSite - Vehicle Marketplace System

A comprehensive ASP.NET Core 8.0 MVC application for managing vehicle marketplace operations with real-time inventory updates using SignalR.

## 🎯 Project Overview

This is a complete Vehicle Marketplace Management System featuring:
- **3 User Roles**: Admin, Owner, Customer
- **Real-time Updates**: SignalR for inventory changes
- **Full CRUD Operations**: Vehicles, Payments, Sales, Commissions, Add‑ons, Receipts
- **Responsive UI**: Modern gradients, collapsible sidebar, mobile-friendly
- **Database**: SQL Server with EF Core + retry resiliency
- **Security**: BCrypt password hashing, session management, anti-forgery

## ✅ Current Implementation Status

### Status Summary (Current)
- ✅ Data Layer complete (models, context, migrations, seed)
- ✅ Repository/Unit of Work + Services (Auth, Admin, Inventory, Payment, Company, Commission, DiscountRule, Receipt, Report, Sale)
- ✅ SignalR Hubs (Inventory, Notification)
- ✅ Controllers (Admin, Owner, Customer, Account, Companies, AddOns, Checkout/Cart)
- ✅ Views & UI (responsive, thermal receipts, reports)
- ✅ Documentation (Deployment + User Guide)

## 🗄️ Database Schema

### Core Entities
- **Admin**: System administrators (1 default login)
- **Company**: Vehicle trading companies (3 seeded; each company is managed by exactly 1 owner — no shared owners)
- **OwnerProfile**: Vehicle owners (3 seeded; strict 1:1 — each owner manages exactly 1 company, and each company has exactly 1 owner)
- **Customer**: Buyers (1 default login provided)
- **Unit**: Vehicles (25 seeded)
- **Payment**: Payment transactions
- **Sale**: Sales records
- **Commission**: Company commissions (2% default; admin marks as paid)
- **DiscountRule**: Discount configurations
- **InventoryTransaction**: Stock change history
- **Notification**: User notifications
- **AuditLog**: System audit trail
- **Receipt**: Transaction receipts (thermal format)

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or Express)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
```bash
cd "C:\Users\DepEd\Desktop\Final WebSite\FinalWebSite"
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Update database connection string** (if needed)
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebSiteDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

4. **Apply migrations** (Already done, but if needed)
```bash
dotnet ef database update
```

5. **Run the application**
```bash
dotnet run
```

6. **Access the application**
```
https://localhost:5001
```

## 🔐 Default Credentials

### Admin (Default)
- Email: `admin@finalwebsite.com`
- Password: `Admin@123`

### Owners (3 Default Logins)
- Company 1 — Email: `juan@drifters.com` / Password: `Owner@123`
- Company 2 — Email: `ana@ramcar.com` / Password: `Owner@123`
- Company 3 — Email: `miguel@redconcept.com` / Password: `Owner@123`

### Customer (Default Login)
- Email: `john.smith@email.com`
- Password: `Customer@123`

## 📦 Seeded Data

### Companies
1. **Drifters Concept Vehicle Trading** - Tajeda Street, Makilala
2. **Ram Car Display** - Malaang Street, Makilala
3. **Red Concept** - Matalam Street, Kidapawan

### Sample Vehicles (25 total)
- Toyota Fortuner, Honda Civic, Mitsubishi Montero Sport
- Mazda CX-5, Nissan Navara, Ford Ranger
- Hyundai Tucson, Suzuki Vitara, Isuzu D-Max
- And 16 more vehicles across all companies

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server with EF Core
- **ORM**: Entity Framework Core
- **Real-time**: SignalR
- **Authentication**: BCrypt.Net
- **Patterns**: Repository, Unit of Work, Dependency Injection
- **UI**: Razor Views, Bootstrap, Modern gradients
- **Resilience**: SQL retry + command timeout in `Program.cs`

## 📁 Project Structure

```
FinalWebSite/
├── Controllers/          # MVC Controllers
├── Data/                 # DbContext
│   └── ApplicationDbContext.cs
├── Models/               # Entity Models (13 models)
│   ├── Admin.cs
│   ├── Company.cs
│   ├── OwnerProfile.cs
│   ├── Customer.cs
│   ├── Unit.cs
│   ├── Payment.cs
│   ├── Sale.cs
│   ├── Commission.cs
│   ├── DiscountRule.cs
│   ├── InventoryTransaction.cs
│   ├── Notification.cs
│   ├── AuditLog.cs
│   └── Receipt.cs
├── Repositories/         # Repository Pattern
│   ├── IRepository.cs
│   ├── Repository.cs
│   ├── IUnitOfWork.cs
│   └── UnitOfWork.cs
├── Services/             # Business Logic
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IInventoryService.cs
│   └── InventoryService.cs
├── Views/                # Razor Views
├── wwwroot/              # Static files
├── Migrations/           # EF Core Migrations
├── appsettings.json      # Configuration
├── Program.cs            # Application entry point
├── TODO.md               # Implementation tracker
└── README.md             # This file
```

## 🎨 Features to Implement

### Admin Portal
- [x] Dashboard with statistics
- [x] Manage commission percentages per company
- [x] Verify/reject owner registrations
- [x] View audit logs
- [x] Mark commissions as paid (with timestamp + history)

### Owner Portal
- [x] Dashboard with sales overview (clickable KPIs)
- [x] CRUD operations for vehicles (up to 10 images)
- [x] Add-ons management (owner-scoped)
- [x] Payments view and outstanding commissions
- [x] Thermal receipts (editable before print)
- [x] Sales reports (daily/weekly/monthly/yearly + printable)
- [x] Discount rules management
- [x] Profile management (update owner info)
- [x] Stock level badges (Low=Red, Moderate=Yellow, High=Green)

### Customer Portal
- [x] Browse companies and view vehicles
- [x] Company details: search + category filters
- [x] Vehicle page with add-ons (prices or FREE)
- [x] Cart/checkout and orders

### Real-time Features (SignalR)
- [ ] Stock level updates
- [ ] New vehicle notifications
- [ ] Payment received alerts
- [ ] Sale completed notifications

## 🧪 Testing

Manual smoke tests guided by `TESTING_CHECKLIST.md` were used during development. Automated tests can be added via `dotnet test`.

## 📊 Database Commands

### Create Migration
```bash
dotnet ef migrations add MigrationName
```

### Update Database
```bash
dotnet ef database update
```

### Remove Last Migration
```bash
dotnet ef migrations remove
```

### Drop Database
```bash
dotnet ef database drop
```

## 🚢 Deployment

### Build for Production
```bash
dotnet publish -c Release -o ./publish
```

### Hosting Options
- **Free**: Render.com, Railway.app, Azure Free Tier
- **Paid**: Azure App Service, AWS, DigitalOcean

### Update Connection String for Production
See `DEPLOYMENT_GUIDE.md` for Azure SQL and App Service configuration.

## 📝 Next Steps

1. **Complete Remaining Services**
   - PaymentService
   - AdminService
   - CompanyService
   - DiscountService
   - NotificationService

2. **Create SignalR Hub**
   - InventoryHub for real-time updates

3. **Implement Controllers**
   - AdminController
   - OwnerController
   - CustomerController
   - AccountController
   - ReportsController

4. **Design UI**
   - Create responsive layout with collapsible sidebar
   - Implement linear gradient themes
   - Add confirmation modals
   - Create image upload/gallery components

5. **Add JavaScript**
   - SignalR client connection
   - Image upload functionality
   - Form validations
   - AJAX operations

6. **Testing**
   - Unit tests for services
   - Integration tests for controllers

## 🤝 Contributing

This is a school project for DepEd. For questions or issues, contact the development team.

## 📄 License

This project is for educational purposes.

## 🔗 Useful Links

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [SignalR Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)

---

**Project Status**: 🟢 Feature Complete (Ready to Publish)

**Key Rules**:
- Owner registration enforces a strict 1:1 relationship between Company and Owner. If a company already has an active owner, new registrations for that company are rejected.
- Owner registration uses a free-text company input (not a dropdown). Admin verifies owners before activation.

**Last Updated**: 2025

**Database**: ✅ Created and Seeded (1 Admin, 3 Owners, 1 Customer, 3 Companies)

**Build Status**: ✅ Compiles Successfully
