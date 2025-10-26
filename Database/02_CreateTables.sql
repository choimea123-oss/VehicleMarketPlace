-- =============================================
-- FinalWebSite Table Creation Script
-- Creates all 13 tables with relationships
-- For Microsoft SQL Server 2019+
-- =============================================

USE FinalWebSiteDB;
GO

-- =============================================
-- 1. Companies Table
-- =============================================
CREATE TABLE Companies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    Description NVARCHAR(2000) NULL,
    ImageUrl NVARCHAR(500) NULL,
    CommissionPercentage DECIMAL(5,2) NOT NULL DEFAULT 2.0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT CK_Companies_CommissionPercentage CHECK (CommissionPercentage >= 0 AND CommissionPercentage <= 100)
);
GO

CREATE INDEX IX_Companies_Name ON Companies(Name);
GO

PRINT 'Table Companies created successfully!';
GO

-- =============================================
-- 2. Admins Table
-- =============================================
CREATE TABLE Admins (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'Admin',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LastLoginAt DATETIME2 NULL
);
GO

CREATE INDEX IX_Admins_Email ON Admins(Email);
CREATE INDEX IX_Admins_IsActive ON Admins(IsActive);
GO

PRINT 'Table Admins created successfully!';
GO

-- =============================================
-- 3. OwnerProfiles Table
-- =============================================
CREATE TABLE OwnerProfiles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    CompanyId INT NOT NULL,
    FbPageLink NVARCHAR(500) NULL,
    Phone NVARCHAR(20) NULL,
    ProfileImageUrl NVARCHAR(500) NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    IsVerified BIT NOT NULL DEFAULT 0,
    RowVersion ROWVERSION NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_OwnerProfiles_Companies FOREIGN KEY (CompanyId) REFERENCES Companies(Id) ON DELETE CASCADE,
    CONSTRAINT CK_OwnerProfiles_Status CHECK (Status IN ('Pending', 'Approved', 'Rejected'))
);
GO

CREATE INDEX IX_OwnerProfiles_Email ON OwnerProfiles(Email);
CREATE INDEX IX_OwnerProfiles_CompanyId ON OwnerProfiles(CompanyId);
CREATE INDEX IX_OwnerProfiles_Status ON OwnerProfiles(Status);
GO

PRINT 'Table OwnerProfiles created successfully!';
GO

-- =============================================
-- 4. Customers Table
-- =============================================
CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(500) NULL,
    LoyaltyPoints INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE INDEX IX_Customers_Email ON Customers(Email);
GO

PRINT 'Table Customers created successfully!';
GO

-- =============================================
-- 5. Units (Vehicles) Table
-- =============================================
CREATE TABLE Units (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    VehicleName NVARCHAR(200) NOT NULL,
    Model NVARCHAR(100) NOT NULL,
    Variant NVARCHAR(100) NULL,
    Price DECIMAL(18,2) NOT NULL,
    StockLevel INT NOT NULL DEFAULT 0,
    Description NVARCHAR(2000) NULL,
    Year INT NOT NULL,
    Mileage INT NULL,
    FuelType NVARCHAR(50) NULL,
    Transmission NVARCHAR(50) NULL,
    Color NVARCHAR(50) NULL,
    EngineSize NVARCHAR(50) NULL,
    Horsepower INT NULL,
    SeatingCapacity INT NULL,
    ChassisNumber NVARCHAR(100) NULL,
    EngineNumber NVARCHAR(100) NULL,
    VisibleToCustomers BIT NOT NULL DEFAULT 1,
    IsHidden BIT NOT NULL DEFAULT 0,
    AddOns NVARCHAR(1000) NULL,
    CompanyId INT NOT NULL,
    OwnerId INT NOT NULL,
    ImageUrl1 NVARCHAR(500) NULL,
    ImageUrl2 NVARCHAR(500) NULL,
    ImageUrl3 NVARCHAR(500) NULL,
    ImageUrl4 NVARCHAR(500) NULL,
    ImageUrl5 NVARCHAR(500) NULL,
    ImageUrl6 NVARCHAR(500) NULL,
    ImageUrl7 NVARCHAR(500) NULL,
    ImageUrl8 NVARCHAR(500) NULL,
    ImageUrl9 NVARCHAR(500) NULL,
    ImageUrl10 NVARCHAR(500) NULL,
    RowVersion ROWVERSION NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Units_Companies FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_Units_OwnerProfiles FOREIGN KEY (OwnerId) REFERENCES OwnerProfiles(Id),
    CONSTRAINT CK_Units_Price CHECK (Price >= 0),
    CONSTRAINT CK_Units_StockLevel CHECK (StockLevel >= 0),
    CONSTRAINT CK_Units_Year CHECK (Year >= 1900 AND Year <= 2100)
);
GO

