namespace Airport.Web.Bookings;

public sealed record DirectFlightOption(
    FlightDto Flight,
    AirportDto? Origin,
    AirportDto? Destination,
    AirlineDto? Airline,
    IReadOnlyList<FareDto> Fares,
    long ReferencePriceCents,
    bool IsReservable,
    TimeSpan Duration);

public sealed record DirectSearchQuery(
    Guid? OriginId,
    Guid? DestinationId,
    DateOnly? DepartureDate,
    string? Cabin,
    bool IncludeNonReservable = false,
    string SortBy = "departure");

public sealed record DirectSearchResult(
    bool IsSuccess,
    int StatusCode,
    string? ErrorMessage,
    IReadOnlyList<AirportDto> Airports,
    IReadOnlyList<AirlineDto> Airlines,
    IReadOnlyList<DirectFlightOption> Options,
    int TotalFlightsFetched,
    int HiddenNonReservableCount);

public sealed class FlightSearchService(BookingApiClient apiClient)
{
    public async Task<DirectSearchResult> SearchDirectFlightsAsync(
        DirectSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        var airportsTask = apiClient.GetAllAirportsAsync(cancellationToken);
        var airlinesTask = apiClient.GetAllAirlinesAsync(cancellationToken);
        var flightsTask = apiClient.GetAllFlightsAsync(cancellationToken);
        var faresTask = apiClient.GetAllFaresAsync(cancellationToken);

        await Task.WhenAll(airportsTask, airlinesTask, flightsTask, faresTask);

        var airportsRes = await airportsTask;
        var airlinesRes = await airlinesTask;
        var flightsRes = await flightsTask;
        var faresRes = await faresTask;

        foreach (var failed in new[]
                 {
                     (airportsRes.IsSuccess, airportsRes.StatusCode, airportsRes.ErrorMessage),
                     (airlinesRes.IsSuccess, airlinesRes.StatusCode, airlinesRes.ErrorMessage),
                     (flightsRes.IsSuccess, flightsRes.StatusCode, flightsRes.ErrorMessage),
                     (faresRes.IsSuccess, faresRes.StatusCode, faresRes.ErrorMessage)
                 })
        {
            if (!failed.IsSuccess)
            {
                return new DirectSearchResult(
                    false,
                    failed.StatusCode,
                    failed.ErrorMessage ?? "Erro ao consultar dados de voos.",
                    airportsRes.Value ?? [],
                    airlinesRes.Value ?? [],
                    [],
                    0,
                    0);
            }
        }

        var airports = airportsRes.Value!;
        var airlines = airlinesRes.Value!;
        var flights = flightsRes.Value!;
        var fares = faresRes.Value!;

        var filtered = BuildDirectOptions(flights, airports, airlines, fares, query, out var hiddenCount);

        return new DirectSearchResult(
            true,
            200,
            null,
            airports,
            airlines,
            filtered,
            flights.Count,
            hiddenCount);
    }

    public static IReadOnlyList<DirectFlightOption> BuildDirectOptions(
        IReadOnlyList<FlightDto> flights,
        IReadOnlyList<AirportDto> airports,
        IReadOnlyList<AirlineDto> airlines,
        IReadOnlyList<FareDto> fares,
        DirectSearchQuery query,
        out int hiddenNonReservableCount)
    {
        var airportMap = airports.ToDictionary(a => a.Id);
        var airlineMap = airlines.ToDictionary(a => a.Id);
        var faresByFlight = fares
            .GroupBy(f => f.FlightId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<FareDto>)g.OrderBy(x => x.PriceCents).ToList());

        var routeMatched = flights.Where(f =>
        {
            if (query.OriginId.HasValue && f.OriginId != query.OriginId.Value)
            {
                return false;
            }

            if (query.DestinationId.HasValue && f.DestinationId != query.DestinationId.Value)
            {
                return false;
            }

            if (query.DepartureDate.HasValue)
            {
                var flightDateLocal = DateOnly.FromDateTime(f.DepartureUtc.ToLocalTime().DateTime);
                var flightDateUtc = DateOnly.FromDateTime(f.DepartureUtc.UtcDateTime);
                if (flightDateLocal != query.DepartureDate.Value && flightDateUtc != query.DepartureDate.Value)
                {
                    return false;
                }
            }

            return true;
        }).ToList();

        hiddenNonReservableCount = routeMatched.Count(f => !BookingPermissions.IsFlightReservable(f.Status));

        var options = new List<DirectFlightOption>();
        foreach (var flight in routeMatched)
        {
            var isReservable = BookingPermissions.IsFlightReservable(flight.Status);
            if (!query.IncludeNonReservable && !isReservable)
            {
                continue;
            }

            var flightFares = faresByFlight.TryGetValue(flight.Id, out var matchedFares)
                ? matchedFares
                : Array.Empty<FareDto>();

            if (!string.IsNullOrWhiteSpace(query.Cabin)
                && flightFares.Count > 0
                && !flightFares.Any(x => string.Equals(x.Cabin, query.Cabin, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var referencePrice = ResolveReferencePriceCents(flight, flightFares, query.Cabin);
            var duration = flight.ArrivalUtc - flight.DepartureUtc;

            options.Add(new DirectFlightOption(
                flight,
                airportMap.GetValueOrDefault(flight.OriginId),
                airportMap.GetValueOrDefault(flight.DestinationId),
                airlineMap.GetValueOrDefault(flight.AirlineId),
                flightFares,
                referencePrice,
                isReservable,
                duration));
        }

        return query.SortBy switch
        {
            "price" => options.OrderBy(o => o.ReferencePriceCents).ThenBy(o => o.Flight.DepartureUtc).ToList(),
            "duration" => options.OrderBy(o => o.Duration).ThenBy(o => o.Flight.DepartureUtc).ToList(),
            _ => options.OrderBy(o => o.Flight.DepartureUtc).ToList()
        };
    }

    public static long ResolveReferencePriceCents(FlightDto flight, IReadOnlyList<FareDto> flightFares, string? cabin)
    {
        if (!string.IsNullOrWhiteSpace(cabin))
        {
            var cabinFare = flightFares.FirstOrDefault(f => string.Equals(f.Cabin, cabin, StringComparison.OrdinalIgnoreCase));
            if (cabinFare is not null)
            {
                return cabinFare.PriceCents;
            }
        }

        return flightFares.Count > 0
            ? flightFares.Min(f => f.PriceCents)
            : flight.BaseFareCents;
    }
}
