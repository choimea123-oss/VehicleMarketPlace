using Microsoft.EntityFrameworkCore;
using FinalWebSite.Models;
using FinalWebSite.Repositories;
using FinalWebSite.Data;

namespace FinalWebSite.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public CompanyService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<IEnumerable<Company>> GetAllCompaniesAsync()
        {
            return await _context.Companies
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Company?> GetCompanyByIdAsync(int id)
        {
            return await _unitOfWork.Companies.GetByIdAsync(id);
        }

        public async Task<Company?> GetCompanyByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            var normalized = name.Trim().ToLower();
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Name.ToLower() == normalized);
        }

        public async Task<Company?> GetCompanyWithUnitsAsync(int id)
        {
            return await _context.Companies
                .Include(c => c.Units.Where(u => !u.IsHidden && u.VisibleToCustomers))
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Company?> GetCompanyWithOwnersAsync(int id)
        {
            return await _context.Companies
                .Include(c => c.Owners.Where(o => o.Status == "Active"))
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> UpdateCompanyAsync(Company company)
        {
            var existingCompany = await _unitOfWork.Companies.GetByIdAsync(company.Id);
            if (existingCompany == null)
                return false;

            existingCompany.Name = company.Name;
            existingCompany.Address = company.Address;
            existingCompany.Description = company.Description;
            existingCompany.ImageUrl = company.ImageUrl;

            _unitOfWork.Companies.Update(existingCompany);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Unit>> GetCompanyVehiclesAsync(int companyId)
        {
            return await _context.Units
                .Include(u => u.Owner)
                .Where(u => u.CompanyId == companyId && !u.IsHidden)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> HasDuplicateCompanyNamesAsync()
        {
            var duplicates = await _context.Companies
                .GroupBy(c => c.Name.Trim().ToLower())
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .Where(x => x.Count > 1)
                .AnyAsync();
            return duplicates;
        }

        public async Task<int> CountOwnersForCompanyAsync(int companyId)
        {
            return await _context.OwnerProfiles.CountAsync(o => o.CompanyId == companyId && (o.Status == "Approved" || o.Status == "Pending"));
        }
    }
}
