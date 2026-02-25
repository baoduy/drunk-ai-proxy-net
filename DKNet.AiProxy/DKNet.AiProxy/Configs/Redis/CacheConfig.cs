namespace DKNet.AiProxy.Configs.Redis;

[ExcludeFromCodeCoverage]
internal static class CacheConfigs
{
    #region Fields

    private static bool _configAdded;

    #endregion

    #region Methods

    public static IServiceCollection CacheConfig(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString(SharedKeys.RedisName);

        if (string.IsNullOrWhiteSpace(conn))
        {
            services.AddDistributedMemoryCache();
        }
        else
        {
            // if (feature.EnableOutputCache)
            //     services.AddStackExchangeRedisOutputCache(o =>
            //     {
            //         o.Configuration = conn;
            //         o.InstanceName = $"{SharedKeys.ApiName}Outputs";
            //     });

            services.AddStackExchangeRedisCache(s =>
            {
                s.InstanceName = SharedKeys.ApiName;
                s.Configuration = conn;

                // Use Azure AD authentication if no password is specified in the connection string
                // if (!conn.Contains("password", StringComparison.OrdinalIgnoreCase))
                //     s.ConnectionMultiplexerFactory = async () =>
                //     {
                //         Console.WriteLine("Redis cache is authenticating with EntraID.");
                //         var uId = configuration.GetManagedIdentity();
                //
                //         var configurationOptions =
                //             ConfigurationOptions.Parse("sandbox-az-db-rds-vvo.redis.cache.windows.net:6380;");
                //         configurationOptions.AbortOnConnectFail = true;
                //         configurationOptions.ConnectRetry = 5;
                //         configurationOptions.ConnectTimeout = 10000;
                //         configurationOptions.SyncTimeout = 10000;
                //
                //         if (string.IsNullOrEmpty(uId))
                //             configurationOptions = await configurationOptions
                //                 .ConfigureForAzureWithTokenCredentialAsync(new DefaultAzureCredential())
                //                 .ConfigureAwait(false);
                //         else
                //             configurationOptions = await configurationOptions
                //                 .ConfigureForAzureWithUserAssignedManagedIdentityAsync(uId).ConfigureAwait(false);
                //
                //         return await ConnectionMultiplexer.ConnectAsync(configurationOptions, Console.Out)
                //             .ConfigureAwait(false);
                //     };
            });

            Console.WriteLine("Redis cache is enabled.");
        }

        services.AddHybridCache();

        // if (feature.EnableOutputCache)
        // {
        //     var config =
        //         configuration.GetValue<int?>(
        //             $"{CacheOptions.ConfigName}:{nameof(CacheOptions.OutputCacheExpirationSeconds)}") ?? 1;
        //     services.AddOutputCache(o => o.AddBasePolicy(b => b.Expire(TimeSpan.FromSeconds(config))));
        //     _configAdded = true;
        // }

        return services;
    }

    public static WebApplication UseCacheConfig(this WebApplication app)
    {
        if (_configAdded) app.UseOutputCache();
        return app;
    }

    #endregion
}