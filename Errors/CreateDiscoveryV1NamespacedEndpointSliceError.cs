using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<CreateDiscoveryV1NamespacedEndpointSliceError>
{
    public static CreateDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private CreateDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<CreateDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
