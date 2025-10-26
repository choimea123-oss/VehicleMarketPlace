using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IAdminService
    {
        Task<Dictionary<string, int>> GetDashboardStatsAsync();
        Task<IEnumerable<OwnerProfile>> GetPendingOwnersAsync();
        Task<IEnumerable<OwnerProfile>> GetAllOwnersAsync();
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<bool> UpdateCommissionAsync(int companyId, decimal percentage, int adminId);
        Task<IEnumerable<AuditLog>> GetAuditLogsAsync(DateTime? startDate = null, DateTime? endDate = null, string? userType = null);
        Task<IEnumerable<Commission>> GetAllCommissionsAsync();
        Task<Dictionary<string, decimal>> GetRevenueStatsAsync();
        Task<bool> MarkCommissionPaidAsync(int commissionId, int adminId);
    }
}
