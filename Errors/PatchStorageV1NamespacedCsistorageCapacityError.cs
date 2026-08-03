using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1NamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1NamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1NamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1NamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1NamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1NamespacedCsistorageCapacityErrorResponse : IErrorResponse<PatchStorageV1NamespacedCsistorageCapacityError>
{
    public static PatchStorageV1NamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private PatchStorageV1NamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<PatchStorageV1NamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchStorageV1NamespacedCsistorageCapacityError.Create(response, ct);
}
