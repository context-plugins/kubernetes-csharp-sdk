using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError>
{
    public static ReplaceCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPersistentVolumeClaimStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedPersistentVolumeClaimStatusError.Create(response, ct);
}
