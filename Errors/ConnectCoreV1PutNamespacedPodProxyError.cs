using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PutNamespacedPodProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PutNamespacedPodProxyError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PutNamespacedPodProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PutNamespacedPodProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PutNamespacedPodProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PutNamespacedPodProxyErrorResponse : IErrorResponse<ConnectCoreV1PutNamespacedPodProxyError>
{
    public static ConnectCoreV1PutNamespacedPodProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PutNamespacedPodProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PutNamespacedPodProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PutNamespacedPodProxyError.Create(response, ct);
}
