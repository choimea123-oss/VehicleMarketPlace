using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface ICommissionService
    {
        Task<Commission?> CreateCommissionAsync(Commission commission);
        Task<IEnumerable<Commission>> GetCommissionsByOwnerAsync(int ownerId);
        Task<IEnumerable<Commission>> GetUnpaidCommissionsByOwnerAsync(int ownerId);
        Task<bool> MarkCommissionAsPaidAsync(int commissionId, int adminId);
    }
}
