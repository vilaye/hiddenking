namespace hiddenking.Models.DTOs;

public class PlayerHeroStatsDto
{
    public int HeroId { get; set; }
    public string HeroName { get; set; } = "";
    public long MatchesPlayed { get; set; }
    public long Wins { get; set; }
    public double WinRate { get; set; }
    public long Kills { get; set; }
    public long Deaths { get; set; }
    public long Assists { get; set; }
    public double KillsPerMin { get; set; }
    public double DeathsPerMin { get; set; }
    public double AssistsPerMin { get; set; }
    public double DamagePerMin { get; set; }
    public double NetworthPerMin { get; set; }
    public double Accuracy { get; set; }
    public double AvgEndingLevel { get; set; }
}
