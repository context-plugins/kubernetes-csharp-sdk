using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNodeProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNodeProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNodeProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNodeProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNodeProxyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNodeProxyErrorResponse : IErrorResponse<ConnectCoreV1PostNodeProxyError>
{
    public static ConnectCoreV1PostNodeProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNodeProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNodeProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PostNodeProxyError.Create(response, ct);
}
