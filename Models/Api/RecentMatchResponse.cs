using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class RecentMatchResponse
{
    [JsonPropertyName("match_id")]
    public long MatchId { get; set; }

    [JsonPropertyName("start_time")]
    public int StartTime { get; set; }

    [JsonPropertyName("duration_s")]
    public int DurationS { get; set; }

    [JsonPropertyName("match_mode")]
    public int MatchMode { get; set; }

    [JsonPropertyName("average_badge_team0")]
    public int? AverageBadgeTeam0 { get; set; }

    [JsonPropertyName("average_badge_team1")]
    public int? AverageBadgeTeam1 { get; set; }
}
