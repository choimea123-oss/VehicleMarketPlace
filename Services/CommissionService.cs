using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class CommissionService : ICommissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public CommissionService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<Commission?> CreateCommissionAsync(Commission commission)
        {
            await _unitOfWork.Commissions.AddAsync(commission);
            await _unitOfWork.SaveChangesAsync();
            return commission;
        }

        public async Task<IEnumerable<Commission>> GetCommissionsByOwnerAsync(int ownerId)
        {
            return await _context.Commissions
                .Include(c => c.Sale)
                .ThenInclude(s => s.Unit)
                .Where(c => c.OwnerId == ownerId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Commission>> GetUnpaidCommissionsByOwnerAsync(int ownerId)
        {
            return await _context.Commissions
                .Include(c => c.Sale)
                .ThenInclude(s => s.Unit)
                .Where(c => c.OwnerId == ownerId && !c.IsPaid)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> MarkCommissionAsPaidAsync(int commissionId, int adminId)
        {
            var commission = await _unitOfWork.Commissions.GetByIdAsync(commissionId);
            if (commission == null)
                return false;

            commission.IsPaid = true;
            commission.PaidAt = DateTime.UtcNow;

            _unitOfWork.Commissions.Update(commission);

            // Create audit log
            var auditLog = new AuditLog
            {
                UserId = adminId,
                UserType = "Admin",
                Action = "MarkCommissionAsPaid",
                EntityType = "Commission",
                EntityId = commissionId,
                Details = $"Commission marked as paid: ₱{commission.CommissionAmount:N2}",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.AuditLogs.AddAsync(auditLog);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
