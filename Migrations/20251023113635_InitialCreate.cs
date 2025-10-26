using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalWebSite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartId);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CommissionPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PurchaseCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastPurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<int>(type: "int", nullable: false),
                    RecipientType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActionUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OwnerProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    FbPageLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    HasAgreedToTerms = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerProfiles_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AddOns",
                columns: table => new
                {
                    AddOnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddOns", x => x.AddOnId);
                    table.ForeignKey(
                        name: "FK_AddOns_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiscountRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    TierThreshold = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MinimumPurchases = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiscountRules_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Variant = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockLevel = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Mileage = table.Column<int>(type: "int", nullable: true),
                    FuelType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Transmission = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EngineSize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Horsepower = table.Column<int>(type: "int", nullable: true),
                    SeatingCapacity = table.Column<int>(type: "int", nullable: true),
                    ChassisNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EngineNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VisibleToCustomers = table.Column<bool>(type: "bit", nullable: false),
                    IsHidden = table.Column<bool>(type: "bit", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    ImageUrls = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Units_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Units_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AddOnsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiscountApplied = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuantityChanged = table.Column<int>(type: "int", nullable: false),
                    PreviousStock = table.Column<int>(type: "int", nullable: false),
                    NewStock = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountApplied = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AddOnsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartialPayment = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RemainingBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_Sales_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sales_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sales_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Commissions",
                columns: table => new
                {
                    CommissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CommissionPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CommissionAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CompanyId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commissions", x => x.CommissionId);
                    table.ForeignKey(
                        name: "FK_Commissions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Commissions_Companies_CompanyId1",
                        column: x => x.CompanyId1,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Commissions_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Commissions_Sales_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Sales",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    AmountPaid = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFullPayment = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    OwnerProfileId = table.Column<int>(type: "int", nullable: true),
                    UnitId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_OwnerProfiles_OwnerProfileId",
                        column: x => x.OwnerProfileId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payments_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Receipts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    OwnerId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartialPayment = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Receipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Receipts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Receipts_OwnerProfiles_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "OwnerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Receipts_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Receipts_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "LastLoginAt", "Name", "Password", "Role" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@finalwebsite.com", true, null, "System Administrator", "Admin@123", "SuperAdmin" });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "Address", "CommissionPercentage", "CreatedAt", "Description", "ImageUrl", "Name" },
                values: new object[,]
                {
                    { 1, "Tajeda Street, Makilala, North Cotabato", 2.0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Premium vehicle trading company specializing in quality pre-owned and brand new vehicles.", "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800", "Drifters Concept Vehicle Trading" },
                    { 2, "Malaang Street, Makilala, North Cotabato", 2.0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Your trusted partner for reliable and affordable vehicles with excellent customer service.", "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", "Ram Car Display" },
                    { 3, "Matalam Street, Kidapawan City, North Cotabato", 2.0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Modern vehicle marketplace offering the latest models and exceptional deals.", "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800", "Red Concept" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "LastPurchaseDate", "Name", "Password", "Phone", "PurchaseCount" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "john.smith@email.com", null, "John Smith", "Customer@123", "09171111111", 0 },
                    { 2, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "jane.doe@email.com", null, "Jane Doe", "Customer@123", "09172222222", 0 },
                    { 3, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "michael.brown@email.com", null, "Michael Brown", "Customer@123", "09173333333", 0 },
                    { 4, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sarah.johnson@email.com", null, "Sarah Johnson", "Customer@123", "09174444444", 0 },
                    { 5, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "david.lee@email.com", null, "David Lee", "Customer@123", "09175555555", 0 },
                    { 6, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "emma.wilson@email.com", null, "Emma Wilson", "Customer@123", "09176666666", 0 },
                    { 7, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "james.martinez@email.com", null, "James Martinez", "Customer@123", "09177777777", 0 },
                    { 8, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "olivia.anderson@email.com", null, "Olivia Anderson", "Customer@123", "09178888888", 0 },
                    { 9, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "william.taylor@email.com", null, "William Taylor", "Customer@123", "09179999999", 0 },
                    { 10, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sophia.thomas@email.com", null, "Sophia Thomas", "Customer@123", "09170000000", 0 }
                });

            migrationBuilder.InsertData(
                table: "OwnerProfiles",
                columns: new[] { "Id", "CompanyId", "CreatedAt", "Email", "FbPageLink", "HasAgreedToTerms", "IsVerified", "Name", "Password", "Phone", "ProfileImageUrl", "Status", "VerifiedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "juan@drifters.com", null, true, true, "Juan Dela Cruz", "Owner@123", "09171234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "maria@drifters.com", null, true, true, "Maria Santos", "Owner@123", "09181234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "pedro@drifters.com", null, true, true, "Pedro Reyes", "Owner@123", "09191234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ana@ramcar.com", null, true, true, "Ana Garcia", "Owner@123", "09201234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "carlos@ramcar.com", null, true, true, "Carlos Mendoza", "Owner@123", "09211234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "rosa@ramcar.com", null, true, true, "Rosa Fernandez", "Owner@123", "09221234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "miguel@redconcept.com", null, true, true, "Miguel Torres", "Owner@123", "09231234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "elena@redconcept.com", null, true, true, "Elena Ramos", "Owner@123", "09241234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "roberto@redconcept.com", null, true, true, "Roberto Cruz", "Owner@123", "09251234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sofia@redconcept.com", null, true, true, "Sofia Morales", "Owner@123", "09261234567", null, "Active", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "ChassisNumber", "Color", "CompanyId", "CreatedAt", "Description", "DiscountPercentage", "EngineNumber", "EngineSize", "FinalPrice", "FuelType", "Horsepower", "ImageUrls", "IsHidden", "Mileage", "Model", "OwnerId", "Price", "SeatingCapacity", "StockLevel", "Transmission", "UpdatedAt", "Variant", "VehicleName", "VisibleToCustomers", "Year" },
                values: new object[,]
                {
                    { 1, "TF2023001", "White Pearl", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "TFE2023001", "2.4L", 0m, "Diesel", 150, "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800,https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 5000, "2023", 1, 1850000m, 7, 3, "Automatic", null, "G 4x2 AT", "Toyota Fortuner", true, 2023 },
                    { 2, "HC2024001", "Rallye Red", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "HCE2024001", "1.5L", 0m, "Gasoline", 180, "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=800,https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", false, 1000, "2024", 1, 1650000m, 5, 5, "CVT", null, "RS Turbo", "Honda Civic", true, 2024 },
                    { 3, "MM2023001", "Graphite Gray", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "MME2023001", "2.4L", 0m, "Diesel", 181, "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800", false, 8000, "2023", 2, 2100000m, 7, 2, "Automatic", null, "GLS Premium 4x2", "Mitsubishi Montero Sport", true, 2023 },
                    { 4, "MC2024001", "Soul Red Crystal", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "MCE2024001", "2.5L", 0m, "Gasoline", 187, "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?w=800", false, 2000, "2024", 2, 2200000m, 5, 4, "Automatic", null, "AWD Sport", "Mazda CX-5", true, 2024 },
                    { 5, "NN2023001", "Burning Red", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "NNE2023001", "2.5L", 0m, "Diesel", 190, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 12000, "2023", 3, 1750000m, 5, 3, "Automatic", null, "VL 4x4 AT", "Nissan Navara", true, 2023 },
                    { 6, "FR2024001", "Arctic White", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "FRE2024001", "2.0L", 0m, "Diesel", 210, "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800", false, 3000, "2024", 4, 1950000m, 5, 4, "Automatic", null, "Wildtrak 4x4", "Ford Ranger", true, 2024 },
                    { 7, "HT2024001", "Phantom Black", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "HTE2024001", "2.0L", 0m, "Gasoline", 156, "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", false, 1500, "2024", 4, 1580000m, 5, 6, "Automatic", null, "2.0 GL AT", "Hyundai Tucson", true, 2024 },
                    { 8, "SV2023001", "Bright Red", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "SVE2023001", "1.4L", 0m, "Gasoline", 140, "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800", false, 7000, "2023", 5, 1250000m, 5, 5, "Automatic", null, "GLX AT", "Suzuki Vitara", true, 2023 },
                    { 9, "ID2024001", "Splash White", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "IDE2024001", "3.0L", 0m, "Diesel", 190, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 4000, "2024", 5, 1680000m, 5, 3, "Automatic", null, "LS-A 4x4 AT", "Isuzu D-Max", true, 2024 },
                    { 10, "KS2024001", "Snow White Pearl", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "KSE2024001", "2.0L", 0m, "Gasoline", 155, "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?w=800", false, 2500, "2024", 6, 1780000m, 5, 4, "Automatic", null, "EX AT", "Kia Sportage", true, 2024 },
                    { 11, "TV2024001", "Silver Metallic", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "TVE2024001", "1.5L", 0m, "Gasoline", 107, "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=800", false, 500, "2024", 7, 1050000m, 5, 8, "CVT", null, "1.5 G CVT", "Toyota Vios", true, 2024 },
                    { 12, "HCV2024001", "Platinum White Pearl", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "HCVE2024001", "1.5L", 0m, "Gasoline", 193, "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", false, 1800, "2024", 7, 2150000m, 7, 3, "CVT", null, "S CVT", "Honda CR-V", true, 2024 },
                    { 13, "MX2024001", "Red Metallic", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "MXE2024001", "1.5L", 0m, "Gasoline", 105, "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800", false, 3000, "2024", 8, 1280000m, 7, 6, "Automatic", null, "GLS Sport AT", "Mitsubishi Xpander", true, 2024 },
                    { 14, "M32024001", "Machine Gray", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "M3E2024001", "2.0L", 0m, "Gasoline", 153, "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?w=800", false, 2000, "2024", 8, 1680000m, 5, 5, "Automatic", null, "2.0 Sportback", "Mazda 3", true, 2024 },
                    { 15, "NT2023001", "Twilight Gray", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "NTE2023001", "2.5L", 0m, "Diesel", 190, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 9000, "2023", 9, 2050000m, 7, 2, "Automatic", null, "VL 4x4 AT", "Nissan Terra", true, 2023 },
                    { 16, "FE2024001", "Meteor Gray", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "FEE2024001", "2.0L", 0m, "Diesel", 210, "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800", false, 1000, "2024", 9, 2450000m, 7, 2, "Automatic", null, "Titanium+ 4x4", "Ford Everest", true, 2024 },
                    { 17, "HS2024001", "Abyss Black", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "HSE2024001", "1.5L", 0m, "Gasoline", 115, "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", false, 800, "2024", 10, 1150000m, 7, 7, "IVT", null, "GLS IVT", "Hyundai Stargazer", true, 2024 },
                    { 18, "SJ2023001", "Kinetic Yellow", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "SJE2023001", "1.5L", 0m, "Gasoline", 102, "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800", false, 6000, "2023", 10, 1350000m, 4, 3, "Automatic", null, "GLX AT", "Suzuki Jimny", true, 2023 },
                    { 19, "IM2024001", "Titanium Silver", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "IME2024001", "3.0L", 0m, "Diesel", 190, "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?w=800", false, 2500, "2024", 10, 2180000m, 7, 3, "Automatic", null, "LS-A 4x4 AT", "Isuzu mu-X", true, 2024 },
                    { 20, "KSO2024001", "Aurora Black Pearl", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "KSOE2024001", "2.2L", 0m, "Diesel", 200, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 1200, "2024", 10, 2350000m, 7, 2, "Automatic", null, "SX AT", "Kia Sorento", true, 2024 },
                    { 21, "TH2024001", "Super White", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "THE2024001", "2.8L", 0m, "Diesel", 204, "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800", false, 3500, "2024", 1, 1950000m, 5, 4, "Automatic", null, "Conquest 4x4 AT", "Toyota Hilux", true, 2024 },
                    { 22, "HA2024001", "Platinum White Pearl", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "HAE2024001", "1.5L", 0m, "Gasoline", 192, "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=800", false, 1500, "2024", 4, 2250000m, 5, 3, "CVT", null, "1.5 Turbo", "Honda Accord", true, 2024 },
                    { 23, "MMG2024001", "Red Solid", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "MMGE2024001", "1.2L", 0m, "Gasoline", 78, "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800", false, 500, "2024", 2, 850000m, 5, 10, "CVT", null, "GLS CVT", "Mitsubishi Mirage G4", true, 2024 },
                    { 24, "MC92023001", "Deep Crystal Blue", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "MC9E2023001", "2.5L", 0m, "Gasoline", 250, "https://images.unsplash.com/photo-1617531653332-bd46c24f2068?w=800", false, 8000, "2023", 5, 2850000m, 7, 1, "Automatic", null, "AWD Sport", "Mazda CX-9", true, 2023 },
                    { 25, "NP2023001", "Pearl White", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "NPE2023001", "5.6L", 0m, "Gasoline", 400, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", false, 10000, "2023", 7, 3500000m, 8, 1, "Automatic", null, "Royale", "Nissan Patrol", true, 2023 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AddOns_OwnerId",
                table: "AddOns",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Email",
                table: "Admins",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId_UserType_CreatedAt",
                table: "AuditLogs",
                columns: new[] { "UserId", "UserType", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UnitId",
                table: "CartItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_CompanyId",
                table: "Commissions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_CompanyId1",
                table: "Commissions",
                column: "CompanyId1");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_OwnerId",
                table: "Commissions",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_TransactionId",
                table: "Commissions",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_Name",
                table: "Companies",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiscountRules_OwnerId",
                table: "DiscountRules",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_UnitId",
                table: "InventoryTransactions",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RecipientId_RecipientType_IsRead",
                table: "Notifications",
                columns: new[] { "RecipientId", "RecipientType", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_OwnerProfiles_CompanyId",
                table: "OwnerProfiles",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerProfiles_Email",
                table: "OwnerProfiles",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OwnerProfileId",
                table: "Payments",
                column: "OwnerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SaleId",
                table: "Payments",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UnitId",
                table: "Payments",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_CustomerId",
                table: "Receipts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_OwnerId",
                table: "Receipts",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_ReceiptNumber",
                table: "Receipts",
                column: "ReceiptNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_SaleId",
                table: "Receipts",
                column: "SaleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_UnitId",
                table: "Receipts",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CustomerId",
                table: "Sales",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_OwnerId_CustomerId",
                table: "Sales",
                columns: new[] { "OwnerId", "CustomerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_UnitId",
                table: "Sales",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Units_ChassisNumber",
                table: "Units",
                column: "ChassisNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_CompanyId_OwnerId",
                table: "Units",
                columns: new[] { "CompanyId", "OwnerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Units_EngineNumber",
                table: "Units",
                column: "EngineNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_OwnerId",
                table: "Units",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AddOns");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "Commissions");

            migrationBuilder.DropTable(
                name: "DiscountRules");

            migrationBuilder.DropTable(
                name: "InventoryTransactions");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Receipts");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "OwnerProfiles");

            migrationBuilder.DropTable(
                name: "Companies");
        }
    }
}
