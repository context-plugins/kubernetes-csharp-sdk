using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1CsistorageCapacityListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1CsistorageCapacityListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1CsistorageCapacityListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1CsistorageCapacityListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1CsistorageCapacityListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1CsistorageCapacityListForAllNamespacesErrorResponse : IErrorResponse<WatchStorageV1CsistorageCapacityListForAllNamespacesError>
{
    public static WatchStorageV1CsistorageCapacityListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchStorageV1CsistorageCapacityListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchStorageV1CsistorageCapacityListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchStorageV1CsistorageCapacityListForAllNamespacesError.Create(response, ct);
}
