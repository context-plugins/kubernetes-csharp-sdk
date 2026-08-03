using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1NamespacedNetworkPolicyListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1NamespacedNetworkPolicyListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1NamespacedNetworkPolicyListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1NamespacedNetworkPolicyListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1NamespacedNetworkPolicyListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1NamespacedNetworkPolicyListErrorResponse : IErrorResponse<WatchNetworkingV1NamespacedNetworkPolicyListError>
{
    public static WatchNetworkingV1NamespacedNetworkPolicyListErrorResponse Instance { get; } = new();

    private WatchNetworkingV1NamespacedNetworkPolicyListErrorResponse()
    {
    }

    public Task<WatchNetworkingV1NamespacedNetworkPolicyListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchNetworkingV1NamespacedNetworkPolicyListError.Create(response, ct);
}
