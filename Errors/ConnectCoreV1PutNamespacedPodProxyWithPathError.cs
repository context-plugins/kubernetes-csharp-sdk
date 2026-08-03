using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PutNamespacedPodProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PutNamespacedPodProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PutNamespacedPodProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PutNamespacedPodProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PutNamespacedPodProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PutNamespacedPodProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PutNamespacedPodProxyWithPathError>
{
    public static ConnectCoreV1PutNamespacedPodProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PutNamespacedPodProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PutNamespacedPodProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PutNamespacedPodProxyWithPathError.Create(response, ct);
}
