using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNetworkingV1NamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNetworkingV1NamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNetworkingV1NamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNetworkingV1NamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNetworkingV1NamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNetworkingV1NamespacedNetworkPolicyErrorResponse : IErrorResponse<WatchNetworkingV1NamespacedNetworkPolicyError>
{
    public static WatchNetworkingV1NamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private WatchNetworkingV1NamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<WatchNetworkingV1NamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchNetworkingV1NamespacedNetworkPolicyError.Create(response, ct);
}
