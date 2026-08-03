using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchDiscoveryV1EndpointSliceListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchDiscoveryV1EndpointSliceListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchDiscoveryV1EndpointSliceListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchDiscoveryV1EndpointSliceListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchDiscoveryV1EndpointSliceListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchDiscoveryV1EndpointSliceListForAllNamespacesErrorResponse : IErrorResponse<WatchDiscoveryV1EndpointSliceListForAllNamespacesError>
{
    public static WatchDiscoveryV1EndpointSliceListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchDiscoveryV1EndpointSliceListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchDiscoveryV1EndpointSliceListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchDiscoveryV1EndpointSliceListForAllNamespacesError.Create(response, ct);
}
