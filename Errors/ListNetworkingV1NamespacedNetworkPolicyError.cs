using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1NamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1NamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1NamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1NamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1NamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1NamespacedNetworkPolicyErrorResponse : IErrorResponse<ListNetworkingV1NamespacedNetworkPolicyError>
{
    public static ListNetworkingV1NamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private ListNetworkingV1NamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<ListNetworkingV1NamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListNetworkingV1NamespacedNetworkPolicyError.Create(response, ct);
}
