using System.Text.Json.Serialization;

// NOTE: The ProxyChatResponseChoice and ProxyChatResponseMessage records in this file are similar to, but not directly reusable with, the Choice and Delta records in ProxyChatResponseUpdate.cs.
// This is because the structures and intended serialization formats differ between streaming and non-streaming chat responses.
// If you wish to enforce shared structure, consider using interfaces or base classes, but keep in mind the serialization requirements.

namespace DKNet.AiProxy.Models;

public sealed record ProxyChatResponse
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    [JsonPropertyName("model")]
    public required string Model { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("created")]
    public long Created { get; init; }

    [JsonPropertyName("choices")]
    public required List<ProxyChatResponseChoice> Choices { get; init; } = new List<ProxyChatResponseChoice>();

    [JsonPropertyName("usage")]
    public Usage? Usage { get; init; }
}

public sealed record ProxyChatResponseChoice
{
    [JsonPropertyName("logprobs")]
    public object? Logprobs { get; init; }

    [JsonPropertyName("finish_reason")]
    public string? FinishReason { get; init; }

    [JsonPropertyName("native_finish_reason")]
    public string? NativeFinishReason { get; init; }

    [JsonPropertyName("index")]
    public int Index { get; init; }

    [JsonPropertyName("message")]
    public required ProxyChatResponseMessage Message { get; init; }
}

public sealed record ProxyChatResponseMessage
{
    [JsonPropertyName("role")]
    public required string Role { get; init; }

    [JsonPropertyName("content")]
    public required string Content { get; init; }

    [JsonPropertyName("refusal")]
    public object? Refusal { get; init; }

    [JsonPropertyName("reasoning")]
    public string? Reasoning { get; init; }

    [JsonPropertyName("reasoning_details")]
    public List<ProxyChatResponseReasoningDetail>? ReasoningDetails { get; init; }
}

public sealed record ProxyChatResponseReasoningDetail
{
    [JsonPropertyName("format")]
    public string? Format { get; init; }

    [JsonPropertyName("index")]
    public int Index { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }
}

public sealed record Usage
{
    [JsonPropertyName("prompt_tokens")]
    public int PromptTokens { get; init; }

    [JsonPropertyName("completion_tokens")]
    public int CompletionTokens { get; init; }

    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; init; }

    [JsonPropertyName("cost")]
    public decimal Cost { get; init; }

    [JsonPropertyName("is_byok")]
    public bool IsByok { get; init; }

    [JsonPropertyName("prompt_tokens_details")]
    public PromptTokensDetails? PromptTokensDetails { get; init; }

    [JsonPropertyName("cost_details")]
    public CostDetails? CostDetails { get; init; }

    [JsonPropertyName("completion_tokens_details")]
    public CompletionTokensDetails? CompletionTokensDetails { get; init; }
}

public sealed record PromptTokensDetails
{
    [JsonPropertyName("cached_tokens")]
    public int CachedTokens { get; init; }

    [JsonPropertyName("audio_tokens")]
    public int AudioTokens { get; init; }
}

public sealed record CostDetails
{
    [JsonPropertyName("upstream_inference_cost")]
    public decimal UpstreamInferenceCost { get; init; }

    [JsonPropertyName("upstream_inference_prompt_cost")]
    public decimal UpstreamInferencePromptCost { get; init; }

    [JsonPropertyName("upstream_inference_completions_cost")]
    public decimal UpstreamInferenceCompletionsCost { get; init; }
}

public sealed record CompletionTokensDetails
{
    [JsonPropertyName("reasoning_tokens")]
    public int ReasoningTokens { get; init; }

    [JsonPropertyName("audio_tokens")]
    public int AudioTokens { get; init; }
}
