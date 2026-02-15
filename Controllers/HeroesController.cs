using hiddenking.Models.DTOs;
using hiddenking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hiddenking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HeroesController : ControllerBase
{
    private readonly IHeroService _heroService;

    public HeroesController(IHeroService heroService)
    {
        _heroService = heroService;
    }

    [HttpGet]
    [ProducesResponseType<List<HeroDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HeroDto>>> GetAllHeroes()
    {
        var heroes = await _heroService.GetAllHeroesAsync();
        return Ok(heroes);
    }

    [HttpGet("{heroId:int}")]
    [ProducesResponseType<HeroDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HeroDto>> GetHeroById(int heroId)
    {
        var hero = await _heroService.GetHeroByIdAsync(heroId);

        if (hero is null)
            return NotFound(new { error = "Hero not found", heroId });

        return Ok(hero);
    }

    [HttpGet("stats")]
    [ProducesResponseType<List<HeroStatsDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HeroStatsDto>>> GetHeroStats()
    {
        var stats = await _heroService.GetHeroStatsAsync();
        return Ok(stats);
    }
}
