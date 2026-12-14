using Airport.Web.Authentication;
using Airport.Web.Maintenance;
using Airport.Web.Pages.Modules.Maintenance;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Error");
});
builder.Services.AddDataProtection()
    .SetApplicationName("Airport.Web")
    .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration["DataProtection:KeyPath"]
        ?? Path.Combine(builder.Environment.ContentRootPath, ".runtime", "keys")));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Airport.Web";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        options.LoginPath = "/login";
        options.SlidingExpiration = false;
        options.Events.OnRedirectToLogin = context =>
        {
            var returnUrl = context.Request.PathBase.ToString() + context.Request.Path + context.Request.QueryString;
            context.Response.Redirect(context.Options.LoginPath + QueryString.Create("ReturnUrl", returnUrl));
            return Task.CompletedTask;
        };
    });
builder.Services.AddHttpClient("AirportApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AirportApi:BaseUrl"]
        ?? throw new InvalidOperationException("Configure AirportApi:BaseUrl."));
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApiLoginService>();
builder.Services.AddScoped<MaintenanceApiService>();
builder.Services.AddScoped<Airport.Web.Bookings.BookingApiClient>();
builder.Services.AddScoped<Airport.Web.Bookings.FlightSearchService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();

public partial class Program { }
