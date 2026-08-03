using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1IpaddressListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1IpaddressListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1IpaddressListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1IpaddressListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1IpaddressListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1IpaddressListErrorResponse : IErrorResponse<WatchNetworkingV1IpaddressListError>
{
    public static WatchNetworkingV1IpaddressListErrorResponse Instance { get; } = new();

    private WatchNetworkingV1IpaddressListErrorResponse()
    {
    }

    public Task<WatchNetworkingV1IpaddressListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1IpaddressListError.Create(response, ct);
}
