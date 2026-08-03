using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteDiscoveryV1CollectionNamespacedEndpointSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteDiscoveryV1CollectionNamespacedEndpointSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteDiscoveryV1CollectionNamespacedEndpointSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteDiscoveryV1CollectionNamespacedEndpointSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteDiscoveryV1CollectionNamespacedEndpointSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteDiscoveryV1CollectionNamespacedEndpointSliceErrorResponse : IErrorResponse<DeleteDiscoveryV1CollectionNamespacedEndpointSliceError>
{
    public static DeleteDiscoveryV1CollectionNamespacedEndpointSliceErrorResponse Instance { get; } = new();

    private DeleteDiscoveryV1CollectionNamespacedEndpointSliceErrorResponse()
    {
    }

    public Task<DeleteDiscoveryV1CollectionNamespacedEndpointSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteDiscoveryV1CollectionNamespacedEndpointSliceError.Create(response, ct);
}
