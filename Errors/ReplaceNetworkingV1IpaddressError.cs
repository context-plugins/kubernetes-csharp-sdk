using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1IpaddressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1IpaddressErrorResponse : IErrorResponse<ReplaceNetworkingV1IpaddressError>
{
    public static ReplaceNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceNetworkingV1IpaddressError.Create(response, ct);
}
