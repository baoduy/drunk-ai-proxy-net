// ReSharper disable once CheckNamespace

namespace Microsoft.AspNetCore.Builder;

internal interface IEndpointConfig
{
    string GroupEndpoint { get; }
    string Tag => GroupEndpoint.Replace("/", "-", StringComparison.OrdinalIgnoreCase).TrimStart('-').ToUpperInvariant();
    int Version { get; }

    void Map(RouteGroupBuilder group);
}