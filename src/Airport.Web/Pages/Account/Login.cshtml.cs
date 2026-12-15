using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Airport.Web.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Airport.Web.Pages.Account;

public sealed class LoginModel(ApiLoginService login) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Indique o utilizador."), StringLength(80)]
    public string Username { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Indique a palavra-passe."), StringLength(128)]
    public string Password { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string ReturnUrl { get; set; } = "/";

    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? LocalRedirect(Destination()) : Page();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return Page();
        var result = await login.LoginAsync(Username, Password, cancellationToken);
        Password = "";
        ModelState.Remove(nameof(Password));
        if (result.Session is not { } session)
        {
            ModelState.AddModelError("", result.Error ?? "Não foi possível iniciar sessão.");
            return Page();
        }
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, session.Username),
            new Claim(ClaimTypes.Role, session.Role)
        ], CookieAuthenticationDefaults.AuthenticationScheme));
        var properties = new AuthenticationProperties { ExpiresUtc = session.ExpiresAt, IsPersistent = false };
        properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = session.AccessToken }]);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
        return LocalRedirect(Destination());
    }

    private string Destination() => Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/";
}
