using DKNet.AiProxy.Models;
using Microsoft.Extensions.AI;

namespace DKNet.AiProxy.Endpoints;

internal sealed class LlmEndPoints : IEndpointConfig
{
    public string GroupEndpoint => "/llm";
    public int Version => 1;
    //public string Tag => "LLM";

    public void Map(RouteGroupBuilder group)
    {
        group.MapGet("/providers", (ILlmProxy proxy) => Task.FromResult(proxy.ListProviders().ToResult()));
        group.MapGet("/models",
            async (ILlmProxy proxy, CancellationToken ct) => (await proxy.ListModelsAsync(ct)).ToResult());
        group.MapGet("/models/{provider}",
            async (string provider, ILlmProxy proxy, CancellationToken ct) =>
                (await proxy.ListModelsAsync(provider, ct)).ToResult());

        group.MapPost("/chat/completions", async (ProxyChatRequest request, ILlmProxy proxy, CancellationToken ct) =>
        {
            var client = proxy.GetClient(request.Model);
            var message = request.Messages.Select(m => new ChatMessage(new ChatRole(m.Role), m.Content));

            var option = new ChatOptions
            {
                AllowMultipleToolCalls = request.ParallelToolCalls,
                MaxOutputTokens = request.MaxCompletionTokens,
                Reasoning = new ReasoningOptions
                    { Effort = request.ReasoningEffort, Output = ReasoningOutput.Summary },
                ResponseFormat = request.ResponseFormat,
                Seed = request.Seed,
                FrequencyPenalty = request.FrequencyPenalty,
                Temperature = request.Temperature,
                ToolMode = request.ToolChoice,
                Tools = request.Tools,
                TopP = request.TopP
            };

            if (request.Stream)
            {
                // Stream the response as JSON
                return Results.Stream(async responseStream =>
                {
                    await foreach (var chatResponse in client.GetStreamingResponseAsync(message, option, ct))
                    {
                        var json = System.Text.Json.JsonSerializer.Serialize(chatResponse.ToProxyChatResponse(request.Model),
                            SharedKeys.JsonSerializerOptions);
                        var bytes = System.Text.Encoding.UTF8.GetBytes(json + "\n");
                        await responseStream.WriteAsync(bytes, ct);
                        await responseStream.FlushAsync(ct);
                    }
                }, "application/json");
            }

            return Results.Json((await client.GetResponseAsync(message, option, ct)).ToProxyChatResponse(request.Model));
        });
    }
}