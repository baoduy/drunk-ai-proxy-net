using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OpenAI;

namespace DKNet.AiProxy.Models;

public interface ILlmProxy
{
    IChatClient GetClient(string modelId);
    Task<IEnumerable<AIModel>> ListModelsAsync(string provider,CancellationToken cancellationToken=default);
    Task<IEnumerable<AIModel>> ListModelsAsync(CancellationToken cancellationToken=default);
    IEnumerable<ProviderModel> ListProviders();
}

public sealed class LlmProxy(IOptions<LlmOptions> options, IServiceProvider serviceProvider) : ILlmProxy
{
    private readonly LlmOptions _options = options.Value;

    /// <summary>
    /// The modelId will be formated as "{provider}/{modelId}", for example "lm/openai/gpt-4" or "ls/openai/gpt-3.5-turbo".
    /// This method will parse the provider and modelId from the input string.
    /// </summary>
    /// <param name="modelId"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static (string provider, string modelId) GetProviderAndModelId(string modelId)
    {
        var slashIndex = modelId.IndexOf('/');
        if (slashIndex == -1)
        {
            throw new ArgumentException(
                $"Invalid model ID format: '{modelId}'. Expected format is 'prefix/provider/modelId'.");
        }

        var prefix = modelId[..slashIndex];
        var rest = modelId[(slashIndex + 1)..];

        return (prefix.ToLowerInvariant(), rest);
    }

    private IChatClient GetOllamaClient(string key, string model)
    {
        var client = serviceProvider.GetRequiredKeyedService<OllamaApiClient>(key);
        client.SelectedModel = model;
        return client;
    }

    private (string provider, string model, string serviceKey, LlmProxyConfig config) GetConfigFromModelId(
        string modelId)
    {
        var (provider, model) = GetProviderAndModelId(modelId);
        var config = _options.GetValueOrDefault(provider);
        if (config is null)
        {
            throw new ArgumentException($"No configuration found for model proxy with name '{modelId}'.");
        }

        var key = LlmOptions.GetServiceKey(provider, config);
        return (provider, model, key, config);
    }

    public IChatClient GetClient(string modelId)
    {
        var (provider, model, key, config) = GetConfigFromModelId(modelId);
        return config.Provider switch
        {
            LlmProvider.OpenAI => serviceProvider.GetRequiredKeyedService<OpenAIClient>(key)
                .GetChatClient(model).AsIChatClient(),
            LlmProvider.AzureOpenAI => serviceProvider.GetRequiredKeyedService<AzureOpenAIClient>(key)
                .GetChatClient(model).AsIChatClient(),
            LlmProvider.Ollama => GetOllamaClient(key, model),
            _ => throw new NotSupportedException(
                $"The provider '{config.Provider}' is not supported for model proxy '{modelId}'.")
        };
    }

    public async Task<IEnumerable<AIModel>> ListModelsAsync(string provider, CancellationToken cancellationToken=default)
    {
        var list = new List<AIModel>();
        var config = _options.GetValueOrDefault(provider);
        if (config is null)
        {
            throw new ArgumentException($"No configuration found for model proxy with name '{provider}'.");
        }

        var key = LlmOptions.GetServiceKey(provider, config);
        switch (config.Provider)
        {

            case LlmProvider.AzureOpenAI:
                var azureAi = serviceProvider.GetRequiredKeyedService<AzureOpenAIClient>(key);
                var azureModels = await azureAi.GetOpenAIModelClient().GetModelsAsync(cancellationToken);
                list.AddRange(
                    azureModels.Value.Select(model => new AIModel($"{provider}/{model.Id}".ToLowerInvariant())));
                break;

            case LlmProvider.Ollama:
                var ollamaAi = serviceProvider.GetRequiredKeyedService<OllamaApiClient>(key);
                var models = await ollamaAi.ListLocalModelsAsync(cancellationToken);
                list.AddRange(models.Select(model => new AIModel($"{provider}/{model.Name}".ToLowerInvariant())));
                break;

            case LlmProvider.OpenAI:
            default:
                var openAi = serviceProvider.GetRequiredKeyedService<OpenAIClient>(key);
                var openAiModels = await openAi.GetOpenAIModelClient().GetModelsAsync(cancellationToken);
                list.AddRange(openAiModels.Value.Select(model =>
                    new AIModel($"{provider}/{model.Id}".ToLowerInvariant())));
                break;
        }

        return list;
    }

    public async Task<IEnumerable<AIModel>> ListModelsAsync(CancellationToken cancellationToken=default)
    {
        var list = new List<AIModel>();
        foreach (var config in _options)
        {
            var models = await ListModelsAsync(config.Key, cancellationToken);
            list.AddRange(models);
        }
        return list;
    }

    public IEnumerable<ProviderModel> ListProviders() => _options.Select(o => new ProviderModel($"{o.Key} - {o.Value.Provider}", o.Key));
}