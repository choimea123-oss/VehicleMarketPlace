using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class DiscountRuleService : IDiscountRuleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public DiscountRuleService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<IEnumerable<DiscountRule>> GetDiscountRulesByOwnerAsync(int ownerId)
        {
            return await _context.DiscountRules
                .Where(dr => dr.OwnerId == ownerId && dr.IsActive)
                .OrderBy(dr => dr.Type)
                .ThenBy(dr => dr.Percentage)
                .ToListAsync();
        }

        public async Task<DiscountRule?> AddDiscountRuleAsync(DiscountRule discountRule)
        {
            discountRule.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.DiscountRules.AddAsync(discountRule);
            await _unitOfWork.SaveChangesAsync();
            return discountRule;
        }

        public async Task<DiscountRule?> GetDiscountRuleByIdAsync(int id)
        {
            return await _context.DiscountRules
                .Include(dr => dr.Owner)
                .FirstOrDefaultAsync(dr => dr.Id == id);
        }

        public async Task<bool> UpdateDiscountRuleAsync(DiscountRule discountRule)
        {
            try
            {
                var existing = await _context.DiscountRules.FirstOrDefaultAsync(dr => dr.Id == discountRule.Id);
                if (existing == null)
                    return false;

                // Only allow updates on owned properties
                existing.Type = discountRule.Type;
                existing.Percentage = discountRule.Percentage;
                existing.MinimumPurchases = discountRule.MinimumPurchases;
                existing.Description = discountRule.Description;
                existing.IsActive = discountRule.IsActive;

                _context.DiscountRules.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Data changed or deleted by another process; signal failure to caller
                return false;
            }
        }

        public async Task<bool> DeleteDiscountRuleAsync(int id, int ownerId)
        {
            var discountRule = await _unitOfWork.DiscountRules.GetByIdAsync(id);
            if (discountRule == null || discountRule.OwnerId != ownerId)
                return false;

            _unitOfWork.DiscountRules.Remove(discountRule);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
