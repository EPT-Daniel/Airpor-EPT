using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Globalization;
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

    public async Task<IReadOnlyList<IoTDeviceDto>> GetDevicesAsync(string accessToken, CancellationToken cancellationToken)
    {
        var client = CreateAuthorizedClient(accessToken);
        return await GetAllAsync<IoTDeviceDto>(client, "iot/devices", cancellationToken);
    }

    public async Task<IReadOnlyList<AircraftDto>> GetAircraftAsync(string accessToken, CancellationToken cancellationToken)
    {
        var client = CreateAuthorizedClient(accessToken);
        return await GetAllAsync<AircraftDto>(client, "aircraft", cancellationToken);
    }

    public async Task<IReadOnlyList<SensorTypeDto>> GetSensorTypesAsync(string accessToken, CancellationToken cancellationToken)
    {
        var client = CreateAuthorizedClient(accessToken);
        return await GetAllAsync<SensorTypeDto>(client, "sensor-types", cancellationToken);
    }

    public async Task<ApiPage<SensorReadingDto>> GetSensorReadingsAsync(
        string accessToken,
        string deviceId,
        DateTimeOffset from,
        DateTimeOffset to,
        string? sensorTypeId,
        int pageNumber,
        CancellationToken cancellationToken)
    {
        var client = CreateAuthorizedClient(accessToken);
        var query = new List<string>
        {
            $"page={pageNumber}",
            $"pageSize={SensorPageSize}",
            $"from={Uri.EscapeDataString(from.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))}",
            $"to={Uri.EscapeDataString(to.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))}",
            "sort=sourceTimestamp",
            "desc=false"
        };
        if (!string.IsNullOrWhiteSpace(sensorTypeId))
        {
            query.Add("filter=sensorTypeId");
            query.Add($"value={Uri.EscapeDataString(sensorTypeId)}");
        }

        using var response = await SendAuthorizedGetAsync(
            client, $"api/v1/iot/devices/{Uri.EscapeDataString(deviceId)}/readings?{string.Join('&', query)}", cancellationToken);
        return await ReadPageAsync<SensorReadingDto>(response, cancellationToken);
    }

    public async Task<JsonElement> GetDeviceStatusAsync(string accessToken, string deviceId, CancellationToken cancellationToken)
    {
        var client = CreateAuthorizedClient(accessToken);
        using var response = await SendAuthorizedGetAsync(
            client, $"api/v1/iot/devices/{Uri.EscapeDataString(deviceId)}/status", cancellationToken);
        try
        {
            var status = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            return status.Clone();
        }
        catch (JsonException)
        {
            throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
        }
    }

    private HttpClient CreateAuthorizedClient(string accessToken)
    {
        var client = clients.CreateClient("AirportApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    private static async Task<HttpResponseMessage> SendAuthorizedGetAsync(
        HttpClient client,
        string path,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await client.GetAsync(path, cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Unauthorized);
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                response.Dispose();
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Forbidden);
            }
            if (!response.IsSuccessStatusCode)
            {
                response.Dispose();
                throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
            }
            return response;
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
            using var response = await SendAuthorizedGetAsync(
                client, $"api/v1/{resource}?page={pageNumber}&pageSize={PageSize}", cancellationToken);
            var page = await ReadPageAsync<T>(response, cancellationToken);

            items.AddRange(page.Items);
            if (items.Count >= page.Total || page.Items.Count == 0) return items;
            pageNumber++;
        }
    }

    private static async Task<ApiPage<T>> ReadPageAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var page = await response.Content.ReadFromJsonAsync<ApiPage<T>>(cancellationToken: cancellationToken);
            return page ?? throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
        }
        catch (MaintenanceApiException)
        {
            throw;
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            throw new MaintenanceApiException(MaintenanceApiFailureKind.Unavailable);
        }
    }

    private const int SensorPageSize = 50;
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

public sealed class IoTDeviceDto
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string? AircraftId { get; init; }
    public string? LocationId { get; init; }
    public bool Enabled { get; init; }
    public DateTimeOffset? LastSeenAt { get; init; }
    public int IntervalSeconds { get; init; }
}

public sealed class SensorTypeDto
{
    public string Id { get; init; } = "";
    public string Code { get; init; } = "";
    public string Unit { get; init; } = "";
    public bool Enabled { get; init; }
}

public sealed class SensorReadingDto
{
    public string Id { get; init; } = "";
    public string DeviceId { get; init; } = "";
    public string SensorTypeId { get; init; } = "";
    public long Sequence { get; init; }
    public DateTimeOffset SourceTimestamp { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public double Value { get; init; }
    public string? Unit { get; init; }
    public string? AircraftId { get; init; }
    public string? LocationId { get; init; }
    public bool? Duplicate { get; init; }
}