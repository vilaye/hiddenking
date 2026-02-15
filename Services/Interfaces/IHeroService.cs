using hiddenking.Models.DTOs;

namespace hiddenking.Services.Interfaces;

public interface IHeroService
{
    Task<List<HeroDto>> GetAllHeroesAsync();
    Task<HeroDto?> GetHeroByIdAsync(int heroId);
    Task<List<HeroStatsDto>> GetHeroStatsAsync();
    Task<string> GetHeroNameAsync(int heroId);
}
