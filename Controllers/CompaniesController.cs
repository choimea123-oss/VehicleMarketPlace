using FinalWebSite.Data;
using FinalWebSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace FinalWebSite.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompaniesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Companies
        public async Task<IActionResult> Index()
        {
            return View(await _context.Companies.ToListAsync());
        }

        // GET: /Companies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var company = await _context.Companies
                .Include(c => c.Units)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (company == null)
            {
                return NotFound();
            }

            // Filter units for public visibility
            company.Units = company.Units
                .Where(u => u.CompanyId == company.Id && u.VisibleToCustomers && !u.IsHidden)
                .ToList();

            return View(company);
        }

        // GET: /Companies/{id}/Vehicles?category=...&query=...
        public async Task<IActionResult> Vehicles(int id, string? category, string? query)
        {
            IQueryable<Unit> unitsQuery = _context.Units
                .Where(u => u.CompanyId == id && u.VisibleToCustomers && !u.IsHidden);

            if (!string.IsNullOrWhiteSpace(category))
            {
                var cat = category.Trim().ToLower();
                if (cat == "new")
                {
                    unitsQuery = unitsQuery.Where(u => (u.Mileage ?? 0) == 0);
                }
                else if (cat == "used")
                {
                    unitsQuery = unitsQuery.Where(u => (u.Mileage ?? 0) > 0);
                }
                else if (cat == "suv" || cat == "sedan")
                {
                    unitsQuery = unitsQuery.Where(u => (u.Variant ?? "").ToLower().Contains(cat) || (u.Model ?? "").ToLower().Contains(cat));
                }
                else if (cat.StartsWith("price"))
                {
                    // Example: PriceRanges:price<=1000000 or price=500000-1000000
                    // Basic handling: price<=1000000
                    var parts = cat.Split('=');
                    if (parts.Length == 2)
                    {
                        var expr = parts[1];
                        if (expr.Contains('-'))
                        {
                            var rng = expr.Split('-');
                            if (decimal.TryParse(rng[0], out var min) && decimal.TryParse(rng[1], out var max))
                            {
                                unitsQuery = unitsQuery.Where(u => (u.FinalPrice > 0 ? u.FinalPrice : u.Price) >= min && (u.FinalPrice > 0 ? u.FinalPrice : u.Price) <= max);
                            }
                        }
                        else if (expr.StartsWith("<=") && decimal.TryParse(expr.Substring(2), out var up))
                        {
                            unitsQuery = unitsQuery.Where(u => (u.FinalPrice > 0 ? u.FinalPrice : u.Price) <= up);
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLower();
                unitsQuery = unitsQuery.Where(u => (u.VehicleName ?? "").ToLower().Contains(q)
                    || (u.Model ?? "").ToLower().Contains(q)
                    || (u.Variant ?? "").ToLower().Contains(q));
            }

            var list = await unitsQuery
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return PartialView("_VehicleGrid", list);
        }

        // GET: /Companies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        // POST: /Companies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,Description,ImageUrl,CommissionPercentage")] Company company)
        {
            if (id != company.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(company);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompanyExists(company.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(company);
        }

        private bool CompanyExists(int id)
        {
            return _context.Companies.Any(e => e.Id == id);
        }
    }
}
