using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1IngressClassErrorResponse : IErrorResponse<WatchNetworkingV1IngressClassError>
{
    public static WatchNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private WatchNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<WatchNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1IngressClassError.Create(response, ct);
}
