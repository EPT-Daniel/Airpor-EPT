namespace Airport.Web.Navigation;

public sealed record AppModule(string Title, string Page, string Route, string Icon);

public static class AppModules
{
    public static IReadOnlyList<AppModule> All { get; } =
    [
        new("Operações", "/Modules/Operations/Index", "/operations", "M3 21h18M8 21V9h8v12M6 9h12l-2-5H8l-2 5M12 4V2M10 13h4"),
        new("Passageiros", "/Modules/Passengers/Index", "/passengers", "M8 7a3 3 0 1 0 6 0a3 3 0 1 0-6 0M5 21v-2a6 6 0 0 1 12 0v2M17 4a3 3 0 0 1 0 6M20 21v-2a6 6 0 0 0-3-5"),
        new("Reservas", "/Modules/Bookings/Index", "/bookings", "M4 5h16v5a2 2 0 0 0 0 4v5H4v-5a2 2 0 0 0 0-4V5M15 5v2m0 4v2m0 4v2"),
        new("Bagagens", "/Modules/Baggage/Index", "/baggage", "M9 6V3h6v3M5 6h14a2 2 0 0 1 2 2v11H3V8a2 2 0 0 1 2-2M8 6v13m8-13v13"),
        new("Manutenção", "/Modules/Maintenance/Index", "/maintenance", "M14 6l4 4M20 3l-5 1-3 5-8 8a2 2 0 0 0 3 3l8-8 5-3 1-5-4 4-2-2 4-4"),
        new("Embarque", "/Modules/Boarding/Index", "/boarding", "M3 10l7 2 7 9 2-1-3-9 5-5a2 2 0 0 0-3-3l-5 5-9-3-1 2 9 7 2 7")
    ];
}
