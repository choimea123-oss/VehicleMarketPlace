using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IDiscountRuleService
    {
        Task<IEnumerable<DiscountRule>> GetDiscountRulesByOwnerAsync(int ownerId);
        Task<DiscountRule?> AddDiscountRuleAsync(DiscountRule discountRule);
        Task<DiscountRule?> GetDiscountRuleByIdAsync(int id);
        Task<bool> UpdateDiscountRuleAsync(DiscountRule discountRule);
        Task<bool> DeleteDiscountRuleAsync(int id, int ownerId);
    }
}
