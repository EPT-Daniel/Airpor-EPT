namespace Airport.Web.Bookings;

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Total,
    int PageNumber,
    int PageSize);

public sealed record AirportDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    string Code,
    string Name,
    string City);

public sealed record AirlineDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    string Name,
    string Code);

public sealed record FlightDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    string Number,
    Guid AirlineId,
    Guid OriginId,
    Guid DestinationId,
    Guid? AircraftId,
    Guid? GateId,
    DateTimeOffset DepartureUtc,
    DateTimeOffset ArrivalUtc,
    string Status,
    int DelayMinutes,
    long BaseFareCents);

public sealed record FareDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid FlightId,
    string Cabin,
    long PriceCents);

public sealed record FlightStatusHistoryDto(
    Guid Id,
    Guid FlightId,
    string Status,
    string? Reason,
    DateTimeOffset CreatedAt);

public sealed record FlightDetailsDto(
    FlightDto Flight,
    IReadOnlyList<FlightStatusHistoryDto> History,
    IReadOnlyList<FareDto> Fares);

public sealed record BookingDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid PassengerId,
    string Status,
    DateTimeOffset? ExpiresAt,
    long TotalCents);

public sealed record BookingSegmentDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid BookingId,
    Guid FlightId,
    int Position,
    long FareCents);

public sealed record TicketDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid BookingSegmentId,
    string? Number);

public sealed record SeatReservationDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid BookingSegmentId,
    Guid FlightId,
    Guid AircraftSeatId,
    bool Active);

public sealed record BookingBaggageDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid BookingId,
    string RfidTag,
    int WeightGrams,
    string Status,
    Guid? LoadedFlightId);

public sealed record BookingDetailsDto(
    BookingDto Booking,
    IReadOnlyList<BookingSegmentDto> Segments,
    IReadOnlyList<TicketDto> Tickets,
    IReadOnlyList<SeatReservationDto> Seats,
    IReadOnlyList<BookingBaggageDto> Baggage);

public sealed record PassengerDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    string Name,
    string DocumentNumber,
    string? Email,
    int Priority);

public sealed record WaitlistEntryDto(
    Guid Id,
    int Version,
    DateTimeOffset CreatedAt,
    Guid PassengerId,
    Guid FlightId,
    int Priority);

public sealed record ApiProblemDetails(
    string? Type,
    string? Title,
    int? Status,
    string? Detail,
    string? Instance);

public sealed record ApiCallResult<T>(
    bool IsSuccess,
    int StatusCode,
    T? Value,
    string? ErrorMessage)
{
    public bool IsUnauthorized => StatusCode == 401;
    public bool IsForbidden => StatusCode == 403;
    public bool IsConflict => StatusCode == 409;
    public bool IsNotFound => StatusCode == 404;

    public static ApiCallResult<T> Ok(T value, int statusCode = 200) =>
        new(true, statusCode, value, null);

    public static ApiCallResult<T> Fail(int statusCode, string errorMessage) =>
        new(false, statusCode, default, errorMessage);
}
