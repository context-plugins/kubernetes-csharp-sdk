using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<ReadDiscoveryV1NamespacedEndpointSliceError>
{
    public static ReadDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private ReadDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<ReadDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
