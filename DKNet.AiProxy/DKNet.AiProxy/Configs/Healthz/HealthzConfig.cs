using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DKNet.AiProxy.Configs.Healthz;

[ExcludeFromCodeCoverage]
internal static class HealthzConfig
{
    #region Fields

    private static bool _configAdded;

    #endregion

    #region Methods

    public static IServiceCollection AddHealthzConfig(this IServiceCollection services)
    {
        services.AddHealthChecks()
            //.AddDbContextCheck<AppDbContext>()
            .AddCheck<HealthCheckHandler>(SharedKeys.ApiName);
        _configAdded = true;
        return services;
    }

    /// <param name="endpoints"></param>
    extension(WebApplication endpoints)
    {
        private WebApplication MapHealthCheck(string pattern = "/")
        {
            endpoints.MapGet(pattern, async (HealthCheckService healthCheck) =>
                {
                    var report = await healthCheck.CheckHealthAsync().ConfigureAwait(false);
                    if (report.Status == HealthStatus.Healthy) return Results.Ok(report);

                    var failures = report.Entries
                        .Select(e => e.Value.Description)
                        .ToArray();

                    var details = new ProblemDetails
                    {
                        Status = 503,
                        Title = "HealthCheck Failed",
                        Type = "healthChecks",
                        Detail = string.Join(Environment.NewLine, failures)
                    };

                    return Results.Problem(details);
                })
                .AllowAnonymous()
                .Produces<HealthReport>()
                .ProducesProblem(503)
                .WithDescription("Checks the health status of the API");
            return endpoints;
        }

        /// <summary>
        ///     The health check endpoint will be "/healthz"
        /// </summary>
        /// <returns></returns>
        public WebApplication UseHealthzConfig()
        {
            if (!_configAdded) return endpoints;

            // var options = new HealthCheckOptions
            // {
            //     AllowCachingResponses = false,
            //     Predicate = _ => true,
            //     ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            // };
            endpoints.MapHealthCheck("/healthz");
            Console.WriteLine("Healthz enabled.");

            return endpoints;
        }
    }

    #endregion
}