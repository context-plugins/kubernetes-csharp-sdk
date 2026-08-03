using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1CollectionNamespacedResourceClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1CollectionNamespacedResourceClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1CollectionNamespacedResourceClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1CollectionNamespacedResourceClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1CollectionNamespacedResourceClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1CollectionNamespacedResourceClaimErrorResponse : IErrorResponse<DeleteResourceV1CollectionNamespacedResourceClaimError>
{
    public static DeleteResourceV1CollectionNamespacedResourceClaimErrorResponse Instance { get; } = new();

    private DeleteResourceV1CollectionNamespacedResourceClaimErrorResponse()
    {
    }

    public Task<DeleteResourceV1CollectionNamespacedResourceClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteResourceV1CollectionNamespacedResourceClaimError.Create(response, ct);
}
