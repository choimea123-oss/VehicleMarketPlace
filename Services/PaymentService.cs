using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public PaymentService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<Payment?> CreatePaymentAsync(Payment payment)
        {
            var sale = await _unitOfWork.Sales.GetByIdAsync(payment.SaleId);
            if (sale == null)
                return null;

            payment.PaymentDate = DateTime.UtcNow;
            payment.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Payments.AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            // Update sale
            sale.PartialPayment += payment.AmountPaid;
            sale.RemainingBalance -= payment.AmountPaid;
            if (sale.RemainingBalance <= 0)
            {
                sale.PaymentStatus = "Completed";
                sale.RemainingBalance = 0;
            }
            else
            {
                sale.PaymentStatus = "Partial";
            }
            _unitOfWork.Sales.Update(sale);
            await _unitOfWork.SaveChangesAsync();

            // Create notification for owner
            var notification = new Notification
            {
                RecipientId = sale.OwnerId,
                RecipientType = "Owner",
                Message = $"Payment received: ₱{payment.AmountPaid:N2} for {sale.Unit?.VehicleName}",
                Type = "Success",
                Title = "Payment Received",
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();

            return payment;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsBySaleAsync(int saleId)
        {
            return await _context.Payments
                .Where(p => p.SaleId == saleId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<Payment?> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Sale)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}