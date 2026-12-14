using System.Globalization;
using System.Security.Claims;

namespace Airport.Web.Bookings;

public static class BookingPermissions
{
    private static readonly CultureInfo PtCulture = CultureInfo.GetCultureInfo("pt-PT");

    public static bool CanManageBookings(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        return user.IsInRole("BookingManagement") || user.IsInRole("Administrator");
    }

    public static string GetRoleDisplay(ClaimsPrincipal? user) =>
        user?.FindFirstValue(ClaimTypes.Role) ?? "Desconhecido";

    /// <summary>
    /// Voos cancelados ou já encerrados (CheckIn, Boarding, Departed, Arrived) não são reserváveis.
    /// Apenas voos Scheduled ou Delayed aceitam novas pesquisas de reserva direta.
    /// </summary>
    public static bool IsFlightReservable(string? status) =>
        string.Equals(status, "Scheduled", StringComparison.OrdinalIgnoreCase)
        || string.Equals(status, "Delayed", StringComparison.OrdinalIgnoreCase);

    public static string TranslateFlightStatus(string? status) => status switch
    {
        "Scheduled" => "Programado",
        "Delayed" => "Atrasado",
        "CheckIn" => "Check-in aberto",
        "Boarding" => "Embarque",
        "Departed" => "Descolou",
        "Arrived" => "Chegou",
        "Cancelled" => "Cancelado",
        _ => status ?? "Desconhecido"
    };

    public static string FlightStatusBadgeClass(string? status) => status switch
    {
        "Scheduled" => "bg-green-lt text-green",
        "Delayed" => "bg-yellow-lt text-yellow",
        "CheckIn" => "bg-blue-lt text-blue",
        "Boarding" => "bg-indigo-lt text-indigo",
        "Departed" => "bg-secondary-lt text-secondary",
        "Arrived" => "bg-secondary-lt text-secondary",
        "Cancelled" => "bg-red-lt text-red",
        _ => "bg-secondary-lt text-secondary"
    };

    public static string TranslateBookingStatus(string? status) => status switch
    {
        "Held" => "Temporária (Hold)",
        "Confirmed" => "Confirmada",
        "Cancelled" => "Cancelada",
        "Expired" => "Expirada",
        _ => status ?? "Desconhecido"
    };

    public static string BookingStatusBadgeClass(string? status) => status switch
    {
        "Held" => "bg-yellow-lt text-yellow",
        "Confirmed" => "bg-green-lt text-green",
        "Cancelled" => "bg-red-lt text-red",
        "Expired" => "bg-secondary-lt text-secondary",
        _ => "bg-secondary-lt text-secondary"
    };

    public static string FormatCents(long cents)
    {
        var euros = cents / 100m;
        return string.Format(PtCulture, "{0:N2} € ({1} cêntimos)", euros, cents);
    }

    public static string FormatEuroShort(long cents) =>
        string.Format(PtCulture, "{0:N2} €", cents / 100m);

    public static string FormatDuration(DateTimeOffset departureUtc, DateTimeOffset arrivalUtc)
    {
        var duration = arrivalUtc - departureUtc;
        if (duration <= TimeSpan.Zero)
        {
            return "—";
        }

        var hours = (int)duration.TotalHours;
        var minutes = duration.Minutes;
        return hours > 0 ? $"{hours}h {minutes:D2}min" : $"{minutes}min";
    }

    public static string FormatLocalAndUtc(DateTimeOffset utcValue)
    {
        var utc = utcValue.ToUniversalTime();
        var local = utcValue.ToLocalTime();
        return $"{local:dd/MM/yyyy HH:mm} (local) · {utc:yyyy-MM-dd HH:mm}Z (UTC)";
    }
}
