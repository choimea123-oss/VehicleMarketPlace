using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface ILoyaltyService
    {
        Task<string> CalculateLoyaltyTierAsync(int customerId);
        Task<decimal> GetLoyaltyDiscountPercentageAsync(int customerId);
        Task<decimal> GetLoyaltyDiscountPercentageByTierAsync(string loyaltyTier);
        Task UpdateCustomerLoyaltyAsync(int customerId);
        Task<Customer?> GetCustomerWithLoyaltyAsync(int customerId);
        Dictionary<string, decimal> GetLoyaltyTierRules();
    }
}
