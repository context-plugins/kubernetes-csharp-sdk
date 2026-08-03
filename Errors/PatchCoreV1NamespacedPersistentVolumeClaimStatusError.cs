using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedPersistentVolumeClaimStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedPersistentVolumeClaimStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedPersistentVolumeClaimStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedPersistentVolumeClaimStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedPersistentVolumeClaimStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse : IErrorResponse<PatchCoreV1NamespacedPersistentVolumeClaimStatusError>
{
    public static PatchCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedPersistentVolumeClaimStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoreV1NamespacedPersistentVolumeClaimStatusError.Create(response, ct);
}
