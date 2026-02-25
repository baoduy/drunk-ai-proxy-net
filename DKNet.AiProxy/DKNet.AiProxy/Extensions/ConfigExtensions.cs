namespace DKNet.AiProxy.Extensions;

internal static class ConfigExtensions
{
    public static T Bind<T>(this IConfiguration configuration) where T : IOptionConfig, new()
    {
        var rs = new T();
        configuration.GetSection(LlmOptions.ConfigName).Bind(rs);
        return rs;
    }
}