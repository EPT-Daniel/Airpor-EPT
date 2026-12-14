using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Airport.Web.Navigation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Airport.Web.Tests;

public sealed class AuthenticationTests
{
    private const string Token = "test-access-token-kept-out-of-html";

    [Fact]
    public async Task Anonymous_requests_redirect_to_a_relative_login_address()
    {
        using var factory = new Application();
        using var client = factory.Client();
        using var response = await client.GetAsync("/operations");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/login?ReturnUrl=%2Foperations", response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("Operations")]
    [InlineData("PassengerManagement")]
    [InlineData("BookingManagement")]
    [InlineData("BaggageManagement")]
    [InlineData("Maintenance")]
    [InlineData("Boarding")]
    public async Task Every_profile_can_open_the_six_modules(string role)
    {
        using var factory = new Application(role);
        using var client = factory.Client();
        using var login = await SignIn(client);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.Equal("/", login.Headers.Location?.OriginalString);
        var home = await client.GetStringAsync("/");
        Assert.Contains("test-user", home);
        Assert.DoesNotContain(Token, home);
        foreach (var module in AppModules.All)
        {
            Assert.Contains($"href=\"{module.Route}\"", home);
            using var page = await client.GetAsync(module.Route);
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
            var html = await page.Content.ReadAsStringAsync();
            if (module.Route == "/maintenance")
                Assert.Contains("Frota, avarias e intervenções", WebUtility.HtmlDecode(html));
            else
                Assert.Contains("Por implementar.", html);
            Assert.DoesNotContain(Token, html);
        }
        Assert.Equal(1, factory.LoginCalls);
        Assert.Equal("/api/v1/auth/login", factory.LastLoginPath);
    }

    [Fact]
    public async Task Rejected_credentials_never_create_a_session_or_echo_the_password()
    {
        using var factory = new Application(status: HttpStatusCode.Unauthorized);
        using var client = factory.Client();
        using var response = await SignIn(client);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("role=\"alert\"", html);
        Assert.DoesNotContain("test-password", html);
        using var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, home.StatusCode);
    }

    [Fact]
    public async Task Unavailable_api_returns_a_login_error_without_authenticating()
    {
        using var factory = new Application(unavailable: true);
        using var client = factory.Client();
        using var response = await SignIn(client);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("role=\"alert\"", await response.Content.ReadAsStringAsync());
        using var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, home.StatusCode);
    }

    [Fact]
    public async Task Login_post_requires_antiforgery()
    {
        using var factory = new Application();
        using var client = factory.Client();
        using var response = await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Username"] = "test-user", ["Password"] = "test-password"
        }));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, factory.LoginCalls);
    }

    [Theory]
    [InlineData("https://example.invalid/steal")]
    [InlineData("//example.invalid/steal")]
    public async Task Return_url_cannot_redirect_to_an_external_site(string returnUrl)
    {
        using var factory = new Application();
        using var client = factory.Client();
        using var response = await SignIn(client, returnUrl);
        Assert.Equal("/", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Logout_only_ends_the_session_after_an_antiforgery_protected_post()
    {
        using var factory = new Application();
        using var client = factory.Client();
        using var login = await SignIn(client);
        using var getLogout = await client.GetAsync("/logout");
        Assert.Equal(HttpStatusCode.Redirect, getLogout.StatusCode);
        using var missingToken = await client.PostAsync("/logout", new FormUrlEncodedContent([]));
        Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);
        var home = await client.GetStringAsync("/");
        var token = Antiforgery(home);
        using var logout = await client.PostAsync("/logout", new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        Assert.Equal("/login", logout.Headers.Location?.OriginalString);
        using var afterLogout = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, afterLogout.StatusCode);
    }

    private static async Task<HttpResponseMessage> SignIn(HttpClient client, string returnUrl = "/")
    {
        var form = await client.GetStringAsync("/login");
        return await client.PostAsync("/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Username"] = "test-user", ["Password"] = "test-password", ["ReturnUrl"] = returnUrl,
            ["__RequestVerificationToken"] = Antiforgery(form)
        }));
    }

    private static string Antiforgery(string html)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "Expected an antiforgery field in the form.");
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private sealed class Application(string role = "Operations", HttpStatusCode status = HttpStatusCode.OK, bool unavailable = false) : WebApplicationFactory<Program>
    {
        public int LoginCalls;
        public string? LastLoginPath;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services => services.AddHttpClient("AirportApi")
                .ConfigurePrimaryHttpMessageHandler(() => new Handler(this, role, status, unavailable)));
        }

        public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false, HandleCookies = true, BaseAddress = new Uri("http://localhost:5180")
        });
    }

    private sealed class Handler(Application application, string role, HttpStatusCode status, bool unavailable) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (unavailable) throw new HttpRequestException("Unavailable test upstream.");

            if (request.RequestUri?.AbsolutePath == "/api/v1/auth/login")
            {
                application.LoginCalls++;
                application.LastLoginPath = request.RequestUri.AbsolutePath;
                return Task.FromResult(new HttpResponseMessage(status)
                {
                    Content = JsonContent.Create(new { accessToken = Token, expiresAt = DateTimeOffset.UtcNow.AddMinutes(20), role, username = "test-user" })
                });
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { items = Array.Empty<object>(), total = 0, pageNumber = 1, pageSize = 200 })
            });
        }
    }
}
