using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<ListNetworkingV1NamespacedIngressError>
{
    public static ListNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private ListNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<ListNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListNetworkingV1NamespacedIngressError.Create(response, ct);
}
