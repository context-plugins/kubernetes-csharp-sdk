using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<WatchNetworkingV1NamespacedIngressError>
{
    public static WatchNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private WatchNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<WatchNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNetworkingV1NamespacedIngressError.Create(response, ct);
}
