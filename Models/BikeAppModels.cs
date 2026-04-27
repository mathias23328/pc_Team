using System.ComponentModel.DataAnnotations;

namespace Nueva_carpeta__3_.Models;

public class BikeRoute
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string DifficultyClass { get; set; } = string.Empty;
    public string DistanceText { get; set; } = string.Empty;
    public string DurationText { get; set; } = string.Empty;
    public int SafetyScore { get; set; }
    public int Stars { get; set; }
    public string BestTime { get; set; } = string.Empty;
    public string SafePoint { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
}

public class BikeAlert
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
}

public class BikeProfileSummary
{
    public string DisplayName { get; set; } = string.Empty;
    public string MemberSince { get; set; } = string.Empty;
    public int SavedRoutes { get; set; }
    public int ReportsCreated { get; set; }
    public IReadOnlyList<string> SafetyTips { get; set; } = Array.Empty<string>();
}

public class BikeStatsSummary
{
    public decimal TotalDistanceKm { get; set; }
    public int CompletedRoutes { get; set; }
    public int TotalHours { get; set; }
    public int ReportsSent { get; set; }
    public int AverageSafety { get; set; }
}

public class ReportInputModel
{
    [Required(ErrorMessage = "Ingresa una zona.")]
    public string Area { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa un titulo.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Describe el problema.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona una severidad.")]
    public string Severity { get; set; } = "Precaucion";

    public string ReturnAction { get; set; } = "Map";
}

public class DashboardViewModel
{
    public BikeProfileSummary Profile { get; set; } = new();
    public BikeStatsSummary Stats { get; set; } = new();
    public IReadOnlyList<BikeRoute> Routes { get; set; } = Array.Empty<BikeRoute>();
    public IReadOnlyList<BikeAlert> Alerts { get; set; } = Array.Empty<BikeAlert>();
}

public class RoutesPageViewModel
{
    public string Search { get; set; } = string.Empty;
    public IReadOnlyList<BikeRoute> Routes { get; set; } = Array.Empty<BikeRoute>();
    public string? StatusMessage { get; set; }
}

public class MapPageViewModel
{
    public IReadOnlyList<BikeRoute> Routes { get; set; } = Array.Empty<BikeRoute>();
    public IReadOnlyList<BikeAlert> Alerts { get; set; } = Array.Empty<BikeAlert>();
    public ReportInputModel ReportForm { get; set; } = new();
    public string? StatusMessage { get; set; }
}

public class StatsPageViewModel
{
    public BikeStatsSummary Stats { get; set; } = new();
    public IReadOnlyList<BikeRoute> FavoriteRoutes { get; set; } = Array.Empty<BikeRoute>();
}

public class ProfilePageViewModel
{
    public BikeProfileSummary Profile { get; set; } = new();
    public IReadOnlyList<BikeRoute> FavoriteRoutes { get; set; } = Array.Empty<BikeRoute>();
}