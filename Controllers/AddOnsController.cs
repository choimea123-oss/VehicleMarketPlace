using FinalWebSite.Data;
using FinalWebSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace FinalWebSite.Controllers
{
    public class AddOnsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AddOnsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsOwner()
        {
            return HttpContext.Session.GetString("UserType") == "Owner";
        }

        private int GetOwnerId()
        {
            int.TryParse(HttpContext.Session.GetString("UserId"), out var id);
            return id;
        }

        // GET: /AddOns
        public async Task<IActionResult> Index()
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            var ownerId = GetOwnerId();
            var addOns = await _context.AddOns.Where(a => a.OwnerId == ownerId).ToListAsync();
            return View(addOns);
        }

        // GET: /AddOns/Create
        public IActionResult Create()
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            return View(new AddOn());
        }

        // POST: /AddOns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Price,Description,IsActive")] AddOn addOn, IFormFile? imageFile)
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            addOn.OwnerId = GetOwnerId(); 
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "addons");
                    Directory.CreateDirectory(uploads);
                    var safeName = Path.GetFileName(imageFile.FileName);
                    var uniqueFileName = $"{Guid.NewGuid()}_{safeName}";
                    var filePath = Path.Combine(uploads, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    addOn.ImageUrl = $"/uploads/addons/{uniqueFileName}";
                }
                _context.Add(addOn);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(addOn);
        }

        // GET: /AddOns/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            if (id == null)
            {
                return NotFound();
            }

            var addOn = await _context.AddOns.FindAsync(id);
            if (addOn == null)
            {
                return NotFound();
            }
            if (addOn.OwnerId != GetOwnerId()) return Forbid();
            return View(addOn);
        }

        // POST: /AddOns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AddOnId,OwnerId,Name,Price,Description,ImageUrl,IsActive")] AddOn addOn, IFormFile? imageFile)
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            if (id != addOn.AddOnId)
            {
                return NotFound();
            }
            if (addOn.OwnerId != GetOwnerId()) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle optional image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "addons");
                        Directory.CreateDirectory(uploads);
                        var safeName = Path.GetFileName(imageFile.FileName);
                        var uniqueFileName = $"{Guid.NewGuid()}_{safeName}";
                        var filePath = Path.Combine(uploads, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                        addOn.ImageUrl = $"/uploads/addons/{uniqueFileName}";
                    }
                    _context.Update(addOn);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AddOnExists(addOn.AddOnId))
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
            return View(addOn);
        }

        // GET: /AddOns/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            if (id == null)
            {
                return NotFound();
            }

            var addOn = await _context.AddOns
                .FirstOrDefaultAsync(m => m.AddOnId == id);
            if (addOn == null)
            {
                return NotFound();
            }
            if (addOn.OwnerId != GetOwnerId()) return Forbid();

            return View(addOn);
        }

        // POST: /AddOns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsOwner()) return RedirectToAction("Login", "Account");
            var addOn = await _context.AddOns.FindAsync(id);
            if (addOn == null) return NotFound();
            if (addOn.OwnerId != GetOwnerId()) return Forbid();
            _context.AddOns.Remove(addOn);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AddOnExists(int id)
        {
            return _context.AddOns.Any(e => e.AddOnId == id);
        }
    }
}
