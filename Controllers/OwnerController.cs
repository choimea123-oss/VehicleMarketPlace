using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

using FinalWebSite.Data;
using FinalWebSite.Models;
using FinalWebSite.Services;
using FinalWebSite.Hubs;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace FinalWebSite.Controllers
{
    public class OwnerController : Controller
    {
        private readonly IInventoryService _inventoryService;
        private readonly IPaymentService _paymentService;
        private readonly IAuthService _authService;
        private readonly IHubContext<InventoryHub> _hubContext;
        private readonly ICommissionService _commissionService;
        private readonly IDiscountRuleService _discountRuleService;
        private readonly IReceiptService _receiptService;
        private readonly IReportService _reportService;
        private readonly ISaleService _saleService;
        private readonly ICompanyService _companyService;
        private readonly INotificationService _notificationService;
        private readonly ILoyaltyService _loyaltyService;
        private readonly ApplicationDbContext _context;

        public OwnerController(
            IInventoryService inventoryService,
            IPaymentService paymentService,
            IAuthService authService,
            IHubContext<InventoryHub> hubContext,
            ICommissionService commissionService,
            IDiscountRuleService discountRuleService,
            IReceiptService receiptService,
            IReportService reportService,
            ISaleService saleService,
            ICompanyService companyService,
            INotificationService notificationService,
            ILoyaltyService loyaltyService,
            ApplicationDbContext context)
        {
            _inventoryService = inventoryService;
            _paymentService = paymentService;
            _authService = authService;
            _hubContext = hubContext;
            _commissionService = commissionService;
            _discountRuleService = discountRuleService;
            _receiptService = receiptService;
            _reportService = reportService;
            _saleService = saleService;
            _companyService = companyService;
            _notificationService = notificationService;
            _loyaltyService = loyaltyService;
            _context = context;
        }

        private bool IsOwnerLoggedIn()
        {
            var userType = HttpContext.Session.GetString("UserType");
            return userType == "Owner";
        }

        private int GetOwnerId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        // GET: /Owner/AddUnit
        [HttpGet]
        public IActionResult AddUnit()
        {
            if (!IsOwnerLoggedIn()) return RedirectToAction("Login", "Account");
            var ownerId = GetOwnerId();
            var companyId = _context.OwnerProfiles.Where(o => o.Id == ownerId).Select(o => o.CompanyId).FirstOrDefault();
            var model = new Unit
            {
                OwnerId = ownerId,
                CompanyId = companyId,
                DiscountType = "None",
                FinalPrice = 0
            };
            return View(model);
        }

        // POST: /Owner/AddUnit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUnit(Unit unit)
        {
            if (!IsOwnerLoggedIn()) return RedirectToAction("Login", "Account");
            
            // Set OwnerId and CompanyId from session (these are required for foreign key constraints)
            var ownerId = GetOwnerId();
            var companyId = _context.OwnerProfiles.Where(o => o.Id == ownerId).Select(o => o.CompanyId).FirstOrDefault();
            
            unit.OwnerId = ownerId;
            unit.CompanyId = companyId;
            
            // Validate that CompanyId exists
            if (companyId <= 0)
            {
                TempData["Error"] = $"No company associated with owner ID {ownerId}. Please contact administrator to set up company association.";
                return View(unit);
            }
            
            if (!await _context.Companies.AnyAsync(c => c.Id == companyId))
            {
                TempData["Error"] = $"Company ID {companyId} does not exist in the system. Please contact administrator.";
                return View(unit);
            }
            
            // Normalize DiscountType
            unit.DiscountType = string.IsNullOrWhiteSpace(unit.DiscountType) ? "None" : unit.DiscountType;
            // Compute FinalPrice for Percentage type (preview value client-side, but persist here)
            if (string.Equals(unit.DiscountType, "Percentage", StringComparison.OrdinalIgnoreCase) && unit.DiscountPercentage.HasValue && unit.DiscountPercentage.Value > 0)
            {
                var pct = Math.Clamp(unit.DiscountPercentage.Value, 0, 100);
                var discAmt = decimal.Round(unit.Price * (pct / 100m), 2);
                unit.FinalPrice = Math.Max(0, unit.Price - discAmt);
            }
            else
            {
                // If owner provided a specific FinalPrice earlier, keep it; otherwise set equal to Price
                if (unit.FinalPrice <= 0) unit.FinalPrice = unit.Price;
            }

            if (!ModelState.IsValid)
            {
                // Add debugging information for validation errors
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();
                
                TempData["Error"] = $"Validation failed: {string.Join("; ", errors)}";
                return View(unit);
            }

            // Check for duplicate ChassisNumber and EngineNumber
            var existingChassisNumber = await _context.Units
                .AnyAsync(u => u.ChassisNumber == unit.ChassisNumber);
            if (existingChassisNumber)
            {
                ModelState.AddModelError("ChassisNumber", $"Chassis Number '{unit.ChassisNumber}' already exists. Please use a unique chassis number.");
                TempData["Error"] = $"Chassis Number '{unit.ChassisNumber}' is already in use. Please enter a unique chassis number.";
                return View(unit);
            }

            var existingEngineNumber = await _context.Units
                .AnyAsync(u => u.EngineNumber == unit.EngineNumber);
            if (existingEngineNumber)
            {
                ModelState.AddModelError("EngineNumber", $"Engine Number '{unit.EngineNumber}' already exists. Please use a unique engine number.");
                TempData["Error"] = $"Engine Number '{unit.EngineNumber}' is already in use. Please enter a unique engine number.";
                return View(unit);
            }

            try
            {
                unit.CreatedAt = DateTime.UtcNow;
                _context.Units.Add(unit);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Database error: {ex.Message}. Inner exception: {ex.InnerException?.Message}";
                return View(unit);
            }
            
            // Send notification for new vehicle added
            var company = await _context.Companies.FindAsync(unit.CompanyId);
            if (company != null)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveNewUnit", new
                {
                    unitId = unit.Id,
                    vehicleName = unit.VehicleName,
                    companyName = company.Name,
                    price = unit.FinalPrice,
                    timestamp = DateTime.UtcNow
                });
            }
            
            TempData["Success"] = "Vehicle added successfully!";
            return RedirectToAction("ManageUnits");
        }

        // GET: /Owner/EditUnit/{id}
        [HttpGet]
        public async Task<IActionResult> EditUnit(int id)
        {
            if (!IsOwnerLoggedIn()) return RedirectToAction("Login", "Account");
            var ownerId = GetOwnerId();
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == id && u.OwnerId == ownerId);
            if (unit == null)
            {
                TempData["Error"] = "Vehicle not found.";
                return RedirectToAction("ManageUnits");
            }
            return View(unit);
        }

        // POST: /Owner/EditUnit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUnit(Unit unitModel)
        {
            if (!IsOwnerLoggedIn()) return RedirectToAction("Login", "Account");
            var ownerId = GetOwnerId();
            
            // Debug: Log the model ID and other key fields
            if (unitModel.Id <= 0)
            {
                // Check if ModelState has any errors that might give us clues
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();
                
                var errorDetails = errors.Any() ? string.Join("; ", errors) : "No specific validation errors";
                TempData["Error"] = $"Invalid vehicle ID received: {unitModel.Id}. ModelState errors: {errorDetails}";
                return RedirectToAction("ManageUnits");
            }
            
            // Fetch existing unit
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == unitModel.Id);
            if (unit == null)
            {
                TempData["Error"] = $"Vehicle with ID {unitModel.Id} not found.";
                return RedirectToAction("ManageUnits");
            }
            
            // Check ownership
            if (unit.OwnerId != ownerId)
            {
                TempData["Error"] = "Access denied. You do not own this vehicle.";
                return RedirectToAction("ManageUnits");
            }

            if (!ModelState.IsValid)
            {
                return View(unitModel);
            }

            // Check for duplicate ChassisNumber and EngineNumber (excluding current unit)
            var existingChassisNumber = await _context.Units
                .AnyAsync(u => u.ChassisNumber == unitModel.ChassisNumber && u.Id != unitModel.Id);
            if (existingChassisNumber)
            {
                ModelState.AddModelError("ChassisNumber", $"Chassis Number '{unitModel.ChassisNumber}' already exists. Please use a unique chassis number.");
                TempData["Error"] = $"Chassis Number '{unitModel.ChassisNumber}' is already in use. Please enter a unique chassis number.";
                return View(unitModel);
            }

            var existingEngineNumber = await _context.Units
                .AnyAsync(u => u.EngineNumber == unitModel.EngineNumber && u.Id != unitModel.Id);
            if (existingEngineNumber)
            {
                ModelState.AddModelError("EngineNumber", $"Engine Number '{unitModel.EngineNumber}' already exists. Please use a unique engine number.");
                TempData["Error"] = $"Engine Number '{unitModel.EngineNumber}' is already in use. Please enter a unique engine number.";
                return View(unitModel);
            }

            // Update editable fields
            unit.VehicleName = unitModel.VehicleName;
            unit.Model = unitModel.Model;
            unit.Variant = unitModel.Variant;
            unit.Price = unitModel.Price;
            unit.StockLevel = unitModel.StockLevel;
            unit.Description = unitModel.Description;
            unit.Year = unitModel.Year;
            unit.Mileage = unitModel.Mileage;
            unit.FuelType = unitModel.FuelType;
            unit.Transmission = unitModel.Transmission;
            unit.Color = unitModel.Color;
            unit.EngineSize = unitModel.EngineSize;
            unit.Horsepower = unitModel.Horsepower;
            unit.SeatingCapacity = unitModel.SeatingCapacity;
            unit.ChassisNumber = unitModel.ChassisNumber;
            unit.EngineNumber = unitModel.EngineNumber;
            unit.VisibleToCustomers = unitModel.VisibleToCustomers;
            unit.IsHidden = unitModel.IsHidden;
            unit.DiscountType = string.IsNullOrWhiteSpace(unitModel.DiscountType) ? "None" : unitModel.DiscountType;
            unit.DiscountPercentage = unitModel.DiscountPercentage;

            // Recompute FinalPrice based on DiscountType/Percentage unless explicitly set by owner elsewhere
            if (string.Equals(unit.DiscountType, "Percentage", StringComparison.OrdinalIgnoreCase) && unit.DiscountPercentage.HasValue && unit.DiscountPercentage.Value > 0)
            {
                var pct = Math.Clamp(unit.DiscountPercentage.Value, 0, 100);
                var discAmt = decimal.Round(unit.Price * (pct / 100m), 2);
                unit.FinalPrice = Math.Max(0, unit.Price - discAmt);
            }
            else
            {
                unit.FinalPrice = unit.Price;
            }

            unit.UpdatedAt = DateTime.UtcNow;
            _context.Units.Update(unit);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Vehicle updated.";
            return RedirectToAction("ManageUnits");
        }

        private int GetCompanyId()
        {
            var companyIdStr = HttpContext.Session.GetString("CompanyId");
            return int.TryParse(companyIdStr, out int companyId) ? companyId : 0;
        }

        private decimal CalculateCommissionAmount(decimal basePrice, decimal commissionPercentage)
        {
            var calculatedAmount = decimal.Round((basePrice * commissionPercentage) / 100m, 2);
            // Cap commission at ₱3,000 maximum
            return Math.Min(calculatedAmount, 3000m);
        }

        // GET: Owner/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var allUnits = await _context.Units.Where(u => u.OwnerId == ownerId).ToListAsync();
            var recentUnits = allUnits.Take(5);

            var salesQ = _context.Sales.Where(s => s.OwnerId == ownerId);
            var commissionsQ = _context.Commissions.Where(c => c.OwnerId == ownerId);

            ViewBag.TotalUnits = allUnits.Count;
            ViewBag.AvailableUnits = allUnits.Count(u => !u.IsHidden && u.VisibleToCustomers && u.StockLevel > 0);
            ViewBag.TotalSales = await salesQ.CountAsync();
            ViewBag.LowStockUnits = allUnits.Count(u => u.StockLevel <= 2 && !u.IsHidden);
            // Calculate comprehensive revenue data
            var salesList = await salesQ.ToListAsync();
            
            // Total potential revenue (all sales)
            var totalPotentialRevenue = salesList.Sum(s => s.TotalAmount);
            
            // Actual received revenue (payments made)
            var actualRevenue = salesList.Sum(s => s.PartialPayment);
            
            // Pending revenue (remaining balances)
            var pendingRevenue = salesList.Sum(s => s.RemainingBalance);
            
            ViewBag.TotalRevenue = actualRevenue; // Show actual received revenue
            ViewBag.PotentialRevenue = totalPotentialRevenue; // For additional display
            ViewBag.PendingRevenue = pendingRevenue; // Outstanding amounts
            ViewBag.PendingCommission = await commissionsQ.Where(c => !c.IsPaid).SumAsync(c => (decimal?)c.CommissionAmount) ?? 0m;
            ViewBag.PaidCommission = await commissionsQ.Where(c => c.IsPaid).SumAsync(c => (decimal?)c.CommissionAmount) ?? 0m;
            ViewBag.RecentUnits = recentUnits;

            return View();
        }

        // GET: Owner/ManageUnits
        public async Task<IActionResult> ManageUnits()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var units = await _inventoryService.GetUnitsByOwnerAsync(ownerId);

            return View(units);
        }

        // POST: Owner/HideUnit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HideUnit(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var result = await _inventoryService.HideUnitAsync(id, ownerId);

            if (result)
            {
                TempData["Success"] = "Vehicle hidden successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to hide vehicle.";
            }

            return RedirectToAction("ManageUnits");
        }

        // GET: Owner/ActiveDiscountRules
        [HttpGet]
        public async Task<IActionResult> ActiveDiscountRules()
        {
            if (!IsOwnerLoggedIn())
            {
                return Unauthorized();
            }

            int ownerId = GetOwnerId();
            var rules = await _context.DiscountRules
                .Where(r => r.OwnerId == ownerId && r.IsActive && r.Type == "Percentage" && (r.ExpiresAt == null || r.ExpiresAt >= DateTime.UtcNow))
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new {
                    r.Id,
                    r.Type,
                    r.Percentage,
                    r.MinimumPurchases,
                    Label = $"Percentage - {r.Percentage:N0}%"
                })
                .ToListAsync();

            return Json(new { success = true, items = rules });
        }

        // POST: Owner/UnhideUnit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnhideUnit(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var result = await _inventoryService.UnhideUnitAsync(id, ownerId);

            if (result)
            {
                TempData["Success"] = "Vehicle unhidden successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to unhide vehicle.";
            }

            return RedirectToAction("ManageUnits");
        }

        // POST: Owner/DeleteUnit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnit(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var result = await _inventoryService.DeleteUnitAsync(id, ownerId);

            if (result)
            {
                TempData["Success"] = "Vehicle deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete vehicle.";
            }

            return RedirectToAction("ManageUnits");
        }

        // GET: Owner/Payments
        public async Task<IActionResult> Payments()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            
            // First, migrate existing receipts to payment records if needed
            await MigrateExistingReceiptsToPayments(ownerId);
            
            var sales = await _saleService.GetSalesByOwnerAsync(ownerId);
            var payments = new List<Payment>();
            foreach (var sale in sales)
            {
                payments.AddRange(await _paymentService.GetPaymentsBySaleAsync(sale.TransactionId));
            }

            return View(payments);
        }

        // Helper method to migrate existing receipts to payment records
        private async Task MigrateExistingReceiptsToPayments(int ownerId)
        {
            try
            {
                // Get all receipts for this owner that don't have corresponding payment records
                var receiptsWithoutPayments = await _context.Receipts
                    .Include(r => r.Sale)
                    .Where(r => r.OwnerId == ownerId && r.PartialPayment > 0)
                    .Where(r => !_context.Payments.Any(p => p.SaleId == r.SaleId))
                    .ToListAsync();

                foreach (var receipt in receiptsWithoutPayments)
                {
                    // Create payment record based on receipt data
                    var payment = new Payment
                    {
                        SaleId = receipt.SaleId,
                        AmountPaid = receipt.PartialPayment,
                        PaymentDate = receipt.CreatedAt,
                        IsFullPayment = receipt.Balance <= 0,
                        Notes = $"Migrated from existing receipt (Receipt #{receipt.ReceiptNumber})",
                        CreatedAt = receipt.CreatedAt
                    };
                    
                    _context.Payments.Add(payment);
                }

                // Also check for sales with payments but no receipts
                var salesWithPaymentsNoReceipts = await _context.Sales
                    .Where(s => s.OwnerId == ownerId && s.PartialPayment > 0)
                    .Where(s => !_context.Receipts.Any(r => r.SaleId == s.TransactionId))
                    .Where(s => !_context.Payments.Any(p => p.SaleId == s.TransactionId))
                    .ToListAsync();

                foreach (var sale in salesWithPaymentsNoReceipts)
                {
                    // Create payment record based on sale data
                    var payment = new Payment
                    {
                        SaleId = sale.TransactionId,
                        AmountPaid = sale.PartialPayment,
                        PaymentDate = sale.CreatedAt,
                        IsFullPayment = sale.PaymentStatus == "Full",
                        Notes = $"Migrated from existing sale (Transaction #{sale.TransactionId})",
                        CreatedAt = sale.CreatedAt
                    };
                    
                    _context.Payments.Add(payment);
                }

                if (receiptsWithoutPayments.Any() || salesWithPaymentsNoReceipts.Any())
                {
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Log error but don't break the payment history page
                // In a real application, you'd log this properly
                System.Diagnostics.Debug.WriteLine($"Error migrating payments: {ex.Message}");
            }
        }

        // GET: Owner/Notifications
        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var items = await _context.Notifications
                .Where(n => n.RecipientType == "Owner" && n.RecipientId == ownerId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(200)
                .ToListAsync();

            return View(items);
        }

        // POST: Owner/Notifications/MarkAsRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var notif = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.RecipientType == "Owner" && n.RecipientId == ownerId);
            if (notif != null && !notif.IsRead)
            {
                notif.IsRead = true;
                notif.ReadAt = DateTime.UtcNow;
                _context.Notifications.Update(notif);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Notifications");
        }

        // GET: Owner/StockReport
        [HttpGet]
        public async Task<IActionResult> StockReport()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var units = await _inventoryService.GetUnitsByOwnerAsync(ownerId);

            var low = units.Where(u => u.StockLevel <= 2).ToList();
            var moderate = units.Where(u => u.StockLevel > 2 && u.StockLevel <= 5).ToList();
            var high = units.Where(u => u.StockLevel > 5).ToList();

            ViewBag.LowCount = low.Count;
            ViewBag.ModerateCount = moderate.Count;
            ViewBag.HighCount = high.Count;
            ViewBag.TotalCount = units.Count();

            return View(units);
        }

        // GET: Owner/ExportStockCsv
        [HttpGet]
        public async Task<IActionResult> ExportStockCsv()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            int ownerId = GetOwnerId();
            var units = await _inventoryService.GetUnitsByOwnerAsync(ownerId);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Vehicle,Model,Variant,Stock,Price,FinalPrice,Visible");
            foreach (var u in units)
            {
                sb.AppendLine($"{Escape(u.VehicleName)},{Escape(u.Model)},{Escape(u.Variant)},{u.StockLevel},{u.Price},{u.FinalPrice},{(u.VisibleToCustomers ? "Yes" : "No")}");
            }
            return File(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"stock_report_{DateTime.UtcNow:yyyyMMdd}.csv");

            static string Escape(string? v)
            {
                v ??= string.Empty;
                if (v.Contains(',') || v.Contains('"'))
                {
                    v = "\"" + v.Replace("\"", "\"\"") + "\"";
                }
                return v;
            }
        }

        // GET: Owner/PrintStockReport
        [HttpGet]
        public async Task<IActionResult> PrintStockReport()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            int ownerId = GetOwnerId();
            var units = await _inventoryService.GetUnitsByOwnerAsync(ownerId);
            ViewBag.Print = true;
            return View("StockReport", units);
        }

        // POST: Owner/Notifications/MarkAllRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var unread = await _context.Notifications
                .Where(n => n.RecipientType == "Owner" && n.RecipientId == ownerId && !n.IsRead)
                .ToListAsync();
            if (unread.Count > 0)
            {
                foreach (var n in unread)
                {
                    n.IsRead = true;
                    n.ReadAt = DateTime.UtcNow;
                }
                _context.Notifications.UpdateRange(unread);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Notifications");
        }

        // POST: Owner/MarkCommissionPaid/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> MarkCommissionPaid(int commissionId)
        //{
        //    if (!IsOwnerLoggedIn())
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    int ownerId = GetOwnerId();
        //    var result = await _commissionService.MarkCommissionAsPaidAsync(commissionId, ownerId);

        //    if (result)
        //    {
        //        TempData["Success"] = "Commission marked as paid!";
        //    }
        //    else
        //    {
        //        TempData["Error"] = "Failed to mark commission as paid.";
        //    }

        //    return RedirectToAction("OutstandingPayments");
        //}

        // GET: Owner/DiscountRules
        public async Task<IActionResult> DiscountRules()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var discountRules = await _discountRuleService.GetDiscountRulesByOwnerAsync(ownerId);

            return View(discountRules);
        }

        // GET: Owner/AddDiscountRule
        [HttpGet]
        public IActionResult AddDiscountRule()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: Owner/AddDiscountRule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDiscountRule(DiscountRule discountRule)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(discountRule);
            }

            int ownerId = GetOwnerId();
            discountRule.OwnerId = ownerId;

            var result = await _discountRuleService.AddDiscountRuleAsync(discountRule);

            if (result != null)
            {
                TempData["Success"] = "Discount rule added successfully!";
                return RedirectToAction("DiscountRules");
            }

            TempData["Error"] = "Failed to add discount rule.";
            return View(discountRule);
        }

        // GET: Owner/EditDiscountRule/5
        [HttpGet]
        public async Task<IActionResult> EditDiscountRule(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var discountRule = await _discountRuleService.GetDiscountRuleByIdAsync(id);

            if (discountRule == null || discountRule.OwnerId != ownerId)
            {
                TempData["Error"] = "Discount rule not found or access denied.";
                return RedirectToAction("DiscountRules");
            }

            return View(discountRule);
        }

        // POST: Owner/EditDiscountRule/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDiscountRule(int id, DiscountRule discountRule)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != discountRule.Id)
            {
                return NotFound();
            }

            int ownerId = GetOwnerId();
            if (discountRule.OwnerId != ownerId)
            {
                TempData["Error"] = "Access denied.";
                return RedirectToAction("DiscountRules");
            }

            var result = await _discountRuleService.UpdateDiscountRuleAsync(discountRule);

            if (result)
            {
                TempData["Success"] = "Discount rule updated successfully!";
                return RedirectToAction("DiscountRules");
            }

            TempData["Error"] = "Failed to update discount rule.";
            return View(discountRule);
        }

        // POST: Owner/DeleteDiscountRule/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDiscountRule(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var result = await _discountRuleService.DeleteDiscountRuleAsync(id, ownerId);

            if (result)
            {
                TempData["Success"] = "Discount rule deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete discount rule.";
            }

            return RedirectToAction("DiscountRules");
        }

        // GET: Owner/TransactionHistory
        public async Task<IActionResult> TransactionHistory(DateTime? startDate, DateTime? endDate, string? status)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();

            var sales = await _saleService.GetSalesByOwnerAsync(ownerId);

            if (startDate.HasValue)
            {
                sales = sales.Where(s => s.CreatedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                sales = sales.Where(s => s.CreatedAt <= endDate.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                sales = sales.Where(s => s.PaymentStatus == status);
            }

            // Get commission and receipt data for each sale
            var salesWithCommissions = new List<dynamic>();
            foreach (var sale in sales)
            {
                var commission = await _context.Commissions
                    .FirstOrDefaultAsync(c => c.TransactionId == sale.TransactionId);
                
                var receipt = await _context.Receipts
                    .FirstOrDefaultAsync(r => r.SaleId == sale.TransactionId);
                
                salesWithCommissions.Add(new
                {
                    TransactionId = sale.TransactionId,
                    CreatedAt = sale.CreatedAt,
                    Unit = sale.Unit,
                    Customer = sale.Customer,
                    PaymentStatus = sale.PaymentStatus,
                    TotalAmount = sale.TotalAmount,
                    DiscountApplied = sale.DiscountApplied,
                    PartialPayment = sale.PartialPayment,
                    RemainingBalance = sale.RemainingBalance,
                    CommissionAmount = commission?.CommissionAmount ?? 0m,
                    CommissionPercentage = commission?.CommissionPercentage ?? 0m,
                    Receipt = receipt
                });
            }

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            return View(salesWithCommissions);
        }

        // GET: Owner/Receipts
        public async Task<IActionResult> Receipts()
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var sales = await _saleService.GetSalesByOwnerAsync(ownerId);
            return View(sales);
        }

        // POST: Owner/GenerateReceipt/{saleId}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateReceipt(int saleId, string? paymentType)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var sale = await _saleService.GetSaleByIdAsync(saleId);
            if (sale == null || sale.OwnerId != ownerId)
            {
                TempData["Error"] = "Sale not found or access denied.";
                return RedirectToAction("Receipts");
            }

            // If a receipt already exists, apply paymentType if provided, then go to edit
            if (sale.Receipt != null)
            {
                var choice = (paymentType ?? string.Empty).Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(choice))
                {
                    var existingReceipt = await _context.Receipts.FirstOrDefaultAsync(r => r.Id == sale.Receipt.Id);
                    if (existingReceipt != null)
                    {
                        if (choice == "full")
                        {
                            // Use FinalAmount when present; else fallback to TotalPrice or Sale.TotalAmount
                            var finalToPay = existingReceipt.FinalAmount > 0 ? existingReceipt.FinalAmount
                                : (existingReceipt.TotalPrice > 0 ? existingReceipt.TotalPrice : sale.TotalAmount);
                            existingReceipt.PartialPayment = finalToPay;
                            existingReceipt.Balance = 0m;
                            sale.PartialPayment = finalToPay;
                            sale.RemainingBalance = 0m;
                            sale.PaymentStatus = "Full";
                            
                            // Create Payment record for full payment
                            var fullPayment = new Payment
                            {
                                SaleId = sale.TransactionId,
                                AmountPaid = finalToPay,
                                PaymentDate = DateTime.UtcNow,
                                IsFullPayment = true,
                                Notes = "Full payment via receipt generation",
                                CreatedAt = DateTime.UtcNow
                            };
                            _context.Payments.Add(fullPayment);
                        }
                        else if (choice == "partial")
                        {
                            // Update existing receipt using provided partialAmount if present
                            var amtStr = Request?.Form["partialAmount"].ToString();
                            if (decimal.TryParse(amtStr, out var partAmt) && partAmt >= 0)
                            {
                                var final = existingReceipt.FinalAmount;
                                var newBal = Math.Max(0m, final - partAmt);
                                existingReceipt.PartialPayment = partAmt;
                                existingReceipt.Balance = newBal;
                                sale.PartialPayment = partAmt;
                                sale.RemainingBalance = newBal;
                                
                                // Create Payment record for partial payment
                                var partialPayment = new Payment
                                {
                                    SaleId = sale.TransactionId,
                                    AmountPaid = partAmt,
                                    PaymentDate = DateTime.UtcNow,
                                    IsFullPayment = false,
                                    Notes = $"Partial payment via receipt generation (Balance: ₱{newBal:N2})",
                                    CreatedAt = DateTime.UtcNow
                                };
                                _context.Payments.Add(partialPayment);
                            }
                            // Mark status as Partial per requirement
                            sale.PaymentStatus = "Partial";
                        }
                        _context.Receipts.Update(existingReceipt);
                        _context.Sales.Update(sale);
                        await _context.SaveChangesAsync();
                    }
                }
                return RedirectToAction("EditReceipt", new { id = sale.Receipt.Id });
            }

            // Safety check: query receipt by SaleId in case navigation isn't loaded
            var existing = await _context.Receipts.FirstOrDefaultAsync(r => r.SaleId == sale.TransactionId);
            if (existing != null)
            {
                return RedirectToAction("EditReceipt", new { id = existing.Id });
            }

            try
            {
                // Create a new receipt from sale data
                // Validate related entities to avoid FK errors
                var ownerExists = await _context.OwnerProfiles.AnyAsync(o => o.Id == sale.OwnerId);
                var customerExists = await _context.Customers.AnyAsync(c => c.Id == sale.CustomerId);
                // Sale.UnitId is non-nullable int; fetch unit and allow null if not found
                Unit? unitEntity = await _context.Units.FindAsync(sale.UnitId);

                if (!ownerExists || !customerExists)
                {
                    TempData["Error"] = "Failed to generate receipt: owner or customer record is missing.";
                    return RedirectToAction("Receipts");
                }

                // Compute defaults from sale
                var totalPrice = sale.TotalAmount + sale.DiscountApplied;
                var discount = sale.DiscountApplied;
                var finalAmount = sale.TotalAmount;
                decimal partial = sale.PartialPayment;
                decimal balance = sale.RemainingBalance;

                var choice = (paymentType ?? "").Trim().ToLowerInvariant();
                if (choice == "full")
                {
                    // Full payment: mark as fully paid
                    var finalToPay = finalAmount > 0 ? finalAmount : (totalPrice > 0 ? totalPrice : sale.TotalAmount);
                    partial = finalToPay;
                    balance = 0m;
                    sale.PartialPayment = partial;
                    sale.RemainingBalance = 0m;
                    sale.PaymentStatus = "Full";
                    _context.Sales.Update(sale);
                    await _context.SaveChangesAsync();

                    // Ensure commission exists (Pending)
                    var hasCommission = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                    if (!hasCommission)
                    {
                        var unitForComm = await _context.Units.FirstOrDefaultAsync(u => u.Id == sale.UnitId);
                        if (unitForComm != null)
                        {
                            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unitForComm.CompanyId);
                            var rate = company?.CommissionPercentage ?? 0m;
                            var amount = CalculateCommissionAmount(unitForComm.Price, rate);
                            var commission = new Commission
                            {
                                TransactionId = sale.TransactionId,
                                OwnerId = sale.OwnerId,
                                CompanyId = unitForComm.CompanyId,
                                CommissionPercentage = rate,
                                CommissionAmount = amount,
                                IsPaid = false
                            };
                            _context.Commissions.Add(commission);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                else if (choice == "partial")
                {
                    // Partial payment: use provided partialAmount if present
                    var amtStr = Request?.Form["partialAmount"].ToString();
                    if (decimal.TryParse(amtStr, out var partAmt) && partAmt >= 0)
                    {
                        partial = partAmt;
                        balance = Math.Max(0m, finalAmount - partAmt);
                        sale.PartialPayment = partial;
                        sale.RemainingBalance = balance;
                    }
                    sale.PaymentStatus = "Partial";
                    _context.Sales.Update(sale);
                    await _context.SaveChangesAsync();
                }
                // Ensure commission exists (Pending) when any payment occurs
                if (partial > 0)
                {
                    var hasCommission = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                    if (!hasCommission)
                    {
                        var unitForComm = await _context.Units.FirstOrDefaultAsync(u => u.Id == sale.UnitId);
                        if (unitForComm != null)
                        {
                            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unitForComm.CompanyId);
                            var rate = company?.CommissionPercentage ?? 0m;
                            var amount = CalculateCommissionAmount(unitForComm.Price, rate);
                            var commission = new Commission
                            {
                                TransactionId = sale.TransactionId,
                                OwnerId = sale.OwnerId,
                                CompanyId = unitForComm.CompanyId,
                                CommissionPercentage = rate,
                                CommissionAmount = amount,
                                IsPaid = false
                            };
                            _context.Commissions.Add(commission);
                            await _context.SaveChangesAsync();
                        }
                    }
                }

                var receipt = new Receipt
                {
                    SaleId = sale.TransactionId,
                    OwnerId = sale.OwnerId,
                    CustomerId = sale.CustomerId,
                    UnitId = unitEntity != null ? unitEntity.Id : (int?)null,
                    Date = DateTime.UtcNow,
                    TotalPrice = totalPrice,
                    Discount = discount,
                    FinalAmount = finalAmount,
                    PartialPayment = partial,
                    Balance = balance,
                    ReceiptNumber = $"R-{DateTime.UtcNow:yyyyMMddHHmmss}-{sale.TransactionId}"
                };

                var created = await _receiptService.CreateReceiptAsync(receipt);
                // Ensure commission exists on receipt creation if any payment (partial>0) or full selected
                var ensureCommission = (partial > 0) || balance == 0m;
                if (ensureCommission && unitEntity != null)
                {
                    var hasCommission2 = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                    if (!hasCommission2)
                    {
                        var company2 = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unitEntity.CompanyId);
                        var rate2 = company2?.CommissionPercentage ?? 0m;
                        var amount2 = CalculateCommissionAmount(unitEntity.Price, rate2);
                        _context.Commissions.Add(new Commission
                        {
                            TransactionId = sale.TransactionId,
                            OwnerId = sale.OwnerId,
                            CompanyId = unitEntity.CompanyId,
                            CommissionPercentage = rate2,
                            CommissionAmount = amount2,
                            IsPaid = false
                        });
                        await _context.SaveChangesAsync();
                    }
                }
                TempData["Success"] = "Receipt generated.";
                return RedirectToAction("EditReceipt", new { id = created.Id });
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = $"Failed to generate receipt: {ex.InnerException?.Message ?? ex.Message}";
                return RedirectToAction("Receipts");
            }
        }

        // GET: Owner/EditReceipt/5
        [HttpGet]
        public async Task<IActionResult> EditReceipt(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var receipt = await _receiptService.GetReceiptByIdAsync(id);

            if (receipt == null || receipt.OwnerId != ownerId)
            {
                TempData["Error"] = "Receipt not found or access denied.";
                return RedirectToAction("TransactionHistory");
            }

            return View(receipt);
        }

        // POST: Owner/EditReceipt/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditReceipt(int id, Receipt receipt, decimal? paymentAmount, decimal? discountPercent)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != receipt.Id)
            {
                return NotFound();
            }

            int ownerId = GetOwnerId();
            if (receipt.OwnerId != ownerId)
            {
                TempData["Error"] = "Access denied.";
                return RedirectToAction("TransactionHistory");
            }

            // Load existing and apply controlled updates
            var existing = await _receiptService.GetReceiptByIdAsync(id);
            if (existing == null || existing.OwnerId != ownerId)
            {
                TempData["Error"] = "Receipt not found or access denied.";
                return RedirectToAction("TransactionHistory");
            }

            // Update editable numeric fields
            existing.TotalPrice = receipt.TotalPrice;
            
            // Enhanced discount processing - prioritize percentage over direct amount
            if (discountPercent.HasValue && discountPercent.Value > 0)
            {
                // Use percentage-based discount calculation
                var pct = Math.Max(0m, Math.Min(100m, discountPercent.Value));
                existing.Discount = Math.Round(existing.TotalPrice * (pct / 100m), 2);
            }
            else if (receipt.Discount >= 0)
            {
                // Use direct discount amount, but ensure it doesn't exceed total price
                existing.Discount = Math.Min(receipt.Discount, existing.TotalPrice);
            }
            else
            {
                existing.Discount = 0;
            }
            
            // Compute final amount (ensure it's never negative)
            existing.FinalAmount = Math.Max(0, existing.TotalPrice - existing.Discount);

            // Enhanced payment processing - ensure partial payment doesn't exceed final amount
            if (paymentAmount.HasValue && paymentAmount.Value > 0)
            {
                // Add payment amount to existing partial payment
                var oldPartialPayment = existing.PartialPayment;
                existing.PartialPayment = Math.Min(existing.PartialPayment + paymentAmount.Value, existing.FinalAmount);
                
                // Create Payment record for the additional payment
                var actualPaymentAdded = existing.PartialPayment - oldPartialPayment;
                if (actualPaymentAdded > 0)
                {
                    var payment = new Payment
                    {
                        SaleId = existing.SaleId,
                        AmountPaid = actualPaymentAdded,
                        PaymentDate = DateTime.UtcNow,
                        IsFullPayment = existing.PartialPayment >= existing.FinalAmount,
                        Notes = $"Payment added via receipt edit (Total paid: ₱{existing.PartialPayment:N2})",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Payments.Add(payment);
                }
            }
            else if (receipt.PartialPayment >= 0)
            {
                // Use direct partial payment amount, but cap it at final amount
                existing.PartialPayment = Math.Min(receipt.PartialPayment, existing.FinalAmount);
            }
            else
            {
                existing.PartialPayment = 0;
            }

            // Automatically calculate balance (always non-negative)
            existing.Balance = Math.Max(0, existing.FinalAmount - existing.PartialPayment);

            // Automatically update sale status based on payment
            var sale = await _context.Sales.FirstOrDefaultAsync(s => s.TransactionId == existing.SaleId);
            if (sale != null)
            {
                sale.RemainingBalance = existing.Balance;
                sale.PartialPayment = existing.PartialPayment;
                sale.TotalAmount = existing.FinalAmount;
                sale.DiscountApplied = existing.Discount; // Update discount in sale record
                
                // Automatic payment status determination
                if (existing.Balance <= 0 && existing.PartialPayment >= existing.FinalAmount)
                {
                    sale.PaymentStatus = "Full";
                }
                else if (existing.PartialPayment > 0 && existing.Balance > 0)
                {
                    sale.PaymentStatus = "Partial";
                }
                else
                {
                    sale.PaymentStatus = "Pending";
                }
                
                _context.Sales.Update(sale);
            }

            var result = await _receiptService.UpdateReceiptAsync(existing);

            // Safeguard: Ensure commission exists for any monetary transaction (Partial > 0 or Full with Balance == 0)
            if (sale != null && (existing.PartialPayment > 0 || existing.Balance <= 0))
            {
                var hasCommissionEdit = await _context.Commissions.AnyAsync(c => c.TransactionId == sale.TransactionId);
                if (!hasCommissionEdit)
                {
                    var unitForCommEdit = await _context.Units.FirstOrDefaultAsync(u => u.Id == sale.UnitId);
                    if (unitForCommEdit != null)
                    {
                        var companyEdit = await _context.Companies.FirstOrDefaultAsync(c => c.Id == unitForCommEdit.CompanyId);
                        var rateEdit = companyEdit?.CommissionPercentage ?? 0m;
                        var amountEdit = CalculateCommissionAmount(unitForCommEdit.Price, rateEdit);
                        _context.Commissions.Add(new Commission
                        {
                            TransactionId = sale.TransactionId,
                            OwnerId = sale.OwnerId,
                            CompanyId = unitForCommEdit.CompanyId,
                            CommissionPercentage = rateEdit,
                            CommissionAmount = amountEdit,
                            IsPaid = false
                        });
                        await _context.SaveChangesAsync();
                    }
                }
            }

            if (result)
            {
                // Send notifications for payment updates
                if (paymentAmount.HasValue && paymentAmount.Value > 0 && sale != null)
                {
                    var customer = await _context.Customers.FindAsync(existing.CustomerId);
                    var unit = await _context.Units.FindAsync(existing.UnitId);
                    
                    if (customer != null && unit != null)
                    {
                        bool isFullPayment = existing.Balance <= 0;
                        await _notificationService.NotifyPaymentReceivedAsync(
                            ownerId, 
                            customer.Name, 
                            unit.VehicleName, 
                            paymentAmount.Value, 
                            isFullPayment
                        );
                    }
                }

                TempData["Success"] = "Receipt updated successfully!";
                return RedirectToAction("EditReceipt", new { id = receipt.Id });
            }

            TempData["Error"] = "Failed to update receipt.";
            return View(receipt);
        }

        // GET: /Owner/OutstandingPayments
        public async Task<IActionResult> OutstandingPayments()
        {
            // Ensure owner session
            var userType = HttpContext.Session.GetString("UserType");
            if (!string.Equals(userType, "Owner", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var commissions = await _context.Commissions
                .Include(c => c.Sale)
                    .ThenInclude(s => s.Unit)
                .Include(c => c.Owner)
                .Where(c => c.OwnerId == ownerId && !c.IsPaid)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(commissions);
        }

        // GET: Owner/PrintReceipt/5
        public async Task<IActionResult> PrintReceipt(int id)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var receipt = await _receiptService.GetReceiptByIdAsync(id);

            if (receipt == null || receipt.OwnerId != ownerId)
            {
                TempData["Error"] = "Receipt not found or access denied.";
                return RedirectToAction("TransactionHistory");
            }

            return View(receipt);
        }

        // GET: Owner/SalesReports
        public async Task<IActionResult> SalesReports(string period = "monthly")
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var owner = await _authService.GetOwnerByIdAsync(ownerId);
            var companyName = owner?.Company?.Name ?? "";
            DateTime startDate, endDate;

            switch (period.ToLower())
            {
                case "daily":
                    startDate = DateTime.UtcNow.Date;
                    endDate = DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);
                    break;
                case "weekly":
                    startDate = DateTime.UtcNow.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case "yearly":
                    startDate = new DateTime(DateTime.UtcNow.Year, 1, 1);
                    endDate = new DateTime(DateTime.UtcNow.Year, 12, 31, 23, 59, 59);
                    break;
                default: // monthly
                    startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
            }

            var report = await _reportService.GenerateSalesReportAsync(ownerId, startDate, endDate);

            ViewBag.Period = period;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.CompanyName = companyName;
            ViewBag.OwnerName = owner?.Name ?? "";

            return View(report);
        }

        // GET: Owner/PrintSalesReport
        public async Task<IActionResult> PrintSalesReport(string period = "monthly")
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var owner = await _authService.GetOwnerByIdAsync(ownerId);
            var companyName = owner?.Company?.Name ?? "";
            DateTime startDate, endDate;

            switch (period.ToLower())
            {
                case "daily":
                    startDate = DateTime.UtcNow.Date;
                    endDate = DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);
                    break;
                case "weekly":
                    startDate = DateTime.UtcNow.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case "yearly":
                    startDate = new DateTime(DateTime.UtcNow.Year, 1, 1);
                    endDate = new DateTime(DateTime.UtcNow.Year, 12, 31, 23, 59, 59);
                    break;
                default: // monthly
                    startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
            }

            var report = await _reportService.GenerateSalesReportAsync(ownerId, startDate, endDate);

            ViewBag.Period = period;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.CompanyName = companyName;
            ViewBag.OwnerName = owner?.Name ?? "";

            return View("PrintSalesReport", report);
        }

        // GET: Owner/ExportSalesCsv
        public async Task<IActionResult> ExportSalesCsv(string period = "monthly")
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            DateTime startDate, endDate;

            switch (period.ToLower())
            {
                case "daily":
                    startDate = DateTime.UtcNow.Date;
                    endDate = DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);
                    break;
                case "weekly":
                    startDate = DateTime.UtcNow.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case "yearly":
                    startDate = new DateTime(DateTime.UtcNow.Year, 1, 1);
                    endDate = new DateTime(DateTime.UtcNow.Year, 12, 31, 23, 59, 59);
                    break;
                default: // monthly
                    startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
            }

            var report = await _reportService.GenerateSalesReportAsync(ownerId, startDate, endDate);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Date,Vehicle,Customer,Status,Total Amount,Discount,Amount Paid,Balance");
            if (report.Sales != null)
            {
                foreach (var s in report.Sales)
                {
                    var line = string.Join(',',
                        s.CreatedAt.ToString("yyyy-MM-dd"),
                        EscapeCsv(s.VehicleName),
                        EscapeCsv(s.CustomerName),
                        EscapeCsv(s.PaymentStatus),
                        s.TotalAmount.ToString("F2"),
                        s.DiscountApplied.ToString("F2"),
                        s.PartialPayment.ToString("F2"),
                        s.RemainingBalance.ToString("F2")
                    );
                    sb.AppendLine(line);
                }
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var fileName = $"sales_{period}_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
            return File(bytes, "text/csv", fileName);

            static string EscapeCsv(string? input)
            {
                input ??= string.Empty;
                if (input.Contains('"') || input.Contains(',') || input.Contains('\n'))
                {
                    return '"' + input.Replace("\"", "\"\"") + '"';
                }
                return input;
            }
        }


        // POST: Owner/GenerateReceiptWithPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateReceiptWithPayment(int saleId, string paymentMode, decimal? partialAmount = null)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var sale = await _context.Sales
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.TransactionId == saleId && s.OwnerId == ownerId);

            if (sale == null)
            {
                TempData["Error"] = "Sale not found or access denied.";
                return RedirectToAction("TransactionHistory");
            }

            try
            {
                // Calculate discount based on unit's discount type
                decimal discountAmount = 0;
                decimal finalPrice = sale.Unit.Price; // Start with base price

                if (sale.Unit.DiscountType == "Percentage" && sale.Unit.DiscountPercentage.HasValue)
                {
                    discountAmount = Math.Round((sale.Unit.Price * sale.Unit.DiscountPercentage.Value) / 100m, 2);
                }
                else if (sale.Unit.DiscountType == "Loyalty")
                {
                    var loyaltyDiscount = await _loyaltyService.GetLoyaltyDiscountPercentageAsync(sale.CustomerId);
                    discountAmount = Math.Round((sale.Unit.Price * loyaltyDiscount) / 100m, 2);
                    
                    // Update customer loyalty after applying discount
                    await _loyaltyService.UpdateCustomerLoyaltyAsync(sale.CustomerId);
                }

                finalPrice = Math.Max(0, sale.Unit.Price - discountAmount);

                // Calculate payment amounts based on mode
                decimal partialPayment = 0;
                decimal balance = 0;
                string paymentStatus = "Pending";

                if (paymentMode == "Full")
                {
                    partialPayment = finalPrice;
                    balance = 0;
                    paymentStatus = "Full";
                }
                else if (paymentMode == "Partial" && partialAmount.HasValue)
                {
                    partialPayment = Math.Min(partialAmount.Value, finalPrice);
                    balance = Math.Max(0, finalPrice - partialPayment);
                    paymentStatus = partialPayment >= finalPrice ? "Full" : "Partial";
                }

                // Update sale record
                sale.TotalAmount = finalPrice;
                sale.DiscountApplied = discountAmount;
                sale.PartialPayment = partialPayment;
                sale.RemainingBalance = balance;
                sale.PaymentStatus = paymentStatus;
                _context.Sales.Update(sale);

                // Create or update receipt
                var existingReceipt = await _context.Receipts.FirstOrDefaultAsync(r => r.SaleId == saleId);
                if (existingReceipt != null)
                {
                    // Update existing receipt
                    existingReceipt.TotalPrice = sale.Unit.Price;
                    existingReceipt.Discount = discountAmount;
                    existingReceipt.FinalAmount = finalPrice;
                    existingReceipt.PartialPayment = partialPayment;
                    existingReceipt.Balance = balance;
                    existingReceipt.UpdatedAt = DateTime.UtcNow;
                    _context.Receipts.Update(existingReceipt);
                }
                else
                {
                    // Create new receipt
                    var newReceipt = new Receipt
                    {
                        SaleId = saleId,
                        OwnerId = ownerId,
                        CustomerId = sale.CustomerId,
                        UnitId = sale.UnitId,
                        Date = DateTime.UtcNow,
                        TotalPrice = sale.Unit.Price,
                        Discount = discountAmount,
                        FinalAmount = finalPrice,
                        PartialPayment = partialPayment,
                        Balance = balance,
                        ReceiptNumber = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{saleId:D6}",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Receipts.Add(newReceipt);
                }

                // Create commission based on base price (not discounted price)
                var hasCommission = await _context.Commissions.AnyAsync(c => c.TransactionId == saleId);
                if (!hasCommission && (partialPayment > 0 || paymentStatus == "Full"))
                {
                    var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == sale.Unit.CompanyId);
                    var commissionRate = company?.CommissionPercentage ?? 0m;
                    var commissionAmount = Math.Round((sale.Unit.Price * commissionRate) / 100m, 2); // Based on base price

                    _context.Commissions.Add(new Commission
                    {
                        TransactionId = saleId,
                        OwnerId = ownerId,
                        CompanyId = sale.Unit.CompanyId,
                        CommissionPercentage = commissionRate,
                        CommissionAmount = commissionAmount,
                        IsPaid = false
                    });
                }

                // Create Payment record if payment was made
                if (partialPayment > 0)
                {
                    var payment = new Payment
                    {
                        SaleId = saleId,
                        AmountPaid = partialPayment,
                        PaymentDate = DateTime.UtcNow,
                        IsFullPayment = paymentStatus == "Full",
                        Notes = paymentMode == "Full" ? "Full payment via receipt generation" : $"Partial payment via receipt generation (Balance: ₱{balance:N2})",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Payments.Add(payment);
                }

                await _context.SaveChangesAsync();

                // Send notifications
                if (partialPayment > 0)
                {
                    await _notificationService.NotifyPaymentReceivedAsync(
                        ownerId,
                        sale.Customer.Name,
                        sale.Unit.VehicleName,
                        partialPayment,
                        paymentStatus == "Full"
                    );
                }

                TempData["Success"] = $"Receipt generated successfully for {paymentMode.ToLower()} payment!";
                
                var receipt = await _context.Receipts.FirstOrDefaultAsync(r => r.SaleId == saleId);
                return RedirectToAction("PrintReceipt", new { id = receipt.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to generate receipt: {ex.Message}";
                return RedirectToAction("TransactionHistory");
            }
        }

        // POST: Owner/DeleteReceipt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReceipt(int receiptId, string email, string password)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var ownerId = GetOwnerId();

            // Verify owner credentials
            var owner = await _context.OwnerProfiles.FirstOrDefaultAsync(o => o.Id == ownerId);
            if (owner == null || owner.Email != email)
            {
                TempData["Error"] = "Invalid email or password. Delete operation cancelled.";
                return RedirectToAction("Receipts");
            }

            // Multiple authentication methods for maximum compatibility
            bool passwordValid = false;
            string debugInfo = "";
            
            // Method 1: Try BCrypt verification
            try
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(password, owner.Password);
                debugInfo += "BCrypt: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            catch (Exception ex)
            {
                debugInfo += "BCrypt ERROR: " + ex.Message + "; ";
            }
            
            // Method 2: Direct string comparison (for plain text passwords)
            if (!passwordValid)
            {
                passwordValid = (password == owner.Password);
                debugInfo += "Direct: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            
            // Method 3: Case-insensitive comparison
            if (!passwordValid)
            {
                passwordValid = string.Equals(password, owner.Password, StringComparison.OrdinalIgnoreCase);
                debugInfo += "CaseInsensitive: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            
            // Method 4: Trim whitespace and try again
            if (!passwordValid)
            {
                passwordValid = (password.Trim() == owner.Password.Trim());
                debugInfo += "Trimmed: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }

            if (!passwordValid)
            {
                TempData["Error"] = $"Authentication failed. Debug: {debugInfo} Email: '{email}' vs '{owner.Email}', Password length: {password.Length} vs {owner.Password.Length}";
                return RedirectToAction("Receipts");
            }

            // Find and verify receipt ownership
            var receipt = await _context.Receipts
                .Include(r => r.Sale)
                .FirstOrDefaultAsync(r => r.Id == receiptId && r.OwnerId == ownerId);

            if (receipt == null)
            {
                TempData["Error"] = "Receipt not found or access denied.";
                return RedirectToAction("Receipts");
            }

            try
            {
                // Delete related commission if exists
                var commission = await _context.Commissions.FirstOrDefaultAsync(c => c.TransactionId == receipt.Sale.TransactionId);
                if (commission != null)
                {
                    _context.Commissions.Remove(commission);
                }

                // Delete the receipt
                _context.Receipts.Remove(receipt);
                
                // Reset sale payment status to pending
                if (receipt.Sale != null)
                {
                    receipt.Sale.PartialPayment = 0;
                    receipt.Sale.RemainingBalance = receipt.Sale.TotalAmount;
                    receipt.Sale.PaymentStatus = "Pending";
                    _context.Sales.Update(receipt.Sale);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Receipt deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to delete receipt: {ex.Message}";
            }

            return RedirectToAction("Receipts");
        }

        // POST: Owner/DeleteTransaction
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTransaction(int transactionId, string email, string password)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var ownerId = GetOwnerId();

            // Verify owner credentials
            var owner = await _context.OwnerProfiles.FirstOrDefaultAsync(o => o.Id == ownerId);
            if (owner == null || owner.Email != email)
            {
                TempData["Error"] = "Invalid email or password. Delete operation cancelled.";
                return RedirectToAction("TransactionHistory");
            }

            // Multiple authentication methods for maximum compatibility
            bool passwordValid = false;
            string debugInfo = "";
            
            // Method 1: Try BCrypt verification
            try
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(password, owner.Password);
                debugInfo += "BCrypt: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            catch (Exception ex)
            {
                debugInfo += "BCrypt ERROR: " + ex.Message + "; ";
            }
            
            // Method 2: Direct string comparison (for plain text passwords)
            if (!passwordValid)
            {
                passwordValid = (password == owner.Password);
                debugInfo += "Direct: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            
            // Method 3: Case-insensitive comparison
            if (!passwordValid)
            {
                passwordValid = string.Equals(password, owner.Password, StringComparison.OrdinalIgnoreCase);
                debugInfo += "CaseInsensitive: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }
            
            // Method 4: Trim whitespace and try again
            if (!passwordValid)
            {
                passwordValid = (password.Trim() == owner.Password.Trim());
                debugInfo += "Trimmed: " + (passwordValid ? "SUCCESS" : "FAILED") + "; ";
            }

            if (!passwordValid)
            {
                TempData["Error"] = $"Authentication failed. Debug: {debugInfo} Email: '{email}' vs '{owner.Email}', Password length: {password.Length} vs {owner.Password.Length}";
                return RedirectToAction("TransactionHistory");
            }

            // Find and verify transaction ownership
            var sale = await _context.Sales
                .Include(s => s.Unit)
                .FirstOrDefaultAsync(s => s.TransactionId == transactionId && s.OwnerId == ownerId);

            if (sale == null)
            {
                TempData["Error"] = "Transaction not found or access denied.";
                return RedirectToAction("TransactionHistory");
            }

            try
            {
                // Delete related records in order
                var receipt = await _context.Receipts.FirstOrDefaultAsync(r => r.SaleId == transactionId);
                if (receipt != null)
                {
                    _context.Receipts.Remove(receipt);
                }

                var commission = await _context.Commissions.FirstOrDefaultAsync(c => c.TransactionId == transactionId);
                if (commission != null)
                {
                    _context.Commissions.Remove(commission);
                }

                var payments = await _context.Payments.Where(p => p.SaleId == transactionId).ToListAsync();
                if (payments.Any())
                {
                    _context.Payments.RemoveRange(payments);
                }

                // Restore stock level
                if (sale.Unit != null)
                {
                    sale.Unit.StockLevel += 1; // Assuming quantity was 1
                    _context.Units.Update(sale.Unit);
                }

                // Delete the sale
                _context.Sales.Remove(sale);

                await _context.SaveChangesAsync();
                TempData["Success"] = "Transaction deleted successfully and stock restored.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to delete transaction: {ex.Message}";
            }

            return RedirectToAction("TransactionHistory");
        }

        // GET: Owner/CreatePartialReceipt/{saleId}
        [HttpGet]
        public async Task<IActionResult> CreatePartialReceipt(int saleId)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int ownerId = GetOwnerId();
            var sale = await _context.Sales
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.TransactionId == saleId && s.OwnerId == ownerId);

            if (sale == null)
            {
                TempData["Error"] = "Sale not found or access denied.";
                return RedirectToAction("Receipts");
            }

            // Check if receipt already exists
            var existingReceipt = await _context.Receipts.FirstOrDefaultAsync(r => r.SaleId == saleId);
            if (existingReceipt != null)
            {
                return RedirectToAction("EditReceipt", new { id = existingReceipt.Id });
            }

            try
            {
                // Calculate discount based on unit's discount type
                decimal discountAmount = 0;
                decimal finalPrice = sale.Unit.Price;

                if (sale.Unit.DiscountType == "Percentage" && sale.Unit.DiscountPercentage.HasValue)
                {
                    discountAmount = Math.Round((sale.Unit.Price * sale.Unit.DiscountPercentage.Value) / 100m, 2);
                }
                else if (sale.Unit.DiscountType == "Loyalty")
                {
                    var loyaltyDiscount = await _loyaltyService.GetLoyaltyDiscountPercentageAsync(sale.CustomerId);
                    discountAmount = Math.Round((sale.Unit.Price * loyaltyDiscount) / 100m, 2);
                }

                finalPrice = Math.Max(0, sale.Unit.Price - discountAmount);

                // Create receipt with zero payment (to be filled in EditReceipt)
                var receipt = new Receipt
                {
                    SaleId = saleId,
                    OwnerId = ownerId,
                    CustomerId = sale.CustomerId,
                    UnitId = sale.UnitId,
                    Date = DateTime.UtcNow,
                    TotalPrice = sale.Unit.Price,
                    Discount = discountAmount,
                    FinalAmount = finalPrice,
                    PartialPayment = 0, // Start with zero - user will add payment in EditReceipt
                    Balance = finalPrice,
                    ReceiptNumber = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{saleId:D6}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Receipts.Add(receipt);

                // Update sale record
                sale.TotalAmount = finalPrice;
                sale.DiscountApplied = discountAmount;
                sale.PartialPayment = 0;
                sale.RemainingBalance = finalPrice;
                sale.PaymentStatus = "Pending";
                _context.Sales.Update(sale);

                await _context.SaveChangesAsync();

                TempData["Info"] = "Receipt created. Please add payment amount below.";
                return RedirectToAction("EditReceipt", new { id = receipt.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating receipt: {ex.Message}";
                return RedirectToAction("Receipts");
            }
        }

        // GET: Owner/CheckCompanyAssociation - Diagnostic action
        [HttpGet]
        public async Task<IActionResult> CheckCompanyAssociation()
        {
            if (!IsOwnerLoggedIn()) return RedirectToAction("Login", "Account");
            
            var ownerId = GetOwnerId();
            var owner = await _context.OwnerProfiles.FindAsync(ownerId);
            var companies = await _context.Companies.ToListAsync();
            
            var diagnosticInfo = new
            {
                OwnerId = ownerId,
                OwnerExists = owner != null,
                OwnerCompanyId = owner?.CompanyId ?? 0,
                CompanyExists = owner?.CompanyId > 0 && companies.Any(c => c.Id == owner.CompanyId),
                AvailableCompanies = companies.Select(c => new { c.Id, c.Name }).ToList(),
                OwnerName = owner?.Name ?? "Unknown"
            };
            
            return Json(diagnosticInfo);
        }

        // Alternative delete methods without password verification (for testing)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceDeleteReceipt(int receiptId)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var ownerId = GetOwnerId();
            
            try
            {
                var receipt = await _context.Receipts
                    .Include(r => r.Sale)
                    .FirstOrDefaultAsync(r => r.Id == receiptId && r.OwnerId == ownerId);

                if (receipt == null)
                {
                    TempData["Error"] = "Receipt not found or access denied.";
                    return RedirectToAction("Receipts");
                }

                // Delete associated payments first
                var payments = await _context.Payments.Where(p => p.SaleId == receipt.SaleId).ToListAsync();
                _context.Payments.RemoveRange(payments);

                // Reset sale payment status
                if (receipt.Sale != null)
                {
                    receipt.Sale.PartialPayment = 0;
                    receipt.Sale.RemainingBalance = receipt.Sale.TotalAmount;
                    receipt.Sale.PaymentStatus = "Pending";
                    _context.Sales.Update(receipt.Sale);
                }

                _context.Receipts.Remove(receipt);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Receipt deleted successfully (force method).";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting receipt: {ex.Message}";
            }

            return RedirectToAction("Receipts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceDeleteTransaction(int transactionId)
        {
            if (!IsOwnerLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var ownerId = GetOwnerId();
            
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Unit)
                    .FirstOrDefaultAsync(s => s.TransactionId == transactionId && s.OwnerId == ownerId);

                if (sale == null)
                {
                    TempData["Error"] = "Transaction not found or access denied.";
                    return RedirectToAction("TransactionHistory");
                }

                // Delete associated payments and receipts
                var payments = await _context.Payments.Where(p => p.SaleId == transactionId).ToListAsync();
                var receipts = await _context.Receipts.Where(r => r.SaleId == transactionId).ToListAsync();
                
                _context.Payments.RemoveRange(payments);
                _context.Receipts.RemoveRange(receipts);

                // Restore stock
                if (sale.Unit != null)
                {
                    sale.Unit.StockLevel += 1;
                    _context.Units.Update(sale.Unit);
                }

                _context.Sales.Remove(sale);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Transaction deleted successfully (force method) and stock restored.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting transaction: {ex.Message}";
            }

            return RedirectToAction("TransactionHistory");
        }
    }
}