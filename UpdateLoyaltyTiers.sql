-- Update existing customers to have Bronze loyalty tier
UPDATE Customers 
SET LoyaltyTier = 'Bronze' 
WHERE LoyaltyTier = '' OR LoyaltyTier IS NULL;

-- Update loyalty tiers based on successful purchases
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

-- Ensure all customers have at least Bronze tier
UPDATE Customers 
SET LoyaltyTier = 'Bronze' 
WHERE LoyaltyTier = '' OR LoyaltyTier IS NULL;
