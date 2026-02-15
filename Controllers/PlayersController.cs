using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hiddenking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerService _playerService;
    private readonly IMatchService _matchService;

    public PlayersController(IPlayerService playerService, IMatchService matchService)
    {
        _playerService = playerService;
        _matchService = matchService;
    }

    [HttpGet("{accountId:long}/profile")]
    [ProducesResponseType<PlayerProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlayerProfileDto>> GetPlayerProfile(long accountId)
    {
        var profile = await _playerService.GetPlayerProfileAsync(accountId);

        if (profile is null)
            return NotFound(new { error = "Player not found", accountId });

        return Ok(profile);
    }

    [HttpGet("{accountId:long}/heroes")]
    [ProducesResponseType<List<PlayerHeroStatsDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PlayerHeroStatsDto>>> GetPlayerHeroStats(long accountId)
    {
        var stats = await _playerService.GetPlayerHeroStatsAsync(accountId);
        return Ok(stats);
    }

    [HttpGet("{accountId:long}/matches")]
    [ProducesResponseType<List<MatchSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MatchSummaryDto>>> GetPlayerMatchHistory(long accountId)
    {
        var matches = await _matchService.GetPlayerMatchHistoryAsync(accountId);
        return Ok(matches);
    }
}
