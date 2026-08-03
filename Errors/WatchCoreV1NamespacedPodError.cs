using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedPodError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedPodErrorResponse : IErrorResponse<WatchCoreV1NamespacedPodError>
{
    public static WatchCoreV1NamespacedPodErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedPodErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedPodError.Create(response, ct);
}
