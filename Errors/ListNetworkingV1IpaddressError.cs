using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1IpaddressError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1IpaddressErrorResponse : IErrorResponse<ListNetworkingV1IpaddressError>
{
    public static ListNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private ListNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<ListNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListNetworkingV1IpaddressError.Create(response, ct);
}
