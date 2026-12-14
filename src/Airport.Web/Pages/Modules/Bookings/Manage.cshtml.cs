using Airport.Web.Bookings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Airport.Web.Pages.Modules.Bookings;

public sealed class ManageModel(BookingApiClient apiClient) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public int BookingsPage { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public Guid? SelectedBookingId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? LookupBookingId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PassengerSearch { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? WaitlistFlightId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? WaitlistPassengerId { get; set; }

    [BindProperty]
    public int WaitlistPriority { get; set; } = 1;

    public PagedResponse<BookingDto>? Bookings { get; private set; }
    public BookingDetailsDto? SelectedDetails { get; private set; }
    public PassengerDto? SelectedBookingPassenger { get; private set; }
    public IReadOnlyList<WaitlistEntryDto> WaitlistEntries { get; private set; } = [];
    public IReadOnlyList<PassengerDto> MatchedPassengers { get; private set; } = [];
    public IReadOnlyList<FlightDto> Flights { get; private set; } = [];
    public IReadOnlyDictionary<Guid, FlightDto> FlightMap { get; private set; } = new Dictionary<Guid, FlightDto>();
    public IReadOnlyDictionary<Guid, AirportDto> AirportMap { get; private set; } = new Dictionary<Guid, AirportDto>();
    public IReadOnlyDictionary<Guid, PassengerDto> PassengerMap { get; private set; } = new Dictionary<Guid, PassengerDto>();

    public string? SuccessMessage { get; private set; }
    public string? ErrorMessage { get; private set; }

    public bool CanManageBookings => BookingPermissions.CanManageBookings(User);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (LookupBookingId.HasValue)
        {
            SelectedBookingId = LookupBookingId.Value;
        }

        return await LoadPageAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid bookingId, int version, CancellationToken cancellationToken)
    {
        SelectedBookingId = bookingId;
        if (!CanManageBookings)
        {
            Response.StatusCode = 403;
            ErrorMessage = "Permissão insuficiente (403): apenas utilizadores de Reservas ou Administrador podem confirmar reservas.";
            return await LoadPageAsync(cancellationToken);
        }

        var result = await apiClient.ConfirmBookingAsync(bookingId, version, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await SignOutAndChallengeAsync();
        }

        if (!result.IsSuccess)
        {
            if (result.IsForbidden)
            {
                Response.StatusCode = 403;
            }

            ErrorMessage = result.ErrorMessage;
            return await LoadPageAsync(cancellationToken);
        }

        SelectedDetails = result.Value;
        SuccessMessage = $"Reserva {bookingId} confirmada com sucesso. Bilhetes emitidos: {result.Value?.Tickets.Count ?? 0}.";
        return await LoadPageAsync(cancellationToken, skipDetailsReload: true);
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid bookingId, int version, CancellationToken cancellationToken)
    {
        SelectedBookingId = bookingId;
        if (!CanManageBookings)
        {
            Response.StatusCode = 403;
            ErrorMessage = "Permissão insuficiente (403): apenas utilizadores de Reservas ou Administrador podem cancelar reservas.";
            return await LoadPageAsync(cancellationToken);
        }

        var result = await apiClient.CancelBookingAsync(bookingId, version, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await SignOutAndChallengeAsync();
        }

        if (!result.IsSuccess)
        {
            if (result.IsForbidden)
            {
                Response.StatusCode = 403;
            }

            ErrorMessage = result.ErrorMessage;
            return await LoadPageAsync(cancellationToken);
        }

        // Reconsultar os detalhes na API para confirmar estado atualizado e libertação de lugares.
        var refreshed = await apiClient.GetBookingDetailsAsync(bookingId, cancellationToken);
        SelectedDetails = refreshed.IsSuccess ? refreshed.Value : result.Value;
        var activeSeats = SelectedDetails?.Seats.Count(s => s.Active) ?? 0;
        SuccessMessage = $"Reserva {bookingId} cancelada segundo o servidor. Lugares ativos restantes nesta reserva: {activeSeats}.";
        return await LoadPageAsync(cancellationToken, skipDetailsReload: true);
    }

