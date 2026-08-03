using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<WatchCoreV1NamespacedPersistentVolumeClaimError>
{
    public static WatchCoreV1NamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1NamespacedPersistentVolumeClaimError.Create(response, ct);
}
