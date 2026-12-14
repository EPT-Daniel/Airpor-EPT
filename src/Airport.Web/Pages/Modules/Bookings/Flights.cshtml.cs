using Airport.Web.Bookings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Airport.Web.Pages.Modules.Bookings;

public sealed class FlightsModel(FlightSearchService searchService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid? OriginId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DestinationId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateOnly? DepartureDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Cabin { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SortBy { get; set; } = "departure";

    [BindProperty(SupportsGet = true)]
    public bool IncludeNonReservable { get; set; }

    public DirectSearchResult? SearchResult { get; private set; }

    public bool CanManageBookings => BookingPermissions.CanManageBookings(User);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var query = new DirectSearchQuery(
            OriginId,
            DestinationId,
            DepartureDate,
            Cabin,
            IncludeNonReservable,
            SortBy);

        var result = await searchService.SearchDirectFlightsAsync(query, cancellationToken);
        if (result.StatusCode == 401)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Challenge(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        if (result.StatusCode == 403)
        {
            Response.StatusCode = 403;
        }

        SearchResult = result;
        return Page();
    }
}
