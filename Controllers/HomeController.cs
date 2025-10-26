using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinalWebSite.Models;
using FinalWebSite.Services;

namespace FinalWebSite.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICompanyService _companyService;

    public HomeController(ILogger<HomeController> logger, ICompanyService companyService)
    {
        _logger = logger;
        _companyService = companyService;
    }

    public async Task<IActionResult> Index()
    {
        var companies = await _companyService.GetAllCompaniesAsync();
        return View(companies);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
