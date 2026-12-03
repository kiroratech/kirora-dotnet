using Kirora;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers <see cref="KiroraClient"/> with dependency injection.</summary>
public static class KiroraServiceCollectionExtensions
{
    private const string HttpClientName = "Kirora";

    /// <summary>
    /// Registers a singleton <see cref="KiroraClient"/> configured from the <c>KIRORA_API_KEY</c> and
    /// optional <c>KIRORA_BASE_URL</c> environment variables. Configuration is validated when the host starts.
    /// </summary>
    /// <returns>The SDK's <see cref="IHttpClientBuilder"/>, for adding your own message handlers.</returns>
    public static IHttpClientBuilder AddKirora(this IServiceCollection services) => services.AddKirora(static _ => { });

    /// <summary>
    /// Registers a singleton <see cref="KiroraClient"/>, configured by <paramref name="configure"/> and validated when the host starts.
    /// Inject <see cref="KiroraClient"/> into endpoints, controllers and hosted services.
    /// </summary>
    /// <remarks>
    /// Connections come from <see cref="IHttpClientFactory"/> with redirects and cookies disabled and pooled connections
    /// recycled every five minutes. Factory logging is removed because request URLs can contain contact identifiers.
    /// Because the client is a singleton, message handlers you add to the returned builder are created once and live
    /// as long as the client; don't capture scoped services or configuration snapshots in them.
    /// </remarks>
    /// <returns>The SDK's <see cref="IHttpClientBuilder"/>, for adding your own message handlers.</returns>
    public static IHttpClientBuilder AddKirora(this IServiceCollection services, Action<KiroraOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        services.AddOptions<KiroraOptions>().Configure(configure).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<KiroraOptions>, KiroraOptionsValidator>());
        var builder = services.AddHttpClient(HttpClientName, http => http.Timeout = Timeout.InfiniteTimeSpan)
            .RemoveAllLoggers()
            .RedactLoggedHeaders(_ => true)
            .ConfigurePrimaryHttpMessageHandler(KiroraClient.CreateHandler)
            // The singleton client keeps its HttpClient; the handler's pooled connection lifetime handles DNS changes.
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        services.TryAddSingleton(provider => new KiroraClient(
            provider.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName),
            provider.GetRequiredService<IOptions<KiroraOptions>>().Value));
        return builder;
    }

    private sealed class KiroraOptionsValidator : IValidateOptions<KiroraOptions>
    {
        public ValidateOptionsResult Validate(string? name, KiroraOptions options)
        {
            try
            {
                options.Snapshot();
                return ValidateOptionsResult.Success;
            }
            catch (ArgumentException error)
            {
                // Messages name the invalid setting; they never include the key's value.
                return ValidateOptionsResult.Fail("Kirora configuration is invalid: " + error.Message);
            }
        }
    }
}
