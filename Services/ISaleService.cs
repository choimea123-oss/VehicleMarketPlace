using FinalWebSite.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinalWebSite.Services
{
    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetSalesByOwnerAsync(int ownerId);
        Task<Sale?> GetSaleByIdAsync(int id);
    }
}
