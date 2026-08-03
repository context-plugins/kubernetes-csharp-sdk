using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateNetworkingV1IpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateNetworkingV1IpaddressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateNetworkingV1IpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateNetworkingV1IpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateNetworkingV1IpaddressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateNetworkingV1IpaddressErrorResponse : IErrorResponse<CreateNetworkingV1IpaddressError>
{
    public static CreateNetworkingV1IpaddressErrorResponse Instance { get; } = new();

    private CreateNetworkingV1IpaddressErrorResponse()
    {
    }

    public Task<CreateNetworkingV1IpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateNetworkingV1IpaddressError.Create(response, ct);
}
