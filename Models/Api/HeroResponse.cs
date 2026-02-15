using System.Text.Json.Serialization;

namespace hiddenking.Models.Api;

public class HeroResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("class_name")]
    public string ClassName { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("description")]
    public HeroDescription? Description { get; set; }

    [JsonPropertyName("player_selectable")]
    public bool PlayerSelectable { get; set; }

    [JsonPropertyName("disabled")]
    public bool Disabled { get; set; }

    [JsonPropertyName("in_development")]
    public bool InDevelopment { get; set; }

    [JsonPropertyName("hero_type")]
    public string? HeroType { get; set; }

    [JsonPropertyName("complexity")]
    public int Complexity { get; set; }

    [JsonPropertyName("images")]
    public HeroImages? Images { get; set; }

    [JsonPropertyName("items")]
    public HeroAbilities? Items { get; set; }

    [JsonPropertyName("starting_stats")]
    public Dictionary<string, HeroStatValue>? StartingStats { get; set; }
}

public class HeroDescription
{
    [JsonPropertyName("lore")]
    public string? Lore { get; set; }

    [JsonPropertyName("role")]
    public string? Role { get; set; }

    [JsonPropertyName("playstyle")]
    public string? Playstyle { get; set; }
}

public class HeroImages
{
    [JsonPropertyName("icon_hero_card")]
    public string? IconHeroCard { get; set; }

    [JsonPropertyName("icon_hero_card_webp")]
    public string? IconHeroCardWebp { get; set; }

    [JsonPropertyName("icon_image_small")]
    public string? IconImageSmall { get; set; }

    [JsonPropertyName("icon_image_small_webp")]
    public string? IconImageSmallWebp { get; set; }

    [JsonPropertyName("minimap_image")]
    public string? MinimapImage { get; set; }

    [JsonPropertyName("top_bar_vertical_image")]
    public string? TopBarVerticalImage { get; set; }
}

public class HeroAbilities
{
    [JsonPropertyName("signature_1")]
    public string? Signature1 { get; set; }

    [JsonPropertyName("signature_2")]
    public string? Signature2 { get; set; }

    [JsonPropertyName("signature_3")]
    public string? Signature3 { get; set; }

    [JsonPropertyName("signature_4")]
    public string? Signature4 { get; set; }
}

public class HeroStatValue
{
    [JsonPropertyName("value")]
    public double Value { get; set; }

    [JsonPropertyName("display_stat_name")]
    public string? DisplayStatName { get; set; }
}
