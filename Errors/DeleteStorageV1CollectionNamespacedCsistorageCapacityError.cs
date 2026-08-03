using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CollectionNamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CollectionNamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CollectionNamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CollectionNamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CollectionNamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CollectionNamespacedCsistorageCapacityErrorResponse : IErrorResponse<DeleteStorageV1CollectionNamespacedCsistorageCapacityError>
{
    public static DeleteStorageV1CollectionNamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private DeleteStorageV1CollectionNamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<DeleteStorageV1CollectionNamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteStorageV1CollectionNamespacedCsistorageCapacityError.Create(response, ct);
}
