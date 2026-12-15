using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Airport.Web.Tests;

public sealed class MaintenanceTests
{
    private const string Token = "maintenance-test-token";

    [Fact]
    public async Task Maintenance_page_paginates_and_displays_related_aircraft_data()
    {
        using var factory = new Application();
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/maintenance");
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("CS-AAA", html);
        Assert.Contains("Falcon 100", html);
        Assert.Contains("EPT Air", html);
        Assert.Contains("Falha sistema 42", html);
        Assert.Contains("Inspecao de rotina", html);
        Assert.Contains("Tarefa de motor", html);
        Assert.Contains("Revisao anual", html);
        Assert.Contains("Concluída", html);
        Assert.Contains("Disponibilidade confirmada", html);
        Assert.DoesNotContain(Token, html);
        Assert.Contains(factory.RequestedPaths, path => path.Contains("/api/v1/aircraft?page=2", StringComparison.OrdinalIgnoreCase));
        Assert.All(factory.ApiRequests.Where(request => request.Path != "/api/v1/auth/login"),
            request => Assert.Equal($"Bearer {Token}", request.Authorization));
    }

    [Fact]
    public async Task Expired_api_session_redirects_back_to_login()
    {
        using var factory = new Application(HttpStatusCode.Unauthorized);
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/maintenance");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/login?ReturnUrl=%2Fmaintenance", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Forbidden_api_response_is_shown_without_failing_the_page()
    {
        using var factory = new Application(HttpStatusCode.Forbidden);
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/maintenance");
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("não tem permissão", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Token, html);
    }

    [Fact]
    public async Task Sensor_series_uses_selected_device_sensor_period_and_pagination()
    {
        using var factory = new Application();
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync(
            "/maintenance/sensors?deviceId=device-1&sensorTypeId=sensor-temperature&from=2026-12-14T10%3A00&to=2026-12-14T12%3A00&page=2");
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Séries de sensores", html);
        Assert.Contains("temperature", html);
        Assert.Contains("Aeronave: CS-AAA", html);
        Assert.Contains("51 amostra(s)", html);
        Assert.DoesNotContain("Não há leituras", html);
        Assert.Contains(factory.RequestedPaths, path => path.Contains("/readings?", StringComparison.Ordinal) && path.Contains("page=2", StringComparison.Ordinal));
        Assert.Contains("22,5", html);
        Assert.Contains("2026-12-14T10", factory.RequestedPaths.Single(path => path.Contains("/readings?", StringComparison.Ordinal)));
        Assert.Contains("pageSize=50", factory.RequestedPaths.Single(path => path.Contains("/readings?", StringComparison.Ordinal)));
        Assert.All(factory.ApiRequests.Where(request => request.Path != "/api/v1/auth/login"),
            request => Assert.Equal($"Bearer {Token}", request.Authorization));
    }

    [Fact]
    public async Task Offline_device_with_empty_series_shows_no_fabricated_readings()
    {
        using var factory = new Application(emptySensorSeries: true);
        using var client = factory.Client();
        await SignIn(client);

        using var response = await client.GetAsync("/maintenance/sensors?deviceId=device-1&sensorTypeId=sensor-temperature");
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Offline", html);
        Assert.Contains("Não há leituras", html);
        Assert.DoesNotContain("22,5", html);
    }

    private static async Task SignIn(HttpClient client)
    {
        var loginPage = await client.GetStringAsync("/login");
        var match = Regex.Match(loginPage, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "Expected an antiforgery field in the login form.");
        var token = WebUtility.HtmlDecode(match.Groups[1].Value);
        using var response = await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Username"] = "maintenance-user",
            ["Password"] = "test-password",
            ["ReturnUrl"] = "/",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private sealed class Application(HttpStatusCode resourceStatus = HttpStatusCode.OK, bool emptySensorSeries = false) : WebApplicationFactory<Program>
    {
        private readonly ConcurrentBag<(string Path, string? Authorization)> _apiRequests = [];

        public IReadOnlyCollection<(string Path, string? Authorization)> ApiRequests => _apiRequests;
        public IEnumerable<string> RequestedPaths => _apiRequests.Select(request => request.Path);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services => services.AddHttpClient("AirportApi")
                .ConfigurePrimaryHttpMessageHandler(() => new Handler(this, resourceStatus, emptySensorSeries)));
        }

        public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("http://localhost:5180")
        });

        private sealed class Handler(Application application, HttpStatusCode resourceStatus, bool emptySensorSeries) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var path = request.RequestUri?.AbsolutePath ?? "";
                var authorization = request.Headers.Authorization?.ToString();
                application._apiRequests.Add((path + request.RequestUri?.Query, authorization));

                if (path == "/api/v1/auth/login")
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = JsonContent.Create(new
                        {
                            accessToken = Token,
                            expiresAt = DateTimeOffset.UtcNow.AddMinutes(20),
                            role = "Maintenance",
                            username = "maintenance-user"
                        })
                    });
                }

                if (resourceStatus != HttpStatusCode.OK)
                    return Task.FromResult(new HttpResponseMessage(resourceStatus));

                if (path == "/api/v1/iot/devices")
                    return Task.FromResult(Page(new[]
                    {
                        new { id = "device-1", name = "Sensor bancada", aircraftId = (string?)"aircraft-1", locationId = (string?)null, enabled = true, lastSeenAt = (string?)"2026-12-14T11:30:00Z", intervalSeconds = 10 }
                    }));
                if (path == "/api/v1/sensor-types")
                    return Task.FromResult(Page(new[]
                    {
                        new { id = "sensor-temperature", code = "temperature", unit = "C", enabled = true },
                        new { id = "sensor-humidity", code = "humidity", unit = "%", enabled = true }
                    }));
                if (path == "/api/v1/iot/devices/device-1/status")
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = JsonContent.Create(new { online = false })
                    });
                if (path == "/api/v1/iot/devices/device-1/readings")
                {
                    var query = request.RequestUri?.Query ?? "";
                    Assert.Contains("filter=sensorTypeId", query);
                    Assert.Contains("value=sensor-temperature", query);
                    var sensorPageNumber = query.Contains("page=2", StringComparison.OrdinalIgnoreCase) ? 2 : 1;
                    if (emptySensorSeries)
                        return Task.FromResult(Page(Array.Empty<object>()));
                    var sample = sensorPageNumber == 1
                        ? new { id = "reading-1", deviceId = "device-1", sensorTypeId = "sensor-temperature", sequence = 40L, sourceTimestamp = "2026-12-14T10:30:00Z", createdAt = "2026-12-14T10:30:02Z", value = 21.5, unit = "C", duplicate = false }
                        : new { id = "reading-2", deviceId = "device-1", sensorTypeId = "sensor-temperature", sequence = 41L, sourceTimestamp = "2026-12-14T11:00:00Z", createdAt = "2026-12-14T11:00:03Z", value = 22.5, unit = "C", duplicate = true };
                    return Task.FromResult(Page(new[] { sample }, total: 51, pageNumber: sensorPageNumber));
                }

                var pageNumber = request.RequestUri?.Query.Contains("page=2", StringComparison.OrdinalIgnoreCase) == true ? 2 : 1;
                var content = path switch
                {
                    "/api/v1/aircraft" => AircraftPage(pageNumber),
                    "/api/v1/aircraft-models" => Page(new[] { new { id = "model-1", name = "Falcon 100" } }),
                    "/api/v1/airlines" => Page(new[] { new { id = "airline-1", name = "EPT Air", code = "EP" } }),
                    "/api/v1/aircraft-faults" => Page(new[] { new { id = "fault-1", aircraftId = "aircraft-1", description = "Falha sistema 42", createdAt = "2026-12-10T09:00:00Z", resolved = false } }),
                    "/api/v1/maintenance-records" => Page(new[]
                    {
                        new { id = "record-pending", aircraftId = "aircraft-1", description = "Inspecao de rotina", plannedAt = "2026-12-15T10:00:00Z", completedAt = (string?)null },
                        new { id = "record-done", aircraftId = "aircraft-1", description = "Revisao anual", plannedAt = "2026-12-01T10:00:00Z", completedAt = (string?)"2026-12-02T10:00:00Z" }
                    }),
                    "/api/v1/maintenance-tasks" => Page(new[]
                    {
                        new { id = "task-pending", maintenanceRecordId = "record-pending", description = "Tarefa de motor", completed = false },
                        new { id = "task-done", maintenanceRecordId = "record-done", description = "Tarefa de travoes", completed = true }
                    }),
                    _ => new HttpResponseMessage(HttpStatusCode.NotFound)
                };

                return Task.FromResult(content);
            }

            private static HttpResponseMessage AircraftPage(int pageNumber)
            {
                var items = pageNumber == 1
                    ? new[] { new { id = "aircraft-1", registration = "CS-AAA", modelId = "model-1", airlineId = "airline-1", available = true } }
                    : new[] { new { id = "aircraft-2", registration = "CS-BBB", modelId = "model-1", airlineId = "airline-1", available = false } };
                return Page(items, total: 2, pageNumber);
            }

            private static HttpResponseMessage Page<T>(T[] items, int? total = null, int pageNumber = 1) => new(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { items, total = total ?? items.Length, pageNumber, pageSize = 200 })
            };
        }
    }
}