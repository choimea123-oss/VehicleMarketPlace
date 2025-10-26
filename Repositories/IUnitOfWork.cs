using FinalWebSite.Models;

namespace FinalWebSite.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Admin> Admins { get; }
        IRepository<Company> Companies { get; }
        IRepository<OwnerProfile> OwnerProfiles { get; }
        IRepository<Customer> Customers { get; }
        IRepository<Unit> Units { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Sale> Sales { get; }
        IRepository<Commission> Commissions { get; }
        IRepository<DiscountRule> DiscountRules { get; }
        IRepository<InventoryTransaction> InventoryTransactions { get; }
        IRepository<Notification> Notifications { get; }
        IRepository<AuditLog> AuditLogs { get; }
        IRepository<Receipt> Receipts { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
