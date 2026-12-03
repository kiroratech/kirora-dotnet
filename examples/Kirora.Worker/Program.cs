using Kirora;
using Kirora.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Reads Kirora:ApiKey from configuration (appsettings, user secrets or Kirora__ApiKey), else KIRORA_API_KEY.
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddKirora(options =>
{
    if (builder.Configuration["Kirora:ApiKey"] is { } apiKey) options.ApiKey = apiKey;
});
builder.Services.AddHostedService<KiroraPoller>();
await builder.Build().RunAsync();

// KiroraClient is a singleton, so hosted services can inject it directly.
internal sealed class KiroraPoller(KiroraClient kirora, ILogger<KiroraPoller> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            try
            {
                await kirora.Reports.GetOverviewAsync(cancellationToken: stoppingToken);
                logger.LogInformation("Kirora overview request succeeded.");
            }
            catch (KiroraApiException error)
            {
                logger.LogWarning("Kirora API status {Status}, code {Code}, request {RequestId}.", (int)error.StatusCode, error.Code, error.RequestId);
            }
            catch (KiroraTransportException)
            {
                logger.LogWarning("Kirora was unreachable; retrying on the next tick.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
