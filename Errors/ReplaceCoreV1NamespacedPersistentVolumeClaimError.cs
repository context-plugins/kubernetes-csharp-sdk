using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPersistentVolumeClaimError>
{
    public static ReplaceCoreV1NamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedPersistentVolumeClaimError.Create(response, ct);
}
