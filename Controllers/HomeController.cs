using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nueva_carpeta__3_.Models;
using Nueva_carpeta__3_.Services;

namespace Nueva_carpeta__3_.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IBikeDataService _bikeDataService;

    public HomeController(ILogger<HomeController> logger, IBikeDataService bikeDataService)
    {
        _logger = logger;
        _bikeDataService = bikeDataService;
    }

    public IActionResult Index()
    {
        return View(_bikeDataService.GetDashboard());
    }

    public IActionResult Map()
    {
        return View(new MapPageViewModel
        {
            Routes = _bikeDataService.GetRoutes(),
            Alerts = _bikeDataService.GetAlerts(),
            ReportForm = new ReportInputModel { ReturnAction = nameof(Map) },
            StatusMessage = TempData["StatusMessage"] as string
        });
    }

    public IActionResult Routes(string? search)
    {
        return View(new RoutesPageViewModel
        {
            Search = search ?? string.Empty,
            Routes = _bikeDataService.GetRoutes(search),
            StatusMessage = TempData["StatusMessage"] as string
        });
    }

    public IActionResult Stats()
    {
        return View(new StatsPageViewModel
        {
            Stats = _bikeDataService.GetStats(),
            FavoriteRoutes = _bikeDataService.GetFavoriteRoutes()
        });
    }

    public IActionResult Profile()
    {
        return View(new ProfilePageViewModel
        {
            Profile = _bikeDataService.GetProfile(),
            FavoriteRoutes = _bikeDataService.GetFavoriteRoutes()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateReport(ReportInputModel report)
    {
        if (!ModelState.IsValid)
        {
            return View("Map", new MapPageViewModel
            {
                Routes = _bikeDataService.GetRoutes(),
                Alerts = _bikeDataService.GetAlerts(),
                ReportForm = report,
                StatusMessage = "Completa todos los campos del reporte."
            });
        }

        _bikeDataService.AddAlert(report);
        TempData["StatusMessage"] = "Reporte enviado correctamente.";
        return RedirectToAction(string.IsNullOrWhiteSpace(report.ReturnAction) ? nameof(Map) : report.ReturnAction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleFavorite(int routeId, string returnAction = "Routes")
    {
        bool isFavorite = _bikeDataService.ToggleFavorite(routeId);
        TempData["StatusMessage"] = isFavorite ? "Ruta guardada en favoritos." : "Ruta eliminada de favoritos.";
        return RedirectToAction(returnAction);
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
