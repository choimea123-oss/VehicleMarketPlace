using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FinalWebSite.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<dynamic> GenerateSalesReportAsync(int ownerId, DateTime startDate, DateTime endDate)
        {
            var sales = await _context.Sales
                .Where(s => s.OwnerId == ownerId && s.CreatedAt >= startDate && s.CreatedAt <= endDate)
                .Include(s => s.Unit)
                .Include(s => s.Customer)
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => p.Sale.OwnerId == ownerId && p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .ToListAsync();

            var commissions = await _context.Commissions
                .Where(c => c.OwnerId == ownerId && c.CreatedAt >= startDate && c.CreatedAt <= endDate)
                .ToListAsync();

            var totalSales = sales.Sum(s => s.TotalAmount);
            var totalDiscounts = sales.Sum(s => s.DiscountApplied);
            var totalPayments = payments.Sum(p => p.AmountPaid);
            var totalCommissions = commissions.Where(c => c.IsPaid).Sum(c => c.CommissionAmount);
            var outstandingCommissions = commissions.Where(c => !c.IsPaid).Sum(c => c.CommissionAmount);

            return new
            {
                Period = $"{startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy}",
                TotalSales = sales.Count,
                TotalRevenue = totalSales,
                TotalDiscounts = totalDiscounts,
                NetRevenue = totalSales - totalDiscounts,
                TotalPaymentsReceived = totalPayments,
                TotalCommissionsPaid = totalCommissions,
                OutstandingCommissions = outstandingCommissions,
                Sales = sales.Select(s => new
                {
                    s.TransactionId,
                    s.CreatedAt,
                    s.PaymentStatus,
                    s.TotalAmount,
                    s.DiscountApplied,
                    s.PartialPayment,
                    s.RemainingBalance,
                    VehicleName = s.Unit?.VehicleName,
                    CustomerName = s.Customer?.Name ?? "Unknown"
                }).ToList()
            };
        }
    }
}
