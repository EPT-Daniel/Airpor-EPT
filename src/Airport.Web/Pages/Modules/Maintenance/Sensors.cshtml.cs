using System.Globalization;
using System.Text.Json;
using Airport.Web.Maintenance;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Airport.Web.Pages.Modules.Maintenance;

public sealed class SensorsModel(MaintenanceApiService maintenance) : PageModel
{
    private const int PageSize = 50;
    private const string DateTimeFormat = "yyyy-MM-ddTHH:mm";

    public string? ErrorMessage { get; private set; }
    public string? ValidationMessage { get; private set; }
    public IReadOnlyList<IoTDeviceDto> Devices { get; private set; } = [];
    public IReadOnlyList<AircraftDto> Aircraft { get; private set; } = [];
    public IReadOnlyList<SensorTypeDto> SensorTypes { get; private set; } = [];
    public IReadOnlyList<SensorReadingDto> Readings { get; private set; } = [];
    public IoTDeviceDto? SelectedDevice { get; private set; }
    public SensorTypeDto? SelectedSensorType { get; private set; }
    public DateTimeOffset FromUtc { get; private set; }
    public DateTimeOffset ToUtc { get; private set; }
    public string FromInput => FromUtc.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
    public string ToInput => ToUtc.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
    public int PageNumber { get; private set; } = 1;
    public int Total { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public int DuplicateCount => Readings.Count(IsRepeatedReception);
    public int AnalysisSampleCount => ChartReadings.Count;
    public bool? IsOnline { get; private set; }
    public DateTimeOffset? LastSeenAt { get; private set; }
    public string OnlineDescription => IsOnline switch
    {
        true => "Online",
        false => "Offline",
        _ => "Estado desconhecido"
    };
    public double? MinimumValue => ChartReadings.Count == 0 ? null : ChartReadings.Min(item => item.Value);
    public double? MaximumValue => ChartReadings.Count == 0 ? null : ChartReadings.Max(item => item.Value);
    public string ChartPoints => BuildChartPoints(ChartReadings);
    public bool HasUnitMismatch => SelectedSensorType is not null
        && Readings.Any(item => !string.IsNullOrWhiteSpace(item.Unit)
            && !string.Equals(item.Unit, SelectedSensorType.Unit, StringComparison.OrdinalIgnoreCase));

    private IReadOnlyList<SensorReadingDto> ChartReadings => SelectedSensorType is null
        ? []
        : Readings.Where(item => string.Equals(item.SensorTypeId, SelectedSensorType.Id, StringComparison.OrdinalIgnoreCase)
            && (string.IsNullOrWhiteSpace(item.Unit)
                || string.Equals(item.Unit, SelectedSensorType.Unit, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(item => item.SourceTimestamp)
            .ToArray();

    public async Task<IActionResult> OnGetAsync(
        string? deviceId,
        string? sensorTypeId,
        string? from,
        string? to,
        [FromQuery(Name = "page")] int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        PageNumber = Math.Max(1, pageNumber);
        var now = DateTimeOffset.UtcNow;
        FromUtc = ParseUtcInput(from) ?? now.AddHours(-24);
        ToUtc = ParseUtcInput(to) ?? now;
        if (ToUtc <= FromUtc)
        {
            ValidationMessage = "A data final tem de ser posterior à data inicial.";
            FromUtc = now.AddHours(-24);
            ToUtc = now;
        }

        var accessToken = await HttpContext.GetTokenAsync("access_token");
        if (string.IsNullOrWhiteSpace(accessToken))
            return Challenge(CookieAuthenticationDefaults.AuthenticationScheme);

        try
        {
            var devicesTask = maintenance.GetDevicesAsync(accessToken, cancellationToken);
            var aircraftTask = maintenance.GetAircraftAsync(accessToken, cancellationToken);
            var sensorTypesTask = maintenance.GetSensorTypesAsync(accessToken, cancellationToken);
            await Task.WhenAll(devicesTask, aircraftTask, sensorTypesTask);
            Devices = (await devicesTask).OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase).ToArray();
            Aircraft = await aircraftTask;
            SensorTypes = (await sensorTypesTask).OrderBy(item => item.Code, StringComparer.OrdinalIgnoreCase).ToArray();
        }
        catch (MaintenanceApiException exception)
        {
            return await HandleApiFailureAsync(exception);
        }

        SelectedDevice = Devices.FirstOrDefault(item => string.Equals(item.Id, deviceId, StringComparison.OrdinalIgnoreCase))
            ?? Devices.FirstOrDefault();
        SelectedSensorType = SensorTypes.FirstOrDefault(item => string.Equals(item.Id, sensorTypeId, StringComparison.OrdinalIgnoreCase))
            ?? SensorTypes.FirstOrDefault(item => item.Enabled)
            ?? SensorTypes.FirstOrDefault();

        if (SelectedDevice is null)
        {
            ValidationMessage ??= "Não há dispositivos IoT disponíveis para consultar.";
            return Page();
        }

        try
        {
            var statusTask = maintenance.GetDeviceStatusAsync(accessToken, SelectedDevice.Id, cancellationToken);
            var readingsTask = maintenance.GetSensorReadingsAsync(
                accessToken, SelectedDevice.Id, FromUtc, ToUtc, SelectedSensorType?.Id, PageNumber, cancellationToken);
            await Task.WhenAll(statusTask, readingsTask);
            var status = await statusTask;
            var pageResult = await readingsTask;
            IsOnline = ReadOnlineFromStatus(status) ?? CalculateOnline(SelectedDevice, now);
            LastSeenAt = SelectedDevice.LastSeenAt;
            Readings = pageResult.Items.OrderBy(item => item.SourceTimestamp).ToArray();
            Total = pageResult.Total;
            if (PageNumber > PageCount && Total > 0)
                return RedirectToPage("./Sensors", RouteValues(SelectedDevice.Id, SelectedSensorType?.Id, FromUtc, ToUtc, PageCount));
        }
        catch (MaintenanceApiException exception)
        {
            return await HandleApiFailureAsync(exception);
        }

        return Page();
    }

    public bool IsRepeatedReception(SensorReadingDto reading)
    {
        if (reading.Duplicate == true) return true;
        return Readings.Count(item => item.Sequence == reading.Sequence) > 1;
    }

    public string FormatUtc(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("dd/MM/yyyy HH:mm:ss 'UTC'", CultureInfo.GetCultureInfo("pt-PT"));

    public string FormatValue(double value) => value.ToString("0.###", CultureInfo.GetCultureInfo("pt-PT"));

    public string AircraftName(string? aircraftId)
    {
        if (aircraftId is null) return "Sem aeronave associada";
        var aircraft = Aircraft.FirstOrDefault(item => string.Equals(item.Id, aircraftId, StringComparison.OrdinalIgnoreCase));
        return aircraft is null ? $"Aeronave {aircraftId}" : aircraft.Registration;
    }

    public object RouteValues(string? deviceId, string? sensorTypeId, DateTimeOffset from, DateTimeOffset to, int page) => new
    {
        deviceId,
        sensorTypeId,
        from = from.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
        to = to.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
        page
    };

    private async Task<IActionResult> HandleApiFailureAsync(MaintenanceApiException exception)
    {
        if (exception.Kind == MaintenanceApiFailureKind.Unauthorized)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Account/Login", new { ReturnUrl = "/maintenance/sensors" });
        }
        ErrorMessage = exception.Kind == MaintenanceApiFailureKind.Forbidden
            ? "A sua conta não tem permissão para consultar as leituras IoT."
            : "Não foi possível carregar os dados dos sensores. Verifique a ligação à API e tente novamente.";
        return Page();
    }

    private static DateTimeOffset? ParseUtcInput(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.ToUniversalTime()
            : null;

    private static bool? ReadOnlineFromStatus(JsonElement status)
    {
        if (status.ValueKind == JsonValueKind.True) return true;
        if (status.ValueKind == JsonValueKind.False) return false;
        if (status.ValueKind != JsonValueKind.Object) return null;

        foreach (var property in status.EnumerateObject())
        {
            if (property.Name.Equals("online", StringComparison.OrdinalIgnoreCase)
                || property.Name.Equals("isOnline", StringComparison.OrdinalIgnoreCase))
            {
                if (property.Value.ValueKind == JsonValueKind.True) return true;
                if (property.Value.ValueKind == JsonValueKind.False) return false;
            }
        }
        return null;
    }

    private static bool CalculateOnline(IoTDeviceDto device, DateTimeOffset now)
    {
        if (!device.Enabled || device.LastSeenAt is null) return false;
        var thresholdSeconds = Math.Max(30, 3 * device.IntervalSeconds);
        return now - device.LastSeenAt.Value <= TimeSpan.FromSeconds(thresholdSeconds);
    }

    private static string BuildChartPoints(IReadOnlyList<SensorReadingDto> readings)
    {
        if (readings.Count == 0) return "";
        const double width = 800;
        const double height = 220;
        const double padding = 12;
        var min = readings.Min(item => item.Value);
        var max = readings.Max(item => item.Value);
        var range = max - min;
        return string.Join(" ", readings.Select((reading, index) =>
        {
            var x = readings.Count == 1 ? width / 2 : padding + index * (width - 2 * padding) / (readings.Count - 1);
            var y = range == 0 ? height / 2 : height - padding - (reading.Value - min) * (height - 2 * padding) / range;
            return $"{x.ToString("0.##", CultureInfo.InvariantCulture)},{y.ToString("0.##", CultureInfo.InvariantCulture)}";
        }));
    }
}