using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;

namespace hiddenking.Services;

public class MatchService : IMatchService
{
    private readonly IDeadlockApiService _api;
    private readonly IHeroService _heroService;

    public MatchService(IDeadlockApiService api, IHeroService heroService)
    {
        _api = api;
        _heroService = heroService;
    }

    public async Task<List<MatchSummaryDto>> GetPlayerMatchHistoryAsync(long accountId)
    {
        var matches = await _api.GetPlayerMatchHistoryAsync(accountId);

        var result = new List<MatchSummaryDto>();
        foreach (var m in matches.OrderByDescending(m => m.StartTime))
        {
            // match_result: team0 win = 2, team1 win = 3
            var won = (m.PlayerTeam == 0 && m.MatchResult == 2) ||
                      (m.PlayerTeam == 1 && m.MatchResult == 3);

            result.Add(new MatchSummaryDto
            {
                MatchId = m.MatchId,
                HeroId = m.HeroId,
                HeroName = await _heroService.GetHeroNameAsync(m.HeroId),
                HeroLevel = m.HeroLevel,
                StartTime = DateTimeOffset.FromUnixTimeSeconds(m.StartTime).UtcDateTime,
                DurationSeconds = m.MatchDurationS,
                Kills = m.PlayerKills,
                Deaths = m.PlayerDeaths,
                Assists = m.PlayerAssists,
                NetWorth = m.NetWorth,
                LastHits = m.LastHits,
                Denies = m.Denies,
                PlayerTeam = m.PlayerTeam,
                MatchResult = m.MatchResult,
                Won = won,
            });
        }

        return result;
    }

    public async Task<List<RecentMatchDto>> GetRecentMatchesAsync()
    {
        var matches = await _api.GetRecentlyFetchedMatchesAsync();

        return matches
            .OrderByDescending(m => m.StartTime)
            .Select(m => new RecentMatchDto
            {
                MatchId = m.MatchId,
                StartTime = DateTimeOffset.FromUnixTimeSeconds(m.StartTime).UtcDateTime,
                DurationSeconds = m.DurationS,
                MatchMode = m.MatchMode,
                AverageBadgeTeam0 = m.AverageBadgeTeam0,
                AverageBadgeTeam1 = m.AverageBadgeTeam1,
            })
            .ToList();
    }
}
