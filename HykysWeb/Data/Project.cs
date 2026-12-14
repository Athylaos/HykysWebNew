namespace HykysWeb.Data;

public enum ProjectStatus
{
    InDevelopment,
    Finished
}

public enum LinkKind
{
    Live,
    Play,
    Download,
    Source
}

public sealed record ProjectLink(string Label, string Url, LinkKind Kind);

public sealed record ProjectImage(string Src, string Alt);

public sealed record ProjectPart(string Name, string Text, string Tech);

public sealed record WebGame(string BuildUrl, string DownloadSize, IReadOnlyList<GameControl> Controls);

public sealed record GameControl(IReadOnlyList<string> Keys, string Action);

public sealed record Project
{
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string Tagline { get; init; }
    public required string Platform { get; init; }
    public required ProjectStatus Status { get; init; }
    public required string Logo { get; init; }
    public required IReadOnlyList<string> Tech { get; init; }
    public required IReadOnlyList<string> Description { get; init; }

    public DateOnly? StartedOn { get; init; }

    public string? Duration { get; init; }

    public string? Framework { get; init; }

    public string? Repository { get; init; }

    public string? Version { get; init; }
    public string? Cover { get; init; }

    public string? Thumbnail { get; init; }

    public string? YouTubeId { get; init; }

    public WebGame? WebGame { get; init; }

    public bool PortraitGallery { get; init; }

    public IReadOnlyList<string> Features { get; init; } = [];
    public IReadOnlyList<TechGroup> Stack { get; init; } = [];
    public IReadOnlyList<ProjectPart> Parts { get; init; } = [];
    public IReadOnlyList<ProjectLink> Links { get; init; } = [];
    public IReadOnlyList<ProjectImage> Gallery { get; init; } = [];

    public string Url => $"projects/{Slug}";

    public string StatusLabel => Status == ProjectStatus.InDevelopment ? "ve vývoji" : "dokončeno";

    public string? AccessLabel =>
        Platform == "Web" || WebGame is not null ? "Online"
        : Links.Any(link => link.Kind == LinkKind.Download) ? "Stáhnout"
        : null;

    public string? Started => StartedOn is { } date ? $"{date.Month}/{date.Year}" : null;

    public string? DevelopmentTime =>
        Duration ?? (StartedOn is { } date ? CzechTime.Between(date, DateOnly.FromDateTime(DateTime.Today)) : null);
}
