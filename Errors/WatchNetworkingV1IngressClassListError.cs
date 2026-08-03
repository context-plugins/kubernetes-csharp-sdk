using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1IngressClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1IngressClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1IngressClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1IngressClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1IngressClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1IngressClassListErrorResponse : IErrorResponse<WatchNetworkingV1IngressClassListError>
{
    public static WatchNetworkingV1IngressClassListErrorResponse Instance { get; } = new();

    private WatchNetworkingV1IngressClassListErrorResponse()
    {
    }

    public Task<WatchNetworkingV1IngressClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1IngressClassListError.Create(response, ct);
}
