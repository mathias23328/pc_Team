using Nueva_carpeta__3_.Models;

namespace Nueva_carpeta__3_.Services;

public interface IBikeDataService
{
    DashboardViewModel GetDashboard();
    IReadOnlyList<BikeRoute> GetRoutes(string? search = null);
    IReadOnlyList<BikeRoute> GetFavoriteRoutes();
    IReadOnlyList<BikeAlert> GetAlerts();
    BikeStatsSummary GetStats();
    BikeProfileSummary GetProfile();
    bool ToggleFavorite(int routeId);
    void AddAlert(ReportInputModel report);
}

public class BikeDataService : IBikeDataService
{
    private readonly List<BikeRoute> _routes;
    private readonly List<BikeAlert> _alerts;
    private readonly BikeProfileSummary _profile;

    public BikeDataService()
    {
        _routes = new List<BikeRoute>
        {
            new() { Id = 1, Name = "Ciclovia Universitaria", Description = "Ruta dedicada para ciclistas con excelente iluminacion.", Category = "Universidad", Difficulty = "Facil", DifficultyClass = "easy", DistanceText = "3.2 km", DurationText = "15 min", SafetyScore = 95, Stars = 4, BestTime = "6:30 a.m. - 5:00 p.m.", SafePoint = "Plaza universitaria", IsFavorite = true },
            new() { Id = 2, Name = "Ruta Parque Central", Description = "Atraviesa el parque principal con carriles compartidos.", Category = "Trabajo", Difficulty = "Moderada", DifficultyClass = "moderate", DistanceText = "5.8 km", DurationText = "25 min", SafetyScore = 78, Stars = 3, BestTime = "7:00 a.m. - 6:00 p.m.", SafePoint = "Estacion verde", IsFavorite = true },
            new() { Id = 3, Name = "Ciclovia Ribera", Description = "Ruta escenica junto al rio con paisajes y zonas de descanso.", Category = "Recreativa", Difficulty = "Moderada", DifficultyClass = "moderate", DistanceText = "8.5 km", DurationText = "40 min", SafetyScore = 88, Stars = 5, BestTime = "4:00 p.m. - 7:00 p.m.", SafePoint = "Mirador costero", IsFavorite = true },
            new() { Id = 4, Name = "Ruta Campus Sur", Description = "Conecta los principales edificios del campus con pasos seguros.", Category = "Universidad", Difficulty = "Facil", DifficultyClass = "easy", DistanceText = "2.1 km", DurationText = "10 min", SafetyScore = 92, Stars = 4, BestTime = "6:00 a.m. - 8:00 p.m.", SafePoint = "Biblioteca central", IsFavorite = false }
        };

        _alerts = new List<BikeAlert>
        {
            new() { Id = 1, Title = "Hueco grande en Av. Libertad con Calle 9", Description = "Se recomienda desviar una cuadra hacia la ciclovia interna.", Severity = "Alta", Area = "Centro", Recommendation = "Tomar la via lateral y reducir velocidad." },
            new() { Id = 2, Title = "Poca iluminacion cerca del puente peatonal", Description = "Mejor usar esta ruta en grupo o durante el dia.", Severity = "Precaucion", Area = "Ribera", Recommendation = "Evitar despues de las 7 p.m." },
            new() { Id = 3, Title = "Basura acumulada en carril bici del mercado", Description = "El paso sigue habilitado, pero conviene reducir velocidad.", Severity = "Seguimiento", Area = "Mercado", Recommendation = "Circular por el costado izquierdo." }
        };

        _profile = new BikeProfileSummary
        {
            DisplayName = "Usuario Ciclista",
            MemberSince = "Marzo 2026",
            SavedRoutes = _routes.Count(route => route.IsFavorite),
            ReportsCreated = _alerts.Count,
            SafetyTips = new[]
            {
                "Usa casco siempre",
                "Luces delanteras y traseras",
                "Respeta las senales de transito"
            }
        };
    }

    public DashboardViewModel GetDashboard()
    {
        return new DashboardViewModel
        {
            Profile = GetProfile(),
            Stats = GetStats(),
            Routes = GetRoutes().Take(4).ToList(),
            Alerts = GetAlerts().Take(3).ToList()
        };
    }

    public IReadOnlyList<BikeRoute> GetRoutes(string? search = null)
    {
        IEnumerable<BikeRoute> query = _routes.OrderByDescending(route => route.SafetyScore);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(route =>
                route.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                route.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                route.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public IReadOnlyList<BikeRoute> GetFavoriteRoutes()
    {
        return _routes.Where(route => route.IsFavorite).OrderByDescending(route => route.SafetyScore).ToList();
    }

    public IReadOnlyList<BikeAlert> GetAlerts()
    {
        return _alerts.OrderByDescending(alert => alert.Id).ToList();
    }

    public BikeStatsSummary GetStats()
    {
        return new BikeStatsSummary
        {
            TotalDistanceKm = 127.3m,
            CompletedRoutes = 18,
            TotalHours = 12,
            ReportsSent = _alerts.Count,
            AverageSafety = (int)Math.Round(_routes.Average(route => route.SafetyScore))
        };
    }

    public BikeProfileSummary GetProfile()
    {
        _profile.SavedRoutes = _routes.Count(route => route.IsFavorite);
        _profile.ReportsCreated = _alerts.Count;
        return _profile;
    }

    public bool ToggleFavorite(int routeId)
    {
        BikeRoute? route = _routes.FirstOrDefault(item => item.Id == routeId);
        if (route is null)
        {
            return false;
        }

        route.IsFavorite = !route.IsFavorite;
        return route.IsFavorite;
    }

    public void AddAlert(ReportInputModel report)
    {
        int nextId = _alerts.Count == 0 ? 1 : _alerts.Max(alert => alert.Id) + 1;
        _alerts.Add(new BikeAlert
        {
            Id = nextId,
            Title = report.Title,
            Description = report.Description,
            Severity = report.Severity,
            Area = report.Area,
            Recommendation = "Reporte enviado por la comunidad. Revisar el sector y tomar precauciones."
        });
    }
}