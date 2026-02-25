namespace DKNet.AiProxy.Shared;

public sealed record ApiResult<TData>(TData Data)
{
    public TData Data { get; } = Data;
}

public static class ApiResultExtensions
{
    public static ApiResult<TData> ToResult<TData>(this TData data) => new(data);
}