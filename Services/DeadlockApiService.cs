using System.Net.Http.Json;
using hiddenking.Models;
using hiddenking.Models.Api;
using hiddenking.Services.Interfaces;
using hiddenking.Utilities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace hiddenking.Services;

public class DeadlockApiService : IDeadlockApiService
{
    private readonly HttpClient _mainApiClient;
    private readonly HttpClient _assetsApiClient;
    private readonly IMemoryCache _cache;
    private readonly CachingSettings _cachingSettings;
    private readonly ILogger<DeadlockApiService> _logger;

    public DeadlockApiService(
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        IOptions<CachingSettings> cachingSettings,
        ILogger<DeadlockApiService> logger)
    {
        _mainApiClient = httpClientFactory.CreateClient("DeadlockMainApi");
        _assetsApiClient = httpClientFactory.CreateClient("DeadlockAssetsApi");
        _cache = cache;
        _cachingSettings = cachingSettings.Value;
        _logger = logger;
    }

    public async Task<List<HeroResponse>> GetAllHeroesAsync()
    {
        return await GetCachedAsync(
            CacheKeys.AllHeroes,
            () => _assetsApiClient.GetFromJsonAsync<List<HeroResponse>>("/v2/heroes"),
            TimeSpan.FromMinutes(_cachingSettings.HeroDataMinutes)) ?? [];
    }

    public async Task<HeroResponse?> GetHeroByIdAsync(int heroId)
    {
        return await GetCachedAsync(
            CacheKeys.Hero(heroId),
            () => _assetsApiClient.GetFromJsonAsync<HeroResponse>($"/v2/heroes/{heroId}"),
            TimeSpan.FromMinutes(_cachingSettings.HeroDataMinutes));
    }

    public async Task<List<AnalyticsHeroStatsResponse>> GetHeroAnalyticsAsync()
    {
        return await GetCachedAsync(
            CacheKeys.HeroAnalytics,
            () => _mainApiClient.GetFromJsonAsync<List<AnalyticsHeroStatsResponse>>("/v1/analytics/hero-stats"),
            TimeSpan.FromMinutes(_cachingSettings.AnalyticsMinutes)) ?? [];
    }

    public async Task<SteamProfileResponse?> GetSteamProfileAsync(long accountId)
    {
        return await GetCachedAsync(
            CacheKeys.PlayerProfile(accountId),
            async () =>
            {
                var profiles = await _mainApiClient.GetFromJsonAsync<List<SteamProfileResponse>>(
                    $"/v1/players/steam?account_ids={accountId}");
                return profiles?.FirstOrDefault();
            },
            TimeSpan.FromMinutes(_cachingSettings.PlayerDataMinutes));
    }

    public async Task<List<PlayerHeroStatsResponse>> GetPlayerHeroStatsAsync(long accountId)
    {
        return await GetCachedAsync(
            CacheKeys.PlayerHeroStats(accountId),
            () => _mainApiClient.GetFromJsonAsync<List<PlayerHeroStatsResponse>>(
                $"/v1/players/hero-stats?account_ids={accountId}"),
            TimeSpan.FromMinutes(_cachingSettings.PlayerDataMinutes)) ?? [];
    }

    public async Task<List<PlayerMatchHistoryResponse>> GetPlayerMatchHistoryAsync(long accountId)
    {
        return await GetCachedAsync(
            CacheKeys.PlayerMatchHistory(accountId),
            () => _mainApiClient.GetFromJsonAsync<List<PlayerMatchHistoryResponse>>(
                $"/v1/players/{accountId}/match-history"),
            TimeSpan.FromMinutes(_cachingSettings.MatchDataMinutes)) ?? [];
    }

    public async Task<List<RecentMatchResponse>> GetRecentlyFetchedMatchesAsync()
    {
        return await GetCachedAsync(
            CacheKeys.RecentMatches,
            () => _mainApiClient.GetFromJsonAsync<List<RecentMatchResponse>>("/v1/matches/recently-fetched"),
            TimeSpan.FromMinutes(5)) ?? [];
    }

    private async Task<T?> GetCachedAsync<T>(string cacheKey, Func<Task<T?>> factory, TimeSpan expiration)
    {
        if (_cache.TryGetValue(cacheKey, out T? cached))
        {
            _logger.LogDebug("Cache hit for {CacheKey}", cacheKey);
            return cached;
        }

        _logger.LogDebug("Cache miss for {CacheKey}, fetching from API", cacheKey);

        try
        {
            var result = await factory();
            if (result is not null)
            {
                _cache.Set(cacheKey, result, expiration);
            }
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch data for {CacheKey}", cacheKey);
            return default;
        }
    }
}
