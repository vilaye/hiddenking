using hiddenking.Models.DTOs;

namespace hiddenking.Services.Interfaces;

public interface IPlayerService
{
    Task<PlayerProfileDto?> GetPlayerProfileAsync(long accountId);
    Task<List<PlayerHeroStatsDto>> GetPlayerHeroStatsAsync(long accountId);
}
