namespace DKNet.AiProxy.Shared.Options;

public sealed class LlmOptions() : Dictionary<string, LlmProxyConfig>(StringComparer.OrdinalIgnoreCase), IOptionConfig
{
    public static string ConfigName => "LlmProxies";
    public static string GetServiceKey(string provider, LlmProxyConfig config)
    {
        return $"{provider}-{config.Provider}".ToLowerInvariant();
    }
}

public enum LlmProvider
{
    OpenAI,
    AzureOpenAI,
    Ollama
}

public sealed class LlmProxyConfig
{
    public LlmProvider Provider { get; set; } = LlmProvider.OpenAI;
    public string ApiKey { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
}