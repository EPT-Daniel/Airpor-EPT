using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Airport.Web.Bookings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Airport.Web.Tests;

public sealed class BookingsModuleTests
{
    private const string Token = "test-booking-token-secret";

    [Fact]
    public async Task Direct_flight_search_fetches_multiple_pages_excludes_non_reservable_and_formats_price_and_duration()
    {
        using var factory = new BookingsApplication("BookingManagement");
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/bookings/flights");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Contains("EPT101", html);
        Assert.Contains("EPT102", html);
        Assert.DoesNotContain("EPT999", html); // Cancelled flight hidden by default
        Assert.DoesNotContain("EPT998", html); // Departed flight hidden by default
        Assert.Contains("1h 15min", html);
        Assert.Contains("45,00", html);
        Assert.Contains("4500 cêntimos", html);
        Assert.Contains("2026-12-01 06:00Z (UTC)", html);
        Assert.Contains("consultados 4 voos na API", html);
        Assert.DoesNotContain(Token, html);
    }

    [Fact]
    public async Task Direct_flight_search_distinguishes_empty_results_from_network_error()
    {
        using var emptyFactory = new BookingsApplication("BookingManagement");
        using var emptyClient = emptyFactory.Client();
        await SignIn(emptyClient);

        using var emptyResponse = await emptyClient.GetAsync("/bookings/flights?DepartureDate=2026-12-25");
        Assert.Equal(HttpStatusCode.OK, emptyResponse.StatusCode);
        var emptyHtml = await emptyResponse.Content.ReadAsStringAsync();
        Assert.Contains("Não existem voos diretos disponíveis", emptyHtml);
        Assert.DoesNotContain("Não foi possível contactar a API", emptyHtml);

        using var failingFactory = new BookingsApplication("BookingManagement", failFlightRequests: true);
        using var failingClient = failingFactory.Client();
        await SignIn(failingClient);

        using var errorResponse = await failingClient.GetAsync("/bookings/flights");
        Assert.Equal(HttpStatusCode.OK, errorResponse.StatusCode);
        var errorHtml = WebUtility.HtmlDecode(await errorResponse.Content.ReadAsStringAsync());
        Assert.Contains("Erro ao consultar voos:", errorHtml);
        Assert.Contains("Não foi possível contactar a API do aeroporto", errorHtml);
    }

    [Fact]
    public async Task Read_only_role_can_view_pages_but_cannot_execute_write_operations()
    {
        using var factory = new BookingsApplication("Operations");
        using var client = factory.Client();
        await SignIn(client);

        using var flightsPage = await client.GetAsync("/bookings/flights");
        Assert.Equal(HttpStatusCode.OK, flightsPage.StatusCode);
        var flightsHtml = await flightsPage.Content.ReadAsStringAsync();
        Assert.Contains("Apenas consulta", flightsHtml);

        using var managePage = await client.GetAsync($"/bookings/manage?SelectedBookingId={BookingsApplication.HeldBookingId}");
        Assert.Equal(HttpStatusCode.OK, managePage.StatusCode);
        var manageHtml = await managePage.Content.ReadAsStringAsync();
        Assert.Contains("Apenas consulta", manageHtml);
        Assert.DoesNotContain("Confirmar compra", manageHtml);
        Assert.DoesNotContain("Registar na lista de espera", manageHtml);

        var token = Antiforgery(manageHtml);
        using var confirmPost = await client.PostAsync(
            "/bookings/manage?handler=Confirm",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["bookingId"] = BookingsApplication.HeldBookingId.ToString(),
                ["version"] = "1",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Forbidden, confirmPost.StatusCode);
        Assert.Equal(0, factory.ConfirmCalls);
    }

