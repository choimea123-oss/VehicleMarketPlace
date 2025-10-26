using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Services;

namespace FinalWebSite.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Admin?> GetAdminByIdAsync(int adminId)
        {
            return await _unitOfWork.Admins.GetByIdAsync(adminId);
        }

        public async Task<bool> UpdateAdminAsync(Admin admin, string? auditAction = null, string? details = null)
        {
            _unitOfWork.Admins.Update(admin);
            if (!string.IsNullOrEmpty(auditAction))
            {
                var log = new AuditLog
                {
                    UserId = admin.Id,
                    UserType = "Admin",
                    Action = auditAction,
                    EntityType = "Admin",
                    EntityId = admin.Id,
                    Details = details ?? string.Empty,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.AuditLogs.AddAsync(log);
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<Admin?> AuthenticateAdminAsync(string email, string password)
        {
            var admin = await _unitOfWork.Admins.FirstOrDefaultAsync(a => a.Email == email && a.IsActive);

            if (admin == null)
            {
                // Seed default admin if matching known credentials and not present
                if (email.Equals("admin@finalwebsite.com", StringComparison.OrdinalIgnoreCase))
                {
                    var hashed = PasswordHasher.Hash("Admin@123");
                    var newAdmin = new Admin
                    {
                        Name = "Administrator",
                        Email = "admin@finalwebsite.com",
                        Password = hashed,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.Admins.AddAsync(newAdmin);
                    await _unitOfWork.SaveChangesAsync();
                    admin = newAdmin;
                }
                else
                {
                    return null;
                }
            }

            // Verify hashed password
            if (!PasswordHasher.Verify(password, admin.Password))
                return null;

            admin.LastLoginAt = DateTime.UtcNow;
            _unitOfWork.Admins.Update(admin);
            await _unitOfWork.SaveChangesAsync();

            return admin;
        }

        public async Task<OwnerProfile?> AuthenticateOwnerAsync(string email, string password)
        {
            var owner = await _unitOfWork.OwnerProfiles.FirstOrDefaultAsync(o => o.Email == email);

            if (owner == null)
                return null;

            if (owner.Status != "Active" || !owner.IsVerified)
                return null;

            // Verify hashed password
            if (!PasswordHasher.Verify(password, owner.Password))
                return null;

            return owner;
        }

        public async Task<Customer?> AuthenticateCustomerAsync(string email, string password)
        {
            var customer = await _unitOfWork.Customers.FirstOrDefaultAsync(c => c.Email == email);

            if (customer == null)
                return null;

            // Verify hashed password
            if (!PasswordHasher.Verify(password, customer.Password))
                return null;

            return customer;
        }

        public async Task<OwnerProfile?> RegisterOwnerAsync(OwnerProfile owner, string password)
        {
            // Check if email already exists
            var existingOwner = await _unitOfWork.OwnerProfiles.FirstOrDefaultAsync(o => o.Email == owner.Email);
            if (existingOwner != null)
                return null;

            // Enforce one owner per company (unless previous status is Rejected and removed)
            var existingCompanyOwner = await _unitOfWork.OwnerProfiles.FirstOrDefaultAsync(o => o.CompanyId == owner.CompanyId && o.Status != "Rejected");
            if (existingCompanyOwner != null)
                return null;

            owner.Status = "Pending";
            owner.IsVerified = false;
            owner.CreatedAt = DateTime.UtcNow;

            // Hash password before saving
            owner.Password = PasswordHasher.Hash(password);

            await _unitOfWork.OwnerProfiles.AddAsync(owner);
            await _unitOfWork.SaveChangesAsync();

            // Audit log: owner registration
            var ownerAudit = new AuditLog
            {
                UserId = owner.Id,
                UserType = "Owner",
                Action = "RegisterOwner",
                EntityType = "OwnerProfile",
                EntityId = owner.Id,
                Details = $"Owner {owner.Name} registered for CompanyId={owner.CompanyId}",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(ownerAudit);

            // Create notification for admin
            var notification = new Notification
            {
                RecipientId = 1, // Admin
                RecipientType = "Admin",
                Message = $"New owner registration: {owner.Name} ({owner.Email})",
                Type = "Info",
                Title = "New Owner Registration",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();

            return owner;
        }

        public async Task<Customer?> RegisterCustomerAsync(Customer customer, string password)
        {
            // Check if email already exists
            var existingCustomer = await _unitOfWork.Customers.FirstOrDefaultAsync(c => c.Email == customer.Email);
            if (existingCustomer != null)
                return null;

            customer.CreatedAt = DateTime.UtcNow;

            // Hash password before saving
            customer.Password = PasswordHasher.Hash(password);

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            // Audit log: customer registration
            var audit = new AuditLog
            {
                UserId = customer.Id,
                UserType = "Customer",
                Action = "RegisterCustomer",
                EntityType = "Customer",
                EntityId = customer.Id,
                Details = $"Customer {customer.Name} registered with email {customer.Email}",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(audit);
            await _unitOfWork.SaveChangesAsync();

            return customer;
        }

        public async Task<bool> VerifyOwnerAsync(int ownerId, int adminId)
        {
            var owner = await _unitOfWork.OwnerProfiles.GetByIdAsync(ownerId);
            if (owner == null)
                return false;

            owner.Status = "Active";
            owner.IsVerified = true;
            owner.VerifiedAt = DateTime.UtcNow;

            _unitOfWork.OwnerProfiles.Update(owner);

            // Create audit log
            var auditLog = new AuditLog
            {
                UserId = adminId,
                UserType = "Admin",
                Action = "VerifyOwner",
                EntityType = "OwnerProfile",
                EntityId = ownerId,
                Details = $"Owner {owner.Name} verified and activated",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(auditLog);

            // Create notification for owner
            var notification = new Notification
            {
                RecipientId = ownerId,
                RecipientType = "Owner",
                Message = "Your account has been verified and activated. You can now start adding vehicles.",
                Type = "Success",
                Title = "Account Verified",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Notifications.AddAsync(notification);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectOwnerAsync(int ownerId, int adminId, string reason)
        {
            var owner = await _unitOfWork.OwnerProfiles.GetByIdAsync(ownerId);
            if (owner == null)
                return false;

            owner.Status = "Rejected";
            owner.IsVerified = false;

            _unitOfWork.OwnerProfiles.Update(owner);

            // Create audit log
            var auditLog = new AuditLog
            {
                UserId = adminId,
                UserType = "Admin",
                Action = "RejectOwner",
                EntityType = "OwnerProfile",
                EntityId = ownerId,
                Details = $"Owner {owner.Name} rejected. Reason: {reason}",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(auditLog);

            // Create notification for owner
            var notification = new Notification
            {
                RecipientId = ownerId,
                RecipientType = "Owner",
                Message = $"Your registration has been rejected. Reason: {reason}",
                Type = "Error",
                Title = "Registration Rejected",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Notifications.AddAsync(notification);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<object?> LoginAsync(string email, string password, string userType)
        {
            switch (userType.ToLower())
            {
                case "admin":
                    return await AuthenticateAdminAsync(email, password);
                case "owner":
                    return await AuthenticateOwnerAsync(email, password);
                case "customer":
                    return await AuthenticateCustomerAsync(email, password);
                default:
                    return null;
            }
        }

        public async Task<OwnerProfile?> GetOwnerByIdAsync(int ownerId)
        {
            return await _unitOfWork.OwnerProfiles.GetByIdAsync(ownerId);
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _unitOfWork.Customers.GetByIdAsync(customerId);
        }

        public async Task<bool> UpdateOwnerAsync(OwnerProfile owner, string? auditAction = null, string? details = null)
        {
            _unitOfWork.OwnerProfiles.Update(owner);
            if (!string.IsNullOrEmpty(auditAction))
            {
                var log = new AuditLog
                {
                    UserId = owner.Id,
                    UserType = "Owner",
                    Action = auditAction,
                    EntityType = "OwnerProfile",
                    EntityId = owner.Id,
                    Details = details ?? "",
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.AuditLogs.AddAsync(log);
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer, string? auditAction = null, string? details = null)
        {
            _unitOfWork.Customers.Update(customer);
            if (!string.IsNullOrEmpty(auditAction))
            {
                var log = new AuditLog
                {
                    UserId = customer.Id,
                    UserType = "Customer",
                    Action = auditAction,
                    EntityType = "Customer",
                    EntityId = customer.Id,
                    Details = details ?? "",
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.AuditLogs.AddAsync(log);
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
