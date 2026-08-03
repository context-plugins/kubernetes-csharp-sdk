using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<ReplaceDiscoveryV1NamespacedEndpointSliceError>
{
    public static ReplaceDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private ReplaceDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<ReplaceDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
