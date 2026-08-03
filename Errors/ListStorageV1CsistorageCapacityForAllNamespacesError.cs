using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1CsistorageCapacityForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1CsistorageCapacityForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1CsistorageCapacityForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1CsistorageCapacityForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1CsistorageCapacityForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1CsistorageCapacityForAllNamespacesErrorResponse : IErrorResponse<ListStorageV1CsistorageCapacityForAllNamespacesError>
{
    public static ListStorageV1CsistorageCapacityForAllNamespacesErrorResponse Instance { get; } = new();

    private ListStorageV1CsistorageCapacityForAllNamespacesErrorResponse()
    {
    }

    public Task<ListStorageV1CsistorageCapacityForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListStorageV1CsistorageCapacityForAllNamespacesError.Create(response, ct);
}
