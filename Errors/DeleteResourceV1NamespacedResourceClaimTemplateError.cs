using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1NamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1NamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1NamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1NamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1NamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1NamespacedResourceClaimTemplateErrorResponse : IErrorResponse<DeleteResourceV1NamespacedResourceClaimTemplateError>
{
    public static DeleteResourceV1NamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private DeleteResourceV1NamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<DeleteResourceV1NamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteResourceV1NamespacedResourceClaimTemplateError.Create(response, ct);
}
