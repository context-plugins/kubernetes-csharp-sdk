using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadResourceV1Beta2NamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadResourceV1Beta2NamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadResourceV1Beta2NamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadResourceV1Beta2NamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadResourceV1Beta2NamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse : IErrorResponse<ReadResourceV1Beta2NamespacedResourceClaimTemplateError>
{
    public static ReadResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private ReadResourceV1Beta2NamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<ReadResourceV1Beta2NamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadResourceV1Beta2NamespacedResourceClaimTemplateError.Create(response, ct);
}
