using DKNet.Svc.Encryption;
using Projects;

#pragma warning disable ASPIRECERTIFICATES001

var builder = DistributedApplication.CreateBuilder(args);
var pass = builder.AddParameter("password", secret: true);
var passRaw = await pass.Resource.GetValueAsync(CancellationToken.None);
var apiKey = builder.AddParameter("apiKey", secret: true);
var hfToken = builder.AddParameter("hfToken", secret: true);

//Redis Cache
var cache = builder.AddRedis("redis", 60334)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithoutHttpsCertificate()
    .WithPassword(pass);
var redisConn = $"redis://:{passRaw}@redis:6379";

var proxy = builder.AddProject<DKNet_AiProxy>("ai-proxy")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development");

//Open WebUI
var webUI = builder.AddContainer("webUI", "ghcr.io/open-webui/open-webui","v0.8.5")
    .WithEndpoint(port: 5003, targetPort: 8080, scheme: "http")
    .WithEnvironment("WEBUI_SECRET_KEY", apiKey)
    .WithEnvironment("ENABLE_MEMORIES", "true")
    .WithEnvironment("USER_PERMISSIONS_FEATURES_MEMORIES", "true")
    .WithEnvironment("WEBUI_AUTH", "false")
    .WithEnvironment("ENABLE_SIGNUP", "false")
    .WithEnvironment("ENABLE_CODE_EXECUTION", "false")
    .WithEnvironment("ENABLE_CODE_INTERPRETER", "false")
    .WithEnvironment("ENABLE_NOTES", "true")
    .WithEnvironment("ENABLE_CHANNELS", "true")
    .WithEnvironment("ENABLE_OLLAMA_API", "false")
    .WithEnvironment("ENABLE_OPENAI_API", "true")
    .WithEnvironment("OPENAI_API_KEY", apiKey)
    .WithEnvironment("OPENAI_API_BASE_URL", "http://host.docker.internal:5269/llm/v1")
    .WithEnvironment("ENABLE_TAGS_GENERATION", "false")
    .WithEnvironment("WEBSOCKET_MANAGER", "redis")
    .WithEnvironment("WEBSOCKET_REDIS_URL", redisConn)
    .WithEnvironment("REDIS_URL", redisConn)
    .WithEnvironment("TRUST_PROXY", "true")
    .WithEnvironment("HF_TOKEN",hfToken)
    .WithBindMount(source: "StaticData/webUI/", target: "/app/backend/data")
    .WaitFor(cache)
    .WaitFor(proxy);

builder.Build().Run();