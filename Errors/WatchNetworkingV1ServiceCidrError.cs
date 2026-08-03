using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1ServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1ServiceCidrError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1ServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1ServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1ServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1ServiceCidrErrorResponse : IErrorResponse<WatchNetworkingV1ServiceCidrError>
{
    public static WatchNetworkingV1ServiceCidrErrorResponse Instance { get; } = new();

    private WatchNetworkingV1ServiceCidrErrorResponse()
    {
    }

    public Task<WatchNetworkingV1ServiceCidrError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1ServiceCidrError.Create(response, ct);
}
