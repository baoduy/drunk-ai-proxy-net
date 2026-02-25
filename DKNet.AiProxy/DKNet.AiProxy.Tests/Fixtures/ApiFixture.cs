using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DKNet.AiProxy.Tests.Fixtures;

public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private AsyncServiceScope _scope;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        base.ConfigureWebHost(builder);
    }

    public TService GetService<TService>(string? key = null) where TService : class
    {
        if (string.IsNullOrEmpty(key))
            return _scope.ServiceProvider.GetRequiredService<TService>();
        return _scope.ServiceProvider.GetRequiredKeyedService<TService>(key);
    }

    public Task InitializeAsync()
    {
        _scope = Services.CreateAsyncScope();
        return Task.CompletedTask;
    }

    public new async Task DisposeAsync()
    {
        await _scope.DisposeAsync();
        await base.DisposeAsync();
    }
}