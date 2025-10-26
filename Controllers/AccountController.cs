using Microsoft.AspNetCore.Mvc;
using FinalWebSite.Models;
using FinalWebSite.Services;
using FinalWebSite.Data;
using Microsoft.EntityFrameworkCore;
using FinalWebSite.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.IO;

namespace FinalWebSite.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ICompanyService _companyService;
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<InventoryHub> _hubContext;

        public AccountController(
            IAuthService authService,
            ICompanyService companyService,
            IHubContext<InventoryHub> hubContext,
            ApplicationDbContext context)
        {
            _authService = authService;
            _companyService = companyService;
            _hubContext = hubContext;
            _context = context;
        }

        // GET: Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdStr);

            bool ok = false;
            if (userType == "Admin")
            {
                var admin = await _authService.GetAdminByIdAsync(userId);
                if (admin != null && (PasswordHasher.Verify(currentPassword, admin.Password) || admin.Password == currentPassword))
                {
                    if (!PasswordHasher.IsComplex(newPassword))
                    {
                        TempData["Error"] = "Password must be at least 6 characters, include a number and a special character.";
                        return View();
                    }
                    admin.Password = PasswordHasher.Hash(newPassword);
                    await _authService.UpdateAdminAsync(admin, "ChangePassword", "Admin changed password");
                    TempData["Success"] = "Password updated.";
                    ok = true;
                }
            }
            else if (userType == "Owner")
            {
                var owner = await _authService.GetOwnerByIdAsync(userId);
                if (owner != null && (PasswordHasher.Verify(currentPassword, owner.Password) || owner.Password == currentPassword))
                {
                    if (!PasswordHasher.IsComplex(newPassword))
                    {
                        TempData["Error"] = "Password must be at least 6 characters, include a number and a special character.";
                        return View();
                    }
                    owner.Password = PasswordHasher.Hash(newPassword);
                    await _authService.UpdateOwnerAsync(owner, "ChangePassword", "Owner changed password");
                    TempData["Success"] = "Password updated.";
                    ok = true;
                }
            }
            else if (userType == "Customer")
            {
                var customer = await _authService.GetCustomerByIdAsync(userId);
                if (customer != null && (PasswordHasher.Verify(currentPassword, customer.Password) || customer.Password == currentPassword))
                {
                    if (!PasswordHasher.IsComplex(newPassword))
                    {
                        TempData["Error"] = "Password must be at least 6 characters, include a number and a special character.";
                        return View();
                    }
                    customer.Password = PasswordHasher.Hash(newPassword);
                    await _authService.UpdateCustomerAsync(customer, "ChangePassword", "Customer changed password");
                    TempData["Success"] = "Password updated.";
                    ok = true;
                }
            }

            if (!ok)
            {
                TempData["Error"] = "Invalid current password.";
            }

            return RedirectToAction("Profile");
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Please fill in all fields.";
                return View();
            }

            // Try to authenticate as Admin first
            var admin = await _authService.AuthenticateAdminAsync(email, password);
            if (admin != null)
            {
                HttpContext.Session.SetString("UserId", admin.Id.ToString());
                HttpContext.Session.SetString("UserType", "Admin");
                HttpContext.Session.SetString("UserName", admin.Name);
                TempData["Success"] = $"Welcome back, {admin.Name}!";
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Dashboard", "Admin");
            }

            // Pre-check Owner by email to surface suspended/pending status before password auth
            var ownerByEmail = await _context.OwnerProfiles.FirstOrDefaultAsync(o => o.Email == email);
            if (ownerByEmail != null)
            {
                if (string.Equals(ownerByEmail.Status, "Suspended", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Your account is suspended. Please contact the Admin.";
                    return View();
                }
                if (string.Equals(ownerByEmail.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = "Your account is pending admin verification.";
                    return View();
                }
                if (string.Equals(ownerByEmail.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Your account has been rejected. Please contact support.";
                    return View();
                }
            }

            // Try to authenticate as Owner
            var owner = await _authService.AuthenticateOwnerAsync(email, password);
            if (owner != null)
            {
                // Integrity checks before allowing login
                if (await _companyService.HasDuplicateCompanyNamesAsync())
                {
                    TempData["Error"] = "Login blocked: duplicate company names detected. Please contact admin.";
                    return View();
                }
                if (owner.CompanyId > 0)
                {
                    var ownerCount = await _companyService.CountOwnersForCompanyAsync(owner.CompanyId);
                    if (ownerCount > 1)
                    {
                        TempData["Error"] = "Login blocked: multiple owners associated with your company. Please contact admin.";
                        return View();
                    }
                }

                if (string.Equals(owner.Status, "Suspended", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Your account is suspended. Please contact the Admin.";
                    return View();
                }
                if (string.Equals(owner.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = "Your account is pending admin verification.";
                    return View();
                }
                if (string.Equals(owner.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Your account has been rejected. Please contact support.";
                    return View();
                }
                if (!string.Equals(owner.Status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Error"] = "Your owner account is not active. Please contact admin.";
                    return View();
                }
                
                HttpContext.Session.SetString("UserId", owner.Id.ToString());
                HttpContext.Session.SetString("UserType", "Owner");
                HttpContext.Session.SetString("UserName", owner.Name);
                HttpContext.Session.SetString("CompanyId", owner.CompanyId.ToString());
                TempData["Success"] = $"Welcome back, {owner.Name}!";
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Dashboard", "Owner");
            }

            // Pre-check Customer by email to surface suspended status before password auth
            var customerByEmail = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customerByEmail != null && !customerByEmail.IsActive)
            {
                TempData["Error"] = "Your account is suspended. Please contact the Admin.";
                return View();
            }

            // Try to authenticate as Customer
            var customer = await _authService.AuthenticateCustomerAsync(email, password);
            if (customer != null)
            {
                if (!customer.IsActive)
                {
                    TempData["Error"] = "Your account is suspended. Please contact the Admin.";
                    return View();
                }
                HttpContext.Session.SetString("UserId", customer.Id.ToString());
                HttpContext.Session.SetString("UserType", "Customer");
                HttpContext.Session.SetString("UserName", customer.Name);
                TempData["Success"] = $"Welcome back, {customer.Name}!";
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Customer");
            }

            // If no user found
            TempData["Error"] = "Invalid email or password.";
            return View();
        }

        // GET: Account/RegisterOwner
        [HttpGet]
        public IActionResult RegisterOwner()
        {
            return View();
        }

        // POST: Account/RegisterOwner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterOwner(OwnerProfile owner, IFormFile? profileImage)
        {
            // Gmail-only email validation
            if (string.IsNullOrWhiteSpace(owner.Email) || !owner.Email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Please use a valid Gmail address (e.g., yourname@gmail.com).";
                return View(owner);
            }

            // Terms agreement check (bind from model)
            if (!owner.HasAgreedToTerms)
            {
                TempData["Error"] = "You must agree to the terms and conditions.";
                return View(owner);
            }

            if (!ModelState.IsValid)
            {
                return View(owner);
            }

            // Resolve Company by free-text name; create if it doesn't exist (avoid duplicates)
            var companyName = (Request.Form["CompanyName"].ToString() ?? string.Empty).Trim();
            var companyAddress = (Request.Form["CompanyAddress"].ToString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(companyName))
            {
                TempData["Error"] = "Company name is required.";
                return View(owner);
            }
            if (string.IsNullOrWhiteSpace(companyAddress))
            {
                TempData["Error"] = "Company address is required.";
                return View(owner);
            }
            // find existing by name (case-insensitive)
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Name.ToLower() == companyName.ToLower());
            if (company == null)
            {
                // create new company
                company = new Company { Name = companyName, Address = companyAddress, CreatedAt = DateTime.UtcNow };
                await _context.Companies.AddAsync(company);
                await _context.SaveChangesAsync();
            }

            var companyWithOwners = await _companyService.GetCompanyWithOwnersAsync(company.Id);
            if (companyWithOwners?.Owners != null && companyWithOwners.Owners.Any(o => o.Status == "Active" || o.Status == "Pending"))
            {
                TempData["Error"] = "This company already has an owner account.";
                return View(owner);
            }

            owner.CompanyId = company.Id;

            // Handle profile image upload
            if (profileImage != null && profileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{profileImage.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await profileImage.CopyToAsync(fileStream);
                }

                owner.ProfileImageUrl = $"/uploads/profiles/{uniqueFileName}";
            }

            owner.HasAgreedToTerms = true;
            
            // Extract password from form (assuming it's in the model or form data)
            var password = Request.Form["Password"].ToString();
            if (string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Password is required.";
                return View(owner);
            }
            if (!PasswordHasher.IsComplex(password))
            {
                TempData["Error"] = "Password must be at least 6 characters, include a number and a special character.";
                return View(owner);
            }
            
            owner.Password = password;
            try
            {
                var result = await _authService.RegisterOwnerAsync(owner, password);

                if (result != null)
                {
                    // Notify admins about new owner registration
                    await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNewOwnerNotification", new
                    {
                        ownerName = owner.Name,
                        companyName = owner.Company?.Name ?? "Unknown",
                        timestamp = DateTime.UtcNow
                    });

                    // Stay on the page and show centered admin confirmation modal
                    ViewBag.ShowAdminConfirm = true;
                    ModelState.Clear();
                    return View(owner);
                }

                TempData["Error"] = "Registration failed. Email may already be in use or company already has an owner.";
                return View(owner);
            }
            catch (DbUpdateException ex)
            {
                // Surface inner exception for debugging
                TempData["Error"] = $"Registration failed due to a database constraint: {ex.InnerException?.Message ?? ex.Message}";
                return View(owner);
            }
        }

        // GET: Account/RegisterCustomer
        [HttpGet]
        public IActionResult RegisterCustomer()
        {
            return View();
        }

        // POST: Account/RegisterCustomer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCustomer(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            // Extract password from form
            var password = Request.Form["Password"].ToString();
            if (string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Password is required.";
                return View(customer);
            }
            if (!PasswordHasher.IsComplex(password))
            {
                TempData["Error"] = "Password must be at least 6 characters, include a number and a special character.";
                return View(customer);
            }

            // Gmail-only email validation
            if (string.IsNullOrWhiteSpace(customer.Email) || !customer.Email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Please use a valid Gmail address (e.g., yourname@gmail.com).";
                return View(customer);
            }
            
            customer.Password = password;
            var result = await _authService.RegisterCustomerAsync(customer, password);

            if (result != null)
            {
                // Auto-login the customer
                HttpContext.Session.SetString("UserId", result.Id.ToString());
                HttpContext.Session.SetString("UserType", "Customer");
                HttpContext.Session.SetString("UserName", result.Name);
                TempData["Success"] = "Registration successful! Welcome.";
                return RedirectToAction("Index", "Customer");
            }

            TempData["Error"] = "Registration failed. Email may already be in use.";
            return View(customer);
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login");
            }
            int userId = int.Parse(userIdStr);
            if (userType == "Owner")
            {
                // Include Company so Address is available in the view
                var owner = await _context.OwnerProfiles
                    .Include(o => o.Company)
                    .FirstOrDefaultAsync(o => o.Id == userId);
                return View(owner);
            }
            if (userType == "Customer")
            {
                var customer = await _authService.GetCustomerByIdAsync(userId);
                return View(customer);
            }
            return RedirectToAction("Profile");
        }

        // POST: Account/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(string name, string? phone, string? address, IFormFile? avatar, string? fbPageLink)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Name is required.";
                return RedirectToAction("EditProfile");
            }
            int userId = int.Parse(userIdStr);
            if (userType == "Owner")
            {
                var owner = await _authService.GetOwnerByIdAsync(userId);
                if (owner == null) return RedirectToAction("Login");
                owner.Name = name.Trim();
                owner.Phone = phone;
                owner.FbPageLink = string.IsNullOrWhiteSpace(fbPageLink) ? owner.FbPageLink : fbPageLink.Trim();
                // Handle avatar upload if provided
                if (avatar != null && avatar.Length > 0)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                    Directory.CreateDirectory(uploads);
                    var safeName = Path.GetFileName(avatar.FileName);
                    var unique = $"{Guid.NewGuid()}_{safeName}";
                    var filePath = Path.Combine(uploads, unique);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await avatar.CopyToAsync(stream);
                    }
                    owner.ProfileImageUrl = $"/uploads/profiles/{unique}";
                }
                if (owner.Company != null)
                {
                    owner.Company.Address = address ?? owner.Company.Address;
                    _context.Companies.Update(owner.Company);
                }
                await _authService.UpdateOwnerAsync(owner, "EditProfile", "Owner updated profile");
                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Profile");
            }
            else if (userType == "Customer")
            {
                var customer = await _authService.GetCustomerByIdAsync(userId);
                if (customer == null) return RedirectToAction("Login");
                customer.Name = name.Trim();
                customer.Phone = phone;
                customer.Address = address;
                await _authService.UpdateCustomerAsync(customer, "EditProfile", "Customer updated profile");
                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Profile");
            }
            return RedirectToAction("Profile");
        }

        // GET: Account/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdStr);

            if (userType == "Owner")
            {
                // Include Company so Company.Name and Address render correctly
                var owner = await _context.OwnerProfiles
                    .Include(o => o.Company)
                    .FirstOrDefaultAsync(o => o.Id == userId);
                return View("OwnerProfile", owner);
            }
            else if (userType == "Customer")
            {
                var customer = await _authService.GetCustomerByIdAsync(userId);
                return View("CustomerProfile", customer);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
