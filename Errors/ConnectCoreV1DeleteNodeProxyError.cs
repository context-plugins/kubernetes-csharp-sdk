using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1DeleteNodeProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1DeleteNodeProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1DeleteNodeProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1DeleteNodeProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1DeleteNodeProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1DeleteNodeProxyErrorResponse : IErrorResponse<ConnectCoreV1DeleteNodeProxyError>
{
    public static ConnectCoreV1DeleteNodeProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1DeleteNodeProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1DeleteNodeProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1DeleteNodeProxyError.Create(response, ct);
}
