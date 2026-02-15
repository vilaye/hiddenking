namespace hiddenking.Models.DTOs;

public class MatchSummaryDto
{
    public long MatchId { get; set; }
    public int HeroId { get; set; }
    public string HeroName { get; set; } = "";
    public int HeroLevel { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationSeconds { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public int NetWorth { get; set; }
    public int LastHits { get; set; }
    public int Denies { get; set; }
    public int PlayerTeam { get; set; }
    public int MatchResult { get; set; }
    public bool Won { get; set; }
}

public class RecentMatchDto
{
    public long MatchId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationSeconds { get; set; }
    public int MatchMode { get; set; }
    public int? AverageBadgeTeam0 { get; set; }
    public int? AverageBadgeTeam1 { get; set; }
}
