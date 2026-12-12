namespace HykysWeb.Data;

public enum ProjectStatus
{
    InDevelopment,
    Finished
}

public enum LinkKind
{
    Download,
    Source,
    External
}

public sealed record ProjectLink(string Label, string Url, LinkKind Kind);

public sealed record ProjectImage(string Src, string Alt);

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

    public string? Started { get; init; }
    public string? Duration { get; init; }
    public string? Version { get; init; }
    public string? Cover { get; init; }

    /// <summary>Image on the project list.</summary>
    public string? Thumbnail { get; init; }

    public string? YouTubeId { get; init; }

    /// <summary>Screens are portrait phone screenshots rather than landscape ones.</summary>
    public bool PortraitGallery { get; init; }

    public IReadOnlyList<string> Features { get; init; } = [];
    public IReadOnlyList<ProjectLink> Links { get; init; } = [];
    public IReadOnlyList<ProjectImage> Gallery { get; init; } = [];

    public string Url => $"projects/{Slug}";

    public string StatusLabel => Status == ProjectStatus.InDevelopment ? "ve vývoji" : "dokončeno";

    /// <summary>Year part of <see cref="Started"/> ("4/2025" → "2025").</summary>
    public string? Year => Started?.Split('/')[^1];
}
