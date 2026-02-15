using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;

namespace hiddenking.Services;

public class PlayerService : IPlayerService
{
    private readonly IDeadlockApiService _api;
    private readonly IHeroService _heroService;

    public PlayerService(IDeadlockApiService api, IHeroService heroService)
    {
        _api = api;
        _heroService = heroService;
    }

    public async Task<PlayerProfileDto?> GetPlayerProfileAsync(long accountId)
    {
        var profileTask = _api.GetSteamProfileAsync(accountId);
        var heroStatsTask = _api.GetPlayerHeroStatsAsync(accountId);

        await Task.WhenAll(profileTask, heroStatsTask);

        var profile = await profileTask;
        var heroStats = await heroStatsTask;

        if (profile is null && heroStats.Count == 0)
            return null;

        var totalMatches = (int)heroStats.Sum(h => h.MatchesPlayed);
        var totalWins = (int)heroStats.Sum(h => h.Wins);

        var topHeroes = new List<PlayerTopHeroDto>();
        foreach (var h in heroStats.OrderByDescending(h => h.MatchesPlayed).Take(3))
        {
            topHeroes.Add(new PlayerTopHeroDto
            {
                HeroId = h.HeroId,
                HeroName = await _heroService.GetHeroNameAsync(h.HeroId),
                MatchesPlayed = h.MatchesPlayed,
                WinRate = h.MatchesPlayed > 0
                    ? Math.Round((double)h.Wins / h.MatchesPlayed * 100, 1)
                    : 0
            });
        }

        return new PlayerProfileDto
        {
            AccountId = profile?.AccountId ?? (int)accountId,
            Name = profile?.PersonaName ?? "Unknown",
            AvatarUrl = profile?.AvatarFull ?? "",
            ProfileUrl = profile?.ProfileUrl ?? "",
            CountryCode = profile?.CountryCode,
            TotalMatches = totalMatches,
            TotalWins = totalWins,
            WinRate = totalMatches > 0 ? Math.Round((double)totalWins / totalMatches * 100, 1) : 0,
            TotalKills = heroStats.Sum(h => h.Kills),
            TotalDeaths = heroStats.Sum(h => h.Deaths),
            TotalAssists = heroStats.Sum(h => h.Assists),
            TopHeroes = topHeroes,
        };
    }

    public async Task<List<PlayerHeroStatsDto>> GetPlayerHeroStatsAsync(long accountId)
    {
        var heroStats = await _api.GetPlayerHeroStatsAsync(accountId);

        var result = new List<PlayerHeroStatsDto>();
        foreach (var h in heroStats.OrderByDescending(h => h.MatchesPlayed))
        {
            result.Add(new PlayerHeroStatsDto
            {
                HeroId = h.HeroId,
                HeroName = await _heroService.GetHeroNameAsync(h.HeroId),
                MatchesPlayed = h.MatchesPlayed,
                Wins = h.Wins,
                WinRate = h.MatchesPlayed > 0
                    ? Math.Round((double)h.Wins / h.MatchesPlayed * 100, 1)
                    : 0,
                Kills = h.Kills,
                Deaths = h.Deaths,
                Assists = h.Assists,
                KillsPerMin = Math.Round(h.KillsPerMin, 2),
                DeathsPerMin = Math.Round(h.DeathsPerMin, 2),
                AssistsPerMin = Math.Round(h.AssistsPerMin, 2),
                DamagePerMin = Math.Round(h.DamagePerMin, 1),
                NetworthPerMin = Math.Round(h.NetworthPerMin, 1),
                Accuracy = Math.Round(h.Accuracy * 100, 1),
                AvgEndingLevel = Math.Round(h.EndingLevel, 1),
            });
        }

        return result;
    }
}
