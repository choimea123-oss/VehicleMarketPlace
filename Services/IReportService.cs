using FinalWebSite.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinalWebSite.Services
{
    public interface IReportService
    {
        Task<dynamic> GenerateSalesReportAsync(int ownerId, DateTime startDate, DateTime endDate);
    }
}
