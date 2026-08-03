using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteDiscoveryV1NamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteDiscoveryV1NamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteDiscoveryV1NamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteDiscoveryV1NamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteDiscoveryV1NamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteDiscoveryV1NamespacedEndpointSliceErrorResponse : IErrorResponse<DeleteDiscoveryV1NamespacedEndpointSliceError>
{
    public static DeleteDiscoveryV1NamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private DeleteDiscoveryV1NamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<DeleteDiscoveryV1NamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteDiscoveryV1NamespacedEndpointSliceError.Create(response, ct);
}
