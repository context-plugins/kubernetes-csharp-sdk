using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1NamespacedResourceClaimListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1NamespacedResourceClaimListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1NamespacedResourceClaimListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1NamespacedResourceClaimListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1NamespacedResourceClaimListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1NamespacedResourceClaimListErrorResponse : IErrorResponse<WatchResourceV1NamespacedResourceClaimListError>
{
    public static WatchResourceV1NamespacedResourceClaimListErrorResponse Instance { get; } = new();

    private WatchResourceV1NamespacedResourceClaimListErrorResponse()
    {
    }

    public Task<WatchResourceV1NamespacedResourceClaimListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1NamespacedResourceClaimListError.Create(response, ct);
}
