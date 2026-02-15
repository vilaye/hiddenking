using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class SteamProfileResponse
{
    [JsonPropertyName("account_id")]
    public int AccountId { get; set; }

    [JsonPropertyName("personaname")]
    public string PersonaName { get; set; } = "";

    [JsonPropertyName("profileurl")]
    public string ProfileUrl { get; set; } = "";

    [JsonPropertyName("avatar")]
    public string Avatar { get; set; } = "";

    [JsonPropertyName("avatarmedium")]
    public string AvatarMedium { get; set; } = "";

    [JsonPropertyName("avatarfull")]
    public string AvatarFull { get; set; } = "";

    [JsonPropertyName("countrycode")]
    public string? CountryCode { get; set; }

    [JsonPropertyName("realname")]
    public string? RealName { get; set; }

    [JsonPropertyName("last_updated")]
    public DateTime LastUpdated { get; set; }
}
