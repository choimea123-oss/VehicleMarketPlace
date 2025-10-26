using Microsoft.AspNetCore.Mvc;
using FinalWebSite.Services;
using FinalWebSite.Hubs;
using FinalWebSite.Data;
using FinalWebSite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

namespace FinalWebSite.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IAuthService _authService;
        private readonly IHubContext<InventoryHub> _hubContext;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IAdminService adminService,
            IAuthService authService,
            IHubContext<InventoryHub> hubContext,
            ApplicationDbContext context)
        {
            _adminService = adminService;
            _authService = authService;
            _hubContext = hubContext;
            _context = context;
        }

        private bool IsAdminLoggedIn()
        {
            var userType = HttpContext.Session.GetString("UserType");
            return userType == "Admin";
        }

        private int GetAdminId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var stats = await _adminService.GetDashboardStatsAsync();
            var revenueStats = await _adminService.GetRevenueStatsAsync();

            ViewBag.Stats = stats;
            ViewBag.RevenueStats = revenueStats;

            return View();
        }

        // GET: Admin/PendingOwners
        public async Task<IActionResult> PendingOwners()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var pendingOwners = await _adminService.GetPendingOwnersAsync();
            return View(pendingOwners);
        }

        // POST: Admin/VerifyOwner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOwner(int ownerId, bool approve)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int adminId = GetAdminId();
            bool result;
            
            if (approve)
            {
                result = await _authService.VerifyOwnerAsync(ownerId, adminId);
            }
            else
            {
                result = await _authService.RejectOwnerAsync(ownerId, adminId, "Rejected by admin");
            }

            if (result)
            {
                var owner = await _authService.GetOwnerByIdAsync(ownerId);
                if (owner != null)
                {
                    // Notify owner via SignalR
                    await _hubContext.Clients.Group($"Owner_{ownerId}").SendAsync("ReceiveVerificationNotification", new
                    {
                        isApproved = approve,
                        message = approve ? "Your account has been approved!" : "Your account has been rejected.",
                        timestamp = DateTime.UtcNow
                    });
                }

                TempData["Success"] = approve ? "Owner approved successfully!" : "Owner rejected.";
            }
            else
            {
                TempData["Error"] = "Failed to update owner status.";
            }

            return RedirectToAction("PendingOwners");
        }

        // GET: Admin/ManageOwners
        public async Task<IActionResult> ManageOwners()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var owners = await _adminService.GetAllOwnersAsync();
            return View(owners);
        }

        // GET: Admin/ViewOwner/{id}
        [HttpGet]
        public async Task<IActionResult> ViewOwner(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var owner = await _authService.GetOwnerByIdAsync(id);
            if (owner == null)
            {
                TempData["Error"] = "Owner not found.";
                return RedirectToAction("ManageOwners");
            }
            return View("~/Views/Account/OwnerProfile.cshtml", owner);
        }

        // POST: Admin/ActivateOwner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateOwner(int ownerId)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var owner = await _authService.GetOwnerByIdAsync(ownerId);
            if (owner == null)
            {
                TempData["Error"] = "Owner not found.";
                return RedirectToAction("ManageOwners");
            }
            owner.Status = "Active";
            owner.IsVerified = true;
            await _authService.UpdateOwnerAsync(owner, "ActivateOwner", $"Admin activated owner {owner.Name}");
            TempData["Success"] = "Owner activated.";
            return RedirectToAction("ManageOwners");
        }

        // POST: Admin/DeactivateOwner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateOwner(int ownerId)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var owner = await _authService.GetOwnerByIdAsync(ownerId);
            if (owner == null)
            {
                TempData["Error"] = "Owner not found.";
                return RedirectToAction("ManageOwners");
            }
            owner.Status = "Suspended";
            await _authService.UpdateOwnerAsync(owner, "DeactivateOwner", $"Admin deactivated owner {owner.Name}");

            // Also hide all units for the owner's company
            var units = await _context.Units.Where(u => u.CompanyId == owner.CompanyId).ToListAsync();
            if (units.Count > 0)
            {
                foreach (var u in units)
                {
                    u.VisibleToCustomers = false;
                    u.IsHidden = true;
                }
                _context.Units.UpdateRange(units);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Owner deactivated and company hidden.";
            return RedirectToAction("ManageOwners");
        }

        // POST: Admin/DeleteOwner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOwner(int ownerId)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var owner = await _authService.GetOwnerByIdAsync(ownerId);
            if (owner == null)
            {
                TempData["Error"] = "Owner not found.";
                return RedirectToAction("ManageOwners");
            }
            // Load company with owners and units
            var company = await _context.Companies
                .Include(c => c.Owners)
                .Include(c => c.Units)
                .FirstOrDefaultAsync(c => c.Id == owner.CompanyId);

            try
            {
                // Remove owner
                _context.OwnerProfiles.Remove(owner);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Unable to delete owner due to related records. Consider deactivating instead.";
                return RedirectToAction("ManageOwners");
            }

            if (company != null)
            {
                // Refresh owners and units after removal
                await _context.Entry(company).Collection(c => c.Owners).LoadAsync();
                await _context.Entry(company).Collection(c => c.Units).LoadAsync();

                bool hasOwners = company.Owners != null && company.Owners.Any();
                if (!hasOwners)
                {
                    // Last owner removed: delete all units and then delete the company
                    if (company.Units != null && company.Units.Count > 0)
                    {
                        _context.Units.RemoveRange(company.Units);
                        await _context.SaveChangesAsync();
                    }
                    _context.Companies.Remove(company);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Owners remain: hide units so company card disappears from browse
                    if (company.Units != null && company.Units.Count > 0)
                    {
                        foreach (var u in company.Units)
                        {
                            u.VisibleToCustomers = false;
                            u.IsHidden = true;
                        }
                        _context.Units.UpdateRange(company.Units);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            TempData["Success"] = "Owner deleted.";
            return RedirectToAction("ManageOwners");
        }

        // GET: Admin/ManageCustomers
        public async Task<IActionResult> ManageCustomers()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var customers = await _adminService.GetAllCustomersAsync();
            return View(customers);
        }

        // GET: Admin/ViewCustomer/{id}
        [HttpGet]
        public async Task<IActionResult> ViewCustomer(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var customer = await _authService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                TempData["Error"] = "Customer not found.";
                return RedirectToAction("ManageCustomers");
            }
            return View("~/Views/Account/CustomerProfile.cshtml", customer);
        }

        // POST: Admin/ToggleCustomerActive
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCustomerActive(int customerId, string mode)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var customer = await _authService.GetCustomerByIdAsync(customerId);
            if (customer == null)
            {
                TempData["Error"] = "Customer not found.";
                return RedirectToAction("ManageCustomers");
            }
            bool activate = string.Equals(mode, "activate", StringComparison.OrdinalIgnoreCase);
            customer.IsActive = activate;
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            TempData["Success"] = activate ? "Customer activated." : "Customer deactivated.";
            return RedirectToAction("ManageCustomers");
        }

        // POST: Admin/DeleteCustomer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            var customer = await _authService.GetCustomerByIdAsync(customerId);
            if (customer == null)
            {
                TempData["Error"] = "Customer not found.";
                return RedirectToAction("ManageCustomers");
            }
            // If customer has sales, block deletion to avoid FK constraint errors
            bool customerHasSales = await _context.Sales.AnyAsync(s => s.CustomerId == customerId);
            if (customerHasSales)
            {
                TempData["Error"] = "Cannot delete customer: sales records exist for this customer. Consider deactivating instead.";
                return RedirectToAction("ManageCustomers");
            }

            // Clean up carts for the customer (if modeled)
            var carts = await _context.Carts.Where(c => c.CustomerId == customerId.ToString()).ToListAsync();
            if (carts.Count > 0)
            {
                _context.Carts.RemoveRange(carts);
            }

            try
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Customer deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Unable to delete customer due to related records. Consider deactivating instead.";
            }
            return RedirectToAction("ManageCustomers");
        }

        // GET: Admin/ManageCommissions
        public async Task<IActionResult> ManageCommissions()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var commissions = await _adminService.GetAllCommissionsAsync();
            return View(commissions);
        }

        // POST: Admin/MarkCommissionPaid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkCommissionPaid(int commissionId)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int adminId = GetAdminId();
            var ok = await _adminService.MarkCommissionPaidAsync(commissionId, adminId);
            if (ok)
            {
                // Load commission to identify owner and details for broadcast
                var commission = await _context.Commissions
                    .Include(c => c.Sale)
                    .ThenInclude(s => s.Unit)
                    .FirstOrDefaultAsync(c => c.CommissionId == commissionId);
                if (commission != null)
                {
                    await _hubContext.Clients.Group($"Owner_{commission.OwnerId}").SendAsync("CommissionStatusUpdated", new
                    {
                        commissionId = commission.CommissionId,
                        status = "Paid",
                        amount = commission.CommissionAmount,
                        unit = commission.Sale?.Unit?.VehicleName,
                        timestamp = DateTime.UtcNow
                    });
                }
            }
            TempData[ok ? "Success" : "Error"] = ok ? "Commission marked as paid." : "Unable to mark commission as paid.";
            return RedirectToAction("ManageCommissions");
        }

        // GET: Admin/CommissionHistory (Paid commissions only)
        public async Task<IActionResult> CommissionHistory()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var commissions = await _adminService.GetAllCommissionsAsync();
            var paid = commissions.Where(c => c.IsPaid).OrderByDescending(c => c.PaidAt);
            return View("ManageCommissions", paid);
        }

        // POST: Admin/UpdateCommission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCommission(int companyId, decimal percentage)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (percentage < 0 || percentage > 100)
            {
                TempData["Error"] = "Commission percentage must be between 0 and 100.";
                return RedirectToAction("ManageCommissions");
            }

            int adminId = GetAdminId();
            var result = await _adminService.UpdateCommissionAsync(companyId, percentage, adminId);

            if (result)
            {
                TempData["Success"] = "Commission updated successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to update commission.";
            }

            return RedirectToAction("ManageCommissions");
        }

        // GET: Admin/AuditLogs
        public async Task<IActionResult> AuditLogs(DateTime? startDate, DateTime? endDate, string? userType)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var logs = await _adminService.GetAuditLogsAsync(startDate, endDate, userType);
            
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.UserType = userType;

            return View(logs);
        }

        // GET: Admin/Reports
        [HttpGet]
        public IActionResult Reports()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // GET: Admin/Health
        public async Task<IActionResult> Health()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            bool canConnect = await _context.Database.CanConnectAsync();
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();

            var counts = new
            {
                Companies = await _context.Companies.CountAsync(),
                Owners = await _context.OwnerProfiles.CountAsync(),
                Customers = await _context.Customers.CountAsync(),
                Units = await _context.Units.CountAsync(),
                Sales = await _context.Sales.CountAsync(),
                Payments = await _context.Payments.CountAsync(),
                Commissions = await _context.Commissions.CountAsync(),
                Notifications = await _context.Notifications.CountAsync()
            };

            ViewBag.CanConnect = canConnect;
            ViewBag.PendingMigrations = pendingMigrations.ToList();
            return View(counts);
        }

        // POST: Admin/PurgeSalesAndReceipts
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PurgeSalesAndReceipts(string confirm)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.Equals(confirm?.Trim(), "PURGE", StringComparison.Ordinal))
            {
                TempData["Error"] = "Type PURGE to confirm deletion.";
                return RedirectToAction("Health");
            }

            try
            {
                using var tx = await _context.Database.BeginTransactionAsync();
                // Delete dependent tables first
                _context.Receipts.RemoveRange(_context.Receipts);
                _context.Payments.RemoveRange(_context.Payments);
                _context.Commissions.RemoveRange(_context.Commissions);
                _context.Sales.RemoveRange(_context.Sales);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                TempData["Success"] = "All receipts, payments, commissions, and sales have been deleted.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Purge failed: {ex.Message}";
            }
            return RedirectToAction("Health");
        }

        // GET: Admin/ManageCompanies
        public async Task<IActionResult> ManageCompanies()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var companies = await _context.Companies
                .Include(c => c.Owners)
                .Include(c => c.Units)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(companies);
        }

        // POST: Admin/UpdateCommissionRate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCommissionRate(int companyId, decimal commissionRate)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var company = await _context.Companies.FindAsync(companyId);
            if (company == null)
            {
                TempData["Error"] = "Company not found.";
                return RedirectToAction("ManageCompanies");
            }

            // Validate commission rate (0-100%)
            if (commissionRate < 0 || commissionRate > 100)
            {
                TempData["Error"] = "Commission rate must be between 0% and 100%.";
                return RedirectToAction("ManageCompanies");
            }

            company.CommissionPercentage = commissionRate;
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Commission rate for {company.Name} updated to {commissionRate:N1}%.";
            return RedirectToAction("ManageCompanies");
        }

        // POST: Admin/MigratePaymentHistory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MigratePaymentHistory()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                int migratedCount = 0;

                // Get all receipts that don't have corresponding payment records
                var receiptsWithoutPayments = await _context.Receipts
                    .Include(r => r.Sale)
                    .Where(r => r.PartialPayment > 0)
                    .Where(r => !_context.Payments.Any(p => p.SaleId == r.SaleId))
                    .ToListAsync();

                foreach (var receipt in receiptsWithoutPayments)
                {
                    var payment = new Payment
                    {
                        SaleId = receipt.SaleId,
                        AmountPaid = receipt.PartialPayment,
                        PaymentDate = receipt.CreatedAt,
                        IsFullPayment = receipt.Balance <= 0,
                        Notes = $"Admin migration from receipt #{receipt.ReceiptNumber}",
                        CreatedAt = receipt.CreatedAt
                    };
                    
                    _context.Payments.Add(payment);
                    migratedCount++;
                }

                // Get sales with payments but no receipts
                var salesWithPaymentsNoReceipts = await _context.Sales
                    .Where(s => s.PartialPayment > 0)
                    .Where(s => !_context.Receipts.Any(r => r.SaleId == s.TransactionId))
                    .Where(s => !_context.Payments.Any(p => p.SaleId == s.TransactionId))
                    .ToListAsync();

                foreach (var sale in salesWithPaymentsNoReceipts)
                {
                    var payment = new Payment
                    {
                        SaleId = sale.TransactionId,
                        AmountPaid = sale.PartialPayment,
                        PaymentDate = sale.CreatedAt,
                        IsFullPayment = sale.PaymentStatus == "Full",
                        Notes = $"Admin migration from transaction #{sale.TransactionId}",
                        CreatedAt = sale.CreatedAt
                    };
                    
                    _context.Payments.Add(payment);
                    migratedCount++;
                }

                if (migratedCount > 0)
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Successfully migrated {migratedCount} payment records to payment history.";
                }
                else
                {
                    TempData["Info"] = "No payment records needed migration. All existing payments are already in the payment history.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error migrating payment history: {ex.Message}";
            }

            return RedirectToAction("Dashboard");
        }
    }
}
