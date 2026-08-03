using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1IngressListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1IngressListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1IngressListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1IngressListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1IngressListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1IngressListForAllNamespacesErrorResponse : IErrorResponse<WatchNetworkingV1IngressListForAllNamespacesError>
{
    public static WatchNetworkingV1IngressListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchNetworkingV1IngressListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchNetworkingV1IngressListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchNetworkingV1IngressListForAllNamespacesError.Create(response, ct);
}
