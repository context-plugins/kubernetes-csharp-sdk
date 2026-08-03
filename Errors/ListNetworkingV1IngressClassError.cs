using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1IngressClassErrorResponse : IErrorResponse<ListNetworkingV1IngressClassError>
{
    public static ListNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private ListNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<ListNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListNetworkingV1IngressClassError.Create(response, ct);
}
