using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNodeProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNodeProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNodeProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNodeProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNodeProxyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNodeProxyErrorResponse : IErrorResponse<ConnectCoreV1GetNodeProxyError>
{
    public static ConnectCoreV1GetNodeProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNodeProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNodeProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNodeProxyError.Create(response, ct);
}
