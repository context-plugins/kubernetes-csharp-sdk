using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1DeleteNamespacedServiceProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1DeleteNamespacedServiceProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1DeleteNamespacedServiceProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1DeleteNamespacedServiceProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1DeleteNamespacedServiceProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1DeleteNamespacedServiceProxyErrorResponse : IErrorResponse<ConnectCoreV1DeleteNamespacedServiceProxyError>
{
    public static ConnectCoreV1DeleteNamespacedServiceProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1DeleteNamespacedServiceProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1DeleteNamespacedServiceProxyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1DeleteNamespacedServiceProxyError.Create(response, ct);
}
