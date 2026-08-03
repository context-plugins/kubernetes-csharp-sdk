using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadNetworkingV1IpaddressError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadNetworkingV1IpaddressErrorResponse : IErrorResponse<ReadNetworkingV1IpaddressError>
{
    public static ReadNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private ReadNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<ReadNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadNetworkingV1IpaddressError.Create(response, ct);
}
