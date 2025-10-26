using Microsoft.EntityFrameworkCore;
using FinalWebSite.Data;
using FinalWebSite.Hubs;
using FinalWebSite.Services;
using FinalWebSite.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure DbContext with SQL Server with retry logic
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            sqlOptions.CommandTimeout(60);
        }));

// Add SignalR
builder.Services.AddSignalR();

// Add Session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor for accessing HttpContext in services
builder.Services.AddHttpContextAccessor();

// Register Repository and Services
builder.Services.AddScoped<FinalWebSite.Repositories.IUnitOfWork, FinalWebSite.Repositories.UnitOfWork>();
builder.Services.AddScoped<FinalWebSite.Services.IAuthService, FinalWebSite.Services.AuthService>();
builder.Services.AddScoped<FinalWebSite.Services.IInventoryService, FinalWebSite.Services.InventoryService>();
builder.Services.AddScoped<FinalWebSite.Services.IPaymentService, FinalWebSite.Services.PaymentService>();
builder.Services.AddScoped<FinalWebSite.Services.IAdminService, FinalWebSite.Services.AdminService>();
builder.Services.AddScoped<FinalWebSite.Services.ICompanyService, FinalWebSite.Services.CompanyService>();
builder.Services.AddScoped<FinalWebSite.Services.ICommissionService, FinalWebSite.Services.CommissionService>();
builder.Services.AddScoped<FinalWebSite.Services.IDiscountRuleService, FinalWebSite.Services.DiscountRuleService>();
builder.Services.AddScoped<FinalWebSite.Services.IReceiptService, FinalWebSite.Services.ReceiptService>();
builder.Services.AddScoped<FinalWebSite.Services.IReportService, FinalWebSite.Services.ReportService>();
builder.Services.AddScoped<FinalWebSite.Services.ISaleService, FinalWebSite.Services.SaleService>();
builder.Services.AddScoped<FinalWebSite.Services.INotificationService, FinalWebSite.Services.NotificationService>();
builder.Services.AddScoped<FinalWebSite.Services.ILoyaltyService, FinalWebSite.Services.LoyaltyService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Map SignalR Hub
app.MapHub<FinalWebSite.Hubs.InventoryHub>("/hubs/inventory");

