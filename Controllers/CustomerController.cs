using Microsoft.AspNetCore.Mvc;
using FinalWebSite.Services;

namespace FinalWebSite.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IInventoryService _inventoryService;

        public CustomerController(
            ICompanyService companyService,
            IInventoryService inventoryService)
        {
            _companyService = companyService;
            _inventoryService = inventoryService;
        }

        private bool IsCustomerLoggedIn()
        {
            var userType = HttpContext.Session.GetString("UserType");
            return userType == "Customer";
        }

        private int GetCustomerId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        // GET: Customer/Index
        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllCompaniesAsync();
            return View(companies);
        }

        // GET: Customer/CompanyVehicles/5
        public async Task<IActionResult> CompanyVehicles(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            if (company == null)
            {
                TempData["Error"] = "Company not found.";
                return RedirectToAction("Index");
            }

            var vehicles = await _companyService.GetCompanyVehiclesAsync(id);

            ViewBag.Company = company;
            return View(vehicles);
        }

        // GET: Customer/VehicleDetails/5
        public async Task<IActionResult> VehicleDetails(int id)
        {
            var vehicle = await _inventoryService.GetUnitByIdAsync(id);

            if (vehicle == null || vehicle.IsHidden || !vehicle.VisibleToCustomers)
            {
                TempData["Error"] = "Vehicle not found or not available.";
                return RedirectToAction("Index");
            }

            return View(vehicle);
        }

        // GET: Customer/Search
        public async Task<IActionResult> Search(string query, string? by)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return RedirectToAction("Index");
            }

            var results = await _inventoryService.SearchUnitsAsync(query, by);
            ViewBag.Query = query;
            ViewBag.By = by;

            return View(results);
        }

        // GET: Customer/BrowseAll
        public async Task<IActionResult> BrowseAll()
        {
            var allVehicles = await _inventoryService.GetAllVisibleUnitsAsync();
            return View(allVehicles);
        }

        // GET: Customer/ContactOwner/5
        public async Task<IActionResult> ContactOwner(int unitId)
        {
            var vehicle = await _inventoryService.GetUnitByIdAsync(unitId);

            if (vehicle == null || vehicle.Owner == null)
            {
                TempData["Error"] = "Vehicle or owner information not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Vehicle = vehicle;
            return View(vehicle.Owner);
        }
    }
}
