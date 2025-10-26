using Microsoft.EntityFrameworkCore;
using FinalWebSite.Data;

public static class UpdateLoyaltyCommand
    {
        public static async Task ExecuteAsync(ApplicationDbContext context)
        {
            try
            {
                // Update existing customers to have Bronze loyalty tier
                await context.Database.ExecuteSqlRawAsync(@"
                    UPDATE Customers 
                    SET LoyaltyTier = 'Bronze' 
                    WHERE LoyaltyTier = '' OR LoyaltyTier IS NULL;
                ");

                // Update loyalty tiers based on successful purchases
                await context.Database.ExecuteSqlRawAsync(@"
                    UPDATE c
                    SET LoyaltyTier = CASE 
                        WHEN purchase_count >= 10 THEN 'Platinum'
                        WHEN purchase_count >= 5 THEN 'Gold'
                        WHEN purchase_count >= 2 THEN 'Silver'
                        ELSE 'Bronze'
                    END,
                    PurchaseCount = purchase_count
                    FROM Customers c
                    INNER JOIN (
                        SELECT 
                            CustomerId,
                            COUNT(*) as purchase_count
                        FROM Sales 
                        WHERE PaymentStatus = 'Full'
                        GROUP BY CustomerId
                    ) s ON c.Id = s.CustomerId;
                ");

                // Ensure all customers have at least Bronze tier
                await context.Database.ExecuteSqlRawAsync(@"
                    UPDATE Customers 
                    SET LoyaltyTier = 'Bronze' 
                    WHERE LoyaltyTier = '' OR LoyaltyTier IS NULL;
                ");

                Console.WriteLine("Loyalty tiers updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating loyalty tiers: {ex.Message}");
            }
        }
    }
