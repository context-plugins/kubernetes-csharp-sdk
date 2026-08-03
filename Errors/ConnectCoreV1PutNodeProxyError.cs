using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PutNodeProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PutNodeProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PutNodeProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PutNodeProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PutNodeProxyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PutNodeProxyErrorResponse : IErrorResponse<ConnectCoreV1PutNodeProxyError>
{
    public static ConnectCoreV1PutNodeProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PutNodeProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PutNodeProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PutNodeProxyError.Create(response, ct);
}
