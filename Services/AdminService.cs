using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public AdminService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<Dictionary<string, int>> GetDashboardStatsAsync()
        {
            var stats = new Dictionary<string, int>
            {
                ["TotalCompanies"] = await _context.Companies.CountAsync(),
                ["TotalOwners"] = await _context.OwnerProfiles.CountAsync(),
                ["ActiveOwners"] = await _context.OwnerProfiles.CountAsync(o => o.Status == "Active"),
                ["PendingOwners"] = await _context.OwnerProfiles.CountAsync(o => o.Status == "Pending"),
                ["TotalCustomers"] = await _context.Customers.CountAsync(),
                ["TotalVehicles"] = await _context.Units.CountAsync(u => !u.IsHidden && u.VisibleToCustomers),
                ["AvailableVehicles"] = await _context.Units.CountAsync(u => !u.IsHidden && u.VisibleToCustomers && u.StockLevel > 0),
                ["TotalSales"] = await _context.Sales.CountAsync(),
                ["CompletedSales"] = await _context.Sales.CountAsync(s => s.PaymentStatus == "Full"),
                ["PendingCommissions"] = await _context.Commissions.CountAsync(c => !c.IsPaid)
            };

            return stats;
        }

        public async Task<IEnumerable<OwnerProfile>> GetPendingOwnersAsync()
        {
            return await _context.OwnerProfiles
                .Include(o => o.Company)
                .Where(o => o.Status == "Pending")
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<OwnerProfile>> GetAllOwnersAsync()
        {
            return await _context.OwnerProfiles
                .Include(o => o.Company)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateCommissionAsync(int companyId, decimal percentage, int adminId)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(companyId);
            if (company == null)
                return false;

            decimal oldPercentage = company.CommissionPercentage;
            company.CommissionPercentage = percentage;

            _unitOfWork.Companies.Update(company);

            // Create audit log
            var auditLog = new AuditLog
            {
                UserId = adminId,
                UserType = "Admin",
                Action = "UpdateCommission",
                EntityType = "Company",
                EntityId = companyId,
                Details = $"Commission for {company.Name} updated from {oldPercentage}% to {percentage}%",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(auditLog);

            // Notify all owners of this company
            var owners = await _context.OwnerProfiles
                .Where(o => o.CompanyId == companyId && o.Status == "Active")
                .ToListAsync();

            foreach (var owner in owners)
            {
                var notification = new Notification
                {
                    RecipientId = owner.Id,
                    RecipientType = "Owner",
                    Message = $"Commission rate for {company.Name} has been updated to {percentage}%",
                    Type = "Info",
                    Title = "Commission Rate Updated",
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Notifications.AddAsync(notification);
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsAsync(DateTime? startDate = null, DateTime? endDate = null, string? userType = null)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.CreatedAt <= endDate.Value);

            if (!string.IsNullOrEmpty(userType))
                query = query.Where(a => a.UserType == userType);

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .Take(1000) // Limit to last 1000 records
                .ToListAsync();
        }

        public async Task<IEnumerable<Commission>> GetAllCommissionsAsync()
        {
            return await _context.Commissions
                .Include(c => c.Company)
                .Include(c => c.Owner)
                .Include(c => c.Sale)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Dictionary<string, decimal>> GetRevenueStatsAsync()
        {
            var totalSales = await _context.Sales
                .Where(s => s.PaymentStatus == "Completed")
                .SumAsync(s => s.TotalAmount);

            var totalCommissions = await _context.Commissions
                .Where(c => c.IsPaid)
                .SumAsync(c => c.CommissionAmount);

            var pendingCommissions = await _context.Commissions
                .Where(c => !c.IsPaid)
                .SumAsync(c => c.CommissionAmount);

            var stats = new Dictionary<string, decimal>
            {
                ["TotalSalesRevenue"] = totalSales,
                ["TotalCommissionsPaid"] = totalCommissions,
                ["PendingCommissions"] = pendingCommissions,
                ["TotalCommissionsExpected"] = totalCommissions + pendingCommissions
            };

            return stats;
        }

        public async Task<bool> MarkCommissionPaidAsync(int commissionId, int adminId)
        {
            var commission = await _context.Commissions
                .Include(c => c.Owner)
                .Include(c => c.Company)
                .Include(c => c.Sale)
                .FirstOrDefaultAsync(c => c.CommissionId == commissionId);

            if (commission == null)
                return false;

            if (commission.IsPaid)
                return false;

            commission.IsPaid = true;
            commission.PaidAt = DateTime.UtcNow;

            _context.Commissions.Update(commission);

            var audit = new AuditLog
            {
                UserId = adminId,
                UserType = "Admin",
                Action = "MarkCommissionPaid",
                EntityType = "Commission",
                EntityId = commissionId,
                Details = $"Marked commission as paid for Owner={commission.OwnerId}, Company={commission.CompanyId}, Amount={commission.CommissionAmount:C2}",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(audit);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}