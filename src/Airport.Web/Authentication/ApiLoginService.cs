using System.Net;
using System.Text.Json;

namespace Airport.Web.Authentication;

public sealed record ApiSession(string AccessToken, DateTimeOffset ExpiresAt, string Role, string Username);
public sealed record LoginResult(ApiSession? Session, string? Error);

public sealed class ApiLoginService(IHttpClientFactory clients)
{
    public async Task<LoginResult> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await clients.CreateClient("AirportApi").PostAsJsonAsync(
                "api/v1/auth/login", new { username, password }, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var error = response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "Não foi possível iniciar sessão. Verifique as credenciais.",
                    HttpStatusCode.TooManyRequests => "Aguarde antes de tentar iniciar sessão novamente.",
                    _ => "O serviço de autenticação está indisponível. Tente novamente."
                };
                return new(null, error);
            }
            var session = await response.Content.ReadFromJsonAsync<ApiSession>(cancellationToken);
            if (session is null || string.IsNullOrWhiteSpace(session.AccessToken)
                || string.IsNullOrWhiteSpace(session.Username) || string.IsNullOrWhiteSpace(session.Role)
                || session.ExpiresAt <= DateTimeOffset.UtcNow)
                return new(null, "O serviço de autenticação devolveu uma resposta inválida.");
            return new(session, null);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new(null, "Não foi possível contactar o serviço de autenticação. Tente novamente.");
        }
    }
}
