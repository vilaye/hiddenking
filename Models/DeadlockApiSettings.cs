namespace hiddenking.Models;

public class DeadlockApiSettings
{
    public string MainApiBaseUrl { get; set; } = "https://api.deadlock-api.com";
    public string AssetsApiBaseUrl { get; set; } = "https://assets.deadlock-api.com";
    public int TimeoutSeconds { get; set; } = 30;
    public int MaxRetries { get; set; } = 3;
}

public class CachingSettings
{
    public int PlayerDataMinutes { get; set; } = 10;
    public int HeroDataMinutes { get; set; } = 60;
    public int MatchDataMinutes { get; set; } = 15;
    public int AnalyticsMinutes { get; set; } = 60;
}
