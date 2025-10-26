using FinalWebSite.Models;

namespace FinalWebSite.Services
{
    public interface IAuthService
    {
        Task<Admin?> AuthenticateAdminAsync(string email, string password);
        Task<OwnerProfile?> AuthenticateOwnerAsync(string email, string password);
        Task<Customer?> AuthenticateCustomerAsync(string email, string password);
        Task<OwnerProfile?> RegisterOwnerAsync(OwnerProfile owner, string password);
        Task<Customer?> RegisterCustomerAsync(Customer customer, string password);
        Task<bool> VerifyOwnerAsync(int ownerId, int adminId);
        Task<bool> RejectOwnerAsync(int ownerId, int adminId, string reason);
        Task<object?> LoginAsync(string email, string password, string userType);
        Task<OwnerProfile?> GetOwnerByIdAsync(int ownerId);
        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<bool> UpdateOwnerAsync(OwnerProfile owner, string? auditAction = null, string? details = null);
        Task<bool> UpdateCustomerAsync(Customer customer, string? auditAction = null, string? details = null);
        Task<Admin?> GetAdminByIdAsync(int adminId);
        Task<bool> UpdateAdminAsync(Admin admin, string? auditAction = null, string? details = null);
    }
}
