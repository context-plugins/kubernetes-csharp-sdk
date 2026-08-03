using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError>
{
    public static DeleteCoreV1CollectionNamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteCoreV1CollectionNamespacedPersistentVolumeClaimError.Create(response, ct);
}
