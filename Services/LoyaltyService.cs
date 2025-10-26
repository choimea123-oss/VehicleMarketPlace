using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class LoyaltyService : ILoyaltyService
    {
        private readonly ApplicationDbContext _context;
        
        // Loyalty tier rules as specified
        private readonly Dictionary<string, decimal> _loyaltyRules = new()
        {
            { "Bronze", 2.0m },   // 2%
            { "Silver", 5.0m },   // 5%
            { "Gold", 8.0m },     // 8%
            { "Platinum", 10.0m } // 10%
        };

        public LoyaltyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CalculateLoyaltyTierAsync(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return "Bronze";

            // Calculate tier based on successful purchases (Full payment status)
            var successfulPurchases = await _context.Sales
                .Where(s => s.CustomerId == customerId && s.PaymentStatus == "Full")
                .CountAsync();

            string newTier = successfulPurchases switch
            {
                >= 10 => "Platinum",
                >= 5 => "Gold",
                >= 2 => "Silver",
                _ => "Bronze"
            };

            // Update customer's tier if it changed
            if (customer.LoyaltyTier != newTier)
            {
                customer.LoyaltyTier = newTier;
                customer.PurchaseCount = successfulPurchases;
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
            }

            return newTier;
        }

        public async Task<decimal> GetLoyaltyDiscountPercentageAsync(int customerId)
        {
            var tier = await CalculateLoyaltyTierAsync(customerId);
            return _loyaltyRules.GetValueOrDefault(tier, 2.0m);
        }

        public Task<decimal> GetLoyaltyDiscountPercentageByTierAsync(string loyaltyTier)
        {
            return Task.FromResult(_loyaltyRules.GetValueOrDefault(loyaltyTier, 2.0m));
        }

        public async Task UpdateCustomerLoyaltyAsync(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return;

            // Recalculate tier and purchase count
            await CalculateLoyaltyTierAsync(customerId);
            
            // Update last purchase date
            customer.LastPurchaseDate = DateTime.UtcNow;
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<Customer?> GetCustomerWithLoyaltyAsync(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
            {
                // Ensure tier is up to date
                await CalculateLoyaltyTierAsync(customerId);
                // Refresh customer data
                customer = await _context.Customers.FindAsync(customerId);
            }
            return customer;
        }

        public Dictionary<string, decimal> GetLoyaltyTierRules()
        {
            return new Dictionary<string, decimal>(_loyaltyRules);
        }
    }
}
