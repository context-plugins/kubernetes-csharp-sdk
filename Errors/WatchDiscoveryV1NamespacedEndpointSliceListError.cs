using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchDiscoveryV1NamespacedEndpointSliceListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchDiscoveryV1NamespacedEndpointSliceListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchDiscoveryV1NamespacedEndpointSliceListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchDiscoveryV1NamespacedEndpointSliceListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchDiscoveryV1NamespacedEndpointSliceListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchDiscoveryV1NamespacedEndpointSliceListErrorResponse : IErrorResponse<WatchDiscoveryV1NamespacedEndpointSliceListError>
{
    public static WatchDiscoveryV1NamespacedEndpointSliceListErrorResponse Instance { get; } = new();

    private WatchDiscoveryV1NamespacedEndpointSliceListErrorResponse()
    {
    }

    public Task<WatchDiscoveryV1NamespacedEndpointSliceListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchDiscoveryV1NamespacedEndpointSliceListError.Create(response, ct);
}
