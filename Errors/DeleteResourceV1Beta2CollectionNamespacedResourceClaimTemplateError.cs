using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateErrorResponse : IErrorResponse<DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError>
{
    public static DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteResourceV1Beta2CollectionNamespacedResourceClaimTemplateError.Create(response, ct);
}
