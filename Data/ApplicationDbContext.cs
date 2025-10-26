using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;

namespace FinalWebSite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<OwnerProfile> OwnerProfiles { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<DiscountRule> DiscountRules { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<AddOn> AddOns { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints

            // Company configurations
            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name);
                entity.Property(e => e.CommissionPercentage).HasPrecision(5, 2);
            });

            // OwnerProfile configurations
            modelBuilder.Entity<OwnerProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                // Enforce 1:1 Owner per Company
                entity.HasIndex(e => e.CompanyId).IsUnique();
                entity.HasOne(e => e.Company)
                    .WithMany(c => c.Owners)
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Customer configurations
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Unit configurations
            modelBuilder.Entity<Unit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ChassisNumber).IsUnique();
                entity.HasIndex(e => e.EngineNumber).IsUnique();
                entity.HasIndex(e => new { e.CompanyId, e.OwnerId });
                
                entity.HasOne(e => e.Company)
                    .WithMany(c => c.Units)
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Owner)
                    .WithMany(o => o.Units)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.Price).HasPrecision(18, 2);
            });

            // Payment configurations
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Sale)
                    .WithMany()
                    .HasForeignKey(e => e.SaleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // Sale configurations
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.HasIndex(e => new { e.OwnerId, e.CustomerId });
                
                entity.HasOne(e => e.Owner)
                    .WithMany(o => o.Sales)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany(u => u.Sales)
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Sales)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
                entity.Property(e => e.PartialPayment).HasPrecision(18, 2);
                entity.Property(e => e.RemainingBalance).HasPrecision(18, 2);
                entity.Property(e => e.DiscountApplied).HasPrecision(18, 2);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // AddOn configurations
            modelBuilder.Entity<AddOn>(entity =>
            {
                entity.HasKey(e => e.AddOnId);
                entity.HasOne(e => e.Owner)
                    .WithMany(o => o.AddOns)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.Price).HasPrecision(18, 2);
            });

            // Cart configurations
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(e => e.CartId);
            });

            // CartItem configurations
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(e => e.CartItemId);
                entity.HasOne(e => e.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(e => e.CartId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
                entity.Property(e => e.DiscountApplied).HasPrecision(18, 2);
                entity.Property(e => e.Subtotal).HasPrecision(18, 2);
            });

            // Commission configurations
            modelBuilder.Entity<Commission>(entity =>
            {
                entity.HasKey(e => e.CommissionId);
                entity.HasOne(e => e.Sale)
                    .WithMany()
                    .HasForeignKey(e => e.TransactionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Owner)
                    .WithMany()
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CommissionPercentage).HasPrecision(5, 2);
                entity.Property(e => e.CommissionAmount).HasPrecision(18, 2);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // DiscountRule configurations
            modelBuilder.Entity<DiscountRule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Owner)
                    .WithMany(o => o.DiscountRules)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.Percentage).HasPrecision(5, 2);
                entity.Property(e => e.TierThreshold).HasPrecision(18, 2);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // InventoryTransaction configurations
            modelBuilder.Entity<InventoryTransaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Unit)
                    .WithMany(u => u.InventoryTransactions)
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Notification configurations
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.RecipientId, e.RecipientType, e.IsRead });
            });

            // AuditLog configurations
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.UserType, e.CreatedAt });
            });

            // Receipt configurations
            modelBuilder.Entity<Receipt>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ReceiptNumber).IsUnique();
                
                entity.HasOne(e => e.Sale)
                    .WithOne(s => s.Receipt)
                    .HasForeignKey<Receipt>(r => r.SaleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Owner)
                    .WithMany(o => o.Receipts)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Receipts)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany(u => u.Receipts)
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.PartialPayment).HasPrecision(18, 2);
                entity.Property(e => e.Balance).HasPrecision(18, 2);
                entity.Property(e => e.TotalPrice).HasPrecision(18, 2);
                entity.Property(e => e.Discount).HasPrecision(18, 2);
                entity.Property(e => e.FinalAmount).HasPrecision(18, 2);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // Admin configurations
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Seed initial data (companies only)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Use static date to avoid model changes warning
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Companies
            modelBuilder.Entity<Company>().HasData(
                new Company
                {
                    Id = 1,
                    Name = "Drifters Concept Vehicle Trading",
                    Address = "Tajeda Street, Makilala, North Cotabato",
                    Description = "Premium vehicle trading company specializing in quality pre-owned and brand new vehicles.",
                    ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=800",
                    CommissionPercentage = 2.0m,
                    CreatedAt = seedDate
                },
                new Company
                {
                    Id = 2,
                    Name = "Ram Car Display",
                    Address = "Malaang Street, Makilala, North Cotabato",
                    Description = "Your trusted partner for reliable and affordable vehicles with excellent customer service.",
                    ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800",
                    CommissionPercentage = 2.0m,
                    CreatedAt = seedDate
                },
                new Company
                {
                    Id = 3,
                    Name = "Red Concept",
                    Address = "Matalam Street, Kidapawan City, North Cotabato",
                    Description = "Modern vehicle marketplace offering the latest models and exceptional deals.",
                    ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800",
                    CommissionPercentage = 2.0m,
                    CreatedAt = seedDate
                }
            );
        }
    }
}
