using System.Text.Json;
using System.Text.Json.Serialization;
using DKNet.AiProxy.Shared.Convertors;

namespace DKNet.AiProxy.Shared;

public static class SharedKeys
{
    #region Properties

    public static string AzureBusConnectionString => "AzureBus";
    public static string AzureSignalRConnectionString => "AzureSignalR";

    public static string AppDbName => "AppDb";
    public static string LogDbName => "LogDb";
    //public static DateTimeOffset ExpirationCharge => DateTimeOffset.Now.AddMinutes(ExpirationChargeInMinute);

    //public static int ExpirationChargeInMinute { get; private set; } = 60;

    /// <summary>
    ///     Default expiration rate for cache is 10 minutes.
    /// </summary>
    //public static int ExpirationRateInMinutes { get; private set; } = 10;

    public static string RedisName => "Redis";

    public static string SystemAccount => "System";

    #endregion

    public const string ApiName = "AI Proxy";

    public static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        //DO NOT changes this if not the first item of enum will be ignored.
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = false,
        WriteIndented = false,
        DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new EnumConvertorFactory() }
    };
}