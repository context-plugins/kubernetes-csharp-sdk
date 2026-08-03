using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PatchNamespacedPodProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PatchNamespacedPodProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PatchNamespacedPodProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PatchNamespacedPodProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PatchNamespacedPodProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PatchNamespacedPodProxyErrorResponse : IErrorResponse<ConnectCoreV1PatchNamespacedPodProxyError>
{
    public static ConnectCoreV1PatchNamespacedPodProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PatchNamespacedPodProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PatchNamespacedPodProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PatchNamespacedPodProxyError.Create(response, ct);
}