    public async Task<IActionResult> OnPostAddWaitlistAsync(CancellationToken cancellationToken)
    {
        if (!CanManageBookings)
        {
            Response.StatusCode = 403;
            ErrorMessage = "Permissão insuficiente (403): apenas utilizadores de Reservas ou Administrador podem registar na lista de espera.";
            return await LoadPageAsync(cancellationToken);
        }

        if (!WaitlistPassengerId.HasValue || !WaitlistFlightId.HasValue)
        {
            ErrorMessage = "Selecione um passageiro e um voo antes de registar na lista de espera.";
            return await LoadPageAsync(cancellationToken);
        }

        var result = await apiClient.AddWaitlistEntryAsync(
            WaitlistPassengerId.Value,
            WaitlistFlightId.Value,
            WaitlistPriority,
            cancellationToken);

        if (result.IsUnauthorized)
        {
            return await SignOutAndChallengeAsync();
        }

        if (!result.IsSuccess)
        {
            if (result.IsForbidden)
            {
                Response.StatusCode = 403;
            }

            ErrorMessage = result.ErrorMessage;
            return await LoadPageAsync(cancellationToken);
        }

        SuccessMessage = "Passageiro registado na lista de espera do voo selecionado (sem criação de reserva paralela).";
        return await LoadPageAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostRemoveWaitlistAsync(Guid waitlistId, int version, CancellationToken cancellationToken)
    {
        if (!CanManageBookings)
        {
            Response.StatusCode = 403;
            ErrorMessage = "Permissão insuficiente (403): apenas utilizadores de Reservas ou Administrador podem remover entradas da lista de espera.";
            return await LoadPageAsync(cancellationToken);
        }

        var result = await apiClient.DeleteWaitlistEntryAsync(waitlistId, version, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await SignOutAndChallengeAsync();
        }

        if (!result.IsSuccess)
        {
            if (result.IsForbidden)
            {
                Response.StatusCode = 403;
            }

            ErrorMessage = result.ErrorMessage;
            return await LoadPageAsync(cancellationToken);
        }

        SuccessMessage = "Registo removido da lista de espera.";
        return await LoadPageAsync(cancellationToken);
    }

    private async Task<IActionResult> LoadPageAsync(CancellationToken cancellationToken, bool skipDetailsReload = false)
    {
        var bookingsTask = apiClient.GetBookingsPageAsync(Math.Max(1, BookingsPage), 15, StatusFilter, cancellationToken);
        var waitlistTask = apiClient.GetWaitlistPageAsync(1, 50, cancellationToken);
        var flightsTask = apiClient.GetAllFlightsAsync(cancellationToken);
        var airportsTask = apiClient.GetAllAirportsAsync(cancellationToken);
        var passengersTask = apiClient.SearchPassengersAsync(PassengerSearch, 1, 20, cancellationToken);

        await Task.WhenAll(bookingsTask, waitlistTask, flightsTask, airportsTask, passengersTask);

        var bookingsRes = await bookingsTask;
        var waitlistRes = await waitlistTask;
        var flightsRes = await flightsTask;
        var airportsRes = await airportsTask;
        var passengersRes = await passengersTask;

        if (bookingsRes.IsUnauthorized || waitlistRes.IsUnauthorized || flightsRes.IsUnauthorized
            || airportsRes.IsUnauthorized || passengersRes.IsUnauthorized)
        {
            return await SignOutAndChallengeAsync();
        }

        foreach (var failed in new[]
                 {
                     (bookingsRes.IsSuccess, bookingsRes.StatusCode, bookingsRes.ErrorMessage),
                     (waitlistRes.IsSuccess, waitlistRes.StatusCode, waitlistRes.ErrorMessage),
                     (flightsRes.IsSuccess, flightsRes.StatusCode, flightsRes.ErrorMessage),
                     (airportsRes.IsSuccess, airportsRes.StatusCode, airportsRes.ErrorMessage),
                     (passengersRes.IsSuccess, passengersRes.StatusCode, passengersRes.ErrorMessage)
                 })
        {
            if (!failed.IsSuccess && ErrorMessage is null)
            {
                if (failed.StatusCode == 403)
                {
                    Response.StatusCode = 403;
                }

                ErrorMessage = failed.ErrorMessage;
            }
        }

        Bookings = bookingsRes.Value;
        WaitlistEntries = waitlistRes.Value?.Items ?? [];
        Flights = flightsRes.Value ?? [];
        FlightMap = Flights.ToDictionary(f => f.Id);
        AirportMap = (airportsRes.Value ?? []).ToDictionary(a => a.Id);
        MatchedPassengers = passengersRes.Value?.Items ?? [];

        var passengerLookup = MatchedPassengers.ToDictionary(p => p.Id);

        if (SelectedBookingId.HasValue && !skipDetailsReload)
        {
            var detailsRes = await apiClient.GetBookingDetailsAsync(SelectedBookingId.Value, cancellationToken);
            if (detailsRes.IsUnauthorized)
            {
                return await SignOutAndChallengeAsync();
            }

            if (detailsRes.IsSuccess)
            {
                SelectedDetails = detailsRes.Value;
            }
            else if (ErrorMessage is null)
            {
                ErrorMessage = detailsRes.ErrorMessage;
            }
        }

        var missingPassengerIds = new HashSet<Guid>();
        if (SelectedDetails is not null && !passengerLookup.ContainsKey(SelectedDetails.Booking.PassengerId))
        {
            missingPassengerIds.Add(SelectedDetails.Booking.PassengerId);
        }

        foreach (var entry in WaitlistEntries)
        {
            if (!passengerLookup.ContainsKey(entry.PassengerId))
            {
                missingPassengerIds.Add(entry.PassengerId);
            }
        }

        if (Bookings is not null)
        {
            foreach (var booking in Bookings.Items)
            {
                if (!passengerLookup.ContainsKey(booking.PassengerId))
                {
                    missingPassengerIds.Add(booking.PassengerId);
                }
            }
        }

        if (missingPassengerIds.Count > 0)
        {
            var passengerTasks = missingPassengerIds.Take(20)
                .Select(id => apiClient.GetPassengerAsync(id, cancellationToken))
                .ToList();
            var fetched = await Task.WhenAll(passengerTasks);
            foreach (var p in fetched)
            {
                if (p.IsSuccess && p.Value is not null)
                {
                    passengerLookup[p.Value.Id] = p.Value;
                }
            }
        }

        PassengerMap = passengerLookup;
        if (SelectedDetails is not null)
        {
            SelectedBookingPassenger = passengerLookup.GetValueOrDefault(SelectedDetails.Booking.PassengerId);
        }

        return Page();
    }

    public string FormatFlightLabel(Guid flightId)
    {
        if (!FlightMap.TryGetValue(flightId, out var flight))
        {
            return flightId.ToString();
        }

        var originCode = AirportMap.GetValueOrDefault(flight.OriginId)?.Code ?? "???";
        var destCode = AirportMap.GetValueOrDefault(flight.DestinationId)?.Code ?? "???";
        return $"{flight.Number} ({originCode} → {destCode} · {flight.DepartureUtc:dd/MM HH:mm}Z)";
    }

    public string FormatPassengerLabel(Guid passengerId) =>
        PassengerMap.TryGetValue(passengerId, out var passenger)
            ? $"{passenger.Name} ({passenger.DocumentNumber})"
            : passengerId.ToString();

    private async Task<IActionResult> SignOutAndChallengeAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Challenge(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
