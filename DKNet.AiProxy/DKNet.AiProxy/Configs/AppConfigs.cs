using DKNet.AiProxy.Configs.Healthz;
using DKNet.AiProxy.Configs.Redis;
using DKNet.AiProxy.Configs.Swagger;
using OwaspHeaders.Core.Extensions;
using OwaspHeaders.Core.Models;

namespace DKNet.AiProxy.Configs;

[ExcludeFromCodeCoverage]
internal static class AppConfigs
{
    #region Methods

    public static IServiceCollection AddAppConfig(this IServiceCollection services, IConfiguration configuration)
    {
        // if (features.EnableAntiforgery)
        //     services.AddAntiforgeryConfig();
        //
        // if (features.RequireAuthorization)
        //     services.AddAuthConfig(configuration);
        //
        // if (features.EnableSwagger)
        //     services.AddOpenApiDoc(features);
        //
        // if (features.EnableHttps)
        //     services.AddHttpsConfig();
        //
        // if (features.EnableJobServer)
        //     services.AddJobServerConfig(configuration);
        //
        // if (features.EnableSignalR)
        //     services.AddSignalRConfig(configuration);
        //
        // if (features.EnableRateLimit)
        //     services.AddRateLimitConfig(configuration);
        //
        //
        // services.AddHttpContextAccessor()
        //     .AddFeatureManagement();

        services.ProxyConfigs(configuration);
        services.AddOpenApiDoc();

        services
            .AddHealthzConfig()
            .CacheConfig(configuration)
            // .AddIdempotency(c =>
            // {
            //     c.IdempotencyHeaderKey = "x-idempotency-key";
            //     c.Expiration = TimeSpan.FromDays(30);
            //     c.ConflictHandling = IdempotentConflictHandling.ConflictResponse;
            // })
            ;

        return services
                .AddCrosConfig()
            //.AddAppVersioning()
            //.AddGlobalException()
            ;
    }

    #endregion

    extension(WebApplication app)
    {
        public Task RunApiAsync(Action<WebApplication>? extra = null)
        {
            app
                .UseCrosConfig()
                //.UseHttpsConfig()
                .UseHealthzConfig()
                //.UseJobServer()
                ;

            app.UseRouting();
            app.UseCacheConfig();
            //This must be after UseRouting
            // app.UseAuthConfig();
            // app.UseMerchantStatusMiddleware();
            // app.UseRateLimitConfig();
            // app.UseSignalRConfig();
            //This is UseEndpoints
            extra?.Invoke(app);

            //These have to be after UseEndpoints.
            app.UseOpenApiDoc();
            //app.UseGlobalException();

            if (SwaggerConfig.ConfigAdded)
                app.UseSecureHeadersMiddleware(new SecureHeadersMiddlewareConfiguration()
                    .UseDefaultContentSecurityPolicy()
                    .UsePermittedCrossDomainPolicies()
                    .UseReferrerPolicy()
                    .UseContentSecurityPolicy()
                );
            else
                app.UseSecureHeadersMiddleware(new SecureHeadersMiddlewareConfiguration()
                    .UseDefaultContentSecurityPolicy()
                );
            app.UseEndpointConfigs();
            return app.RunAsync();
        }
    }
}