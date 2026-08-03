using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1IngressForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1IngressForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1IngressForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1IngressForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1IngressForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1IngressForAllNamespacesErrorResponse : IErrorResponse<ListNetworkingV1IngressForAllNamespacesError>
{
    public static ListNetworkingV1IngressForAllNamespacesErrorResponse Instance { get; } = new();

    private ListNetworkingV1IngressForAllNamespacesErrorResponse()
    {
    }

    public Task<ListNetworkingV1IngressForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListNetworkingV1IngressForAllNamespacesError.Create(response, ct);
}
