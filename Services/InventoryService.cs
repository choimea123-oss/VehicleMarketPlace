using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;

        public InventoryService(IUnitOfWork unitOfWork, ApplicationDbContext context, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<Unit?> GetUnitByIdAsync(int id)
        {
            return await _context.Units
                .Include(u => u.Company)
                .Include(u => u.Owner)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<Unit>> GetAllUnitsAsync()
        {
            return await _context.Units
                .Include(u => u.Company)
                .Include(u => u.Owner)
                .Where(u => !u.IsHidden)
                .ToListAsync();
        }

        public async Task<IEnumerable<Unit>> GetUnitsByCompanyAsync(int companyId)
        {
            return await _context.Units
                .Include(u => u.Owner)
                .Where(u => u.CompanyId == companyId && !u.IsHidden && u.VisibleToCustomers)
                .ToListAsync();
        }

        public async Task<IEnumerable<Unit>> GetUnitsByOwnerAsync(int ownerId)
        {
            return await _context.Units
                .Include(u => u.Company)
                .Where(u => u.OwnerId == ownerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Unit>> GetVisibleUnitsAsync()
        {
            return await _context.Units
                .Include(u => u.Company)
                .Include(u => u.Owner)
                .Where(u => !u.IsHidden && u.VisibleToCustomers && u.StockLevel > 0)
                .ToListAsync();
        }

        public async Task<Unit?> CreateUnitAsync(Unit unit, int ownerId)
        {
            var owner = await _unitOfWork.OwnerProfiles.GetByIdAsync(ownerId);
            if (owner == null || owner.Status != "Active")
                return null;

            unit.OwnerId = ownerId;
            unit.CompanyId = owner.CompanyId;
            unit.CreatedAt = DateTime.UtcNow;
            unit.IsHidden = false;

            await _unitOfWork.Units.AddAsync(unit);
            await _unitOfWork.SaveChangesAsync();

            // Create inventory transaction
            var transaction = new InventoryTransaction
            {
                UnitId = unit.Id,
                ChangeType = "Added",
                QuantityChanged = unit.StockLevel,
                PreviousStock = 0,
                NewStock = unit.StockLevel,
                Reason = "Initial stock",
                PerformedByUserId = ownerId,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.InventoryTransactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();

            return unit;
        }

        public async Task<bool> UpdateUnitAsync(Unit unit, int ownerId)
        {
            var existingUnit = await _unitOfWork.Units.GetByIdAsync(unit.Id);
            if (existingUnit == null || existingUnit.OwnerId != ownerId)
                return false;

            existingUnit.VehicleName = unit.VehicleName;
            existingUnit.Model = unit.Model;
            existingUnit.Variant = unit.Variant;
            existingUnit.Price = unit.Price;
            existingUnit.Description = unit.Description;
            existingUnit.Year = unit.Year;
            existingUnit.Mileage = unit.Mileage;
            existingUnit.FuelType = unit.FuelType;
            existingUnit.Transmission = unit.Transmission;
            existingUnit.Color = unit.Color;
            existingUnit.EngineSize = unit.EngineSize;
            existingUnit.Horsepower = unit.Horsepower;
            existingUnit.SeatingCapacity = unit.SeatingCapacity;
            existingUnit.ImageUrls = unit.ImageUrls;
            existingUnit.VisibleToCustomers = unit.VisibleToCustomers;
            existingUnit.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Units.Update(existingUnit);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteUnitAsync(int id, int ownerId)
        {
            var unit = await _unitOfWork.Units.GetByIdAsync(id);
            if (unit == null || unit.OwnerId != ownerId)
                return false;

            _unitOfWork.Units.Remove(unit);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> HideUnitAsync(int id, int ownerId)
        {
            var unit = await _unitOfWork.Units.GetByIdAsync(id);
            if (unit == null || unit.OwnerId != ownerId)
                return false;

            unit.IsHidden = true;
            unit.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Units.Update(unit);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnhideUnitAsync(int id, int ownerId)
        {
            var unit = await _unitOfWork.Units.GetByIdAsync(id);
            if (unit == null || unit.OwnerId != ownerId)
                return false;

            unit.IsHidden = false;
            // Ensure the unit becomes visible to customers when unhidden
            unit.VisibleToCustomers = true;
            unit.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Units.Update(unit);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateStockAsync(int unitId, int quantity, string changeType, string reason)
        {
            var unit = await _unitOfWork.Units.GetByIdAsync(unitId);
            if (unit == null)
                return false;

            int previousStock = unit.StockLevel;
            
            if (changeType == "Sold")
                unit.StockLevel -= quantity;
            else if (changeType == "Added")
                unit.StockLevel += quantity;
            else if (changeType == "Adjusted")
                unit.StockLevel = quantity;

            if (unit.StockLevel < 0)
                unit.StockLevel = 0;

            _unitOfWork.Units.Update(unit);

            // Create inventory transaction
            var transaction = new InventoryTransaction
            {
                UnitId = unitId,
                ChangeType = changeType,
                QuantityChanged = Math.Abs(unit.StockLevel - previousStock),
                PreviousStock = previousStock,
                NewStock = unit.StockLevel,
                Reason = reason,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.InventoryTransactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();

            // Check for low stock and send notification
            if (changeType == "Sold" && unit.StockLevel <= 2 && unit.StockLevel > 0)
            {
                await _notificationService.NotifyLowStockAsync(unit.OwnerId, unit.VehicleName, unit.StockLevel);
            }

            return true;
        }

        public async Task<IEnumerable<Unit>> SearchUnitsAsync(string searchTerm, string? by = null)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Enumerable.Empty<Unit>();
            }

            var q = _context.Units
                .Include(u => u.Company)
                .Include(u => u.Owner)
                .Where(u => !u.IsHidden && u.VisibleToCustomers);

            switch ((by ?? string.Empty).Trim().ToLower())
            {
                case "name":
                    q = q.Where(u => u.VehicleName.Contains(searchTerm) || u.Model.Contains(searchTerm));
                    break;
                case "chassis":
                    q = q.Where(u => u.ChassisNumber.Contains(searchTerm));
                    break;
                case "engine":
                    q = q.Where(u => u.EngineNumber.Contains(searchTerm));
                    break;
                default:
                    q = q.Where(u =>
                        u.VehicleName.Contains(searchTerm) ||
                        u.Model.Contains(searchTerm) ||
                        u.ChassisNumber.Contains(searchTerm) ||
                        u.EngineNumber.Contains(searchTerm));
                    break;
            }

            return await q.ToListAsync();
        }

        public Task<string> GetStockLevelBadgeAsync(int stockLevel)
        {
            if (stockLevel == 0)
                return Task.FromResult("Out of Stock");
            else if (stockLevel <= 2)
                return Task.FromResult("Low");
            else if (stockLevel <= 5)
                return Task.FromResult("Moderate");
            else
                return Task.FromResult("High");
        }

        public async Task<IEnumerable<Unit>> GetAllVisibleUnitsAsync()
        {
            return await _context.Units
                .Include(u => u.Company)
                .Include(u => u.Owner)
                .Where(u => !u.IsHidden && u.VisibleToCustomers)
                .ToListAsync();
        }

        public async Task<Unit?> AddUnitAsync(Unit unit)
        {
            unit.CreatedAt = DateTime.UtcNow;
            unit.IsHidden = false;
            unit.VisibleToCustomers = true;

            await _unitOfWork.Units.AddAsync(unit);
            await _unitOfWork.SaveChangesAsync();

            return unit;
        }

        public async Task<object> GetOwnerStatsAsync(int ownerId)
        {
            var units = await _context.Units
                .Where(u => u.OwnerId == ownerId)
                .ToListAsync();

            var sales = await _context.Sales
                .Where(s => s.OwnerId == ownerId)
                .ToListAsync();

            var commissions = await _context.Commissions
                .Where(c => c.OwnerId == ownerId)
                .ToListAsync();

            return new
            {
                TotalUnits = units.Count,
                ActiveUnits = units.Count(u => !u.IsHidden && u.VisibleToCustomers),
                TotalRevenue = sales.Sum(s => s.TotalAmount),
                TotalSales = sales.Count,
                PendingCommission = commissions.Where(c => !c.IsPaid).Sum(c => c.CommissionAmount),
                LowStockUnits = units.Count(u => u.StockLevel <= 2 && !u.IsHidden)
            };
        }
    }
}