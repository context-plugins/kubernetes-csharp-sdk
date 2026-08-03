using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta2CollectionNamespacedResourceClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta2CollectionNamespacedResourceClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta2CollectionNamespacedResourceClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta2CollectionNamespacedResourceClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta2CollectionNamespacedResourceClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta2CollectionNamespacedResourceClaimErrorResponse : IErrorResponse<DeleteResourceV1Beta2CollectionNamespacedResourceClaimError>
{
    public static DeleteResourceV1Beta2CollectionNamespacedResourceClaimErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta2CollectionNamespacedResourceClaimErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta2CollectionNamespacedResourceClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteResourceV1Beta2CollectionNamespacedResourceClaimError.Create(response, ct);
}