CREATE INDEX IX_Units_CompanyId ON Units(CompanyId);
CREATE INDEX IX_Units_OwnerId ON Units(OwnerId);
CREATE INDEX IX_Units_VehicleName ON Units(VehicleName);
CREATE INDEX IX_Units_Price ON Units(Price);
CREATE INDEX IX_Units_IsHidden ON Units(IsHidden);
GO

PRINT 'Table Units created successfully!';
GO

-- =============================================
-- 6. Payments Table
-- =============================================
CREATE TABLE Payments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    UnitId INT NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL,
    PaymentDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    PaymentMethod NVARCHAR(50) NOT NULL,
    IsFullPayment BIT NOT NULL DEFAULT 0,
    IsCommissionPaid BIT NOT NULL DEFAULT 0,
    CommissionPaidDate DATETIME2 NULL,
    CommissionAmount DECIMAL(18,2) NULL,
    CONSTRAINT FK_Payments_OwnerProfiles FOREIGN KEY (OwnerId) REFERENCES OwnerProfiles(Id),
    CONSTRAINT FK_Payments_Units FOREIGN KEY (UnitId) REFERENCES Units(Id),
    CONSTRAINT CK_Payments_AmountPaid CHECK (AmountPaid >= 0),
    CONSTRAINT CK_Payments_CommissionAmount CHECK (CommissionAmount IS NULL OR CommissionAmount >= 0)
);
GO

CREATE INDEX IX_Payments_OwnerId ON Payments(OwnerId);
CREATE INDEX IX_Payments_UnitId ON Payments(UnitId);
CREATE INDEX IX_Payments_PaymentDate ON Payments(PaymentDate);
CREATE INDEX IX_Payments_IsCommissionPaid ON Payments(IsCommissionPaid);
GO

PRINT 'Table Payments created successfully!';
GO

-- =============================================
-- 7. Sales Table
-- =============================================
CREATE TABLE Sales (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    UnitId INT NOT NULL,
    CustomerId INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    DiscountApplied DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentStatus NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    SaleDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Sales_OwnerProfiles FOREIGN KEY (OwnerId) REFERENCES OwnerProfiles(Id),
    CONSTRAINT FK_Sales_Units FOREIGN KEY (UnitId) REFERENCES Units(Id),
    CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT CK_Sales_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Sales_DiscountApplied CHECK (DiscountApplied >= 0),
    CONSTRAINT CK_Sales_PaymentStatus CHECK (PaymentStatus IN ('Pending', 'Partial', 'Completed', 'Cancelled'))
);
GO

CREATE INDEX IX_Sales_OwnerId ON Sales(OwnerId);
CREATE INDEX IX_Sales_UnitId ON Sales(UnitId);
CREATE INDEX IX_Sales_CustomerId ON Sales(CustomerId);
CREATE INDEX IX_Sales_SaleDate ON Sales(SaleDate);
CREATE INDEX IX_Sales_PaymentStatus ON Sales(PaymentStatus);
GO

PRINT 'Table Sales created successfully!';
GO

-- =============================================
-- 8. Commissions Table
-- =============================================
CREATE TABLE Commissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyId INT NOT NULL,
    Percentage DECIMAL(5,2) NOT NULL,
    UpdatedByAdminId INT NOT NULL,
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Commissions_Companies FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_Commissions_Admins FOREIGN KEY (UpdatedByAdminId) REFERENCES Admins(Id),
    CONSTRAINT CK_Commissions_Percentage CHECK (Percentage >= 0 AND Percentage <= 100)
);
GO

CREATE INDEX IX_Commissions_CompanyId ON Commissions(CompanyId);
CREATE INDEX IX_Commissions_UpdatedAt ON Commissions(UpdatedAt);
GO

PRINT 'Table Commissions created successfully!';
GO

