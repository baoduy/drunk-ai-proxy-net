using Scalar.AspNetCore;

namespace DKNet.AiProxy.Configs.Swagger;

[ExcludeFromCodeCoverage]
internal static class SwaggerConfig
{
    public static bool ConfigAdded;
    #region Methods

    public static WebApplication UseOpenApiDoc(this WebApplication app)
    {
        if (!ConfigAdded) return app;

        app.MapOpenApi();
        app.MapScalarApiReference("/docs", c =>
            c.WithTitle($"{SharedKeys.ApiName} API")
                .WithTheme(ScalarTheme.Default)
                //.AddPreferredSecuritySchemes("Bearer")
                //.AddHttpAuthentication("Bearer", b => b.Token = "bearer token")
        );

        Console.WriteLine("Swagger enabled.");
        return app;
    }

    #endregion

    extension(IServiceCollection services)
    {
        public IServiceCollection AddOpenApiDoc()
        {
            ConfigAdded = true;
            return services.AddOpenApi("openapi",
                c =>
                {
                    //The OpenAPI version 3.1 is not compatible with APIM yet.
                    c.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
                    c.ShouldInclude = _ => true;

                    c.AddOperationTransformer<PathParameterOperationTransformer>();
                    c.AddSchemaTransformer<JsonStringEnumSchemaTransformer>();
                    c.AddSchemaTransformer<ExcludeInterfaceSchemaTransformer>();

                    // c.AddDocumentTransformer((doc, _, _) =>
                    // {
                    //     doc.Info.Title = $"{SharedKeys.ApiName} API {name} Version";
                    //
                    //     var paths = new OpenApiPaths();
                    //     foreach (var openApiPath in doc.Paths)
                    //     {
                    //         var key = openApiPath.Key.Replace("v{version}", "v1",
                    //             StringComparison.OrdinalIgnoreCase);
                    //         paths.Add(key, openApiPath.Value);
                    //     }
                    //
                    //     doc.Paths = paths;
                    //     return Task.CompletedTask;
                    // });
                });
        }
    }


}