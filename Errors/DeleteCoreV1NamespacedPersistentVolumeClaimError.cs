using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<DeleteCoreV1NamespacedPersistentVolumeClaimError>
{
    public static DeleteCoreV1NamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1NamespacedPersistentVolumeClaimError.Create(response, ct);
}
