using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1NamespacedCsistorageCapacityError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1NamespacedCsistorageCapacityError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1NamespacedCsistorageCapacityError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1NamespacedCsistorageCapacityError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1NamespacedCsistorageCapacityError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1NamespacedCsistorageCapacityErrorResponse : IErrorResponse<ReadStorageV1NamespacedCsistorageCapacityError>
{
    public static ReadStorageV1NamespacedCsistorageCapacityErrorResponse Instance { get; } = new();

    private ReadStorageV1NamespacedCsistorageCapacityErrorResponse()
    {
    }

    public Task<ReadStorageV1NamespacedCsistorageCapacityError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadStorageV1NamespacedCsistorageCapacityError.Create(response, ct);
}
