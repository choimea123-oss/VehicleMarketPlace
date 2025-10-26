using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IPaymentService
    {
        Task<Payment?> CreatePaymentAsync(Payment payment);
        Task<IEnumerable<Payment>> GetPaymentsBySaleAsync(int saleId);
        Task<Payment?> GetPaymentByIdAsync(int id);
    }
}