using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetNetworkingApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetNetworkingApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetNetworkingApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetNetworkingApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetNetworkingApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetNetworkingApigroupErrorResponse : IErrorResponse<GetNetworkingApigroupError>
{
    public static GetNetworkingApigroupErrorResponse Instance { get; } = new();

    private GetNetworkingApigroupErrorResponse()
    {
    }

    public Task<GetNetworkingApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetNetworkingApigroupError.Create(response, ct);
}
