using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedPersistentVolumeClaimListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedPersistentVolumeClaimListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedPersistentVolumeClaimListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedPersistentVolumeClaimListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedPersistentVolumeClaimListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedPersistentVolumeClaimListErrorResponse : IErrorResponse<WatchCoreV1NamespacedPersistentVolumeClaimListError>
{
    public static WatchCoreV1NamespacedPersistentVolumeClaimListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedPersistentVolumeClaimListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedPersistentVolumeClaimListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1NamespacedPersistentVolumeClaimListError.Create(response, ct);
}
