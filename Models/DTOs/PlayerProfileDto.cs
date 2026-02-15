namespace hiddenking.Models.DTOs;

public class PlayerProfileDto
{
    public int AccountId { get; set; }
    public string Name { get; set; } = "";
    public string AvatarUrl { get; set; } = "";
    public string ProfileUrl { get; set; } = "";
    public string? CountryCode { get; set; }
    public int TotalMatches { get; set; }
    public int TotalWins { get; set; }
    public double WinRate { get; set; }
    public long TotalKills { get; set; }
    public long TotalDeaths { get; set; }
    public long TotalAssists { get; set; }
    public List<PlayerTopHeroDto> TopHeroes { get; set; } = [];
}

public class PlayerTopHeroDto
{
    public int HeroId { get; set; }
    public string HeroName { get; set; } = "";
    public long MatchesPlayed { get; set; }
    public double WinRate { get; set; }
}
