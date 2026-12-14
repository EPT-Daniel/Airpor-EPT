using System.Globalization;
using Airport.Web.Maintenance;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Airport.Web.Pages.Modules.Maintenance;

public sealed class IndexModel(MaintenanceApiService maintenance) : PageModel
{
    public string? Search { get; private set; }
    public string? ErrorMessage { get; private set; }
    public IReadOnlyList<AircraftDto> Aircraft { get; private set; } = [];
    public IReadOnlyList<AircraftDto> FilteredAircraft { get; private set; } = [];
    public IReadOnlyList<AircraftFaultDto> SelectedFaults { get; private set; } = [];
    public IReadOnlyList<MaintenanceRecordDto> PendingRecords { get; private set; } = [];
    public IReadOnlyList<MaintenanceRecordDto> CompletedRecords { get; private set; } = [];
    public IReadOnlyList<MaintenanceTaskDto> PendingTasks { get; private set; } = [];
    public IReadOnlyList<MaintenanceTaskDto> CompletedTasks { get; private set; } = [];
    public AircraftDto? SelectedAircraft { get; private set; }
    public int OpenFaultCount => _faults.Count(fault => !fault.Resolved);
    public int PendingRecordCount => _records.Count(record => record.CompletedAt is null);

    public async Task<IActionResult> OnGetAsync(string? search, string? aircraftId, CancellationToken cancellationToken)
    {
        Search = search?.Trim();
        var accessToken = await HttpContext.GetTokenAsync("access_token");
        if (string.IsNullOrWhiteSpace(accessToken))
            return Challenge(CookieAuthenticationDefaults.AuthenticationScheme);

        MaintenanceSnapshot snapshot;
        try
        {
            snapshot = await maintenance.GetSnapshotAsync(accessToken, cancellationToken);
        }
        catch (MaintenanceApiException exception) when (exception.Kind == MaintenanceApiFailureKind.Unauthorized)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Account/Login", new { ReturnUrl = "/maintenance" });
        }
        catch (MaintenanceApiException exception) when (exception.Kind == MaintenanceApiFailureKind.Forbidden)
        {
            ErrorMessage = "A sua conta não tem permissão para consultar os dados de manutenção.";
            return Page();
        }
        catch (MaintenanceApiException)
        {
            ErrorMessage = "Não foi possível carregar os dados da frota. Verifique a ligação à API e tente novamente.";
            return Page();
        }

        Aircraft = snapshot.Aircraft.OrderBy(item => item.Registration, StringComparer.OrdinalIgnoreCase).ToArray();
        _modelsById = snapshot.Models.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
        _airlinesById = snapshot.Airlines.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
        _faults = snapshot.Faults;
        _records = snapshot.Records;
        _faultsByAircraft = snapshot.Faults.GroupBy(item => item.AircraftId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase);
        _recordsByAircraft = snapshot.Records.GroupBy(item => item.AircraftId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase);
        _recordsById = snapshot.Records.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);

        FilteredAircraft = Aircraft.Where(item => MatchesSearch(item, Search))
            .ToArray();
        SelectedAircraft = FilteredAircraft.FirstOrDefault(item =>
            string.Equals(item.Id, aircraftId, StringComparison.OrdinalIgnoreCase)) ?? FilteredAircraft.FirstOrDefault();

        if (SelectedAircraft is null) return Page();

        if (_faultsByAircraft.TryGetValue(SelectedAircraft.Id, out var selectedFaults))
            SelectedFaults = selectedFaults.OrderByDescending(item => item.CreatedAt).ToArray();

        var selectedRecords = _recordsByAircraft.TryGetValue(SelectedAircraft.Id, out var records)
            ? records
            : [];
        PendingRecords = selectedRecords.Where(item => item.CompletedAt is null)
            .OrderBy(item => item.PlannedAt).ToArray();
        CompletedRecords = selectedRecords.Where(item => item.CompletedAt is not null)
            .OrderByDescending(item => item.CompletedAt).ToArray();

        var selectedRecordIds = selectedRecords.Select(item => item.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var selectedTasks = snapshot.Tasks.Where(item => selectedRecordIds.Contains(item.MaintenanceRecordId)).ToArray();
        PendingTasks = selectedTasks.Where(item => !item.Completed).ToArray();
        CompletedTasks = selectedTasks.Where(item => item.Completed).ToArray();
        return Page();
    }

    public string ModelName(string modelId) =>
        _modelsById.TryGetValue(modelId, out var model) ? model.Name : "Modelo não identificado";

    public string AirlineName(string airlineId) =>
        _airlinesById.TryGetValue(airlineId, out var airline) ? airline.Name : "Companhia não identificada";

    public int OpenFaultsFor(string aircraftId) =>
        _faultsByAircraft.TryGetValue(aircraftId, out var faults) ? faults.Count(item => !item.Resolved) : 0;

    public int PendingRecordsFor(string aircraftId) =>
        _recordsByAircraft.TryGetValue(aircraftId, out var records) ? records.Count(item => item.CompletedAt is null) : 0;

    public string RecordDescription(string recordId) =>
        _recordsById.TryGetValue(recordId, out var record) ? record.Description : "Registo de manutenção";

    public string FormatUtc(DateTimeOffset? value) =>
        value?.ToUniversalTime().ToString("dd/MM/yyyy HH:mm 'UTC'", CultureInfo.GetCultureInfo("pt-PT")) ?? "Data não indicada";

    private IReadOnlyList<AircraftFaultDto> _faults = [];
    private IReadOnlyList<MaintenanceRecordDto> _records = [];
    private Dictionary<string, AircraftModelDto> _modelsById = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, AirlineDto> _airlinesById = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, AircraftFaultDto[]> _faultsByAircraft = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, MaintenanceRecordDto[]> _recordsByAircraft = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, MaintenanceRecordDto> _recordsById = new(StringComparer.OrdinalIgnoreCase);

    private bool MatchesSearch(AircraftDto aircraft, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return true;
        var terms = new[]
        {
            aircraft.Registration,
            _modelsById.GetValueOrDefault(aircraft.ModelId)?.Name,
            _airlinesById.GetValueOrDefault(aircraft.AirlineId)?.Name,
            _airlinesById.GetValueOrDefault(aircraft.AirlineId)?.Code
        };
        return terms.Any(term => term?.Contains(search, StringComparison.CurrentCultureIgnoreCase) == true);
    }
}