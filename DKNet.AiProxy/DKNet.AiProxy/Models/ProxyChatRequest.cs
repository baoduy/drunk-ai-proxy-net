using Microsoft.Extensions.AI;

namespace DKNet.AiProxy.Models;

public sealed record ProxyChatRequest
{
    public required string Model { get; init; }
    public List<Message> Messages { get; init; } = [];
    public Dictionary<string,object>? Metadata { get; init; }
    public long? TopLogprobs { get; init; }
    public long? Temperature { get; init; }
    public long? TopP { get; init; }
    public string? User { get; init; }
    public string? SafetyIdentifier { get; init; }
    public string? PromptCacheKey { get; init; }
    public object? ServiceTier { get; init; }
    public string? PromptCacheRetention { get; init; }
    public List<string> Modalities { get; init; } = [];
    public string? Verbosity { get; init; }
    public ReasoningEffort? ReasoningEffort { get; init; }
    public int? MaxCompletionTokens { get; init; }
    public long? FrequencyPenalty { get; init; }
    public long? PresencePenalty { get; init; }
    public WebSearchOptions? WebSearchOptions { get; init; }
    public ChatResponseFormat? ResponseFormat { get; init; }
    public Audio? Audio { get; init; }
    public bool? Store { get; init; }
    public bool Stream { get; init; }
    public string? Stop { get; init; }
    public bool? Logprobs { get; init; }
    public long? MaxTokens { get; init; }
    public long? N { get; init; }
    public Prediction? Prediction { get; init; }
    public long? Seed { get; init; }
    public StreamOption? StreamOptions { get; init; }
    public IList<AITool> Tools { get; init; } = [];
    public ChatToolMode? ToolChoice { get; init; }
    public bool? ParallelToolCalls { get; init; }
}

public sealed record Message(string Role,string Content);

public sealed record StreamOption
{
    public bool IncludeUsage { get; init; }
}

public sealed record Audio
{
    public Voice? Voice { get; init; }
    public string? Format { get; init; }
}

public sealed record Voice
{
    public required string Id { get; init; }
}

public sealed record FunctionCall
{
    public required string Name { get; init; }
}

public sealed record Function
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public Dictionary<string,object>? Parameters { get; init; }
}

public sealed record Prediction
{
    public string? Type { get; init; }
    public List<Content> Content { get; init; } = [];
}

public sealed record Content
{
    public string? Type { get; init; }
    public required string Text { get; init; }
}

public sealed record WebSearchOptions
{
    public UserLocation? UserLocation { get; init; }
    public string? SearchContextSize { get; init; }
}

public sealed record UserLocation
{
    public string? Type { get; init; }
    public Approximate? Approximate { get; init; }
}

public sealed record Approximate
{
    public string? Country { get; init; }
    public string? Region { get; init; }
    public string? City { get; init; }
    public string? Timezone { get; init; }
}