using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;

namespace HykysWeb.Services;

public sealed record RepositoryActivity(int Commits, DateTimeOffset LastCommit);

public sealed record ContributionDay(DateOnly Date, int Count, int Level);

public sealed record RecentRepository(string Name, string Url, string? Language, DateTimeOffset PushedAt);

public sealed partial class GitHubService(HttpClient http, IMemoryCache cache, ILogger<GitHubService> logger)
{
    public const string User = "Athylaos";

    public Task<RepositoryActivity?> GetActivityAsync(string repository) =>
        GetCachedAsync($"activity of {repository}", async () =>
        {
            using var response = await http.GetAsync($"repos/{repository}/commits?per_page=1");
            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
            var lastCommit = json.RootElement[0].GetProperty("commit").GetProperty("committer").GetProperty("date").GetDateTimeOffset();

            var link = response.Headers.TryGetValues("Link", out var values) ? string.Join(",", values) : "";
            var lastPage = LastPage().Match(link);

            return new RepositoryActivity(lastPage.Success ? int.Parse(lastPage.Groups[1].Value) : 1, lastCommit);
        });

    public Task<IReadOnlyList<RecentRepository>?> GetRecentRepositoriesAsync(int count = 3) =>
        GetCachedAsync<IReadOnlyList<RecentRepository>>("recent repositories", async () =>
        {
            using var json = JsonDocument.Parse(await http.GetStringAsync($"users/{User}/repos?sort=pushed&per_page=20"));

            return json.RootElement.EnumerateArray()
                .Where(r => !r.GetProperty("fork").GetBoolean())
                .Take(count)
                .Select(r => new RecentRepository(
                    r.GetProperty("name").GetString()!,
                    r.GetProperty("html_url").GetString()!,
                    r.GetProperty("language").GetString(),
                    r.GetProperty("pushed_at").GetDateTimeOffset()))
                .ToArray();
        });

    public Task<IReadOnlyList<ContributionDay>?> GetContributionsAsync() =>
        GetCachedAsync<IReadOnlyList<ContributionDay>>("contributions", async () =>
        {
            var html = await http.GetStringAsync($"https://github.com/users/{User}/contributions");

            var counts = Tooltip().Matches(html).ToDictionary(
                m => m.Groups["id"].Value,
                m => int.TryParse(m.Groups["count"].Value, NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var count) ? count : 0);

            var days = CalendarCell().Matches(html)
                .Select(m => new ContributionDay(
                    DateOnly.ParseExact(m.Groups["date"].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    counts.GetValueOrDefault(m.Groups["id"].Value),
                    int.Parse(m.Groups["level"].Value)))
                .ToArray();

            return days.Length > 0 ? days : throw new FormatException("The contribution calendar has an unknown format");
        });

    private Task<T?> GetCachedAsync<T>(string what, Func<Task<T>> fetch) where T : class =>
        cache.GetOrCreateAsync($"github:{what}", async entry =>
        {
            try
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return await fetch();
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or FormatException)
            {
                logger.LogWarning(e, "GitHub {What} not available", what);
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return null;
            }
        });

    [GeneratedRegex(@"<td[^>]*data-date=""(?<date>[\d-]+)""[^>]*id=""(?<id>[^""]+)""[^>]*data-level=""(?<level>[0-4])""")]
    private static partial Regex CalendarCell();

    [GeneratedRegex(@"<tool-tip[^>]*\sfor=""(?<id>[^""]+)""[^>]*>(?<count>[\d,]+|No) contribution")]
    private static partial Regex Tooltip();

    [GeneratedRegex(@"[?&]page=(\d+)>; rel=""last""")]
    private static partial Regex LastPage();
}