// One-time password hash upgrade for any plaintext-seeded users
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Ensure database schema is up to date (runs migrations automatically)
    await db.Database.MigrateAsync();

    // Admins
    var admins = await db.Admins.ToListAsync();
    foreach (var a in admins)
    {
        // PasswordHasher format: iterations.salt.hash -> contains two dots
        if (string.IsNullOrWhiteSpace(a.Password) || a.Password.Count(ch => ch == '.') != 2)
        {
            a.Password = PasswordHasher.Hash(a.Password ?? "Admin!123");
        }
    }
    db.Admins.UpdateRange(admins);

    // Owners
    var owners = await db.OwnerProfiles.ToListAsync();
    foreach (var o in owners)
    {
        if (string.IsNullOrWhiteSpace(o.Password) || o.Password.Count(ch => ch == '.') != 2)
        {
            o.Password = PasswordHasher.Hash(o.Password ?? "Owner!123");
        }
    }
    db.OwnerProfiles.UpdateRange(owners);

    // Customers
    var customers = await db.Customers.ToListAsync();
    foreach (var c in customers)
    {
        if (string.IsNullOrWhiteSpace(c.Password) || c.Password.Count(ch => ch == '.') != 2)
        {
            c.Password = PasswordHasher.Hash(c.Password ?? "Customer!123");
        }
    }
    db.Customers.UpdateRange(customers);

    await db.SaveChangesAsync();

    // Update loyalty tiers for existing customers
    await UpdateLoyaltyCommand.ExecuteAsync(db);

    // Ensure Companies exist in all environments (defensive check)
    if (!await db.Companies.AnyAsync())
    {
        await db.Companies.AddRangeAsync(
            new Company
            {
                Name = "Drifters Concept Vehicle Trading",
                Address = "Tajeda Street, Makilala, North Cotabato",
                Description = "Premium vehicle trading company specializing in quality pre-owned and brand new vehicles.",
                ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800",
                CommissionPercentage = 2.0m,
                CreatedAt = DateTime.UtcNow
            },
            new Company
            {
                Name = "Ram Car Display",
                Address = "Malaang Street, Makilala, North Cotabato",
                Description = "Your trusted partner for reliable and affordable vehicles with excellent customer service.",
                ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800",
                CommissionPercentage = 2.0m,
                CreatedAt = DateTime.UtcNow
            },
            new Company
            {
                Name = "Red Concept",
                Address = "Matalam Street, Kidapawan City, North Cotabato",
                Description = "Modern vehicle marketplace offering the latest models and exceptional deals.",
                ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800",
                CommissionPercentage = 2.0m,
                CreatedAt = DateTime.UtcNow
            }
        );
        await db.SaveChangesAsync();
    }

    // Development-only sample data seeding (if empty)
    if (app.Environment.IsDevelopment())
    {
        // Seed 3 owners (1 per company) only if no owners exist
        if (!await db.OwnerProfiles.AnyAsync())
        {
            var companyMap = await db.Companies
                .Where(c => c.Name == "Drifters Concept Vehicle Trading" || c.Name == "Ram Car Display" || c.Name == "Red Concept")
                .ToDictionaryAsync(c => c.Name, c => c.Id);

            var devOwners = new List<OwnerProfile>
            {
                new OwnerProfile { Name = "Juan Dela Cruz", Email = "juan@drifters.com", Password = PasswordHasher.Hash("Owner!123"), CompanyId = companyMap["Drifters Concept Vehicle Trading"], Phone = "09171234567", Status = "Active", IsVerified = true, HasAgreedToTerms = true, CreatedAt = DateTime.UtcNow, VerifiedAt = DateTime.UtcNow },
                new OwnerProfile { Name = "Ana Garcia", Email = "ana@ramcar.com", Password = PasswordHasher.Hash("Owner!123"), CompanyId = companyMap["Ram Car Display"], Phone = "09201234567", Status = "Active", IsVerified = true, HasAgreedToTerms = true, CreatedAt = DateTime.UtcNow, VerifiedAt = DateTime.UtcNow },
                new OwnerProfile { Name = "Miguel Torres", Email = "miguel@redconcept.com", Password = PasswordHasher.Hash("Owner!123"), CompanyId = companyMap["Red Concept"], Phone = "09231234567", Status = "Active", IsVerified = true, HasAgreedToTerms = true, CreatedAt = DateTime.UtcNow, VerifiedAt = DateTime.UtcNow }
            };
            await db.OwnerProfiles.AddRangeAsync(devOwners);
            await db.SaveChangesAsync();
        }

        // Seed sample customers if none
        if (!await db.Customers.AnyAsync())
        {
            var devCustomers = new List<Customer>
            {
                new Customer { Name = "John Smith", Email = "john@example.com", Password = PasswordHasher.Hash("Customer!123"), Phone = "09171111111", CreatedAt = DateTime.UtcNow },
                new Customer { Name = "Jane Doe", Email = "jane@example.com", Password = PasswordHasher.Hash("Customer!123"), Phone = "09172222222", CreatedAt = DateTime.UtcNow }
            };
            await db.Customers.AddRangeAsync(devCustomers);
            await db.SaveChangesAsync();
        }

        // Seed units with images if none
        if (!await db.Units.AnyAsync())
        {
            var now = DateTime.UtcNow;

            var companyMapForUnits = await db.Companies
                .Where(c => c.Name == "Drifters Concept Vehicle Trading" || c.Name == "Ram Car Display" || c.Name == "Red Concept")
                .ToDictionaryAsync(c => c.Name, c => c.Id);

            async Task<int> EnsureOwnerForCompanyAsync(int companyId, string fallbackName, string fallbackEmail)
            {
                var ownerId = await db.OwnerProfiles.Where(o => o.CompanyId == companyId).Select(o => o.Id).FirstOrDefaultAsync();
                if (ownerId != 0) return ownerId;

                var newOwner = new OwnerProfile
                {
                    Name = fallbackName,
                    Email = fallbackEmail,
                    Password = PasswordHasher.Hash("Owner!123"),
                    CompanyId = companyId,
                    Phone = "09170000000",
                    Status = "Active",
                    IsVerified = true,
                    HasAgreedToTerms = true,
                    CreatedAt = DateTime.UtcNow,
                    VerifiedAt = DateTime.UtcNow
                };
                await db.OwnerProfiles.AddAsync(newOwner);
                await db.SaveChangesAsync();
                return newOwner.Id;
            }

            var ownerId1 = await EnsureOwnerForCompanyAsync(companyMapForUnits["Drifters Concept Vehicle Trading"], "Auto Owner Drifters", "auto-owner-drifters@example.com");
            var ownerId2 = await EnsureOwnerForCompanyAsync(companyMapForUnits["Ram Car Display"], "Auto Owner RamCar", "auto-owner-ramcar@example.com");
            var ownerId3 = await EnsureOwnerForCompanyAsync(companyMapForUnits["Red Concept"], "Auto Owner Red", "auto-owner-red@example.com");

            var devUnits = new List<Unit>
            {
                new Unit { VehicleName = "Toyota Fortuner", Model = "2023", Variant = "G 4x2 AT", Price = 1850000, FinalPrice = 1850000, StockLevel = 3, Year = 2023, Mileage = 5000, FuelType = "Diesel", Transmission = "Automatic", Color = "White Pearl", EngineSize = "2.4L", Horsepower = 150, SeatingCapacity = 7, ChassisNumber = "TF2023001", EngineNumber = "TFE2023001", CompanyId = companyMapForUnits["Drifters Concept Vehicle Trading"], OwnerId = ownerId1, ImageUrls = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800,https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", VisibleToCustomers = true, CreatedAt = now },
                new Unit { VehicleName = "Honda Civic", Model = "2024", Variant = "RS Turbo", Price = 1650000, FinalPrice = 1650000, StockLevel = 5, Year = 2024, Mileage = 1000, FuelType = "Gasoline", Transmission = "CVT", Color = "Rallye Red", EngineSize = "1.5L", Horsepower = 180, SeatingCapacity = 5, ChassisNumber = "HC2024001", EngineNumber = "HCE2024001", CompanyId = companyMapForUnits["Drifters Concept Vehicle Trading"], OwnerId = ownerId1, ImageUrls = "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=800,https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", VisibleToCustomers = true, CreatedAt = now },
                new Unit { VehicleName = "Ford Ranger", Model = "2024", Variant = "Wildtrak 4x4", Price = 1950000, FinalPrice = 1950000, StockLevel = 4, Year = 2024, Mileage = 3000, FuelType = "Diesel", Transmission = "Automatic", Color = "Arctic White", EngineSize = "2.0L", Horsepower = 210, SeatingCapacity = 5, ChassisNumber = "FR2024001", EngineNumber = "FRE2024001", CompanyId = companyMapForUnits["Ram Car Display"], OwnerId = ownerId2, ImageUrls = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800", VisibleToCustomers = true, CreatedAt = now },
                new Unit { VehicleName = "Toyota Vios", Model = "2024", Variant = "1.5 G CVT", Price = 1050000, FinalPrice = 1050000, StockLevel = 8, Year = 2024, Mileage = 500, FuelType = "Gasoline", Transmission = "CVT", Color = "Silver Metallic", EngineSize = "1.5L", Horsepower = 107, SeatingCapacity = 5, ChassisNumber = "TV2024001", EngineNumber = "TVE2024001", CompanyId = companyMapForUnits["Red Concept"], OwnerId = ownerId3, ImageUrls = "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=800", VisibleToCustomers = true, CreatedAt = now }
            };
            await db.Units.AddRangeAsync(devUnits);
            await db.SaveChangesAsync();
        }
    }
}

app.Run();
