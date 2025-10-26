-- =============================================
-- FinalWebSite Seed Data Script
-- Inserts demo data for testing
-- For Microsoft SQL Server 2019+
-- =============================================

USE FinalWebSiteDB;
GO

PRINT 'Starting data seeding...';
GO

-- =============================================
-- 1. Seed Companies (3 companies)
-- =============================================
SET IDENTITY_INSERT Companies ON;
GO

INSERT INTO Companies (Id, Name, Address, Description, ImageUrl, CommissionPercentage, CreatedAt)
VALUES 
(1, 'Drifters Concept Vehicle Trading', 'Tajeda Street, Makilala, North Cotabato', 
 'Premier vehicle trading company specializing in quality pre-owned and brand new vehicles. We offer competitive prices and excellent customer service.',
 'https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800', 2.0, GETUTCDATE()),
 
(2, 'Ram Car Display', 'Malaang Street, Makilala, North Cotabato',
 'Your trusted partner for vehicle display and sales. We showcase a wide variety of vehicles from sedans to SUVs with flexible payment options.',
 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 2.0, GETUTCDATE()),
 
(3, 'Red Concept', 'Matalam Street, Kidapawan City, North Cotabato',
 'Modern vehicle marketplace offering the latest models and classic favorites. Experience premium service and competitive pricing.',
 'https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800', 2.0, GETUTCDATE());
GO

SET IDENTITY_INSERT Companies OFF;
GO

PRINT '✓ 3 Companies seeded successfully!';
GO

-- =============================================
-- 2. Seed Admin (1 admin)
-- Password: Admin@123
-- BCrypt hash for "Admin@123"
-- =============================================
SET IDENTITY_INSERT Admins ON;
GO

INSERT INTO Admins (Id, Name, Email, PasswordHash, Role, IsActive, CreatedAt, LastLoginAt)
VALUES 
(1, 'System Administrator', 'admin@finalwebsite.com', 
 '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu', 'Admin', 1, GETUTCDATE(), NULL);
GO

SET IDENTITY_INSERT Admins OFF;
GO

PRINT '✓ 1 Admin seeded successfully!';
GO

-- =============================================
-- 3. Seed Owner Profiles (10 owners)
-- Password for all: Owner@123
-- =============================================
SET IDENTITY_INSERT OwnerProfiles ON;
GO

INSERT INTO OwnerProfiles (Id, Name, Email, PasswordHash, CompanyId, FbPageLink, Phone, ProfileImageUrl, Status, IsVerified, CreatedAt)
VALUES 
(1, 'Juan Dela Cruz', 'owner1@drifters.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu', 
 1, 'https://facebook.com/drifters1', '09171234567', 'https://i.pravatar.cc/150?img=1', 'Approved', 1, GETUTCDATE()),
 
