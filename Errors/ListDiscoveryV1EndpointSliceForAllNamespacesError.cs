using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListDiscoveryV1EndpointSliceForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListDiscoveryV1EndpointSliceForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListDiscoveryV1EndpointSliceForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListDiscoveryV1EndpointSliceForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListDiscoveryV1EndpointSliceForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListDiscoveryV1EndpointSliceForAllNamespacesErrorResponse : IErrorResponse<ListDiscoveryV1EndpointSliceForAllNamespacesError>
{
    public static ListDiscoveryV1EndpointSliceForAllNamespacesErrorResponse Instance { get; } = new();

    private ListDiscoveryV1EndpointSliceForAllNamespacesErrorResponse()
    {
    }

    public Task<ListDiscoveryV1EndpointSliceForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListDiscoveryV1EndpointSliceForAllNamespacesError.Create(response, ct);
}
