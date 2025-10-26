using FinalWebSite.Data;
using FinalWebSite.Models;
using FinalWebSite.Hubs;
using FinalWebSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Linq;
using System.Threading.Tasks;

namespace FinalWebSite.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<InventoryHub> _hubContext;
        private readonly INotificationService _notificationService;
        private readonly IInventoryService _inventoryService;
        private readonly ILoyaltyService _loyaltyService;

        public CheckoutController(ApplicationDbContext context, IHubContext<InventoryHub> hubContext, INotificationService notificationService, IInventoryService inventoryService, ILoyaltyService loyaltyService)
        {
            _context = context;
            _hubContext = hubContext;
            _notificationService = notificationService;
            _inventoryService = inventoryService;
            _loyaltyService = loyaltyService;
        }

        public class CheckoutRequest
        {
            public bool cartCheckout { get; set; } = false;
            public int? unitId { get; set; }
            public int[]? addOnIds { get; set; }
            public int quantity { get; set; } = 1;
            public decimal partialPayment { get; set; } = 0m;
        }

        private decimal CalculateCommissionAmount(decimal basePrice, decimal commissionPercentage)
        {
            var calculatedAmount = decimal.Round((basePrice * commissionPercentage) / 100m, 2);
            // Cap commission at ₱3,000 maximum
            return Math.Min(calculatedAmount, 3000m);
        }

        // POST: /Checkout/CreateTransaction
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTransaction([FromBody] CheckoutRequest request)
        {
            var sessionUserType = HttpContext.Session.GetString("UserType");
            var sessionUserId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sessionUserId) || sessionUserType != "Customer")
            {
                return Unauthorized(new { success = false, message = "Please login as a customer." });
            }

            if (request == null)
            {
                return BadRequest(new { success = false, message = "Invalid request." });
            }

            if (request.cartCheckout)
            {
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Unit)
                    .FirstOrDefaultAsync(c => c.CustomerId == sessionUserId);

                if (cart == null || !cart.CartItems.Any())
                {
                    return BadRequest(new { success = false, message = "Cart is empty." });
                }

                // For initial checkout, do not allocate any payment yet. Start as Pending.
                var cartTotal = cart.CartItems.Sum(ci => ci.Subtotal);
                decimal remainingToAllocate = 0m;
                // Get customer loyalty discount using LoyaltyService
                var customerId = int.Parse(sessionUserId);
                var loyaltyDiscountPct = await _loyaltyService.GetLoyaltyDiscountPercentageAsync(customerId);

                foreach (var ci in cart.CartItems)
                {
                    // Recompute line totals with discount rules (percentage/loyalty)
                    var unit = ci.Unit;
                    var unitBasePrice = unit.Price;
                    var priceAfterOwnerFinal = unit.FinalPrice > 0 ? unit.FinalPrice : unit.Price;

                    // Apply Unit discount type: Percentage or Loyalty
                    decimal appliedPct = 0m;
                    if (string.Equals(unit.DiscountType, "Percentage", StringComparison.OrdinalIgnoreCase))
                    {
                        appliedPct = unit.DiscountPercentage ?? 0m;
                    }
                    else if (string.Equals(unit.DiscountType, "Loyalty", StringComparison.OrdinalIgnoreCase))
                    {
                        appliedPct = loyaltyDiscountPct;
                    }

                    var loyaltyDiscountAmountPerUnit = decimal.Round(priceAfterOwnerFinal * (appliedPct / 100m), 2);
                    var effectiveUnitPrice = priceAfterOwnerFinal - loyaltyDiscountAmountPerUnit;

                    var lineTotal = effectiveUnitPrice * ci.Quantity + (ci.Subtotal - (unitBasePrice * ci.Quantity)); // keep add-ons from stored subtotal

                    // Start as Pending: no allocation at checkout creation time
                    var allocate = 0m;
                    var remaining = lineTotal;
                    var status = "Pending";
                    var sale = new Sale
                    {
                        CustomerId = int.Parse(sessionUserId),
                        OwnerId = ci.Unit.OwnerId,
                        UnitId = ci.UnitId,
                        AddOnsJson = ci.AddOnsJson,
                        TotalAmount = lineTotal,
                        DiscountApplied = ((unitBasePrice - priceAfterOwnerFinal) * ci.Quantity) + (loyaltyDiscountAmountPerUnit * ci.Quantity),
                        PartialPayment = allocate,
                        RemainingBalance = remaining,
                        PaymentStatus = status
                    };
                    _context.Sales.Add(sale);
                    // Create Pending Commission on creation (Pending status)
                    await _context.SaveChangesAsync();
                    var hasCommission = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                    if (!hasCommission)
                    {
                        var unitEntity = await _context.Units.FirstOrDefaultAsync(u => u.Id == ci.UnitId);
                        if (unitEntity != null)
                        {
                            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unitEntity.CompanyId);
                            var rate = company?.CommissionPercentage ?? 0m;
                            var amount = CalculateCommissionAmount(unitEntity.Price, rate);
                            _context.Commissions.Add(new Commission
                            {
                                TransactionId = sale.TransactionId,
                                OwnerId = sale.OwnerId,
                                CompanyId = unitEntity.CompanyId,
                                CommissionPercentage = rate,
                                CommissionAmount = amount,
                                IsPaid = false
                            });
                            await _context.SaveChangesAsync();
                        }
                    }
                    // Notify Owner about purchase (SignalR + Persistent)
                    await _hubContext.Clients.Group($"Owner_{sale.OwnerId}").SendAsync("ReceivePurchaseNotification", new
                    {
                        unitId = ci.UnitId,
                        vehicleName = ci.Unit.VehicleName,
                        totalAmount = sale.TotalAmount,
                        partialPayment = sale.PartialPayment,
                        remainingBalance = sale.RemainingBalance,
                        status = sale.PaymentStatus,
                        timestamp = DateTime.UtcNow
                    });
                    
                    // Create persistent notification for new purchase
                    var customer = await _context.Customers.FindAsync(sale.CustomerId);
                    if (customer != null)
                    {
                        await _notificationService.NotifyNewPurchaseAsync(
                            sale.OwnerId, 
                            customer.Name, 
                            ci.Unit.VehicleName, 
                            sale.TotalAmount
                        );
                    }
                    
                    // Update stock level (this will trigger low stock notifications if needed)
                    await _inventoryService.UpdateStockAsync(ci.UnitId, ci.Quantity, "Sold", $"Sold to {customer?.Name ?? "Customer"}");
                    // Commission reminder if fully paid
                    if (sale.PaymentStatus == "Full" || sale.RemainingBalance <= 0)
                    {
                        await _hubContext.Clients.Group($"Owner_{sale.OwnerId}").SendAsync("ReceiveCommissionReminder", new
                        {
                            unitId = ci.UnitId,
                            vehicleName = ci.Unit.VehicleName,
                            totalAmount = sale.TotalAmount,
                            message = "Commission is due for this completed sale.",
                            timestamp = DateTime.UtcNow
                        });
                    }
                }

                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();

                // Notify admins
                await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNewSaleNotification", new
                {
                    type = "CartCheckout",
                    customerId = int.Parse(sessionUserId),
                    totalItems = cart.CartItems.Count,
                    timestamp = DateTime.UtcNow
                });

                return Json(new { success = true, message = "Checkout successful! The owner will contact you soon." });
            }
            else
            {
                if (request.unitId == null)
                {
                    return BadRequest(new { success = false, message = "Unit is required." });
                }

                var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == request.unitId);
                if (unit == null)
                {
                    return NotFound(new { success = false, message = "Vehicle not found." });
                }

                decimal addOnsTotal = 0m;
                string? addOnsJson = null;
                if (request.addOnIds != null && request.addOnIds.Length > 0)
                {
                    var addOns = await _context.AddOns.Where(a => request.addOnIds.Contains(a.AddOnId) && a.IsActive).ToListAsync();
                    addOnsTotal = addOns.Sum(a => a.Price);
                    addOnsJson = JsonSerializer.Serialize(addOns.Select(a => new { a.AddOnId, a.Name, a.Price }));
                }

                var quantity = request.quantity > 0 ? request.quantity : 1;
                var priceAfterOwnerFinal = unit.FinalPrice > 0 ? unit.FinalPrice : unit.Price;

                // Determine applicable discount rule (Percentage only)
                decimal extraPct = 0m;
                var rule = await _context.DiscountRules
                    .Where(r => r.OwnerId == unit.OwnerId && r.IsActive && r.Type == "Percentage" && (r.ExpiresAt == null || r.ExpiresAt >= DateTime.UtcNow))
                    .OrderByDescending(r => r.CreatedAt)
                    .FirstOrDefaultAsync();
                if (rule != null)
                {
                    extraPct = rule.Percentage;
                }

                // Apply Unit discount type: Percentage or Loyalty
                decimal appliedPct2 = 0m;
                if (string.Equals(unit.DiscountType, "Percentage", StringComparison.OrdinalIgnoreCase))
                {
                    appliedPct2 = unit.DiscountPercentage ?? 0m;
                }
                else if (string.Equals(unit.DiscountType, "Loyalty", StringComparison.OrdinalIgnoreCase))
                {
                    // Use loyalty service for consistency
                    var customerId2 = int.Parse(sessionUserId);
                    appliedPct2 = await _loyaltyService.GetLoyaltyDiscountPercentageAsync(customerId2);
                }
                var loyaltyDiscountAmountPerUnit = decimal.Round(priceAfterOwnerFinal * (appliedPct2 / 100m), 2);
                var effectiveUnitPrice = priceAfterOwnerFinal - loyaltyDiscountAmountPerUnit;
                var lineTotal = (effectiveUnitPrice + addOnsTotal) * quantity;
                // Start as Pending for direct checkout as well (no allocation)
                var allocate = 0m;
                var remaining2 = lineTotal;
                var status2 = "Pending";
                var sale = new Sale
                {
                    CustomerId = int.Parse(sessionUserId),
                    OwnerId = unit.OwnerId,
                    UnitId = unit.Id,
                    AddOnsJson = addOnsJson,
                    TotalAmount = lineTotal,
                    DiscountApplied = ((unit.Price - priceAfterOwnerFinal) * quantity) + (loyaltyDiscountAmountPerUnit * quantity),
                    PartialPayment = allocate,
                    RemainingBalance = remaining2,
                    PaymentStatus = status2
                };
                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();
                // Create Pending Commission on creation (Pending status)
                var hasCommission2 = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                if (!hasCommission2)
                {
                    var company2 = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unit.CompanyId);
                    var rate2 = company2?.CommissionPercentage ?? 0m;
                    var amount2 = CalculateCommissionAmount(unit.Price, rate2);
                    _context.Commissions.Add(new Commission
                    {
                        TransactionId = sale.TransactionId,
                        OwnerId = sale.OwnerId,
                        CompanyId = unit.CompanyId,
                        CommissionPercentage = rate2,
                        CommissionAmount = amount2,
                        IsPaid = false
                    });
                    await _context.SaveChangesAsync();
                }
                // Notify Owner about purchase (SignalR + Persistent)
                await _hubContext.Clients.Group($"Owner_{sale.OwnerId}").SendAsync("ReceivePurchaseNotification", new
                {
                    unitId = unit.Id,
                    vehicleName = unit.VehicleName,
                    totalAmount = sale.TotalAmount,
                    partialPayment = sale.PartialPayment,
                    remainingBalance = sale.RemainingBalance,
                    status = sale.PaymentStatus,
                    timestamp = DateTime.UtcNow
                });
                
                // Create persistent notification for new purchase
                var customer2 = await _context.Customers.FindAsync(sale.CustomerId);
                if (customer2 != null)
                {
                    await _notificationService.NotifyNewPurchaseAsync(
                        sale.OwnerId, 
                        customer2.Name, 
                        unit.VehicleName, 
                        sale.TotalAmount
                    );
                }
                
                // Update stock level (this will trigger low stock notifications if needed)
                await _inventoryService.UpdateStockAsync(unit.Id, request.quantity, "Sold", $"Sold to {customer2?.Name ?? "Customer"}");
                if (sale.PaymentStatus == "Full" || sale.RemainingBalance <= 0)
                {
                    await _hubContext.Clients.Group($"Owner_{sale.OwnerId}").SendAsync("ReceiveCommissionReminder", new
                    {
                        unitId = unit.Id,
                        vehicleName = unit.VehicleName,
                        totalAmount = sale.TotalAmount,
                        message = "Commission is due for this completed sale.",
                        timestamp = DateTime.UtcNow
                    });
                }

                // Notify admins
                await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNewSaleNotification", new
                {
                    type = "DirectCheckout",
                    customerId = int.Parse(sessionUserId),
                    unitId = unit.Id,
                    ownerId = unit.OwnerId,
                    timestamp = DateTime.UtcNow
                });

                return Json(new { success = true, message = "Checkout successful! The owner will contact you soon." });
            }
        }
    }
}
