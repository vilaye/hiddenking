using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class PlayerHeroStatsResponse
{
    [JsonPropertyName("account_id")]
    public int AccountId { get; set; }

    [JsonPropertyName("hero_id")]
    public int HeroId { get; set; }

    [JsonPropertyName("matches_played")]
    public long MatchesPlayed { get; set; }

    [JsonPropertyName("last_played")]
    public int LastPlayed { get; set; }

    [JsonPropertyName("time_played")]
    public long TimePlayed { get; set; }

    [JsonPropertyName("wins")]
    public long Wins { get; set; }

    [JsonPropertyName("ending_level")]
    public double EndingLevel { get; set; }

    [JsonPropertyName("kills")]
    public long Kills { get; set; }

    [JsonPropertyName("deaths")]
    public long Deaths { get; set; }

    [JsonPropertyName("assists")]
    public long Assists { get; set; }

    [JsonPropertyName("denies_per_match")]
    public double DeniesPerMatch { get; set; }

    [JsonPropertyName("kills_per_min")]
    public double KillsPerMin { get; set; }

    [JsonPropertyName("deaths_per_min")]
    public double DeathsPerMin { get; set; }

    [JsonPropertyName("assists_per_min")]
    public double AssistsPerMin { get; set; }

    [JsonPropertyName("denies_per_min")]
    public double DeniesPerMin { get; set; }

    [JsonPropertyName("networth_per_min")]
    public double NetworthPerMin { get; set; }

    [JsonPropertyName("last_hits_per_min")]
    public double LastHitsPerMin { get; set; }

    [JsonPropertyName("damage_per_min")]
    public double DamagePerMin { get; set; }

    [JsonPropertyName("damage_per_soul")]
    public double DamagePerSoul { get; set; }

    [JsonPropertyName("damage_taken_per_min")]
    public double DamageTakenPerMin { get; set; }

    [JsonPropertyName("damage_taken_per_soul")]
    public double DamageTakenPerSoul { get; set; }

    [JsonPropertyName("creeps_per_min")]
    public double CreepsPerMin { get; set; }

    [JsonPropertyName("obj_damage_per_min")]
    public double ObjDamagePerMin { get; set; }

    [JsonPropertyName("obj_damage_per_soul")]
    public double ObjDamagePerSoul { get; set; }

    [JsonPropertyName("accuracy")]
    public double Accuracy { get; set; }

    [JsonPropertyName("crit_shot_rate")]
    public double CritShotRate { get; set; }

    [JsonPropertyName("matches")]
    public List<long> Matches { get; set; } = [];
}
