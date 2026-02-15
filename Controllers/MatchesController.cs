using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hiddenking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly IMatchService _matchService;

    public MatchesController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet("recent")]
    [ProducesResponseType<List<RecentMatchDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RecentMatchDto>>> GetRecentMatches()
    {
        var matches = await _matchService.GetRecentMatchesAsync();
        return Ok(matches);
    }
}
