using hiddenking.Models.Api;

namespace hiddenking.Services.Interfaces;

public interface IDeadlockApiService
{
    Task<List<HeroResponse>> GetAllHeroesAsync();
    Task<HeroResponse?> GetHeroByIdAsync(int heroId);
    Task<List<AnalyticsHeroStatsResponse>> GetHeroAnalyticsAsync();
    Task<SteamProfileResponse?> GetSteamProfileAsync(long accountId);
    Task<List<PlayerHeroStatsResponse>> GetPlayerHeroStatsAsync(long accountId);
    Task<List<PlayerMatchHistoryResponse>> GetPlayerMatchHistoryAsync(long accountId);
    Task<List<RecentMatchResponse>> GetRecentlyFetchedMatchesAsync();
}
