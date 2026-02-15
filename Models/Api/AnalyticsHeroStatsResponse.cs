using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class AnalyticsHeroStatsResponse
{
    [JsonPropertyName("hero_id")]
    public int HeroId { get; set; }

    [JsonPropertyName("bucket")]
    public int Bucket { get; set; }

    [JsonPropertyName("wins")]
    public long Wins { get; set; }

    [JsonPropertyName("losses")]
    public long Losses { get; set; }

    [JsonPropertyName("matches")]
    public long Matches { get; set; }

    [JsonPropertyName("matches_per_bucket")]
    public long MatchesPerBucket { get; set; }

    [JsonPropertyName("players")]
    public long Players { get; set; }

    [JsonPropertyName("total_kills")]
    public long TotalKills { get; set; }

    [JsonPropertyName("total_deaths")]
    public long TotalDeaths { get; set; }

    [JsonPropertyName("total_assists")]
    public long TotalAssists { get; set; }

    [JsonPropertyName("total_net_worth")]
    public long TotalNetWorth { get; set; }

    [JsonPropertyName("total_last_hits")]
    public long TotalLastHits { get; set; }

    [JsonPropertyName("total_denies")]
    public long TotalDenies { get; set; }

    [JsonPropertyName("total_player_damage")]
    public long TotalPlayerDamage { get; set; }

    [JsonPropertyName("total_player_damage_taken")]
    public long TotalPlayerDamageTaken { get; set; }

    [JsonPropertyName("total_boss_damage")]
    public long TotalBossDamage { get; set; }

    [JsonPropertyName("total_creep_damage")]
    public long TotalCreepDamage { get; set; }

    [JsonPropertyName("total_neutral_damage")]
    public long TotalNeutralDamage { get; set; }

    [JsonPropertyName("total_max_health")]
    public long TotalMaxHealth { get; set; }

    [JsonPropertyName("total_shots_hit")]
    public long TotalShotsHit { get; set; }

    [JsonPropertyName("total_shots_missed")]
    public long TotalShotsMissed { get; set; }
}
