using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedPodAttachError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedPodAttachError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedPodAttachError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedPodAttachError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedPodAttachError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedPodAttachErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedPodAttachError>
{
    public static ConnectCoreV1GetNamespacedPodAttachErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedPodAttachErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedPodAttachError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNamespacedPodAttachError.Create(response, ct);
}
