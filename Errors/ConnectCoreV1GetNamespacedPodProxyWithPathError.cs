using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedPodProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedPodProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedPodProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedPodProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedPodProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedPodProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedPodProxyWithPathError>
{
    public static ConnectCoreV1GetNamespacedPodProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedPodProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedPodProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1GetNamespacedPodProxyWithPathError.Create(response, ct);
}
