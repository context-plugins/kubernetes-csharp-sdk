using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1NamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1NamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1NamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1NamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1NamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1NamespacedNetworkPolicyErrorResponse : IErrorResponse<ReplaceNetworkingV1NamespacedNetworkPolicyError>
{
    public static ReplaceNetworkingV1NamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1NamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1NamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceNetworkingV1NamespacedNetworkPolicyError.Create(response, ct);
}
