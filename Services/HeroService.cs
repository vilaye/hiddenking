using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;

namespace hiddenking.Services;

public class HeroService : IHeroService
{
    private readonly IDeadlockApiService _api;

    public HeroService(IDeadlockApiService api)
    {
        _api = api;
    }

    public async Task<List<HeroDto>> GetAllHeroesAsync()
    {
        var heroes = await _api.GetAllHeroesAsync();

        return heroes
            .Where(h => h.PlayerSelectable && !h.Disabled)
            .Select(MapToDto)
            .OrderBy(h => h.Name)
            .ToList();
    }

    public async Task<HeroDto?> GetHeroByIdAsync(int heroId)
    {
        var hero = await _api.GetHeroByIdAsync(heroId);
        return hero is null ? null : MapToDto(hero);
    }

    public async Task<List<HeroStatsDto>> GetHeroStatsAsync()
    {
        var analyticsTask = _api.GetHeroAnalyticsAsync();
        var heroesTask = _api.GetAllHeroesAsync();

        await Task.WhenAll(analyticsTask, heroesTask);

        var analytics = await analyticsTask;
        var heroes = await heroesTask;
        var heroLookup = heroes.ToDictionary(h => h.Id, h => h);

        var grouped = analytics
            .GroupBy(a => a.HeroId)
            .Select(g =>
            {
                var totalMatches = g.Sum(a => a.Matches);
                var totalWins = g.Sum(a => a.Wins);
                var totalKills = g.Sum(a => a.TotalKills);
                var totalDeaths = g.Sum(a => a.TotalDeaths);
                var totalAssists = g.Sum(a => a.TotalAssists);

                heroLookup.TryGetValue(g.Key, out var hero);

                return new HeroStatsDto
                {
                    HeroId = g.Key,
                    HeroName = hero?.Name ?? $"Hero {g.Key}",
                    ImageUrl = hero?.Images?.IconImageSmallWebp,
                    TotalMatches = totalMatches,
                    WinRate = totalMatches > 0 ? Math.Round((double)totalWins / totalMatches * 100, 1) : 0,
                    AvgKills = totalMatches > 0 ? Math.Round((double)totalKills / totalMatches, 1) : 0,
                    AvgDeaths = totalMatches > 0 ? Math.Round((double)totalDeaths / totalMatches, 1) : 0,
                    AvgAssists = totalMatches > 0 ? Math.Round((double)totalAssists / totalMatches, 1) : 0,
                };
            })
            .OrderByDescending(s => s.TotalMatches)
            .ToList();

        return grouped;
    }

    public async Task<string> GetHeroNameAsync(int heroId)
    {
        var heroes = await _api.GetAllHeroesAsync();
        return heroes.FirstOrDefault(h => h.Id == heroId)?.Name ?? $"Hero {heroId}";
    }

    private static HeroDto MapToDto(Models.Api.HeroResponse hero)
    {
        return new HeroDto
        {
            Id = hero.Id,
            Name = hero.Name,
            ClassName = hero.ClassName,
            HeroType = hero.HeroType,
            Complexity = hero.Complexity,
            Role = hero.Description?.Role,
            Playstyle = hero.Description?.Playstyle,
            Lore = hero.Description?.Lore,
            ImageUrl = hero.Images?.IconHeroCardWebp,
            SmallImageUrl = hero.Images?.IconImageSmallWebp,
        };
    }
}
