using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<PatchDiscoveryV1NamespacedEndpointSliceError>
{
    public static PatchDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private PatchDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<PatchDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
