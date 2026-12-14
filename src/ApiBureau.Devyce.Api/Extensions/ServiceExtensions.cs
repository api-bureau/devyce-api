using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;

namespace ApiBureau.Devyce.Api.Extensions;

/// <summary>
/// Dependency injection helpers for registering the Devyce API client.
/// </summary>
public static class ServiceExtensions
{
    private static readonly TimeSpan _attemptTimeout = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan _totalTimeout = TimeSpan.FromSeconds(90);

    /// <summary>
    /// Registers Devyce client services and binds <see cref="DevyceSettings"/> from configuration.
    /// </summary>
    /// <param name="services">The target service collection.</param>
    /// <param name="configuration">Application configuration used to bind settings.</param>
    /// <returns>The original service collection for chaining.</returns>
    public static IServiceCollection AddDevyce(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<DevyceSettings>()
            .Bind(configuration.GetSection(nameof(DevyceSettings)))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddHttpClient<DevyceHttpClient>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<DevyceSettings>>().Value;
                client.BaseAddress = new Uri(settings.BaseUrl);
                //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("X-API-Key", Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{settings.ApiKey}:")));
                client.DefaultRequestHeaders.Add("X-API-Key", settings.ApiKey);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ApiBureau.Devyce.Api/1.0");
            })
            // Total timeout, retry, circuit breaker and per-attempt timeout, in that order. An attempt that times out
            // or fails with a transient error (5xx, 408, 429, network) is retried up to three times; every request
            // is a GET, so retrying is safe. All attempts and delays together stay under the total timeout, which is
            // below HttpClient's default 100 seconds.
            .AddStandardResilienceHandler(options =>
            {
                options.AttemptTimeout.Timeout = _attemptTimeout;
                options.TotalRequestTimeout.Timeout = _totalTimeout;
                options.Retry.MaxRetryAttempts = 3;
                options.Retry.Delay = TimeSpan.FromMilliseconds(500);
                options.Retry.BackoffType = DelayBackoffType.Exponential;
                options.Retry.UseJitter = true;

                // Must be at least twice the attempt timeout
                options.CircuitBreaker.SamplingDuration = _attemptTimeout * 2;
            });

        services.AddSingleton<IDevyceClient, DevyceClient>();

        return services;
    }
}