using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1NamespacedCsistorageCapacityListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1NamespacedCsistorageCapacityListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1NamespacedCsistorageCapacityListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1NamespacedCsistorageCapacityListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1NamespacedCsistorageCapacityListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1NamespacedCsistorageCapacityListErrorResponse : IErrorResponse<WatchStorageV1NamespacedCsistorageCapacityListError>
{
    public static WatchStorageV1NamespacedCsistorageCapacityListErrorResponse Instance { get; } = new();

    private WatchStorageV1NamespacedCsistorageCapacityListErrorResponse()
    {
    }

    public Task<WatchStorageV1NamespacedCsistorageCapacityListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchStorageV1NamespacedCsistorageCapacityListError.Create(response, ct);
}
