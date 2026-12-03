using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OI.Glue.Notifications;
using OI.Glue.Services;
using OI.Integration.Notifications;
using OI.Integration.Products;

namespace OI.Integration;

public static class IntegrationDi
{
    public const string AUTH_CLIENT = "oi-auth";
    public const string HUB_CLIENT = "oi-hub";

    /// <summary>
    /// Registers INotificationPublisher. Needs these settings:
    ///   Auth:Authority            e.g. https://localhost:7300
    ///   Hub:BaseUrl               e.g. https://localhost:7400
    ///   Integration:ClientId      this application's id, as listed in OI.Auth's ServiceClients
    ///   Integration:ClientSecret  keep in user-secrets / environment, never in git
    /// </summary>
    public static IServiceCollection AddNotificationPublisher(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddServiceTokens(configuration);

        string hub = configuration["Hub:BaseUrl"] ?? throw new InvalidOperationException("Hub:BaseUrl is not configured.");
        services.AddHttpClient(HUB_CLIENT, c => c.BaseAddress = new Uri(hub.TrimEnd('/') + "/"));

        services.AddSingleton<INotificationPublisher, HubNotificationPublisher>();
        return services;
    }

    /// <summary>
    /// Registers IProductService, which calls ProductManager.Service with this application's service token.
    /// Needs the same Auth and Integration settings as <see cref="AddNotificationPublisher"/>, plus:
    ///   ProductManager:BaseUrl    e.g. https://localhost:7253
    /// </summary>
    public static IServiceCollection AddProductManagerClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddServiceTokens(configuration);

        string baseUrl = configuration["ProductManager:BaseUrl"] ?? throw new InvalidOperationException("ProductManager:BaseUrl is not configured.");

        services.AddTransient<ServiceTokenHandler>();
        IHttpClientBuilder clientBuilder = services.AddHttpClient<IProductService, ProductManagerClient>(c => c.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"));
        //the order matters: resilience first, then the service token handler, so the token is refreshed if a retry is needed and the token expires during the retry delay
        clientBuilder.AddStandardResilienceHandler();
        clientBuilder .AddHttpMessageHandler<ServiceTokenHandler>();
        return services;
    }

    /// <summary>
    /// What every application that calls another OI application needs: the settings, a client for OI.Auth, and the
    /// shared (singleton, so the token is cached for the whole application) provider of this application's service token.
    /// Safe to call more than once; the later calls change nothing.
    /// </summary>
    private static IServiceCollection AddServiceTokens(this IServiceCollection services, IConfiguration configuration)
    {
        string authority = configuration["Auth:Authority"] ?? throw new InvalidOperationException("Auth:Authority is not configured.");

        services.Configure<IntegrationOptions>(configuration.GetSection("Integration"));
        services.AddHttpClient(AUTH_CLIENT, c => c.BaseAddress = new Uri(authority.TrimEnd('/') + "/"));

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<ServiceTokenProvider>();
        return services;
    }
}
