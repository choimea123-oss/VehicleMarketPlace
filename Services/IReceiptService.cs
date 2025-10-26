using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IReceiptService
    {
        Task<Receipt?> GetReceiptByIdAsync(int id);
        Task<bool> UpdateReceiptAsync(Receipt receipt);
        Task<Receipt> CreateReceiptAsync(Receipt receipt);
    }
}
