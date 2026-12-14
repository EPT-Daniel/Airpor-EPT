using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Airport.Web.Maintenance;

public sealed class MaintenanceApiService(IHttpClientFactory clients)
{
    private const int PageSize = 200;

    public async Task<MaintenanceSnapshot> GetSnapshotAsync(string accessToken, CancellationToken cancellationToken)
    {
        var client = clients.CreateClient("AirportApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            var aircraft = GetAllAsync<AircraftDto>(client, "aircraft", cancellationToken);
            var models = GetAllAsync<AircraftModelDto>(client, "aircraft-models", cancellationToken);
            var airlines = GetAllAsync<AirlineDto>(client, "airlines", cancellationToken);
            var faults = GetAllAsync<AircraftFaultDto>(client, "aircraft-faults", cancellationToken);
            var records = GetAllAsync<MaintenanceRecordDto>(client, "maintenance-records", cancellationToken);
            var tasks = GetAllAsync<MaintenanceTaskDto>(client, "maintenance-tasks", cancellationToken);

            await Task.WhenAll(aircraft, models, airlines, faults, records, tasks);
            return new MaintenanceSnapshot(
                await aircraft, await models, await airlines, await faults, await records, await tasks);
        }
        catch (MaintenanceApiException)
        {
            throw;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidOperationException)
        {
            throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
        }
    }

    private static async Task<IReadOnlyList<T>> GetAllAsync<T>(HttpClient client, string resource, CancellationToken cancellationToken)
    {
        var items = new List<T>();
        var pageNumber = 1;

        while (true)
        {
            using var response = await client.GetAsync(
                $"api/v1/{resource}?page={pageNumber}&pageSize={PageSize}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Unauthorized);
            if (response.StatusCode == HttpStatusCode.Forbidden)
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Forbidden);
            if (!response.IsSuccessStatusCode)
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);

            var page = await response.Content.ReadFromJsonAsync<ApiPage<T>>(cancellationToken: cancellationToken);
            if (page is null)
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);

            items.AddRange(page.Items);
            if (items.Count >= page.Total || page.Items.Count == 0) return items;
            pageNumber++;
        }
    }
}

public enum MaintenanceApiFailureKind
{
    Unauthorized,
    Forbidden,
    Unavailable
}

public sealed class MaintenanceApiException(MaintenanceApiFailureKind kind) : Exception
{
    public MaintenanceApiFailureKind Kind { get; } = kind;
}

public sealed record MaintenanceSnapshot(
    IReadOnlyList<AircraftDto> Aircraft,
    IReadOnlyList<AircraftModelDto> Models,
    IReadOnlyList<AirlineDto> Airlines,
    IReadOnlyList<AircraftFaultDto> Faults,
    IReadOnlyList<MaintenanceRecordDto> Records,
    IReadOnlyList<MaintenanceTaskDto> Tasks);

public sealed class ApiPage<T>
{
    public List<T> Items { get; init; } = [];
    public int Total { get; init; }
}

public sealed class AircraftDto
{
    public string Id { get; init; } = "";
    public string Registration { get; init; } = "";
    public string ModelId { get; init; } = "";
    public string AirlineId { get; init; } = "";
    public bool Available { get; init; }
}

public sealed class AircraftModelDto
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
}

public sealed class AirlineDto
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
}

public sealed class AircraftFaultDto
{
    public string Id { get; init; } = "";
    public string AircraftId { get; init; } = "";
    public string Description { get; init; } = "";
    public DateTimeOffset? CreatedAt { get; init; }
    public bool Resolved { get; init; }
}

public sealed class MaintenanceRecordDto
{
    public string Id { get; init; } = "";
    public string AircraftId { get; init; } = "";
    public string Description { get; init; } = "";
    public DateTimeOffset? PlannedAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
}

public sealed class MaintenanceTaskDto
{
    public string MaintenanceRecordId { get; init; } = "";
    public string Description { get; init; } = "";
    public bool Completed { get; init; }
}