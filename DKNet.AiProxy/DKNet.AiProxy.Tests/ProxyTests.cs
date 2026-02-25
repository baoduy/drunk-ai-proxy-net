using DKNet.AiProxy.Models;
using DKNet.AiProxy.Tests.Fixtures;
using Microsoft.Extensions.AI;
using Shouldly;

namespace DKNet.AiProxy.Tests;

public class ProxyTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task ListModels()
    {
        var sv = api.GetService<ILlmProxy>();
        var models = (await sv.ListModelsAsync()).ToList();
        models.ShouldNotBeEmpty();

        models.Any(m=>m.Id.StartsWith("openai/")).ShouldBeTrue();
        models.Any(m=>m.Id.StartsWith("openrouter/")).ShouldBeTrue();
    }

    [Fact]
    public async Task Chat()
    {
        var sv = api.GetService<ILlmProxy>();
        var client = sv.GetClient("or/openrouter/free");
        var rs = await client.GetResponseAsync([new ChatMessage(ChatRole.User,"Hello How are you?") ]);
        rs.Messages.ShouldNotBeEmpty();
    }
}