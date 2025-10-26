using FinalWebSite.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FinalWebSite.Controllers
{
    public class ReceiptController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReceiptController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Receipt/Print/5
        public async Task<IActionResult> Print(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .Include(s => s.Owner)
                .ThenInclude(o => o.Company)
                .FirstOrDefaultAsync(m => m.TransactionId == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }
    }
}
