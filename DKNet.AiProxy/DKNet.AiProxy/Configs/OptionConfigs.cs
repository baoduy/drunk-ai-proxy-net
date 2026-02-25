using System.Text.Json.Serialization;

namespace DKNet.AiProxy.Configs;

internal static class OptionConfigs
{
    public static IServiceCollection ConfigOptions(this IServiceCollection services,IConfiguration configuration)
    {
        services.ConfigureHttpJsonOptions(op =>
        {
            op.SerializerOptions.PropertyNamingPolicy = SharedKeys.JsonSerializerOptions.PropertyNamingPolicy;
            op.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            op.SerializerOptions.WriteIndented = SharedKeys.JsonSerializerOptions.WriteIndented;
            op.SerializerOptions.PropertyNameCaseInsensitive =
                SharedKeys.JsonSerializerOptions.PropertyNameCaseInsensitive;
            op.SerializerOptions.DictionaryKeyPolicy = SharedKeys.JsonSerializerOptions.DictionaryKeyPolicy;

            foreach (var converter in SharedKeys.JsonSerializerOptions.Converters)
                op.SerializerOptions.Converters.Add(converter);
        });


        return services;
    }
}