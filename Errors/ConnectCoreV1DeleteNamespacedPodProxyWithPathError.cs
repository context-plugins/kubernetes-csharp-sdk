using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1DeleteNamespacedPodProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1DeleteNamespacedPodProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1DeleteNamespacedPodProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1DeleteNamespacedPodProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1DeleteNamespacedPodProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1DeleteNamespacedPodProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1DeleteNamespacedPodProxyWithPathError>
{
    public static ConnectCoreV1DeleteNamespacedPodProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1DeleteNamespacedPodProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1DeleteNamespacedPodProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1DeleteNamespacedPodProxyWithPathError.Create(response, ct);
}
