using FinalWebSite.Data;
using FinalWebSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Linq;
using System.Threading.Tasks;

namespace FinalWebSite.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: /Cart/UpdateAddOns
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAddOns(int cartItemId, [FromBody] int[] addOnIds)
        {
            var customerId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(customerId) || HttpContext.Session.GetString("UserType") != "Customer")
            {
                return Unauthorized(new { success = false, message = "Please login as a customer." });
            }

            var cartItem = await _context.CartItems
                .Include(ci => ci.Unit)
                .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId);
            if (cartItem == null)
            {
                return NotFound(new { success = false });
            }

            // Note: Single-company enforcement occurs on AddToCart. UpdateAddOns only recalculates totals for existing items.

            decimal addOnsTotal = 0m;
            var addOnSummaries = new List<object>();
            if (addOnIds != null && addOnIds.Length > 0)
            {
                var addOns = await _context.AddOns.Where(a => addOnIds.Contains(a.AddOnId) && a.IsActive).ToListAsync();
                foreach (var a in addOns)
                {
                    addOnsTotal += a.Price;
                    addOnSummaries.Add(new { a.AddOnId, a.Name, a.Price });
                }
            }

            var baseUnitPrice = cartItem.Unit.FinalPrice > 0 ? cartItem.Unit.FinalPrice : cartItem.Unit.Price;
            cartItem.AddOnsJson = JsonSerializer.Serialize(addOnSummaries);
            cartItem.UnitPrice = baseUnitPrice; // keep unit price as base vehicle price
            // Per-cart add-ons: add-ons are added once, not multiplied by quantity
            cartItem.Subtotal = (baseUnitPrice * cartItem.Quantity) + addOnsTotal;

            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // GET: /Cart/Index
        public async Task<IActionResult> Index()
        {
            var customerId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(customerId) || HttpContext.Session.GetString("UserType") != "Customer")
            {
                TempData["Warning"] = "Please login as a customer to view your cart.";
                return RedirectToAction("Login", "Account");
            }
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Unit)
                .ThenInclude(u => u.Owner)
                .ThenInclude(o => o.AddOns)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return View(cart);
        }

        public class AddToCartRequest
        {
            public int unitId { get; set; }
            public int quantity { get; set; } = 1;
            public int[]? addOnIds { get; set; }
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            var customerId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(customerId) || HttpContext.Session.GetString("UserType") != "Customer")
            {
                return Unauthorized(new { success = false, message = "Please login as a customer." });
            }

            var unit = await _context.Units.FindAsync(request.unitId);

            if (unit == null)
            {
                return NotFound();
            }

            // Enforce single-company rule: block adding vehicles from a different company than existing cart items
            var existingCartWithItems = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Unit)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            if (existingCartWithItems != null && existingCartWithItems.CartItems != null && existingCartWithItems.CartItems.Count > 0)
            {
                var existingCompanyId = existingCartWithItems.CartItems.First().Unit.CompanyId;
                if (existingCompanyId != unit.CompanyId)
                {
                    return Json(new
                    {
                        success = false,
                        message = "You cannot add vehicles from multiple companies to your cart. Please remove your existing items before adding vehicles from another company."
                    });
                }
            }

            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                _context.Carts.Add(cart);
                // Save immediately to ensure CartId is generated before adding CartItems
                await _context.SaveChangesAsync();
            }

            var unitPrice = unit.FinalPrice > 0 ? unit.FinalPrice : unit.Price;
            var quantity = request.quantity > 0 ? request.quantity : 1;

            // Merge duplicates: if the same unit is already in the cart, just increase quantity
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.UnitId == unit.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = unitPrice;
                existingItem.Subtotal = unitPrice * existingItem.Quantity;
                existingItem.AddOnsJson = null; // add-ons not used anymore
                _context.CartItems.Update(existingItem);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Quantity updated for existing vehicle in cart." });
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    UnitId = unit.Id,
                    UnitPrice = unitPrice,
                    Quantity = quantity,
                    AddOnsJson = null,
                    Subtotal = unitPrice * quantity
                };

                _context.CartItems.Add(cartItem);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Vehicle successfully added to cart!" });
            }
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);

            if (cartItem == null)
            {
                return NotFound();
            }

            cartItem.Quantity = quantity;
            cartItem.Subtotal = cartItem.UnitPrice * quantity;

            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var customerId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(customerId) || HttpContext.Session.GetString("UserType") != "Customer")
            {
                return Unauthorized(new { success = false, message = "Please login as a customer." });
            }
            var cart = await _context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }
    }
}
