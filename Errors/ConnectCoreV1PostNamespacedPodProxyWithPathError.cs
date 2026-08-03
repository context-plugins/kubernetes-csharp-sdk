using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedPodProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedPodProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedPodProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedPodProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedPodProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedPodProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedPodProxyWithPathError>
{
    public static ConnectCoreV1PostNamespacedPodProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedPodProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedPodProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PostNamespacedPodProxyWithPathError.Create(response, ct);
}
