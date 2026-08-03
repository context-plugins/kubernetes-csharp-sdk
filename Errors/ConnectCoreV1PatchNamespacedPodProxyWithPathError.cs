using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PatchNamespacedPodProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PatchNamespacedPodProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PatchNamespacedPodProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PatchNamespacedPodProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PatchNamespacedPodProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PatchNamespacedPodProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PatchNamespacedPodProxyWithPathError>
{
    public static ConnectCoreV1PatchNamespacedPodProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PatchNamespacedPodProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PatchNamespacedPodProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PatchNamespacedPodProxyWithPathError.Create(response, ct);
}
