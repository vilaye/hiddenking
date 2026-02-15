namespace hiddenking.Utilities;

public static class CacheKeys
{
    public static string PlayerProfile(long accountId) => $"player:{accountId}";
    public static string PlayerHeroStats(long accountId) => $"player:herostats:{accountId}";
    public static string PlayerMatchHistory(long accountId) => $"player:matches:{accountId}";
    public static string Match(long matchId) => $"match:{matchId}";
    public const string AllHeroes = "heroes:all";
    public static string Hero(int heroId) => $"hero:{heroId}";
    public const string HeroAnalytics = "analytics:heroes";
    public const string RecentMatches = "matches:recent";
}
