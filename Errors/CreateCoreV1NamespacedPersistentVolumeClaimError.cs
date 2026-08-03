using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedPersistentVolumeClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedPersistentVolumeClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedPersistentVolumeClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedPersistentVolumeClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedPersistentVolumeClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedPersistentVolumeClaimErrorResponse : IErrorResponse<CreateCoreV1NamespacedPersistentVolumeClaimError>
{
    public static CreateCoreV1NamespacedPersistentVolumeClaimErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedPersistentVolumeClaimErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedPersistentVolumeClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCoreV1NamespacedPersistentVolumeClaimError.Create(response, ct);
}
