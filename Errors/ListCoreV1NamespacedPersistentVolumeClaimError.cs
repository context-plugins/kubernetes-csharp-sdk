using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<ListCoreV1NamespacedPersistentVolumeClaimError>
{
    public static ListCoreV1NamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1NamespacedPersistentVolumeClaimError.Create(response, ct);
}
