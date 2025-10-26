using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinalWebSite.Services
{
    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;

        public SaleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sale>> GetSalesByOwnerAsync(int ownerId)
        {
            return await _context.Sales
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .Where(s => s.OwnerId == ownerId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<Sale?> GetSaleByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.TransactionId == id);
        }
    }
}
