using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System;
using FinalWebSite.Data;
using FinalWebSite.Models;

namespace FinalWebSite.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            
            Admins = new Repository<Admin>(_context);
            Companies = new Repository<Company>(_context);
            OwnerProfiles = new Repository<OwnerProfile>(_context);
            Customers = new Repository<Customer>(_context);
            Units = new Repository<Unit>(_context);
            Payments = new Repository<Payment>(_context);
            Sales = new Repository<Sale>(_context);
            Commissions = new Repository<Commission>(_context);
            DiscountRules = new Repository<DiscountRule>(_context);
            InventoryTransactions = new Repository<InventoryTransaction>(_context);
            Notifications = new Repository<Notification>(_context);
            AuditLogs = new Repository<AuditLog>(_context);
            Receipts = new Repository<Receipt>(_context);
        }

        public IRepository<Admin> Admins { get; private set; }
        public IRepository<Company> Companies { get; private set; }
        public IRepository<OwnerProfile> OwnerProfiles { get; private set; }
        public IRepository<Customer> Customers { get; private set; }
        public IRepository<Unit> Units { get; private set; }
        public IRepository<Payment> Payments { get; private set; }
        public IRepository<Sale> Sales { get; private set; }
        public IRepository<Commission> Commissions { get; private set; }
        public IRepository<DiscountRule> DiscountRules { get; private set; }
        public IRepository<InventoryTransaction> InventoryTransactions { get; private set; }
        public IRepository<Notification> Notifications { get; private set; }
        public IRepository<AuditLog> AuditLogs { get; private set; }
        public IRepository<Receipt> Receipts { get; private set; }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.Error.WriteLine("[EF] DbUpdateException: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Console.Error.WriteLine("[EF] InnerException: " + ex.InnerException.Message);
                }
                throw;
            }
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
