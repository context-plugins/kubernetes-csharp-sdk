using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetDiscoveryV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetDiscoveryV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetDiscoveryV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetDiscoveryV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetDiscoveryV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetDiscoveryV1ApiresourcesErrorResponse : IErrorResponse<GetDiscoveryV1ApiresourcesError>
{
    public static GetDiscoveryV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetDiscoveryV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetDiscoveryV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetDiscoveryV1ApiresourcesError.Create(response, ct);
}
