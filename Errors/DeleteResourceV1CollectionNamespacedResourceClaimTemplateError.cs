using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1CollectionNamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1CollectionNamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1CollectionNamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1CollectionNamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1CollectionNamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1CollectionNamespacedResourceClaimTemplateErrorResponse : IErrorResponse<DeleteResourceV1CollectionNamespacedResourceClaimTemplateError>
{
    public static DeleteResourceV1CollectionNamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private DeleteResourceV1CollectionNamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<DeleteResourceV1CollectionNamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteResourceV1CollectionNamespacedResourceClaimTemplateError.Create(response, ct);
}
