using hiddenking.Models.DTOs;

namespace hiddenking.Services.Interfaces;

public interface IMatchService
{
    Task<List<MatchSummaryDto>> GetPlayerMatchHistoryAsync(long accountId);
    Task<List<RecentMatchDto>> GetRecentMatchesAsync();
}
