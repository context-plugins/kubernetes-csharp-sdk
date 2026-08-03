using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1NetworkPolicyForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1NetworkPolicyForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1NetworkPolicyForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1NetworkPolicyForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1NetworkPolicyForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1NetworkPolicyForAllNamespacesErrorResponse : IErrorResponse<ListNetworkingV1NetworkPolicyForAllNamespacesError>
{
    public static ListNetworkingV1NetworkPolicyForAllNamespacesErrorResponse Instance { get; } = new();

    private ListNetworkingV1NetworkPolicyForAllNamespacesErrorResponse()
    {
    }

    public Task<ListNetworkingV1NetworkPolicyForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListNetworkingV1NetworkPolicyForAllNamespacesError.Create(response, ct);
}