-- =============================================
-- 9. DiscountRules Table
-- =============================================
CREATE TABLE DiscountRules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Percentage DECIMAL(5,2) NOT NULL,
    TierThreshold DECIMAL(18,2) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_DiscountRules_OwnerProfiles FOREIGN KEY (OwnerId) REFERENCES OwnerProfiles(Id),
    CONSTRAINT CK_DiscountRules_Type CHECK (Type IN ('Flat', 'Tiered', 'Loyalty')),
    CONSTRAINT CK_DiscountRules_Percentage CHECK (Percentage >= 0 AND Percentage <= 100)
);
GO

CREATE INDEX IX_DiscountRules_OwnerId ON DiscountRules(OwnerId);
CREATE INDEX IX_DiscountRules_Type ON DiscountRules(Type);
GO

PRINT 'Table DiscountRules created successfully!';
GO

-- =============================================
-- 10. InventoryTransactions Table
-- =============================================
CREATE TABLE InventoryTransactions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UnitId INT NOT NULL,
    ChangeType NVARCHAR(50) NOT NULL,
    QuantityChanged INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_InventoryTransactions_Units FOREIGN KEY (UnitId) REFERENCES Units(Id),
    CONSTRAINT CK_InventoryTransactions_ChangeType CHECK (ChangeType IN ('Added', 'Sold', 'Adjusted', 'Returned'))
);
GO

CREATE INDEX IX_InventoryTransactions_UnitId ON InventoryTransactions(UnitId);
CREATE INDEX IX_InventoryTransactions_CreatedAt ON InventoryTransactions(CreatedAt);
GO

PRINT 'Table InventoryTransactions created successfully!';
GO

-- =============================================
-- 11. Notifications Table
-- =============================================
CREATE TABLE Notifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RecipientId INT NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsRead BIT NOT NULL DEFAULT 0
);
GO

CREATE INDEX IX_Notifications_RecipientId ON Notifications(RecipientId);
CREATE INDEX IX_Notifications_IsRead ON Notifications(IsRead);
CREATE INDEX IX_Notifications_CreatedAt ON Notifications(CreatedAt);
GO

PRINT 'Table Notifications created successfully!';
GO

-- =============================================
-- 12. AuditLogs Table
-- =============================================
CREATE TABLE AuditLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Action NVARCHAR(200) NOT NULL,
    Details NVARCHAR(2000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_AuditLogs_Action ON AuditLogs(Action);
CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt);
GO

PRINT 'Table AuditLogs created successfully!';
GO

-- =============================================
-- 13. Receipts Table
-- =============================================
CREATE TABLE Receipts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SaleId INT NOT NULL,
    OwnerId INT NOT NULL,
    CustomerId INT NOT NULL,
    Date DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    EstablishmentName NVARCHAR(200) NOT NULL,
    UnitName NVARCHAR(200) NOT NULL,
    ChassisNumber NVARCHAR(100) NULL,
    EngineNumber NVARCHAR(100) NULL,
    PartialPayment DECIMAL(18,2) NULL,
    Balance DECIMAL(18,2) NULL,
    AddOns NVARCHAR(1000) NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    EditableFields NVARCHAR(MAX) NULL,
    PDFGenerated BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Receipts_Sales FOREIGN KEY (SaleId) REFERENCES Sales(Id),
    CONSTRAINT FK_Receipts_OwnerProfiles FOREIGN KEY (OwnerId) REFERENCES OwnerProfiles(Id),
    CONSTRAINT FK_Receipts_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT CK_Receipts_TotalPrice CHECK (TotalPrice >= 0),
    CONSTRAINT CK_Receipts_Discount CHECK (Discount >= 0)
);
GO

CREATE INDEX IX_Receipts_SaleId ON Receipts(SaleId);
CREATE INDEX IX_Receipts_OwnerId ON Receipts(OwnerId);
CREATE INDEX IX_Receipts_CustomerId ON Receipts(CustomerId);
CREATE INDEX IX_Receipts_Date ON Receipts(Date);
GO

PRINT 'Table Receipts created successfully!';
GO

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '==============================================';
PRINT 'All 13 tables created successfully!';
PRINT '==============================================';
PRINT 'Tables created:';
PRINT '1. Companies';
PRINT '2. Admins';
PRINT '3. OwnerProfiles';
PRINT '4. Customers';
PRINT '5. Units';
PRINT '6. Payments';
PRINT '7. Sales';
PRINT '8. Commissions';
PRINT '9. DiscountRules';
PRINT '10. InventoryTransactions';
PRINT '11. Notifications';
PRINT '12. AuditLogs';
PRINT '13. Receipts';
PRINT '==============================================';
GO
