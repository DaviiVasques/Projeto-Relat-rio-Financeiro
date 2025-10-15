using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoRelatorioFinanceiro.Models;
using ProjetoRelatorioFinanceiro.Services;
using ProjetoRelatorioFinanceiro.Data;

namespace ProjetoRelatorioFinanceiro.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ReportService _reportService;
    private readonly CurrencyService _currencyService;
    private readonly ApplicationDbContext _context;

    public HomeController(
        ILogger<HomeController> logger,
        ReportService reportService,
        CurrencyService currencyService,
        ApplicationDbContext context)
    {
        _logger = logger;
        _reportService = reportService;
        _currencyService = currencyService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Carregar dados para a view
        ViewBag.Statistics = await _reportService.GetGeneralStatisticsAsync();
        ViewBag.TopClients = await _reportService.GetTop10ClientsByTransactionVolumeLastQuarterAsync();
        ViewBag.AccountBalances = await _reportService.GetAccountBalancesAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
