using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DKNet.AiProxy.Configs.Healthz;

[ExcludeFromCodeCoverage]
internal sealed class HealthCheckHandler(ILogger<HealthCheckHandler> logger) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Perform basic health check - this is a template implementation
        var healthCheckResultHealthy = true;

        if (healthCheckResultHealthy)
        {
            const string goodms = $"{SharedKeys.ApiName} Services is in GOOD health";
            logger.LogInformation(goodms);

            return Task.FromResult(
                HealthCheckResult.Healthy(goodms));
        }

        const string ms = $"{SharedKeys.ApiName} Services is in BAD health";
        logger.LogInformation(ms);

        return Task.FromResult(
            HealthCheckResult.Unhealthy(ms));
    }
}