using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class PlayerMatchHistoryResponse
{
    [JsonPropertyName("account_id")]
    public int AccountId { get; set; }

    [JsonPropertyName("match_id")]
    public long MatchId { get; set; }

    [JsonPropertyName("hero_id")]
    public int HeroId { get; set; }

    [JsonPropertyName("hero_level")]
    public int HeroLevel { get; set; }

    [JsonPropertyName("start_time")]
    public int StartTime { get; set; }

    [JsonPropertyName("game_mode")]
    public int GameMode { get; set; }

    [JsonPropertyName("match_mode")]
    public int MatchMode { get; set; }

    [JsonPropertyName("player_team")]
    public int PlayerTeam { get; set; }

    [JsonPropertyName("player_kills")]
    public int PlayerKills { get; set; }

    [JsonPropertyName("player_deaths")]
    public int PlayerDeaths { get; set; }

    [JsonPropertyName("player_assists")]
    public int PlayerAssists { get; set; }

    [JsonPropertyName("denies")]
    public int Denies { get; set; }

    [JsonPropertyName("net_worth")]
    public int NetWorth { get; set; }

    [JsonPropertyName("last_hits")]
    public int LastHits { get; set; }

    [JsonPropertyName("match_duration_s")]
    public int MatchDurationS { get; set; }

    [JsonPropertyName("match_result")]
    public int MatchResult { get; set; }

    [JsonPropertyName("objectives_mask_team0")]
    public int ObjectivesMaskTeam0 { get; set; }

    [JsonPropertyName("objectives_mask_team1")]
    public int ObjectivesMaskTeam1 { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("abandoned_time_s")]
    public int? AbandonedTimeS { get; set; }

    [JsonPropertyName("team_abandoned")]
    public bool? TeamAbandoned { get; set; }
}
