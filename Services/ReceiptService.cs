using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class ReceiptService : IReceiptService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public ReceiptService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<Receipt?> GetReceiptByIdAsync(int id)
        {
            return await _context.Receipts
                .Include(r => r.Sale)
                .ThenInclude(s => s.Unit)
                .Include(r => r.Owner)
                .ThenInclude(o => o.Company)
                .Include(r => r.Customer)
                .Include(r => r.Unit)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> UpdateReceiptAsync(Receipt receipt)
        {
            receipt.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Receipts.Update(receipt);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<Receipt> CreateReceiptAsync(Receipt receipt)
        {
            receipt.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Receipts.AddAsync(receipt);
            await _unitOfWork.SaveChangesAsync();
            return receipt;
        }
    }
}
