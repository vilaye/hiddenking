namespace hiddenking.Models.DTOs;

public class HeroDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string? HeroType { get; set; }
    public int Complexity { get; set; }
    public string? Role { get; set; }
    public string? Playstyle { get; set; }
    public string? Lore { get; set; }
    public string? ImageUrl { get; set; }
    public string? SmallImageUrl { get; set; }
}

public class HeroStatsDto
{
    public int HeroId { get; set; }
    public string HeroName { get; set; } = "";
    public string? ImageUrl { get; set; }
    public long TotalMatches { get; set; }
    public double WinRate { get; set; }
    public double AvgKills { get; set; }
    public double AvgDeaths { get; set; }
    public double AvgAssists { get; set; }
}
