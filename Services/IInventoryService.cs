using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IInventoryService
    {
        Task<Unit?> GetUnitByIdAsync(int id);
        Task<IEnumerable<Unit>> GetAllUnitsAsync();
        Task<IEnumerable<Unit>> GetUnitsByCompanyAsync(int companyId);
        Task<IEnumerable<Unit>> GetUnitsByOwnerAsync(int ownerId);
        Task<IEnumerable<Unit>> GetVisibleUnitsAsync();
        Task<IEnumerable<Unit>> GetAllVisibleUnitsAsync();
        Task<Unit?> CreateUnitAsync(Unit unit, int ownerId);
        Task<Unit?> AddUnitAsync(Unit unit);
        Task<bool> UpdateUnitAsync(Unit unit, int ownerId);
        Task<bool> DeleteUnitAsync(int id, int ownerId);
        Task<bool> HideUnitAsync(int id, int ownerId);
        Task<bool> UnhideUnitAsync(int id, int ownerId);
        Task<bool> UpdateStockAsync(int unitId, int quantity, string changeType, string reason);
        Task<IEnumerable<Unit>> SearchUnitsAsync(string searchTerm, string? by = null);
        Task<string> GetStockLevelBadgeAsync(int stockLevel);
        Task<object> GetOwnerStatsAsync(int ownerId);
    }
}
