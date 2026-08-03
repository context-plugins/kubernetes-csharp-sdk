using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedPodProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedPodProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedPodProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedPodProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedPodProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedPodProxyErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedPodProxyError>
{
    public static ConnectCoreV1GetNamespacedPodProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedPodProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedPodProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNamespacedPodProxyError.Create(response, ct);
}
