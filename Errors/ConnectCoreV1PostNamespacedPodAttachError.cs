using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedPodAttachError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedPodAttachError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedPodAttachError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedPodAttachError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedPodAttachError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedPodAttachErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedPodAttachError>
{
    public static ConnectCoreV1PostNamespacedPodAttachErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedPodAttachErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedPodAttachError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PostNamespacedPodAttachError.Create(response, ct);
}
