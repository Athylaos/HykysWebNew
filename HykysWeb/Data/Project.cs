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

/// <summary>One step of the "how it works" diagram.</summary>
public sealed record ProjectPart(string Name, string Text, string Tech);

/// <param name="BuildUrl">Path of the Unity web build without the file extension.</param>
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

    /// <summary>Day of the first commit, or the first day of the month when only the month is known.</summary>
    public DateOnly? StartedOn { get; init; }

    /// <summary>Set for finished projects. Projects in development count it from <see cref="StartedOn"/>.</summary>
    public string? Duration { get; init; }

    public string? Framework { get; init; }

    /// <summary>Public GitHub repository as "owner/name".</summary>
    public string? Repository { get; init; }

    public string? Version { get; init; }
    public string? Cover { get; init; }

    /// <summary>Image on the project list.</summary>
    public string? Thumbnail { get; init; }

    public string? YouTubeId { get; init; }

    /// <summary>Set for games that can be played in the browser.</summary>
    public WebGame? WebGame { get; init; }

    /// <summary>Screens are portrait phone screenshots rather than landscape ones.</summary>
    public bool PortraitGallery { get; init; }

    public IReadOnlyList<string> Features { get; init; } = [];
    public IReadOnlyList<TechGroup> Stack { get; init; } = [];
    public IReadOnlyList<ProjectPart> Parts { get; init; } = [];
    public IReadOnlyList<ProjectLink> Links { get; init; } = [];
    public IReadOnlyList<ProjectImage> Gallery { get; init; } = [];

    public string Url => $"projects/{Slug}";

    public string StatusLabel => Status == ProjectStatus.InDevelopment ? "ve vývoji" : "dokončeno";

    /// <summary>How a visitor can try the project: in the browser, or after a download.</summary>
    public string? AccessLabel =>
        Platform == "Web" || WebGame is not null ? "Online"
        : Links.Any(link => link.Kind == LinkKind.Download) ? "Stáhnout"
        : null;

    public string? Started => StartedOn is { } date ? $"{date.Month}/{date.Year}" : null;

    public string? DevelopmentTime =>
        Duration ?? (StartedOn is { } date ? CzechTime.Between(date, DateOnly.FromDateTime(DateTime.Today)) : null);
}
