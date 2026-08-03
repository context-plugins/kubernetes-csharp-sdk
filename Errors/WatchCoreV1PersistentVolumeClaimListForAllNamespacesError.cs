using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1PersistentVolumeClaimListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1PersistentVolumeClaimListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1PersistentVolumeClaimListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1PersistentVolumeClaimListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1PersistentVolumeClaimListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1PersistentVolumeClaimListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1PersistentVolumeClaimListForAllNamespacesError>
{
    public static WatchCoreV1PersistentVolumeClaimListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1PersistentVolumeClaimListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1PersistentVolumeClaimListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1PersistentVolumeClaimListForAllNamespacesError.Create(response, ct);
}
