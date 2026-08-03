using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1IpaddressError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1IpaddressErrorResponse : IErrorResponse<WatchNetworkingV1IpaddressError>
{
    public static WatchNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private WatchNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<WatchNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1IpaddressError.Create(response, ct);
}
