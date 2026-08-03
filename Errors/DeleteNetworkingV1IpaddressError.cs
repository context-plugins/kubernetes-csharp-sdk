using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1IpaddressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1IpaddressErrorResponse : IErrorResponse<DeleteNetworkingV1IpaddressError>
{
    public static DeleteNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNetworkingV1IpaddressError.Create(response, ct);
}
