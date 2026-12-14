using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace Airport.Web.Bookings;

public sealed class BookingApiClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ApiCallResult<IReadOnlyList<T>>> GetAllPagesAsync<T>(
        string path,
        string? query = null,
        int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var clampedPageSize = Math.Clamp(pageSize, 1, 200);
        var collected = new List<T>();
        var page = 1;

        while (true)
        {
            var separator = string.IsNullOrWhiteSpace(query) ? "" : $"&{query.TrimStart('&', '?')}";
            var url = $"{path}?page={page}&pageSize={clampedPageSize}{separator}";
            var pageResult = await SendAsync<PagedResponse<T>>(HttpMethod.Get, url, body: null, cancellationToken);
            if (!pageResult.IsSuccess || pageResult.Value is null)
            {
                return ApiCallResult<IReadOnlyList<T>>.Fail(pageResult.StatusCode, pageResult.ErrorMessage ?? "Erro ao consultar a API.");
            }

            var current = pageResult.Value;
            if (current.Items is { Count: > 0 })
            {
                collected.AddRange(current.Items);
            }

            if (collected.Count >= current.Total || current.Items is null || current.Items.Count == 0)
            {
                break;
            }

            page++;
        }

        return ApiCallResult<IReadOnlyList<T>>.Ok(collected);
    }

    public Task<ApiCallResult<PagedResponse<FlightDto>>> GetFlightsPageAsync(
        int page = 1,
        int pageSize = 50,
        string? sort = "departureUtc",
        CancellationToken cancellationToken = default) =>
        SendAsync<PagedResponse<FlightDto>>(
            HttpMethod.Get,
            $"api/v1/flights?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 200)}&sort={Uri.EscapeDataString(sort ?? "departureUtc")}",
            null,
            cancellationToken);

    public Task<ApiCallResult<IReadOnlyList<FlightDto>>> GetAllFlightsAsync(CancellationToken cancellationToken = default) =>
        GetAllPagesAsync<FlightDto>("api/v1/flights", "sort=departureUtc", 50, cancellationToken);

    public Task<ApiCallResult<IReadOnlyList<AirportDto>>> GetAllAirportsAsync(CancellationToken cancellationToken = default) =>
        GetAllPagesAsync<AirportDto>("api/v1/airports", "sort=code", 50, cancellationToken);

    public Task<ApiCallResult<IReadOnlyList<AirlineDto>>> GetAllAirlinesAsync(CancellationToken cancellationToken = default) =>
        GetAllPagesAsync<AirlineDto>("api/v1/airlines", "sort=code", 50, cancellationToken);

    public Task<ApiCallResult<IReadOnlyList<FareDto>>> GetAllFaresAsync(CancellationToken cancellationToken = default) =>
        GetAllPagesAsync<FareDto>("api/v1/fares", null, 50, cancellationToken);

    public Task<ApiCallResult<PagedResponse<BookingDto>>> GetBookingsPageAsync(
        int page = 1,
        int pageSize = 20,
        string? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        var filterPart = string.IsNullOrWhiteSpace(statusFilter)
            ? ""
            : $"&filter=status&value={Uri.EscapeDataString(statusFilter)}";
        var url = $"api/v1/bookings?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 200)}&sort=createdAt&desc=true{filterPart}";
        return SendAsync<PagedResponse<BookingDto>>(HttpMethod.Get, url, null, cancellationToken);
    }

    public Task<ApiCallResult<BookingDetailsDto>> GetBookingDetailsAsync(Guid bookingId, CancellationToken cancellationToken = default) =>
        SendAsync<BookingDetailsDto>(HttpMethod.Get, $"api/v1/bookings/{bookingId}/details", null, cancellationToken);

    public Task<ApiCallResult<BookingDetailsDto>> ConfirmBookingAsync(Guid bookingId, int version, CancellationToken cancellationToken = default) =>
        SendAsync<BookingDetailsDto>(HttpMethod.Post, $"api/v1/bookings/{bookingId}/confirm", new { version }, cancellationToken);

    public Task<ApiCallResult<BookingDetailsDto>> CancelBookingAsync(Guid bookingId, int version, CancellationToken cancellationToken = default) =>
        SendAsync<BookingDetailsDto>(HttpMethod.Post, $"api/v1/bookings/{bookingId}/cancel", new { version }, cancellationToken);

    public Task<ApiCallResult<PagedResponse<WaitlistEntryDto>>> GetWaitlistPageAsync(
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        SendAsync<PagedResponse<WaitlistEntryDto>>(
            HttpMethod.Get,
            $"api/v1/waitlist?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 200)}&sort=priority&desc=true",
            null,
            cancellationToken);

    public Task<ApiCallResult<WaitlistEntryDto>> AddWaitlistEntryAsync(
        Guid passengerId,
        Guid flightId,
        int priority,
        CancellationToken cancellationToken = default) =>
        SendAsync<WaitlistEntryDto>(
            HttpMethod.Post,
            "api/v1/waitlist",
            new { passengerId, flightId, priority = Math.Clamp(priority, 0, 9) },
            cancellationToken);

    public Task<ApiCallResult<bool>> DeleteWaitlistEntryAsync(Guid waitlistId, int version, CancellationToken cancellationToken = default) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/v1/waitlist/{waitlistId}?version={version}", cancellationToken);

    public Task<ApiCallResult<PagedResponse<PassengerDto>>> SearchPassengersAsync(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var searchPart = string.IsNullOrWhiteSpace(search)
            ? ""
            : $"&search={Uri.EscapeDataString(search.Trim())}";
        return SendAsync<PagedResponse<PassengerDto>>(
            HttpMethod.Get,
            $"api/v1/passengers?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 200)}&sort=name{searchPart}",
            null,
            cancellationToken);
    }

    public Task<ApiCallResult<PassengerDto>> GetPassengerAsync(Guid passengerId, CancellationToken cancellationToken = default) =>
        SendAsync<PassengerDto>(HttpMethod.Get, $"api/v1/passengers/{passengerId}", null, cancellationToken);

    private async Task<ApiCallResult<T>> SendAsync<T>(
        HttpMethod method,
        string relativeUrl,
        object? body,
        CancellationToken cancellationToken)
    {
        var token = await GetAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return ApiCallResult<T>.Fail((int)HttpStatusCode.Unauthorized, "Sessão inválida ou expirada. Inicie sessão novamente.");
        }

        try
        {
            using var request = new HttpRequestMessage(method, relativeUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            var client = httpClientFactory.CreateClient("AirportApi");
            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var message = await ExtractErrorMessageAsync(response, cancellationToken);
                return ApiCallResult<T>.Fail((int)response.StatusCode, message);
            }

            var payload = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            if (payload is null)
            {
                return ApiCallResult<T>.Fail((int)HttpStatusCode.BadGateway, "A API devolveu uma resposta vazia.");
            }

            return ApiCallResult<T>.Ok(payload, (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiCallResult<T>.Fail(0, "Não foi possível contactar a API do aeroporto. Verifique a ligação de rede e tente novamente.");
        }
    }

    private async Task<ApiCallResult<bool>> SendNoContentAsync(
        HttpMethod method,
        string relativeUrl,
        CancellationToken cancellationToken)
    {
        var token = await GetAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return ApiCallResult<bool>.Fail((int)HttpStatusCode.Unauthorized, "Sessão inválida ou expirada. Inicie sessão novamente.");
        }

        try
        {
            using var request = new HttpRequestMessage(method, relativeUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var client = httpClientFactory.CreateClient("AirportApi");
            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var message = await ExtractErrorMessageAsync(response, cancellationToken);
                return ApiCallResult<bool>.Fail((int)response.StatusCode, message);
            }

            return ApiCallResult<bool>.Ok(true, (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiCallResult<bool>.Fail(0, "Não foi possível contactar a API do aeroporto. Verifique a ligação de rede e tente novamente.");
        }
    }

    private async Task<string?> GetAccessTokenAsync()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null)
        {
            return null;
        }

        return await context.GetTokenAsync("access_token");
    }

    private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        ApiProblemDetails? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>(JsonOptions, cancellationToken);
        }
        catch
        {
            // Ignore malformed or empty error bodies and fall back to status-based messages.
        }

        var detail = !string.IsNullOrWhiteSpace(problem?.Detail) ? problem.Detail : problem?.Title;

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Sessão inválida ou expirada (401). É necessário autenticar novamente.",
            HttpStatusCode.Forbidden => "Permissão insuficiente (403) para executar esta operação.",
            HttpStatusCode.Conflict => detail is not null
                ? $"Conflito operacional ou de versão (409): {detail}"
                : "Conflito operacional ou de versão (409). Atualize os dados e tente novamente.",
            HttpStatusCode.NotFound => "Registo não encontrado na API (404).",
            HttpStatusCode.TooManyRequests => "Limite de pedidos atingido (429). Aguarde alguns segundos e tente novamente.",
            HttpStatusCode.ServiceUnavailable => "Serviço temporariamente indisponível (503). Tente novamente dentro de instantes.",
            _ => detail ?? $"A API devolveu erro {(int)response.StatusCode}."
        };
    }
}
