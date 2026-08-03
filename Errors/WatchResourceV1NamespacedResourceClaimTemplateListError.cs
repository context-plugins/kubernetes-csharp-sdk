using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1NamespacedResourceClaimTemplateListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1NamespacedResourceClaimTemplateListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1NamespacedResourceClaimTemplateListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1NamespacedResourceClaimTemplateListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1NamespacedResourceClaimTemplateListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1NamespacedResourceClaimTemplateListErrorResponse : IErrorResponse<WatchResourceV1NamespacedResourceClaimTemplateListError>
{
    public static WatchResourceV1NamespacedResourceClaimTemplateListErrorResponse Instance { get; } = new();

    private WatchResourceV1NamespacedResourceClaimTemplateListErrorResponse()
    {
    }

    public Task<WatchResourceV1NamespacedResourceClaimTemplateListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1NamespacedResourceClaimTemplateListError.Create(response, ct);
}
