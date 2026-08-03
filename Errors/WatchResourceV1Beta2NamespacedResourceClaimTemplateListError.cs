using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta2NamespacedResourceClaimTemplateListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta2NamespacedResourceClaimTemplateListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta2NamespacedResourceClaimTemplateListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta2NamespacedResourceClaimTemplateListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta2NamespacedResourceClaimTemplateListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta2NamespacedResourceClaimTemplateListErrorResponse : IErrorResponse<WatchResourceV1Beta2NamespacedResourceClaimTemplateListError>
{
    public static WatchResourceV1Beta2NamespacedResourceClaimTemplateListErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta2NamespacedResourceClaimTemplateListErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta2NamespacedResourceClaimTemplateListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchResourceV1Beta2NamespacedResourceClaimTemplateListError.Create(response, ct);
}
