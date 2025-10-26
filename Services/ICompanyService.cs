using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface ICompanyService
    {
        Task<IEnumerable<Company>> GetAllCompaniesAsync();
        Task<Company?> GetCompanyByIdAsync(int id);
        Task<Company?> GetCompanyByNameAsync(string name);
        Task<Company?> GetCompanyWithUnitsAsync(int id);
        Task<Company?> GetCompanyWithOwnersAsync(int id);
        Task<bool> HasDuplicateCompanyNamesAsync();
        Task<int> CountOwnersForCompanyAsync(int companyId);
        Task<bool> UpdateCompanyAsync(Company company);
        Task<IEnumerable<Unit>> GetCompanyVehiclesAsync(int companyId);
    }
}
