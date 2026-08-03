using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta2NamespacedResourceClaimListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta2NamespacedResourceClaimListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta2NamespacedResourceClaimListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta2NamespacedResourceClaimListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta2NamespacedResourceClaimListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta2NamespacedResourceClaimListErrorResponse : IErrorResponse<WatchResourceV1Beta2NamespacedResourceClaimListError>
{
    public static WatchResourceV1Beta2NamespacedResourceClaimListErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta2NamespacedResourceClaimListErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta2NamespacedResourceClaimListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1Beta2NamespacedResourceClaimListError.Create(response, ct);
}
