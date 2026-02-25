using System.ClientModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using DKNet.AiProxy.Models;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OpenAI;

namespace DKNet.AiProxy.Configs;

internal static class ProxyConfig
{
    public static IServiceCollection ProxyConfigs(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.Bind<LlmOptions>();
        services.AddSingleton(Options.Create(options));

        foreach (var config in options)
        {
            var key = LlmOptions.GetServiceKey(config.Key, config.Value);
            switch (config.Value.Provider)
            {
                case LlmProvider.AzureOpenAI:
                    services.AddKeyedSingleton(key,
                        new AzureOpenAIClient(new Uri(config.Value.Endpoint), new DefaultAzureCredential()));
                    break;

                case LlmProvider.Ollama:
                    services.AddKeyedSingleton(key, new OllamaApiClient(config.Value.Endpoint));
                    break;

                case LlmProvider.OpenAI:
                default:
                    services.AddKeyedSingleton(key, new OpenAIClient(new ApiKeyCredential(config.Value.ApiKey),
                        new OpenAIClientOptions { Endpoint = new Uri(config.Value.Endpoint) }));
                    break;
            }
        }

        return services.AddScoped<ILlmProxy, LlmProxy>();
    }
}