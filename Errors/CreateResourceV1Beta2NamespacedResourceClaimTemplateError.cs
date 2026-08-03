using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateResourceV1Beta2NamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateResourceV1Beta2NamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateResourceV1Beta2NamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateResourceV1Beta2NamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateResourceV1Beta2NamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse : IErrorResponse<CreateResourceV1Beta2NamespacedResourceClaimTemplateError>
{
    public static CreateResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private CreateResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<CreateResourceV1Beta2NamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateResourceV1Beta2NamespacedResourceClaimTemplateError.Create(response, ct);
}
