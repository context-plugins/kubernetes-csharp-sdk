using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1NamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1NamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1NamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1NamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1NamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1NamespacedCsistorageCapacityErrorResponse : IErrorResponse<ListStorageV1NamespacedCsistorageCapacityError>
{
    public static ListStorageV1NamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private ListStorageV1NamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<ListStorageV1NamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListStorageV1NamespacedCsistorageCapacityError.Create(response, ct);
}
