using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace DKNet.AiProxy.Models;

// NOTE: The Choice and Delta records in this file are similar to, but not directly reusable with, the ProxyChatResponseChoice and ProxyChatResponseMessage records in ProxyChatResponse.cs.
// This is because the structures and intended serialization formats differ between streaming and non-streaming chat responses.
// If you wish to enforce shared structure, consider using interfaces or base classes, but keep in mind the serialization requirements.

public enum ChatObjectType
{
    [EnumMember(Value = "chat.completion.chunk")]
    ChatCompletionChunk = 0,



    [EnumMember(Value = "chat.completion")]
    ChatCompletion = 1
}

public class ChatObjectTypeConverter : JsonConverter<ChatObjectType>
{
    public override ChatObjectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return value switch
        {
            "chat.completion.chunk" => ChatObjectType.ChatCompletionChunk,
            "chat.completion" => ChatObjectType.ChatCompletion,
            _ => throw new JsonException($"Unknown ChatObjectType value: {value}")
        };
    }

    public override void Write(Utf8JsonWriter writer, ChatObjectType value, JsonSerializerOptions options)
    {
        var str = value switch
        {
            ChatObjectType.ChatCompletionChunk => "chat.completion.chunk",
            ChatObjectType.ChatCompletion => "chat.completion",
            _ => throw new JsonException($"Unknown ChatObjectType: {value}")
        };
        writer.WriteStringValue(str);
    }
}

public sealed record ProxyChatResponseUpdate
{
    public required string Id { get; init; }
    public string? Provider { get; init; }
    public required string Model { get; init; }

    [JsonConverter(typeof(ChatObjectTypeConverter))]
    public ChatObjectType Object { get; init; }

    public long Created { get; init; }
    public List<Choice> Choices { get; init; } = [];
}

public sealed record Choice
{
    public long Index { get; init; }
    public required Delta Delta { get; init; }
    public string? FinishReason { get; init; }

    public string? NativeFinishReason { get; init; }
    //public string? Logprobs { get; init; }
}

public sealed record Delta
{
    public required string Role { get; init; }
    public required string Content { get; init; }
}

public static class ProxyChatResponseExtensions
{
    public static ProxyChatResponseUpdate ToProxyChatResponse(this ChatResponse response, string modelId)
    {
        return new ProxyChatResponseUpdate
        {
            Id = response.ResponseId!,
            Model = modelId,
            Object = ChatObjectType.ChatCompletion,
            Created = response.CreatedAt?.ToUnixTimeMilliseconds() ?? 0,
            Choices = response.Messages.Select((c, i) => new Choice
            {
                Index = i,
                Delta = new Delta
                {
                    Role = c.Role.ToString(), Content = string.IsNullOrWhiteSpace(c.Text)
                        ? string.Join("", c.Contents.Select(x => x.ToString()))
                        : response.Text
                },
                FinishReason = response.FinishReason?.ToString(),
                NativeFinishReason = response.FinishReason?.ToString(),
            }).ToList()
        };
    }

    public static ProxyChatResponseUpdate ToProxyChatResponse(this ChatResponseUpdate response, string modelId)
    {
        return new ProxyChatResponseUpdate
        {
            Id = response.ResponseId ?? response.MessageId!,
            Model = modelId,
            Object = ChatObjectType.ChatCompletionChunk,
            Created = response.CreatedAt?.ToUnixTimeMilliseconds() ?? 0,
            Choices =
            [
                new Choice
                {
                    Index = 0,
                    Delta = new Delta
                    {
                        Role = response.Role.ToString() ?? Microsoft.Extensions.AI.ChatRole.Assistant.ToString(),
                        Content = string.IsNullOrWhiteSpace(response.Text)
                            ? string.Join("", response.Contents.Select(x => x.ToString()))
                            : response.Text
                    },
                    FinishReason = response.FinishReason?.ToString(),
                    NativeFinishReason = response.FinishReason?.ToString(),
                }
            ]
        };
    }
}