using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedServiceProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedServiceProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedServiceProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedServiceProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedServiceProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedServiceProxyErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedServiceProxyError>
{
    public static ConnectCoreV1PostNamespacedServiceProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedServiceProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedServiceProxyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PostNamespacedServiceProxyError.Create(response, ct);
}