    [Fact]
    public async Task Booking_management_can_confirm_cancel_handle_conflict_and_register_waitlist()
    {
        using var factory = new BookingsApplication("BookingManagement");
        using var client = factory.Client();
        await SignIn(client);

        var manageHtml = await client.GetStringAsync($"/bookings/manage?SelectedBookingId={BookingsApplication.HeldBookingId}");
        var token = Antiforgery(manageHtml);

        // 1. Confirm held booking -> displays emitted ticket
        using var confirmPost = await client.PostAsync(
            "/bookings/manage?handler=Confirm",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["bookingId"] = BookingsApplication.HeldBookingId.ToString(),
                ["version"] = "1",
                ["__RequestVerificationToken"] = token
            }));
        Assert.Equal(HttpStatusCode.OK, confirmPost.StatusCode);
        var confirmHtml = await confirmPost.Content.ReadAsStringAsync();
        Assert.Equal(1, factory.ConfirmCalls);
        Assert.Equal(1, factory.LastConfirmedVersion);
        Assert.Contains("TKT-EPT101-001", confirmHtml);

        // 2. Cancel booking -> re-consults details and shows released seat
        var afterConfirmToken = Antiforgery(confirmHtml);
        using var cancelPost = await client.PostAsync(
            "/bookings/manage?handler=Cancel",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["bookingId"] = BookingsApplication.HeldBookingId.ToString(),
                ["version"] = "2",
                ["__RequestVerificationToken"] = afterConfirmToken
            }));
        Assert.Equal(HttpStatusCode.OK, cancelPost.StatusCode);
        var cancelHtml = await cancelPost.Content.ReadAsStringAsync();
        Assert.Equal(1, factory.CancelCalls);
        Assert.Contains("Libertado", cancelHtml);
        Assert.Contains("Lugares ativos restantes nesta reserva: 0", cancelHtml);

        // 3. Expired/checked-in 409 conflict respects server decision
        using var conflictPost = await client.PostAsync(
            "/bookings/manage?handler=Confirm",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["bookingId"] = BookingsApplication.ExpiredBookingId.ToString(),
                ["version"] = "1",
                ["__RequestVerificationToken"] = Antiforgery(cancelHtml)
            }));
        Assert.Equal(HttpStatusCode.OK, conflictPost.StatusCode);
        var conflictHtml = WebUtility.HtmlDecode(await conflictPost.Content.ReadAsStringAsync());
        Assert.Contains("Conflito operacional ou de versão (409)", conflictHtml);
        Assert.Contains("A reserva temporária expirou", conflictHtml);

        // 4. Add passenger to waitlist without creating parallel booking
        using var waitlistPost = await client.PostAsync(
            "/bookings/manage?handler=AddWaitlist",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["WaitlistPassengerId"] = BookingsApplication.PassengerId.ToString(),
                ["WaitlistFlightId"] = BookingsApplication.Flight1Id.ToString(),
                ["WaitlistPriority"] = "5",
                ["__RequestVerificationToken"] = Antiforgery(conflictHtml)
            }));
        Assert.Equal(HttpStatusCode.OK, waitlistPost.StatusCode);
        var waitlistHtml = await waitlistPost.Content.ReadAsStringAsync();
        Assert.Equal(1, factory.WaitlistCreateCalls);
        Assert.Contains("Prioridade 5", waitlistHtml);
        Assert.Contains("Passageiro Teste", waitlistHtml);
    }

    [Fact]
    public async Task Upstream_unauthorized_signs_out_and_redirects_to_login()
    {
        using var factory = new BookingsApplication("BookingManagement", returnUnauthorizedOnApi: true);
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/bookings/flights");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/login", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public void Pure_helpers_apply_business_rules_for_reservability_and_prices()
    {
        Assert.True(BookingPermissions.IsFlightReservable("Scheduled"));
        Assert.True(BookingPermissions.IsFlightReservable("Delayed"));
        Assert.False(BookingPermissions.IsFlightReservable("Cancelled"));
        Assert.False(BookingPermissions.IsFlightReservable("Departed"));
        Assert.False(BookingPermissions.IsFlightReservable("Arrived"));
        Assert.False(BookingPermissions.IsFlightReservable("CheckIn"));
        Assert.False(BookingPermissions.IsFlightReservable("Boarding"));

        var flight = new FlightDto(
            Guid.NewGuid(), 1, DateTimeOffset.UtcNow, "EPT777",
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, null,
            new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 12, 1, 12, 30, 0, TimeSpan.Zero),
            "Scheduled", 0, 5000);

        Assert.Equal("2h 30min", BookingPermissions.FormatDuration(flight.DepartureUtc, flight.ArrivalUtc));
        Assert.Equal(5000, FlightSearchService.ResolveReferencePriceCents(flight, [], null));

        var fares = new List<FareDto>
        {
            new(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, flight.Id, "Business", 12000),
            new(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, flight.Id, "Economy", 4500)
        };
        Assert.Equal(4500, FlightSearchService.ResolveReferencePriceCents(flight, fares, null));
        Assert.Equal(12000, FlightSearchService.ResolveReferencePriceCents(flight, fares, "Business"));
    }

    private static async Task SignIn(HttpClient client)
    {
        var form = await client.GetStringAsync("/login");
        using var response = await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Username"] = "bookingmanagement1",
            ["Password"] = "test-password",
            ["ReturnUrl"] = "/",
            ["__RequestVerificationToken"] = Antiforgery(form)
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static string Antiforgery(string html)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "Expected an antiforgery field in the form.");
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private sealed class BookingsApplication(
        string role,
        bool failFlightRequests = false,
        bool returnUnauthorizedOnApi = false) : WebApplicationFactory<Program>
    {
        public static readonly Guid OriginId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid DestinationId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public static readonly Guid AirlineId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        public static readonly Guid Flight1Id = Guid.Parse("44444444-4444-4444-4444-444444444441");
        public static readonly Guid Flight2Id = Guid.Parse("44444444-4444-4444-4444-444444444442");
        public static readonly Guid CancelledFlightId = Guid.Parse("44444444-4444-4444-4444-444444444443");
        public static readonly Guid DepartedFlightId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        public static readonly Guid PassengerId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        public static readonly Guid HeldBookingId = Guid.Parse("66666666-6666-6666-6666-666666666661");
        public static readonly Guid ExpiredBookingId = Guid.Parse("66666666-6666-6666-6666-666666666662");
        public static readonly Guid SegmentId = Guid.Parse("77777777-7777-7777-7777-777777777771");
        public static readonly Guid SeatId = Guid.Parse("88888888-8888-8888-8888-888888888881");

        public int ConfirmCalls;
        public int LastConfirmedVersion;
        public int CancelCalls;
        public int WaitlistCreateCalls;
        public string HeldBookingStatus = "Held";
        public int HeldBookingVersion = 1;
        public bool SeatActive = true;
        public List<WaitlistEntryDto> Waitlist = [];

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services => services.AddHttpClient("AirportApi")
                .ConfigurePrimaryHttpMessageHandler(() => new MockApiHandler(this, role, failFlightRequests, returnUnauthorizedOnApi)));
        }

        public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("http://localhost:5180")
        });
    }

    private sealed class MockApiHandler(
        BookingsApplication app,
        string role,
        bool failFlightRequests,
        bool returnUnauthorizedOnApi) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.AbsolutePath ?? "";
            var query = request.RequestUri?.Query ?? "";

            if (path == "/api/v1/auth/login")
            {
                return JsonResponse(HttpStatusCode.OK, new
                {
                    accessToken = Token,
                    expiresAt = DateTimeOffset.UtcNow.AddMinutes(20),
                    role,
                    username = "bookingmanagement1"
                });
            }

            if (returnUnauthorizedOnApi)
            {
                return JsonResponse(HttpStatusCode.Unauthorized, new { title = "Unauthorized", status = 401 });
            }

            if (failFlightRequests && path == "/api/v1/flights")
            {
                throw new HttpRequestException("Simulated network outage.");
            }

            if (path == "/api/v1/airports")
            {
                return JsonResponse(HttpStatusCode.OK, new PagedResponse<AirportDto>(
                [
                    new(BookingsApplication.OriginId, 1, DateTimeOffset.UtcNow, "XAA", "Aeroporto 1", "Lisboa"),
                    new(BookingsApplication.DestinationId, 1, DateTimeOffset.UtcNow, "XAB", "Aeroporto 2", "Porto")
                ], 2, 1, 50));
            }

            if (path == "/api/v1/airlines")
            {
                return JsonResponse(HttpStatusCode.OK, new PagedResponse<AirlineDto>(
                [
                    new(BookingsApplication.AirlineId, 1, DateTimeOffset.UtcNow, "Companhia E01", "E01")
                ], 1, 1, 50));
            }

            if (path == "/api/v1/flights")
            {
                var page = query.Contains("page=2") ? 2 : 1;
                var page1Items = new List<FlightDto>
                {
                    new(BookingsApplication.Flight1Id, 1, DateTimeOffset.UtcNow, "EPT101",
                        BookingsApplication.AirlineId, BookingsApplication.OriginId, BookingsApplication.DestinationId,
                        null, null,
                        new DateTimeOffset(2026, 12, 1, 6, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 1, 7, 15, 0, TimeSpan.Zero),
                        "Scheduled", 0, 4500),
                    new(BookingsApplication.CancelledFlightId, 1, DateTimeOffset.UtcNow, "EPT999",
                        BookingsApplication.AirlineId, BookingsApplication.OriginId, BookingsApplication.DestinationId,
                        null, null,
                        new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 1, 9, 15, 0, TimeSpan.Zero),
                        "Cancelled", 0, 4000)
                };
                var page2Items = new List<FlightDto>
                {
                    new(BookingsApplication.Flight2Id, 1, DateTimeOffset.UtcNow, "EPT102",
                        BookingsApplication.AirlineId, BookingsApplication.OriginId, BookingsApplication.DestinationId,
                        null, null,
                        new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 1, 11, 30, 0, TimeSpan.Zero),
                        "Delayed", 15, 5000),
                    new(BookingsApplication.DepartedFlightId, 1, DateTimeOffset.UtcNow, "EPT998",
                        BookingsApplication.AirlineId, BookingsApplication.OriginId, BookingsApplication.DestinationId,
                        null, null,
                        new DateTimeOffset(2026, 12, 1, 5, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 12, 1, 6, 0, 0, TimeSpan.Zero),
                        "Departed", 0, 4000)
                };

                return JsonResponse(HttpStatusCode.OK, new PagedResponse<FlightDto>(
                    page == 1 ? page1Items : page2Items, 4, page, 2));
            }

            if (path == "/api/v1/fares")
            {
                return JsonResponse(HttpStatusCode.OK, new PagedResponse<FareDto>(
                [
                    new(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, BookingsApplication.Flight1Id, "Economy", 4500),
                    new(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, BookingsApplication.Flight1Id, "Business", 10500)
                ], 2, 1, 50));
            }

            if (path == "/api/v1/passengers" || path == $"/api/v1/passengers/{BookingsApplication.PassengerId}")
            {
                var passenger = new PassengerDto(
                    BookingsApplication.PassengerId, 1, DateTimeOffset.UtcNow,
                    "Passageiro Teste", "SIM-000001", "teste@example.invalid", 1);

                if (path == "/api/v1/passengers")
                {
                    return JsonResponse(HttpStatusCode.OK, new PagedResponse<PassengerDto>([passenger], 1, 1, 20));
                }

                return JsonResponse(HttpStatusCode.OK, passenger);
            }

            if (path == "/api/v1/bookings")
            {
                return JsonResponse(HttpStatusCode.OK, new PagedResponse<BookingDto>(
                [
                    new(BookingsApplication.HeldBookingId, app.HeldBookingVersion, DateTimeOffset.UtcNow,
                        BookingsApplication.PassengerId, app.HeldBookingStatus, DateTimeOffset.UtcNow.AddMinutes(10), 4500),
                    new(BookingsApplication.ExpiredBookingId, 1, DateTimeOffset.UtcNow.AddHours(-1),
                        BookingsApplication.PassengerId, "Expired", DateTimeOffset.UtcNow.AddMinutes(-30), 4500)
                ], 2, 1, 15));
            }

            if (path == $"/api/v1/bookings/{BookingsApplication.HeldBookingId}/details")
            {
                return JsonResponse(HttpStatusCode.OK, BuildDetails(BookingsApplication.HeldBookingId));
            }

            if (path == $"/api/v1/bookings/{BookingsApplication.HeldBookingId}/confirm" && request.Method == HttpMethod.Post)
            {
                var body = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);
                app.ConfirmCalls++;
                app.LastConfirmedVersion = body.GetProperty("version").GetInt32();
                app.HeldBookingStatus = "Confirmed";
                app.HeldBookingVersion++;
                return JsonResponse(HttpStatusCode.OK, BuildDetails(BookingsApplication.HeldBookingId));
            }

            if (path == $"/api/v1/bookings/{BookingsApplication.HeldBookingId}/cancel" && request.Method == HttpMethod.Post)
            {
                app.CancelCalls++;
                app.HeldBookingStatus = "Cancelled";
                app.HeldBookingVersion++;
                app.SeatActive = false;
                return JsonResponse(HttpStatusCode.OK, BuildDetails(BookingsApplication.HeldBookingId));
            }

            if (path == $"/api/v1/bookings/{BookingsApplication.ExpiredBookingId}/confirm" && request.Method == HttpMethod.Post)
            {
                return JsonResponse(HttpStatusCode.Conflict, new ApiProblemDetails(
                    null, "Reserva expirada", 409, "A reserva temporária expirou e não pode ser confirmada.", null));
            }

            if (path == "/api/v1/waitlist" && request.Method == HttpMethod.Get)
            {
                return JsonResponse(HttpStatusCode.OK, new PagedResponse<WaitlistEntryDto>(app.Waitlist, app.Waitlist.Count, 1, 50));
            }

            if (path == "/api/v1/waitlist" && request.Method == HttpMethod.Post)
            {
                var body = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);
                app.WaitlistCreateCalls++;
                var entry = new WaitlistEntryDto(
                    Guid.NewGuid(),
                    1,
                    DateTimeOffset.UtcNow,
                    body.GetProperty("passengerId").GetGuid(),
                    body.GetProperty("flightId").GetGuid(),
                    body.GetProperty("priority").GetInt32());
                app.Waitlist.Add(entry);
                return JsonResponse(HttpStatusCode.Created, entry);
            }

            return JsonResponse(HttpStatusCode.NotFound, new { title = "Not Found", status = 404 });
        }

        private BookingDetailsDto BuildDetails(Guid bookingId)
        {
            var tickets = app.HeldBookingStatus == "Confirmed"
                ? new List<TicketDto> { new(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, BookingsApplication.SegmentId, "TKT-EPT101-001") }
                : [];

            return new BookingDetailsDto(
                new BookingDto(bookingId, app.HeldBookingVersion, DateTimeOffset.UtcNow, BookingsApplication.PassengerId,
                    app.HeldBookingStatus, DateTimeOffset.UtcNow.AddMinutes(10), 4500),
                [new BookingSegmentDto(BookingsApplication.SegmentId, 1, DateTimeOffset.UtcNow, bookingId, BookingsApplication.Flight1Id, 1, 4500)],
                tickets,
                [new SeatReservationDto(Guid.NewGuid(), 1, DateTimeOffset.UtcNow, BookingsApplication.SegmentId, BookingsApplication.Flight1Id, BookingsApplication.SeatId, app.SeatActive)],
                []);
        }

        private static HttpResponseMessage JsonResponse<T>(HttpStatusCode status, T body) =>
            new(status) { Content = JsonContent.Create(body) };
    }
}
