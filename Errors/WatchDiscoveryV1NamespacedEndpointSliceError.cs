using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<WatchDiscoveryV1NamespacedEndpointSliceError>
{
    public static WatchDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private WatchDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<WatchDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
