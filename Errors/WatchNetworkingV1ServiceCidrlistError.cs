using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1ServiceCidrlistError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1ServiceCidrlistError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1ServiceCidrlistError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1ServiceCidrlistError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1ServiceCidrlistError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1ServiceCidrlistErrorResponse : IErrorResponse<WatchNetworkingV1ServiceCidrlistError>
{
    public static WatchNetworkingV1ServiceCidrlistErrorResponse Instance { get; } = new();

    private WatchNetworkingV1ServiceCidrlistErrorResponse()
    {
    }

    public Task<WatchNetworkingV1ServiceCidrlistError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1ServiceCidrlistError.Create(response, ct);
}
