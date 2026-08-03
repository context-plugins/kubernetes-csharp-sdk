using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateResourceV1NamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateResourceV1NamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateResourceV1NamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateResourceV1NamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateResourceV1NamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateResourceV1NamespacedResourceClaimTemplateErrorResponse : IErrorResponse<CreateResourceV1NamespacedResourceClaimTemplateError>
{
    public static CreateResourceV1NamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private CreateResourceV1NamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<CreateResourceV1NamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateResourceV1NamespacedResourceClaimTemplateError.Create(response, ct);
}
