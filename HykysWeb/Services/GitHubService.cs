using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;

namespace HykysWeb.Services;

public sealed record RepositoryActivity(int Commits, DateTimeOffset LastCommit);

/// <summary>Reads public repository data from the GitHub API, cached to stay within its rate limit.</summary>
public sealed partial class GitHubService(HttpClient http, IMemoryCache cache, ILogger<GitHubService> logger)
{
    public Task<RepositoryActivity?> GetActivityAsync(string repository) =>
        cache.GetOrCreateAsync($"github:{repository}", async entry =>
        {
            var activity = await FetchActivityAsync(repository);
            entry.AbsoluteExpirationRelativeToNow = activity is null ? TimeSpan.FromMinutes(5) : TimeSpan.FromHours(1);
            return activity;
        });

    private async Task<RepositoryActivity?> FetchActivityAsync(string repository)
    {
        try
        {
            using var response = await http.GetAsync($"repos/{repository}/commits?per_page=1");
            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
            var lastCommit = json.RootElement[0].GetProperty("commit").GetProperty("committer").GetProperty("date").GetDateTimeOffset();

            // With one commit per page, the number of the last page is the number of commits
            var link = response.Headers.TryGetValues("Link", out var values) ? string.Join(",", values) : "";
            var lastPage = LastPage().Match(link);

            return new(lastPage.Success ? int.Parse(lastPage.Groups[1].Value) : 1, lastCommit);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(e, "GitHub activity of {Repository} is not available", repository);
            return null;
        }
    }

    [GeneratedRegex(@"[?&]page=(\d+)>; rel=""last""")]
    private static partial Regex LastPage();
}
