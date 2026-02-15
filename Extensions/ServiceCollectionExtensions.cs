using hiddenking.Models;
using hiddenking.Services;
using hiddenking.Services.Interfaces;
using Polly;
using Polly.Extensions.Http;

namespace hiddenking.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDeadlockApiClients(
        this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("DeadlockApi").Get<DeadlockApiSettings>()
                       ?? new DeadlockApiSettings();

        services.Configure<DeadlockApiSettings>(configuration.GetSection("DeadlockApi"));
        services.Configure<CachingSettings>(configuration.GetSection("Caching"));

        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(settings.MaxRetries, attempt =>
                TimeSpan.FromSeconds(Math.Pow(2, attempt)));

        services.AddHttpClient("DeadlockMainApi", client =>
        {
            client.BaseAddress = new Uri(settings.MainApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        }).AddPolicyHandler(retryPolicy);

        services.AddHttpClient("DeadlockAssetsApi", client =>
        {
            client.BaseAddress = new Uri(settings.AssetsApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        }).AddPolicyHandler(retryPolicy);

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDeadlockApiService, DeadlockApiService>();
        services.AddScoped<IHeroService, HeroService>();
        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<IMatchService, MatchService>();

        return services;
    }
}