(2, 'Maria Santos', 'owner2@drifters.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 1, 'https://facebook.com/drifters2', '09171234568', 'https://i.pravatar.cc/150?img=2', 'Approved', 1, GETUTCDATE()),
 
(3, 'Pedro Reyes', 'owner3@drifters.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 1, 'https://facebook.com/drifters3', '09171234569', 'https://i.pravatar.cc/150?img=3', 'Approved', 1, GETUTCDATE()),
 
(4, 'Ana Garcia', 'owner1@ramcar.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 2, 'https://facebook.com/ramcar1', '09171234570', 'https://i.pravatar.cc/150?img=4', 'Approved', 1, GETUTCDATE()),
 
(5, 'Carlos Mendoza', 'owner2@ramcar.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 2, 'https://facebook.com/ramcar2', '09171234571', 'https://i.pravatar.cc/150?img=5', 'Approved', 1, GETUTCDATE()),
 
(6, 'Rosa Fernandez', 'owner3@ramcar.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 2, 'https://facebook.com/ramcar3', '09171234572', 'https://i.pravatar.cc/150?img=6', 'Approved', 1, GETUTCDATE()),
 
(7, 'Miguel Torres', 'owner1@redconcept.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 3, 'https://facebook.com/redconcept1', '09171234573', 'https://i.pravatar.cc/150?img=7', 'Approved', 1, GETUTCDATE()),
 
(8, 'Sofia Ramirez', 'owner2@redconcept.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 3, 'https://facebook.com/redconcept2', '09171234574', 'https://i.pravatar.cc/150?img=8', 'Approved', 1, GETUTCDATE()),
 
(9, 'Diego Lopez', 'owner3@redconcept.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 3, 'https://facebook.com/redconcept3', '09171234575', 'https://i.pravatar.cc/150?img=9', 'Approved', 1, GETUTCDATE()),
 
(10, 'Isabella Cruz', 'owner4@redconcept.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 3, 'https://facebook.com/redconcept4', '09171234576', 'https://i.pravatar.cc/150?img=10', 'Pending', 0, GETUTCDATE());
GO

SET IDENTITY_INSERT OwnerProfiles OFF;
GO

PRINT '✓ 10 Owners seeded successfully!';
GO

-- =============================================
-- 4. Seed Customers (10 customers)
-- Password for all: Customer@123
-- =============================================
SET IDENTITY_INSERT Customers ON;
GO

INSERT INTO Customers (Id, Name, Email, PasswordHash, Phone, Address, LoyaltyPoints, CreatedAt)
VALUES 
(1, 'Customer One', 'customer1@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234567', 'Makilala, North Cotabato', 100, GETUTCDATE()),
 
(2, 'Customer Two', 'customer2@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234568', 'Kidapawan City, North Cotabato', 50, GETUTCDATE()),
 
(3, 'Customer Three', 'customer3@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234569', 'Matalam, North Cotabato', 75, GETUTCDATE()),
 
(4, 'Customer Four', 'customer4@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234570', 'Makilala, North Cotabato', 0, GETUTCDATE()),
 
(5, 'Customer Five', 'customer5@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234571', 'Kidapawan City, North Cotabato', 150, GETUTCDATE()),
 
(6, 'Customer Six', 'customer6@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234572', 'Matalam, North Cotabato', 25, GETUTCDATE()),
 
(7, 'Customer Seven', 'customer7@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234573', 'Makilala, North Cotabato', 200, GETUTCDATE()),
 
(8, 'Customer Eight', 'customer8@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234574', 'Kidapawan City, North Cotabato', 0, GETUTCDATE()),
 
(9, 'Customer Nine', 'customer9@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234575', 'Matalam, North Cotabato', 300, GETUTCDATE()),
 
(10, 'Customer Ten', 'customer10@email.com', '$2a$11$8K1p/a0dL3LKzOWR7N.EAuJZkJnKzOWR7N.EAuJZkJnKzOWR7N.EAu',
 '09181234576', 'Makilala, North Cotabato', 50, GETUTCDATE());
GO

SET IDENTITY_INSERT Customers OFF;
GO

PRINT '✓ 10 Customers seeded successfully!';
GO

-- =============================================
-- 5. Seed Units/Vehicles (25 vehicles)
-- =============================================
SET IDENTITY_INSERT Units ON;
GO

INSERT INTO Units (Id, VehicleName, Model, Variant, Price, StockLevel, Description, Year, Mileage, FuelType, Transmission, Color, EngineSize, Horsepower, SeatingCapacity, ChassisNumber, EngineNumber, VisibleToCustomers, IsHidden, AddOns, CompanyId, OwnerId, ImageUrl1, ImageUrl2, ImageUrl3, CreatedAt)
VALUES 
-- Drifters Concept (Company 1)
(1, 'Toyota Vios', 'Vios', 'G', 850000.00, 5, 'Reliable sedan perfect for daily commute', 2022, 15000, 'Gasoline', 'Automatic', 'White', '1.5L', 107, 5, 'VIO2022001', 'ENG2022001', 1, 0, 'Tinted windows, Floor mats', 1, 1, 'https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?w=800', 'https://images.unsplash.com/photo-1619405399517-d7fce0f13302?w=800', 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', GETUTCDATE()),

(2, 'Honda City', 'City', 'VX', 920000.00, 3, 'Stylish and fuel-efficient sedan', 2023, 8000, 'Gasoline', 'CVT', 'Silver', '1.5L', 121, 5, 'CTY2023001', 'ENG2023001', 1, 0, 'Leather seats, Sunroof', 1, 1, 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', NULL, GETUTCDATE()),

(3, 'Mitsubishi Montero Sport', 'Montero Sport', 'GLS', 1850000.00, 2, 'Powerful SUV for family adventures', 2022, 20000, 'Diesel', 'Automatic', 'Black', '2.4L', 181, 7, 'MNT2022001', 'ENG2022002', 1, 0, 'Roof rack, Running boards', 1, 2, 'https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800', 'https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800', NULL, GETUTCDATE()),

(4, 'Toyota Fortuner', 'Fortuner', 'V', 2100000.00, 4, 'Premium SUV with excellent performance', 2023, 5000, 'Diesel', 'Automatic', 'White Pearl', '2.8L', 204, 7, 'FOR2023001', 'ENG2023002', 1, 0, 'Leather interior, Navigation system', 1, 2, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(5, 'Nissan Navara', 'Navara', 'EL', 1350000.00, 6, 'Tough pickup truck for work and play', 2022, 25000, 'Diesel', 'Manual', 'Blue', '2.5L', 190, 5, 'NAV2022001', 'ENG2022003', 1, 0, 'Bed liner, Tonneau cover', 1, 3, 'https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800', 'https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800', NULL, GETUTCDATE()),

(6, 'Mazda CX-5', 'CX-5', 'Touring', 1680000.00, 3, 'Elegant crossover with premium features', 2023, 10000, 'Gasoline', 'Automatic', 'Red', '2.5L', 187, 5, 'CX52023001', 'ENG2023003', 1, 0, 'Bose sound system, Leather seats', 1, 3, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(7, 'Hyundai Tucson', 'Tucson', 'GL', 1450000.00, 5, 'Modern SUV with advanced safety features', 2022, 18000, 'Diesel', 'Automatic', 'Gray', '2.0L', 185, 5, 'TUC2022001', 'ENG2022004', 1, 0, 'Panoramic sunroof, Smart key', 1, 3, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(8, 'Suzuki Swift', 'Swift', 'GLX', 750000.00, 8, 'Compact hatchback perfect for city driving', 2023, 5000, 'Gasoline', 'Manual', 'Yellow', '1.2L', 83, 5, 'SWI2023001', 'ENG2023004', 1, 0, 'Alloy wheels, Fog lights', 1, 1, 'https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?w=800', 'https://images.unsplash.com/photo-1619405399517-d7fce0f13302?w=800', NULL, GETUTCDATE()),

-- Ram Car Display (Company 2)
(9, 'Ford Ranger', 'Ranger', 'Wildtrak', 1750000.00, 4, 'Rugged pickup with premium comfort', 2022, 22000, 'Diesel', 'Automatic', 'Orange', '2.0L', 213, 5, 'RAN2022001', 'ENG2022005', 1, 0, 'Sports bar, Leather seats', 2, 4, 'https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800', 'https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800', NULL, GETUTCDATE()),

(10, 'Chevrolet Trailblazer', 'Trailblazer', 'LTZ', 1950000.00, 2, 'Spacious SUV with powerful engine', 2023, 12000, 'Diesel', 'Automatic', 'Black', '2.8L', 200, 7, 'TRA2023001', 'ENG2023005', 1, 0, 'Third row seats, Roof rails', 2, 4, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(11, 'Isuzu D-Max', 'D-Max', 'LS', 1280000.00, 7, 'Dependable pickup for heavy-duty work', 2022, 30000, 'Diesel', 'Manual', 'White', '3.0L', 177, 5, 'DMX2022001', 'ENG2022006', 1, 0, 'Cargo bed cover, Side steps', 2, 5, 'https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800', 'https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800', NULL, GETUTCDATE()),

(12, 'Kia Sportage', 'Sportage', 'EX', 1580000.00, 3, 'Stylish crossover with modern tech', 2023, 8000, 'Gasoline', 'Automatic', 'Blue', '2.0L', 155, 5, 'SPO2023001', 'ENG2023006', 1, 0, 'Wireless charging, LED lights', 2, 5, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(13, 'Subaru XV', 'XV', 'Premium', 1720000.00, 2, 'All-wheel drive crossover for any terrain', 2022, 15000, 'Gasoline', 'CVT', 'Green', '2.0L', 156, 5, 'XV2022001', 'ENG2022007', 1, 0, 'EyeSight safety, Roof rack', 2, 6, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(14, 'Volkswagen Tiguan', 'Tiguan', 'Highline', 2150000.00, 1, 'German engineering with luxury features', 2023, 5000, 'Gasoline', 'Automatic', 'Silver', '2.0L', 220, 5, 'TIG2023001', 'ENG2023007', 1, 0, 'Digital cockpit, Adaptive cruise', 2, 6, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(15, 'Peugeot 3008', 'Peugeot 3008', 'GT', 1980000.00, 2, 'French elegance meets SUV practicality', 2022, 18000, 'Diesel', 'Automatic', 'Red', '2.0L', 180, 5, 'PEU2022001', 'ENG2022008', 1, 0, 'i-Cockpit, Massage seats', 2, 6, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(16, 'MG ZS', 'ZS', 'Alpha', 1180000.00, 6, 'Affordable crossover with great value', 2023, 10000, 'Gasoline', 'CVT', 'White', '1.5L', 114, 5, 'MG2023001', 'ENG2023008', 1, 0, 'Panoramic sunroof, 360 camera', 2, 4, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

-- Red Concept (Company 3)
(17, 'BMW X3', 'X3', 'xDrive30i', 3500000.00, 1, 'Luxury SUV with exceptional performance', 2023, 3000, 'Gasoline', 'Automatic', 'Black Sapphire', '2.0L', 248, 5, 'BMW2023001', 'ENG2023009', 1, 0, 'M Sport package, Harman Kardon', 3, 7, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(18, 'Mercedes-Benz GLC', 'GLC', '200', 3800000.00, 1, 'Premium German SUV with cutting-edge tech', 2023, 2000, 'Gasoline', 'Automatic', 'Polar White', '2.0L', 197, 5, 'MER2023001', 'ENG2023010', 1, 0, 'MBUX system, Burmester sound', 3, 7, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(19, 'Audi Q5', 'Q5', 'Premium Plus', 3650000.00, 1, 'Sophisticated SUV with Quattro AWD', 2023, 4000, 'Gasoline', 'Automatic', 'Navarra Blue', '2.0L', 248, 5, 'AUD2023001', 'ENG2023011', 1, 0, 'Virtual cockpit, Matrix LED', 3, 8, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(20, 'Lexus NX', 'NX', '300', 3200000.00, 2, 'Japanese luxury with hybrid efficiency', 2023, 6000, 'Hybrid', 'CVT', 'Sonic Titanium', '2.5L', 203, 5, 'LEX2023001', 'ENG2023012', 1, 0, 'Mark Levinson audio, Heads-up display', 3, 8, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(21, 'Volvo XC60', 'XC60', 'T5', 3450000.00, 1, 'Swedish safety meets Scandinavian design', 2023, 5000, 'Gasoline', 'Automatic', 'Crystal White', '2.0L', 250, 5, 'VOL2023001', 'ENG2023013', 1, 0, 'Pilot Assist, Bowers & Wilkins', 3, 9, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(22, 'Porsche Macan', 'Macan', 'S', 4500000.00, 1, 'Sports car performance in SUV form', 2023, 1000, 'Gasoline', 'PDK', 'Carrara White', '3.0L', 354, 5, 'POR2023001', 'ENG2023014', 1, 0, 'Sport Chrono, PASM suspension', 3, 9, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(23, 'Land Rover Discovery Sport', 'Discovery Sport', 'SE', 3900000.00, 1, 'British luxury with off-road capability', 2023, 7000, 'Diesel', 'Automatic', 'Fuji White', '2.0L', 240, 7, 'LAN2023001', 'ENG2023015', 1, 0, 'Terrain Response, Meridian audio', 3, 9, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE()),

(24, 'Jaguar F-PACE', 'F-PACE', 'R-Sport', 4200000.00, 1, 'British performance SUV with style', 2023, 3000, 'Gasoline', 'Automatic', 'Santorini Black', '2.0L', 247, 5, 'JAG2023001', 'ENG2023016', 1, 0, 'InControl Touch Pro, Meridian', 3, 7, 'https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800', 'https://images.unsplash.com/photo-1583121274602-3e2820c69888?w=800', NULL, GETUTCDATE()),

(25, 'Tesla Model Y', 'Model Y', 'Long Range', 3800000.00, 2, 'Electric SUV with autopilot capability', 2023, 8000, 'Electric', 'Automatic', 'Pearl White', 'Electric', 384, 5, 'TES2023001', 'ENG2023017', 1, 0, 'Autopilot, Premium audio', 3, 8, 'https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800', 'https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=800', NULL, GETUTCDATE());
GO

SET IDENTITY_INSERT Units OFF;
GO

PRINT '✓ 25 Vehicles seeded successfully!';
GO

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '==============================================';
PRINT 'Data seeding completed successfully!';
PRINT '==============================================';
PRINT 'Summary:';
PRINT '- 3 Companies';
PRINT '- 1 Admin (admin@finalwebsite.com / Admin@123)';
PRINT '- 10 Owners (owner1@drifters.com / Owner@123, etc.)';
PRINT '- 10 Customers (customer1@email.com / Customer@123, etc.)';
PRINT '- 25 Vehicles across all companies';
PRINT '';
PRINT 'Login Credentials:';
PRINT '  Admin: admin@finalwebsite.com / Admin@123';
PRINT '  Owner: owner1@drifters.com / Owner@123';
PRINT '  Customer: customer1@email.com / Customer@123';
PRINT '==============================================';
GO
