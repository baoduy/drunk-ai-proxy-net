var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAppConfig(builder.Configuration);

var app = builder.Build();

await app.RunApiAsync();

namespace DKNet.AiProxy
{
    public sealed class Program;
}