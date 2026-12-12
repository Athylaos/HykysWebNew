namespace HykysWeb.Data;

public sealed record TechItem(string Name, string? Note = null);

public sealed record TechGroup(string Name, IReadOnlyList<TechItem> Items);

/// <summary>Technologies listed on the home page, the note says where they are used.</summary>
public static class TechStack
{
    public static IReadOnlyList<TechGroup> All { get; } =
    [
        new("Backend",
        [
            new("C# a .NET 10", "skoro všechno tady"),
            new("ASP.NET Core Minimal API", "Pinula"),
            new("Entity Framework Core", "Pinula"),
            new("JWT přihlašování", "Pinula")
        ]),
        new("Frontend",
        [
            new("Blazor WebAssembly", "Pinula"),
            new("Blazor Server", "tenhle web"),
            new("HTML a CSS", "tenhle web, Pinula"),
            new("Bootstrap 5", "Pinula")
        ]),
        new("Databáze",
        [
            new("PostgreSQL", "Pinula"),
            new("SQLite", "testy Pinuly"),
            new("MySQL")
        ]),
        new("Mobil a hry",
        [
            new(".NET MAUI", "BookLib"),
            new("Unity", "Robo's Jwlry, Shoot Ship Squadron"),
            new("Blender", "3D modely"),
            new("Aseprite", "pixel art")
        ]),
        new("Server",
        [
            new("Proxmox a Linux", "domácí server"),
            new("Docker Compose", "Pinula, server"),
            new("Cloudflare Tunnel", "server služby"),
            new("Oracle Cloud", "reverse proxy")
        ]),
        new("Testy a nástroje",
        [
            new("xUnit", "Pinula"),
            new("GitHub Actions", "Pinula"),
            new("Git"),
            new("Rider")
        ])
    ];
}
