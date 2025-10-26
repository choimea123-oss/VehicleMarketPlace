using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalWebSite.Migrations
{
    /// <inheritdoc />
    public partial class SecurePasswordAndOwnerCompanyConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OwnerProfiles_CompanyId",
                table: "OwnerProfiles");

            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OwnerProfiles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.CreateIndex(
                name: "IX_OwnerProfiles_CompanyId",
                table: "OwnerProfiles",
                column: "CompanyId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OwnerProfiles_CompanyId",
                table: "OwnerProfiles");

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "LastLoginAt", "Name", "Password", "Role" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@finalwebsite.com", true, null, "System Administrator", "Admin@123", "SuperAdmin" });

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
                name: "IX_OwnerProfiles_CompanyId",
                table: "OwnerProfiles",
                column: "CompanyId");
        }
    }
}
