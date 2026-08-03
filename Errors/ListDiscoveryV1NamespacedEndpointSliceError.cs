using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<ListDiscoveryV1NamespacedEndpointSliceError>
{
    public static ListDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private ListDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<ListDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
